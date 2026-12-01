using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Text;
using CajeroCorrecaminos.Estructuras;
using CajeroCorrecaminos.Modelos;
using CajeroCorrecaminos.Servicios;

namespace CajeroCorrecaminos
{
    // Panel que se dibuja sin parpadeo (doble búfer).
    public class PanelDoble : Panel
    {
        public PanelDoble()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }

    // Laboratorio de estructuras: demuestra en vivo la cola, la pila, el árbol BST, el grafo y la
    // lista circular sobre el MISMO Banco que usa el cajero. Se construye por código (sin diseñador)
    // para mantener el proyecto modular: este formulario solo presenta; la lógica vive en
    // Estructuras/ y Servicios/.
    public class FormLaboratorio : Form
    {
        private const string Sede = EstadoLaboratorio.Sede;

        private readonly Banco banco;
        private readonly EstadoLaboratorio estado;     // red y colas: sobreviven al cierre de esta ventana
        private readonly Grafo grafo;
        private readonly ProcesadorCola procesador;
        private readonly Color azul = Color.FromArgb(30, 42, 68);
        private readonly Color naranja = Color.FromArgb(242, 140, 40);

        private const int SemillaPico = 2026;

        // Mientras un trabajo pesado corre en otro hilo la ventana queda deshabilitada y no se cierra.
        private bool ocupado;
        private TabControl tabs = null!;

        // ---- pestaña cola ----
        private NumericUpDown nudPico = null!;
        private Label lblEstadoCola = null!;
        private ListBox lstEntrada = null!;
        private ListBox lstReintentos = null!;
        private TextBox txtLogCola = null!;
        private ComboBox cmbCuentaReversa = null!;

        // ---- pestaña árbol ----
        private TextBox txtCodigo = null!;
        private Label lblInfoArbol = null!;
        private Label lblResArbol = null!;
        private ListBox lstCodigos = null!;
        private PanelDoble pnlArbol = null!;
        private List<int> caminoResaltado = new List<int>();

        // ---- pestaña grafo ----
        private PanelDoble pnlGrafo = null!;
        private ComboBox cmbOrigen = null!;
        private ComboBox cmbDestino = null!;
        private Label lblRuta = null!;
        private CheckedListBox clbEnlaces = null!;
        private List<(int A, int B, int Peso, bool Activa)> conexiones = new List<(int A, int B, int Peso, bool Activa)>();
        private ResultadoRuta? rutaActual;
        private bool cargandoEnlaces;

        private static readonly PointF[] PosicionesGrafo =
        {
            new PointF(0.45f, 0.45f), // Sede Arequipa
            new PointF(0.25f, 0.20f), // Cayma
            new PointF(0.58f, 0.17f), // Yanahuara
            new PointF(0.78f, 0.62f), // Characato
            new PointF(0.28f, 0.75f), // Camaná
            new PointF(0.10f, 0.90f), // Mollendo
            new PointF(0.82f, 0.33f), // Chivay
            new PointF(0.92f, 0.10f), // Cabanaconde
            new PointF(0.55f, 0.88f)  // Aplao
        };

        // ---- pestaña rendimiento ----
        private NumericUpDown nudN = null!;
        private TextBox txtMedicion = null!;
        private Button btnMedir = null!;

        // ---- pestaña cajero (fila de clientes + efectivo) ----
        private PanelDoble pnlFila = null!;
        private PanelDoble pnlEfectivo = null!;
        private Label lblEstadoCajero = null!;
        private Label lblResCajero = null!;
        private CheckBox chkAtasco = null!;
        private ComboBox cmbCuentaCajero = null!;
        private NumericUpDown nudRetiro = null!;

        // ---- pestaña pruebas ----
        private ListView lvPruebas = null!;
        private Label lblResumenPruebas = null!;
        private List<ResultadoPrueba> ultimasPruebas = new List<ResultadoPrueba>();
        private DateTime fechaPruebas;

        public FormLaboratorio(Banco banco, EstadoLaboratorio estado)
        {
            this.banco = banco;
            this.estado = estado;
            grafo = estado.Grafo;
            procesador = estado.Procesador;

            Text = "Laboratorio de estructuras de datos — Caja Arequipa (prototipo)";
            ClientSize = new Size(1120, 700);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9F);

            tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(CrearTabCola());
            tabs.TabPages.Add(CrearTabArbol());
            tabs.TabPages.Add(CrearTabGrafo());
            tabs.TabPages.Add(CrearTabRendimiento());
            tabs.TabPages.Add(CrearTabPruebas());
            tabs.TabPages.Add(CrearTabCajero());
            Controls.Add(tabs);

            RefrescarCola();
            RefrescarArbol();
            RefrescarGrafo();
            RefrescarCajero();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (ocupado) e.Cancel = true;   // no se cierra a mitad de un procesamiento
            base.OnFormClosing(e);
        }

        private void EstablecerOcupado(bool valor)
        {
            ocupado = valor;
            tabs.Enabled = !valor;
            Cursor = valor ? Cursors.WaitCursor : Cursors.Default;
            if (!valor) pnlArbol.Invalidate();
        }

        // ============================================================
        //  Utilidades de interfaz
        // ============================================================
        private Button Boton(string texto, EventHandler clic, int ancho = 170)
        {
            Button b = new Button
            {
                Text = texto,
                Width = ancho,
                Height = 32,
                Margin = new Padding(4),
                FlatStyle = FlatStyle.Flat,
                BackColor = azul,
                ForeColor = Color.White
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += clic;
            return b;
        }

        private static Label Etiqueta(string texto) =>
            new Label { Text = texto, AutoSize = true, Margin = new Padding(8, 10, 4, 0) };

        private static TabPage NuevaPestana(string titulo) =>
            new TabPage(titulo) { Padding = new Padding(6) };

        // ============================================================
        //  PESTAÑA 1: COLA (FIFO) + PILA (reversas) + LISTA CIRCULAR (reintentos)
        // ============================================================
        private TabPage CrearTabCola()
        {
            TabPage tab = NuevaPestana("1. Cola de picos y reintentos");

            TableLayoutPanel tabla = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
            tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));

            FlowLayoutPanel barra = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
            nudPico = new NumericUpDown { Minimum = 1, Maximum = 200000, Value = 5000, Width = 90, Margin = new Padding(4, 8, 4, 0) };
            barra.Controls.Add(Etiqueta("Llegadas del pico:"));
            barra.Controls.Add(nudPico);
            barra.Controls.Add(Boton("Generar pico de llegadas", (s, e) => GenerarPico(), 190));
            barra.Controls.Add(Boton("Atender 1", (s, e) => Atender(1), 90));
            barra.Controls.Add(Boton("Atender 100", (s, e) => Atender(100), 100));
            barra.Controls.Add(Boton("Atender todas", (s, e) => Atender(int.MaxValue), 120));
            barra.Controls.Add(Boton("Tick de reintentos", (s, e) => { Registrar(procesador.Tick()); RefrescarCola(); }, 150));
            barra.Controls.Add(Boton("Ciclo completo de reintentos", (s, e) => CicloReintentos(), 200));

            cmbCuentaReversa = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 90, Margin = new Padding(4, 8, 4, 0) };
            foreach (Cuenta c in banco.Cuentas) cmbCuentaReversa.Items.Add(c.Numero);
            cmbCuentaReversa.SelectedIndex = 0;
            barra.Controls.Add(Etiqueta("Pila — cuenta:"));
            barra.Controls.Add(cmbCuentaReversa);
            barra.Controls.Add(Boton("Revertir última operación", (s, e) => RevertirUltimo(), 190));

            lblEstadoCola = new Label { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(6, 4, 6, 4), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };

            TableLayoutPanel listas = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            listas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            listas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            lstEntrada = new ListBox { Dock = DockStyle.Fill, HorizontalScrollbar = true, Font = new Font("Consolas", 8.5F) };
            lstReintentos = new ListBox { Dock = DockStyle.Fill, HorizontalScrollbar = true, Font = new Font("Consolas", 8.5F) };
            GroupBox g1 = new GroupBox { Text = "Cola de entrada (frente → final = orden de llegada)", Dock = DockStyle.Fill };
            GroupBox g2 = new GroupBox { Text = "Cola de reintentos (agencias sin conexión)", Dock = DockStyle.Fill };
            g1.Controls.Add(lstEntrada);
            g2.Controls.Add(lstReintentos);
            listas.Controls.Add(g1, 0, 0);
            listas.Controls.Add(g2, 1, 0);

            txtLogCola = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 9F)
            };

            tabla.Controls.Add(barra, 0, 0);
            tabla.Controls.Add(lblEstadoCola, 0, 1);
            tabla.Controls.Add(listas, 0, 2);
            tabla.Controls.Add(txtLogCola, 0, 3);
            tab.Controls.Add(tabla);
            return tab;
        }

        private void GenerarPico()
        {
            int n = (int)nudPico.Value;
            List<string> agencias = new List<string>();
            foreach (string nombre in grafo.Nombres)
            {
                if (nombre != Sede) agencias.Add(nombre);
            }

            List<string> cuentas = new List<string>();
            foreach (Cuenta c in banco.Cuentas) cuentas.Add(c.Numero);

            List<Solicitud> pico = GeneradorCarga.GenerarPico(n, agencias, cuentas, SemillaPico, estado.SiguienteSolicitud);
            foreach (Solicitud s in pico) procesador.Encolar(s);
            estado.SiguienteSolicitud += n;

            Registrar($"Llegó un pico de {n:N0} solicitudes (semilla {SemillaPico}). En cola: {procesador.Entrada.Cantidad:N0}.");
            RefrescarCola();
        }

        private async void Atender(int cuantas)
        {
            if (ocupado) return;

            if (procesador.Entrada.EstaVacia)
            {
                Registrar("La cola de entrada está vacía: genera un pico de llegadas.");
                return;
            }

            int atendidasAntes = procesador.Atendidas;
            int rechazadasAntes = procesador.Rechazadas;
            int diferidasAntes = procesador.Diferidas;

            EstablecerOcupado(true);
            try
            {
                // El trabajo pesado corre en otro hilo para que la ventana no se congele. Mientras tanto la
                // interfaz está deshabilitada, así que nadie más toca la cola ni el banco.
                (int hechas, long ms, ResultadoProceso? ultimo) = await Task.Run(() =>
                {
                    Stopwatch reloj = Stopwatch.StartNew();
                    int procesadas = 0;
                    ResultadoProceso? ultimoResultado = null;
                    while (procesadas < cuantas)
                    {
                        ResultadoProceso? r = procesador.ProcesarSiguiente();
                        if (r == null) break;
                        ultimoResultado = r;
                        procesadas++;
                    }
                    reloj.Stop();
                    return (procesadas, reloj.ElapsedMilliseconds, ultimoResultado);
                });

                double segundos = Math.Max(0.001, ms / 1000.0);
                Registrar($"Se procesaron {hechas:N0} solicitudes en {ms} ms ({hechas / segundos:N0} sol/s): " +
                          $"{procesador.Atendidas - atendidasAntes:N0} atendidas, " +
                          $"{procesador.Rechazadas - rechazadasAntes:N0} rechazadas, " +
                          $"{procesador.Diferidas - diferidasAntes:N0} diferidas.");
                if (ultimo != null) Registrar("   última → " + ultimo.Mensaje);
            }
            catch (Exception ex)
            {
                Registrar("Error al procesar: " + ex.Message);
            }
            finally
            {
                EstablecerOcupado(false);
            }

            RefrescarCola();
            RefrescarArbol();
        }

        // Recorre los turnos circulares con una cota explícita: nunca queda en bucle infinito.
        private void CicloReintentos()
        {
            if (procesador.Turnos.EstaVacia) return;

            int maximoTicks = procesador.Turnos.Cantidad * ProcesadorCola.MaxIntentos;
            int ticks = 0;
            while (ticks < maximoTicks && !procesador.Reintentos.EstaVacia)
            {
                Registrar(procesador.Tick());
                ticks++;
            }

            Registrar($"Ciclo terminado tras {ticks} tick(s) (cota = {maximoTicks}). En reintentos: {procesador.Reintentos.Cantidad:N0}.");
            RefrescarCola();
        }

        private void RevertirUltimo()
        {
            Cuenta? cuenta = banco.BuscarCuenta(cmbCuentaReversa.Text);
            if (cuenta == null) return;

            Resultado r = banco.RevertirUltima(cuenta);
            Registrar($"[Pila de {cuenta.Numero}] {r.Mensaje}  (saldo S/ {cuenta.Saldo:0.00}, pendientes de revertir: {cuenta.PilaReversas.Cantidad})");
            RefrescarArbol();
        }

        private void Registrar(string texto)
        {
            txtLogCola.AppendText($"{DateTime.Now:HH:mm:ss}  {texto}{Environment.NewLine}");
        }

        private void RefrescarCola()
        {
            lblEstadoCola.Text =
                $"En entrada: {procesador.Entrada.Cantidad:N0}   |   En reintentos: {procesador.Reintentos.Cantidad:N0}   |   " +
                $"Atendidas: {procesador.Atendidas:N0}   |   Rechazadas: {procesador.Rechazadas:N0}   |   " +
                $"Diferidas: {procesador.Diferidas:N0}   |   Violaciones de orden FIFO: {procesador.ViolacionesDeOrden}";

            MostrarPrimeros(lstEntrada, procesador.Entrada, procesador.Entrada.Cantidad, 300);
            MostrarPrimeros(lstReintentos, procesador.Reintentos, procesador.Reintentos.Cantidad, 300);
        }

        private static void MostrarPrimeros(ListBox lista, IEnumerable<Solicitud> origen, int total, int maximo)
        {
            lista.BeginUpdate();
            lista.Items.Clear();

            int mostradas = 0;
            foreach (Solicitud s in origen)
            {
                if (mostradas >= maximo) break;
                lista.Items.Add(s.ToString());
                mostradas++;
            }

            if (total > mostradas)
                lista.Items.Add($"... y {total - mostradas:N0} más");

            lista.EndUpdate();
        }

        // ============================================================
        //  PESTAÑA 2: ÁRBOL BINARIO DE BÚSQUEDA
        // ============================================================
        private TabPage CrearTabArbol()
        {
            TabPage tab = NuevaPestana("2. Árbol BST (consulta por código)");

            TableLayoutPanel tabla = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4 };
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72));
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
            tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            FlowLayoutPanel barra = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
            txtCodigo = new TextBox { Width = 130, Margin = new Padding(4, 8, 4, 0) };
            barra.Controls.Add(Etiqueta("Código de operación:"));
            barra.Controls.Add(txtCodigo);
            barra.Controls.Add(Boton("Buscar en el árbol", (s, e) => Consultar(true, false), 160));
            barra.Controls.Add(Boton("Buscar en la lista", (s, e) => Consultar(false, true), 160));
            barra.Controls.Add(Boton("Comparar ambas", (s, e) => Consultar(true, true), 140));
            barra.Controls.Add(Boton("Generar 1 000 operaciones", (s, e) => GenerarOperaciones(1000), 200));
            tabla.Controls.Add(barra, 0, 0);
            tabla.SetColumnSpan(barra, 2);

            lblInfoArbol = new Label { AutoSize = true, Padding = new Padding(6, 4, 6, 2), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            tabla.Controls.Add(lblInfoArbol, 0, 1);
            tabla.SetColumnSpan(lblInfoArbol, 2);

            lblResArbol = new Label { AutoSize = true, Padding = new Padding(6, 2, 6, 6), ForeColor = Color.FromArgb(30, 42, 68) };
            tabla.Controls.Add(lblResArbol, 0, 2);
            tabla.SetColumnSpan(lblResArbol, 2);

            pnlArbol = new PanelDoble { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            pnlArbol.Paint += PintarArbol;
            tabla.Controls.Add(pnlArbol, 0, 3);

            lstCodigos = new ListBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 8.5F) };
            lstCodigos.SelectedIndexChanged += (s, e) =>
            {
                string texto = lstCodigos.SelectedItem?.ToString() ?? "";
                if (texto.StartsWith("OP-") && texto.Length >= 10) txtCodigo.Text = texto.Substring(0, 10);
            };
            GroupBox grupo = new GroupBox { Text = "Códigos en orden (recorrido en orden)", Dock = DockStyle.Fill };
            grupo.Controls.Add(lstCodigos);
            tabla.Controls.Add(grupo, 1, 3);

            tab.Controls.Add(tabla);
            return tab;
        }

        private static bool LeerCodigo(string texto, out int codigo)
        {
            StringBuilder digitos = new StringBuilder();
            foreach (char c in texto)
            {
                if (char.IsDigit(c)) digitos.Append(c);
            }
            return int.TryParse(digitos.ToString(), out codigo);
        }

        private static double Microsegundos(long inicio, long fin) =>
            (fin - inicio) * 1_000_000.0 / Stopwatch.Frequency;

        private void Consultar(bool usarArbol, bool usarLista)
        {
            if (!LeerCodigo(txtCodigo.Text, out int codigo))
            {
                lblResArbol.Text = "Escribe un código válido (por ejemplo OP-6285070) o elige uno de la lista de la derecha.";
                return;
            }

            StringBuilder sb = new StringBuilder();

            if (usarArbol)
            {
                long t0 = Stopwatch.GetTimestamp();
                Operacion? op = banco.BuscarPorCodigo(codigo, out int comparaciones);
                long t1 = Stopwatch.GetTimestamp();

                caminoResaltado = banco.Indice.CaminoDeBusqueda(codigo);
                sb.Append(op != null
                    ? $"ÁRBOL: encontrada → {op}  |  {comparaciones} comparaciones, {Microsegundos(t0, t1):0.0} µs.   "
                    : $"ÁRBOL: el código OP-{codigo:0000000} no existe  |  {comparaciones} comparaciones, {Microsegundos(t0, t1):0.0} µs.   ");
            }

            if (usarLista)
            {
                long t0 = Stopwatch.GetTimestamp();
                Operacion? op = banco.BuscarPorCodigoLineal(codigo, out int comparaciones);
                long t1 = Stopwatch.GetTimestamp();

                sb.Append(op != null
                    ? $"LISTA (lineal): encontrada  |  {comparaciones:N0} comparaciones, {Microsegundos(t0, t1):0.0} µs."
                    : $"LISTA (lineal): no existe  |  {comparaciones:N0} comparaciones, {Microsegundos(t0, t1):0.0} µs.");
            }

            lblResArbol.Text = sb.ToString();
            pnlArbol.Invalidate();
        }

        private void GenerarOperaciones(int cantidad)
        {
            Cuenta? cuenta = banco.BuscarCuenta("1001");
            if (cuenta == null) return;

            for (int i = 0; i < cantidad; i++)
                banco.Depositar(cuenta, 1m);

            RefrescarArbol();
            lblResArbol.Text = $"Se registraron {cantidad:N0} depósitos de S/ 1.00 en la cuenta 1001 (cada uno entra a la lista, a la pila y al árbol).";
        }

        private void RefrescarArbol()
        {
            int n = banco.Indice.Cantidad;
            int altura = banco.Indice.Altura();
            double log2 = n > 0 ? Math.Log2(n) : 0;
            lblInfoArbol.Text = $"Nodos: {n:N0}   |   Altura: {altura}   |   log₂(n) ≈ {log2:0.0}   |   Mínimo: {FormatoCodigo(banco.Indice.Minimo())}   |   Máximo: {FormatoCodigo(banco.Indice.Maximo())}";

            lstCodigos.BeginUpdate();
            lstCodigos.Items.Clear();
            foreach (KeyValuePair<int, Operacion> par in banco.Indice.EnOrden(200))
                lstCodigos.Items.Add($"{par.Value.CodigoTexto}  (#{par.Value.Id:000} {par.Value.Tipo})");
            lstCodigos.EndUpdate();

            pnlArbol.Invalidate();
        }

        private static string FormatoCodigo(int? codigo) => codigo.HasValue ? $"OP-{codigo.Value:0000000}" : "—";

        private void PintarArbol(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (ocupado)
            {
                g.DrawString("Procesando solicitudes...", Font, Brushes.Gray, 10, 10);
                return;
            }

            const int maxNivel = 4;
            List<(int Clave, int Nivel, int Indice)> nodos = banco.Indice.NodosParaDibujo(maxNivel);

            if (nodos.Count == 0)
            {
                g.DrawString("El índice está vacío. Procesa la cola o genera operaciones.", Font, Brushes.Gray, 10, 10);
                return;
            }

            float ancho = pnlArbol.ClientSize.Width;
            float alto = pnlArbol.ClientSize.Height;
            float anchoNodo = Math.Max(34f, Math.Min(64f, ancho / 17f));
            const float altoNodo = 22f;

            PointF Posicion(int nivel, int indice)
            {
                int primeroDelNivel = 1 << nivel;
                int posicionEnNivel = indice - primeroDelNivel;
                float x = (posicionEnNivel + 0.5f) / primeroDelNivel * ancho;
                float y = 30f + nivel * ((alto - 80f) / maxNivel);
                return new PointF(x, y);
            }

            // Se guarda la posición de cada nodo dibujado para poder trazar las líneas hacia sus padres.
            Dictionary<int, PointF> posiciones = new Dictionary<int, PointF>();
            foreach ((int clave, int nivel, int indice) in nodos)
                posiciones[indice] = Posicion(nivel, indice);

            using Pen lineaPadre = new Pen(Color.Gray, 1.5f);
            foreach ((int clave, int nivel, int indice) in nodos)
            {
                if (indice > 1 && posiciones.TryGetValue(indice / 2, out PointF padre))
                    g.DrawLine(lineaPadre, padre, posiciones[indice]);
            }

            using Font fuente = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            using StringFormat centrado = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using SolidBrush normal = new SolidBrush(Color.LightSteelBlue);
            using SolidBrush resaltado = new SolidBrush(naranja);
            using Pen borde = new Pen(azul, 1f);

            foreach ((int clave, int nivel, int indice) in nodos)
            {
                PointF p = posiciones[indice];
                RectangleF caja = new RectangleF(p.X - anchoNodo / 2, p.Y - altoNodo / 2, anchoNodo, altoNodo);
                g.FillRectangle(caminoResaltado.Contains(clave) ? resaltado : normal, caja);
                g.DrawRectangle(borde, caja.X, caja.Y, caja.Width, caja.Height);
                g.DrawString(clave.ToString("0000000"), fuente, Brushes.Black, caja, centrado);
            }

            g.DrawString("Se dibujan los primeros 5 niveles. Naranja = camino recorrido por la última búsqueda.",
                Font, Brushes.DimGray, 8, alto - 22);
        }

        // ============================================================
        //  PESTAÑA 3: GRAFO DE AGENCIAS (rutas mínimas con conectividad intermitente)
        // ============================================================
        private TabPage CrearTabGrafo()
        {
            TabPage tab = NuevaPestana("3. Grafo de agencias");

            TableLayoutPanel tabla = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));

            pnlGrafo = new PanelDoble { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            pnlGrafo.Paint += PintarGrafo;
            tabla.Controls.Add(pnlGrafo, 0, 0);

            FlowLayoutPanel lateral = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };

            cmbOrigen = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
            cmbDestino = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
            foreach (string nombre in grafo.Nombres)
            {
                cmbOrigen.Items.Add(nombre);
                cmbDestino.Items.Add(nombre);
            }
            cmbOrigen.SelectedIndex = 0;
            cmbDestino.SelectedIndex = grafo.IndiceDe("Mollendo");

            lblRuta = new Label { AutoSize = false, Width = 270, Height = 90, ForeColor = azul, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };

            clbEnlaces = new CheckedListBox { Width = 270, Height = 260, CheckOnClick = true };
            clbEnlaces.ItemCheck += (s, e) =>
            {
                if (cargandoEnlaces || e.Index < 0 || e.Index >= conexiones.Count) return;
                var (a, b, _, _) = conexiones[e.Index];
                grafo.CambiarEstado(a, b, e.NewValue == CheckState.Checked);
                RecalcularRuta();
                pnlGrafo.Invalidate();
                RefrescarCola();
            };

            lateral.Controls.Add(Etiqueta("Origen:"));
            lateral.Controls.Add(cmbOrigen);
            lateral.Controls.Add(Etiqueta("Destino:"));
            lateral.Controls.Add(cmbDestino);
            lateral.Controls.Add(Boton("Calcular ruta mínima (Dijkstra)", (s, e) => { RecalcularRuta(); pnlGrafo.Invalidate(); }, 260));
            lateral.Controls.Add(lblRuta);
            lateral.Controls.Add(Etiqueta("Enlaces (desmarca para simular un corte):"));
            lateral.Controls.Add(clbEnlaces);
            tabla.Controls.Add(lateral, 1, 0);

            tab.Controls.Add(tabla);
            return tab;
        }

        private void RefrescarGrafo()
        {
            cargandoEnlaces = true;
            clbEnlaces.Items.Clear();
            conexiones = grafo.Conexiones();
            foreach ((int a, int b, int peso, bool activa) in conexiones)
                clbEnlaces.Items.Add($"{grafo.Nombres[a]} — {grafo.Nombres[b]} ({peso} min)", activa);
            cargandoEnlaces = false;

            RecalcularRuta();
            pnlGrafo.Invalidate();
        }

        private void RecalcularRuta()
        {
            if (cmbOrigen.SelectedIndex < 0 || cmbDestino.SelectedIndex < 0) return;

            rutaActual = grafo.RutaMinima(cmbOrigen.SelectedIndex, cmbDestino.SelectedIndex);
            if (rutaActual == null)
            {
                lblRuta.Text = "Sin ruta: la agencia está aislada. Sus operaciones esperan en la cola de reintentos.";
                return;
            }

            List<string> nombres = new List<string>();
            foreach (int v in rutaActual.Ruta) nombres.Add(grafo.Nombres[v]);
            lblRuta.Text = $"Ruta: {string.Join(" → ", nombres)}\nCosto total: {rutaActual.Costo} min";
        }

        private void PintarGrafo(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            float ancho = pnlGrafo.ClientSize.Width;
            float alto = pnlGrafo.ClientSize.Height;

            PointF Punto(int v) => new PointF(PosicionesGrafo[v].X * ancho, PosicionesGrafo[v].Y * alto);

            bool EnRuta(int a, int b)
            {
                if (rutaActual == null) return false;
                for (int i = 0; i + 1 < rutaActual.Ruta.Count; i++)
                {
                    int x = rutaActual.Ruta[i];
                    int y = rutaActual.Ruta[i + 1];
                    if ((x == a && y == b) || (x == b && y == a)) return true;
                }
                return false;
            }

            using Font fuente = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using Font fuentePeso = new Font("Segoe UI", 8F);
            using Pen activa = new Pen(Color.SeaGreen, 2f);
            using Pen caida = new Pen(Color.Firebrick, 2f) { DashStyle = DashStyle.Dash };
            using Pen ruta = new Pen(naranja, 5f);

            foreach ((int a, int b, int peso, bool estaActiva) in grafo.Conexiones())
            {
                PointF pa = Punto(a);
                PointF pb = Punto(b);

                if (EnRuta(a, b)) g.DrawLine(ruta, pa, pb);
                else g.DrawLine(estaActiva ? activa : caida, pa, pb);

                g.DrawString($"{peso}", fuentePeso, Brushes.Black, (pa.X + pb.X) / 2f, (pa.Y + pb.Y) / 2f - 8f);
            }

            int sede = grafo.IndiceDe(Sede);
            for (int v = 0; v < grafo.CantidadVertices; v++)
            {
                PointF p = Punto(v);
                bool conectada = v == sede || grafo.Alcanzable(sede, v);
                Brush relleno = v == sede ? new SolidBrush(azul) : (conectada ? Brushes.SeaGreen : Brushes.Firebrick);

                g.FillEllipse(relleno, p.X - 14, p.Y - 14, 28, 28);
                g.DrawString(grafo.Nombres[v], fuente, Brushes.Black, p.X - 38, p.Y + 16);

                if (v == sede) relleno.Dispose();
            }

            g.DrawString("Verde = enlace activo · Rojo discontinuo = enlace caído · Naranja = ruta mínima · Número = minutos de enlace",
                Font, Brushes.DimGray, 8, alto - 22);
        }

        // ============================================================
        //  PESTAÑA 4: RENDIMIENTO (estática vs dinámica)
        // ============================================================
        private TabPage CrearTabRendimiento()
        {
            TabPage tab = NuevaPestana("4. Rendimiento");

            TableLayoutPanel tabla = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            FlowLayoutPanel barra = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            nudN = new NumericUpDown { Minimum = 1000, Maximum = 200000, Value = 20000, Increment = 5000, Width = 90, Margin = new Padding(4, 8, 4, 0) };
            btnMedir = Boton("Ejecutar mediciones", (s, e) => EjecutarMediciones(), 180);
            barra.Controls.Add(Etiqueta("Operaciones (n):"));
            barra.Controls.Add(nudN);
            barra.Controls.Add(btnMedir);

            txtMedicion = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 10F),
                Text = "Pulsa «Ejecutar mediciones». Los CONTEOS (desplazamientos, comparaciones, altura) son deterministas;" +
                       " los milisegundos dependen del equipo. Captura esta pantalla como evidencia."
            };

            tabla.Controls.Add(barra, 0, 0);
            tabla.Controls.Add(txtMedicion, 0, 1);
            tab.Controls.Add(tabla);
            return tab;
        }

        private async void EjecutarMediciones()
        {
            if (ocupado) return;

            int n = (int)nudN.Value;
            EstablecerOcupado(true);
            txtMedicion.Text = "Midiendo... (puede tardar unos segundos con n grande)";

            try
            {
                // Las mediciones no tocan ningún control: corren en otro hilo y la ventana no se congela.
                (MedicionInsercion ins, MedicionBusqueda bus) = await Task.Run(() =>
                    (Medicion.MedirInsercion(n), Medicion.MedirBusqueda(n, 1000)));

                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"Medición realizada: {DateTime.Now:dd/MM/yyyy HH:mm:ss}   (n = {n:N0})");
                sb.AppendLine(new string('=', 78));
                sb.AppendLine("1) LLEGADA DE n TRANSACCIONES");
                sb.AppendLine("   Arreglo estático que se mantiene ordenado (reordena en cada inserción):");
                sb.AppendLine($"      elementos desplazados: {ins.DesplazamientosArreglo:N0}     tiempo: {ins.MsArreglo:N0} ms");
                sb.AppendLine("   Cola enlazada (Encolar):");
                sb.AppendLine($"      elementos desplazados: 0                  tiempo: {ins.MsCola:N0} ms");
                sb.AppendLine();
                sb.AppendLine($"2) CONSULTA POR CÓDIGO ({bus.Consultas:N0} búsquedas, claves existentes)");
                sb.AppendLine($"   Lista (recorrido lineal):  promedio {bus.PromLineal:N1} comparaciones     {bus.MsLineal:N0} ms");
                sb.AppendLine($"   Árbol BST:                 promedio {bus.PromArbol:N1} comparaciones     {bus.MsArbol:N0} ms");
                sb.AppendLine($"      altura del árbol = {bus.AlturaArbol}   (log₂ n ≈ {bus.Log2N:0.0})");
                sb.AppendLine($"      el árbol necesita ≈ {bus.PromLineal / Math.Max(1.0, bus.PromArbol):N0} veces menos comparaciones");
                sb.AppendLine();
                sb.AppendLine("3) PEOR CASO DEL BST (claves que llegan ya ordenadas)");
                sb.AppendLine($"   altura = {bus.AlturaPeorCaso} (el árbol degenera en una lista)   promedio {bus.PromPeorCaso:N0} comparaciones");
                sb.AppendLine("   → por eso los códigos de operación NO son secuenciales (ver Operacion.CodigoDesdeId)");
                sb.AppendLine("     y la mejora natural es un árbol autoequilibrado (AVL / rojo-negro).");
                txtMedicion.Text = sb.ToString();
            }
            catch (Exception ex)
            {
                txtMedicion.Text = "Error durante la medición: " + ex.Message;
            }
            finally
            {
                EstablecerOcupado(false);
            }
        }

        // ============================================================
        //  PESTAÑA 5: CASOS DE PRUEBA
        // ============================================================
        private TabPage CrearTabPruebas()
        {
            TabPage tab = NuevaPestana("5. Casos de prueba");

            TableLayoutPanel tabla = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            FlowLayoutPanel barra = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            barra.Controls.Add(Boton("Ejecutar todos los casos", (s, e) => EjecutarPruebas(), 200));
            barra.Controls.Add(Boton("Guardar registro fechado (.txt)", (s, e) => GuardarRegistroPruebas(), 240));

            lblResumenPruebas = new Label { AutoSize = true, Padding = new Padding(6, 4, 6, 4), Font = new Font("Segoe UI", 10F, FontStyle.Bold), Text = "Aún no se ejecutaron las pruebas." };

            lvPruebas = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true };
            lvPruebas.Columns.Add("Id", 55);
            lvPruebas.Columns.Add("Módulo", 100);
            lvPruebas.Columns.Add("Descripción", 430);
            lvPruebas.Columns.Add("Esperado", 190);
            lvPruebas.Columns.Add("Obtenido", 190);
            lvPruebas.Columns.Add("Resultado", 80);

            tabla.Controls.Add(barra, 0, 0);
            tabla.Controls.Add(lblResumenPruebas, 0, 1);
            tabla.Controls.Add(lvPruebas, 0, 2);
            tab.Controls.Add(tabla);
            return tab;
        }

        private void EjecutarPruebas()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                fechaPruebas = DateTime.Now;
                ultimasPruebas = CasosDePrueba.EjecutarTodos();

                lvPruebas.BeginUpdate();
                lvPruebas.Items.Clear();
                foreach (ResultadoPrueba r in ultimasPruebas)
                {
                    ListViewItem fila = new ListViewItem(r.Id);
                    fila.SubItems.Add(r.Modulo);
                    fila.SubItems.Add(r.Descripcion);
                    fila.SubItems.Add(r.Esperado);
                    fila.SubItems.Add(r.Obtenido);
                    fila.SubItems.Add(r.Aprobada ? "APROBADO" : "FALLÓ");
                    fila.BackColor = r.Aprobada ? Color.Honeydew : Color.MistyRose;
                    lvPruebas.Items.Add(fila);
                }
                lvPruebas.EndUpdate();

                int ok = ultimasPruebas.Count(r => r.Aprobada);
                lblResumenPruebas.ForeColor = ok == ultimasPruebas.Count ? Color.SeaGreen : Color.Firebrick;
                lblResumenPruebas.Text = $"{ok} de {ultimasPruebas.Count} casos aprobados   —   {fechaPruebas:dd/MM/yyyy HH:mm:ss}";
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void GuardarRegistroPruebas()
        {
            if (ultimasPruebas.Count == 0)
            {
                MessageBox.Show("Primero ejecuta los casos de prueba.", "Casos de prueba", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("REGISTRO DE CASOS DE PRUEBA — Cajero Correcaminos (Estructuras de Datos, CIIN1190P)");
            sb.AppendLine($"Fecha y hora de ejecución: {fechaPruebas:dd/MM/yyyy HH:mm:ss}");
            sb.AppendLine($"Aprobados: {ultimasPruebas.Count(r => r.Aprobada)} de {ultimasPruebas.Count}");
            sb.AppendLine(new string('-', 90));

            foreach (ResultadoPrueba r in ultimasPruebas)
            {
                sb.AppendLine($"[{(r.Aprobada ? "APROBADO" : "FALLÓ   ")}] {r.Id} ({r.Modulo}) {r.Descripcion}");
                sb.AppendLine($"           esperado: {r.Esperado}");
                sb.AppendLine($"           obtenido: {r.Obtenido}");
            }

            try
            {
                string carpeta = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string ruta = Path.Combine(carpeta, $"CajeroCorrecaminos_pruebas_{fechaPruebas:yyyyMMdd_HHmmss}.txt");
                File.WriteAllText(ruta, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Registro guardado en:\n" + ruta, "Casos de prueba", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el registro: " + ex.Message, "Casos de prueba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ============================================================
        //  PESTAÑA 6: CAJERO (cola de clientes + efectivo del dispensador)
        // ============================================================
        private TabPage CrearTabCajero()
        {
            TabPage tab = NuevaPestana("6. Cajero: fila y efectivo");

            TableLayoutPanel tabla = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5 };
            tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 38));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 62));

            FlowLayoutPanel barra = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
            barra.Controls.Add(Boton("Llega un cliente", (s, e) => { banco.LlegaCliente(); RefrescarCajero(); }, 150));
            barra.Controls.Add(Boton("Terminar turno actual", (s, e) => { banco.Fila.Terminar(); RefrescarCajero(); }, 170));

            chkAtasco = new CheckBox
            {
                Text = "Simular atasco del dispensador",
                AutoSize = true,
                Margin = new Padding(14, 10, 4, 0),
                Checked = banco.Cajero.Atascado
            };
            chkAtasco.CheckedChanged += (s, e) =>
            {
                banco.Cajero.Atascado = chkAtasco.Checked;
                RefrescarCajero();
            };
            barra.Controls.Add(chkAtasco);

            barra.Controls.Add(Boton("Recargar efectivo", (s, e) => { banco.Cajero.Recargar(); RefrescarCajero(); }, 150));
            barra.Controls.Add(Boton("Desbloquear tarjetas", (s, e) =>
            {
                foreach (Cuenta c in banco.Cuentas) banco.Desbloquear(c);
                RefrescarCajero();
            }, 160));
            tabla.Controls.Add(barra, 0, 0);

            FlowLayoutPanel retiro = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
            cmbCuentaCajero = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 90, Margin = new Padding(4, 8, 4, 0) };
            foreach (Cuenta c in banco.Cuentas) cmbCuentaCajero.Items.Add(c.Numero);
            cmbCuentaCajero.SelectedIndex = 0;
            nudRetiro = new NumericUpDown
            {
                Minimum = Dispensador.DenominacionMinima,
                Maximum = 1000,
                Increment = Dispensador.DenominacionMinima,
                Value = 370,
                Width = 80,
                Margin = new Padding(4, 8, 4, 0)
            };
            retiro.Controls.Add(Etiqueta("Probar retiro — cuenta:"));
            retiro.Controls.Add(cmbCuentaCajero);
            retiro.Controls.Add(Etiqueta("monto S/"));
            retiro.Controls.Add(nudRetiro);
            retiro.Controls.Add(Boton("Retirar en el cajero", (s, e) => ProbarRetiro(), 170));
            tabla.Controls.Add(retiro, 0, 1);

            lblEstadoCajero = new Label { AutoSize = true, Padding = new Padding(6, 4, 6, 2), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            lblResCajero = new Label { AutoSize = true, Padding = new Padding(6, 2, 6, 6), ForeColor = azul };
            FlowLayoutPanel textos = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            textos.Controls.Add(lblEstadoCajero);
            textos.Controls.Add(lblResCajero);
            tabla.Controls.Add(textos, 0, 2);

            pnlFila = new PanelDoble { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            pnlFila.Paint += PintarFila;
            tabla.Controls.Add(pnlFila, 0, 3);

            pnlEfectivo = new PanelDoble { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            pnlEfectivo.Paint += PintarEfectivo;
            tabla.Controls.Add(pnlEfectivo, 0, 4);

            tab.Controls.Add(tabla);
            return tab;
        }

        private void ProbarRetiro()
        {
            Cuenta? cuenta = banco.BuscarCuenta(cmbCuentaCajero.Text);
            if (cuenta == null) return;

            Resultado r = banco.RetirarEnCajero(cuenta, nudRetiro.Value);
            lblResCajero.ForeColor = r.Exito ? Color.SeaGreen : Color.Firebrick;
            lblResCajero.Text = r.Mensaje;
            RefrescarCajero();
            RefrescarArbol();
        }

        private void RefrescarCajero()
        {
            Dispensador cajero = banco.Cajero;

            List<string> bloqueadas = new List<string>();
            foreach (Cuenta c in banco.Cuentas)
            {
                if (c.Bloqueada) bloqueadas.Add(c.Numero);
            }

            lblEstadoCajero.Text =
                $"Efectivo: S/ {cajero.EfectivoTotal:N0}   |   Dispensador: {(cajero.Atascado ? "ATASCADO" : "operativo")}   |   " +
                $"Fila: {banco.Fila.Cantidad} (atendidos: {banco.Fila.Atendidos})   |   " +
                $"Tarjetas bloqueadas: {(bloqueadas.Count == 0 ? "ninguna" : string.Join(", ", bloqueadas))}";

            pnlFila.Invalidate();
            pnlEfectivo.Invalidate();
        }

        // Cola de clientes: el frente (naranja) es el turno que se está atendiendo.
        private void PintarFila(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            float ancho = pnlFila.ClientSize.Width;
            float alto = pnlFila.ClientSize.Height;

            using Font titulo = new Font("Segoe UI", 9F, FontStyle.Bold);
            using Font fuente = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using Font pequena = new Font("Segoe UI", 8F);
            using SolidBrush normal = new SolidBrush(Color.LightSteelBlue);
            using SolidBrush atendiendo = new SolidBrush(naranja);
            using SolidBrush fondoCajero = new SolidBrush(azul);
            using Pen borde = new Pen(azul, 1f);
            using StringFormat centrado = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            g.DrawString("Fila de clientes frente al cajero (cola FIFO: el que llegó primero se atiende primero)",
                titulo, Brushes.Black, 8, 6);

            float altoCajero = Math.Max(50f, Math.Min(alto - 60f, 120f));
            RectangleF cajero = new RectangleF(14, 34, 90, altoCajero);
            g.FillRectangle(fondoCajero, cajero);
            g.DrawString("CAJERO", fuente, Brushes.White, cajero, centrado);

            const float anchoCaja = 72f;
            const float altoCaja = 54f;
            const float separacion = 14f;
            float xInicio = cajero.Right + 28f;
            float y = cajero.Y + (cajero.Height - altoCaja) / 2f;
            int maxCajas = Math.Max(1, (int)((ancho - xInicio - 70f) / (anchoCaja + separacion)));

            int dibujadas = 0;
            foreach (TurnoCliente turno in banco.Fila.Turnos)
            {
                if (dibujadas >= maxCajas) break;

                float x = xInicio + dibujadas * (anchoCaja + separacion);
                RectangleF caja = new RectangleF(x, y, anchoCaja, altoCaja);
                g.FillRectangle(dibujadas == 0 ? atendiendo : normal, caja);
                g.DrawRectangle(borde, caja.X, caja.Y, caja.Width, caja.Height);
                g.DrawString($"{turno.Texto}\n{turno.Cuenta}", fuente, Brushes.Black, caja, centrado);

                if (dibujadas == 0) g.DrawString("atendiendo", pequena, Brushes.DimGray, x, y + altoCaja + 4);
                else if (dibujadas == 1) g.DrawString("siguiente", pequena, Brushes.DimGray, x, y + altoCaja + 4);

                if (dibujadas > 0)
                    g.DrawLine(borde, x - separacion, y + altoCaja / 2f, x, y + altoCaja / 2f);

                dibujadas++;
            }

            int total = banco.Fila.Cantidad;
            if (total > dibujadas)
                g.DrawString($"+{total - dibujadas} más", fuente, Brushes.Black,
                    xInicio + dibujadas * (anchoCaja + separacion), y + altoCaja / 2f - 8f);

            if (total == 0)
                g.DrawString("No hay clientes en la fila. Pulsa «Llega un cliente».", Font, Brushes.Gray, xInicio, y + 16f);

            g.DrawString("frente → final.  Naranja = turno que se atiende; al terminar su sesión sale de la fila y pasa el siguiente.",
                pequena, Brushes.DimGray, 8, alto - 20f);
        }

        // Efectivo del dispensador: una barra por casete (billetes que quedan / con los que se cargó).
        private void PintarEfectivo(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            float ancho = pnlEfectivo.ClientSize.Width;
            float alto = pnlEfectivo.ClientSize.Height;
            Dispensador cajero = banco.Cajero;

            using Font titulo = new Font("Segoe UI", 9F, FontStyle.Bold);
            using Font fuente = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using Font pequena = new Font("Segoe UI", 8F);
            using SolidBrush fondoBarra = new SolidBrush(Color.Gainsboro);
            using Pen borde = new Pen(azul, 1f);
            using StringFormat centrado = new StringFormat { Alignment = StringAlignment.Center };

            g.DrawString($"Efectivo del cajero: S/ {cajero.EfectivoTotal:N0}   (billetes que quedan en cada casete)",
                titulo, Brushes.Black, 8, 6);

            if (cajero.Atascado)
            {
                RectangleF aviso = new RectangleF(Math.Max(8f, ancho - 430f), 4, 420f, 22f);
                g.FillRectangle(Brushes.Firebrick, aviso);
                using StringFormat centradoAviso = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("DISPENSADOR ATASCADO: los retiros se revierten solos", fuente, Brushes.White, aviso, centradoAviso);
            }

            List<Casete> casetes = new List<Casete>(cajero.Casetes);
            if (casetes.Count == 0) return;

            float margen = 40f;
            float paso = (ancho - 2f * margen) / casetes.Count;
            float anchoBarra = Math.Max(20f, Math.Min(80f, paso * 0.6f));
            float baseY = alto - 46f;
            float altoMax = Math.Max(20f, baseY - 56f);

            for (int i = 0; i < casetes.Count; i++)
            {
                Casete c = casetes[i];
                float centroX = margen + paso * (i + 0.5f);
                float izquierda = centroX - anchoBarra / 2f;
                float proporcion = c.Capacidad > 0 ? (float)c.Billetes / c.Capacidad : 0f;
                float altoRelleno = altoMax * proporcion;

                Color color = proporcion < 0.10f ? Color.Firebrick : (proporcion < 0.30f ? naranja : Color.SeaGreen);
                using SolidBrush relleno = new SolidBrush(color);

                g.FillRectangle(fondoBarra, izquierda, baseY - altoMax, anchoBarra, altoMax);
                g.FillRectangle(relleno, izquierda, baseY - altoRelleno, anchoBarra, altoRelleno);
                g.DrawRectangle(borde, izquierda, baseY - altoMax, anchoBarra, altoMax);

                RectangleF zonaArriba = new RectangleF(centroX - paso / 2f, baseY - altoMax - 20f, paso, 18f);
                g.DrawString($"{c.Billetes} / {c.Capacidad}", fuente, Brushes.Black, zonaArriba, centrado);

                RectangleF zonaAbajo = new RectangleF(centroX - paso / 2f, baseY + 4f, paso, 18f);
                g.DrawString($"S/ {c.Denominacion}", fuente, Brushes.Black, zonaAbajo, centrado);

                RectangleF zonaSubtotal = new RectangleF(centroX - paso / 2f, baseY + 22f, paso, 18f);
                g.DrawString($"S/ {c.Denominacion * c.Billetes:N0}", pequena, Brushes.DimGray, zonaSubtotal, centrado);
            }
        }
    }
}
