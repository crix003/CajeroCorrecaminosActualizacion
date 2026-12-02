using CajeroCorrecaminos.Modelos;
using CajeroCorrecaminos.Servicios;

namespace CajeroCorrecaminos
{
    // Cajero automático. Form1 solo maneja la entrada (tarjeta y PIN) y el menú; cada botón del menú
    // abre su propio formulario:
    //   Retiro -> FormRetiro        Depósito -> FormDeposito      Transferencia -> FormTransferencia
    //   Saldo  -> FormSaldo         Movimientos -> FormMovimientos (búsqueda por código con el árbol BST)
    // Las estructuras de datos trabajan por debajo (Banco, Fila, Pila, Lista, BST...). El laboratorio
    // (modo técnico para la sustentación) se abre con el botón ⚙ o con Ctrl + Shift + L.
    public partial class Form1 : Form
    {
        private readonly Banco banco = new Banco();
        // Estado del laboratorio (red, colas, turnos): vive aquí para que NO se pierda al cerrar la ventana.
        private readonly EstadoLaboratorio laboratorio;

        private Cuenta? cuentaActual;
        private string tarjeta = "";
        private Action<string>? alAceptarEntrada;
        private Action? alCancelarEntrada;

        public Form1()
        {
            InitializeComponent();
            laboratorio = new EstadoLaboratorio(banco);

            teclado.TeclaPulsada += Teclear;

            Ui.Centrar(pnlEntrada, pnlCardEntrada);
            Ui.Centrar(pnlMenu, pnlCardMenu);

            ActualizarFila();
            MostrarTarjeta();

            Shown += (_, _) => { if (pnlEntrada.Visible) txtEntrada.Focus(); };
        }

        // =====================================================================
        //  EVENTOS DE LOS BOTONES (los controles están en Form1.Designer.cs)
        // =====================================================================

        private void Teclear(string tecla)
        {
            Ui.EscribirTecla(txtEntrada, tecla, false);
            lblEntradaMsg.Text = "";
        }

        private void btnEntradaAceptar_Click(object? sender, EventArgs e) => alAceptarEntrada?.Invoke(txtEntrada.Text);
        private void btnEntradaCancelar_Click(object? sender, EventArgs e) => alCancelarEntrada?.Invoke();

        private void btnMenuRetiro_Click(object? sender, EventArgs e) => AbrirOperacion(c => new FormRetiro(banco, c));
        private void btnMenuDeposito_Click(object? sender, EventArgs e) => AbrirOperacion(c => new FormDeposito(banco, c));
        private void btnMenuTransferencia_Click(object? sender, EventArgs e) => AbrirOperacion(c => new FormTransferencia(banco, c));
        private void btnMenuSaldo_Click(object? sender, EventArgs e) => AbrirOperacion(c => new FormSaldo(c));
        private void btnMenuMovimientos_Click(object? sender, EventArgs e) => AbrirOperacion(c => new FormMovimientos(banco, c));
        private void btnMenuSalir_Click(object? sender, EventArgs e) => RetirarTarjeta();

        // =====================================================================
        //  NAVEGACIÓN
        // =====================================================================

        private void Mostrar(Panel pantalla, IButtonControl? aceptar = null)
        {
            Ui.Mostrar(pnlContenido, pantalla);
            AcceptButton = aceptar;
            lblSesion.Text = cuentaActual == null ? "" : Ui.TextoSesion(cuentaActual);
            lblTurno.Visible = cuentaActual == null;   // el turno solo se muestra antes de iniciar sesión
        }

        private void MostrarEntrada(string titulo, string subtitulo, int maxLong, bool oculto,
                                    Action<string> aceptar, Action cancelar, string textoCancelar = "Cancelar")
        {
            lblEntradaTitulo.Text = titulo;
            lblEntradaSub.Text = subtitulo;
            lblEntradaMsg.Text = "";
            txtEntrada.Clear();
            txtEntrada.MaxLength = maxLong;
            txtEntrada.PasswordChar = oculto ? '●' : '\0';
            btnEntradaCancelar.Text = textoCancelar;
            alAceptarEntrada = aceptar;
            alCancelarEntrada = cancelar;

            Mostrar(pnlEntrada, btnEntradaAceptar);
            txtEntrada.Focus();
        }

        private void MensajeEntrada(string texto, bool exito)
        {
            lblEntradaMsg.ForeColor = exito ? Ui.Verde : Ui.Rojo;
            lblEntradaMsg.Text = texto;
        }

        // ---------------- TARJETA Y PIN ----------------

        private void MostrarTarjeta(string mensaje = "", bool exito = false)
        {
            tarjeta = "";
            MostrarEntrada("Bienvenido", "Inserte su tarjeta: escriba su número de cuenta",
                           12, false, AceptarTarjeta, () => txtEntrada.Clear(), "Borrar");
            if (mensaje.Length > 0) MensajeEntrada(mensaje, exito);
        }

        private void AceptarTarjeta(string texto)
        {
            string numero = texto.Trim();
            if (numero.Length == 0)
            {
                MensajeEntrada("Escriba el número de su tarjeta.", false);
                return;
            }

            // Si hay clientes en la fila, solo puede entrar el del turno actual.
            TurnoCliente? turno = banco.Fila.Actual;
            if (turno != null && turno.Cuenta != numero)
            {
                txtEntrada.Clear();
                MensajeEntrada($"Turno {turno.Texto}: tarjeta {turno.Cuenta}.", false);
                return;
            }

            // Tarjeta bloqueada: el cajero la retiene y el turno termina.
            if (banco.BuscarCuenta(numero)?.Bloqueada == true)
            {
                if (turno != null) banco.Fila.Terminar();
                ActualizarFila();
                MostrarTarjeta("Tarjeta bloqueada y retenida. Comuníquese con su banco.", false);
                return;
            }

            tarjeta = numero;
            MostrarPin();
        }

        private void MostrarPin()
        {
            MostrarEntrada("Ingrese su PIN", $"Tarjeta {tarjeta}", 6, true, AceptarPin, () => MostrarTarjeta());
        }

        private void AceptarPin(string pin)
        {
            Resultado login = banco.IniciarSesion(tarjeta, pin.Trim(), out Cuenta? cuenta);
            if (cuenta == null)
            {
                // Tercer PIN errado = tarjeta retenida: el turno termina y pasa el siguiente cliente.
                if (banco.BuscarCuenta(tarjeta)?.Bloqueada == true)
                {
                    if (banco.Fila.Actual != null) banco.Fila.Terminar();
                    ActualizarFila();
                    MostrarTarjeta("Tarjeta retenida por seguridad. Comuníquese con su banco.", false);
                    return;
                }

                txtEntrada.Clear();
                MensajeEntrada(login.Mensaje, false);
                return;
            }

            cuentaActual = cuenta;
            MostrarMenu();
        }

        // ---------------- MENÚ ----------------

        private void MostrarMenu()
        {
            if (cuentaActual == null) { MostrarTarjeta(); return; }

            lblMenuSaludo.Text = $"Hola, {cuentaActual.Titular}";
            Mostrar(pnlMenu);
        }

        // Abre el formulario de una operación como ventana modal. Si el cliente eligió
        // "Retirar tarjeta" dentro de ella, se cierra la sesión al volver.
        private void AbrirOperacion(Func<Cuenta, Form> crear)
        {
            if (cuentaActual == null) { MostrarTarjeta(); return; }

            bool retirar;
            using (Form ventana = crear(cuentaActual))
            {
                ventana.ShowDialog(this);
                retirar = ventana is IFormOperacion operacion && operacion.RetirarTarjeta;
            }

            if (retirar) RetirarTarjeta();
        }

        private void RetirarTarjeta()
        {
            // Termina el turno del cliente que se estaba atendiendo: se llama al siguiente de la fila.
            if (cuentaActual != null && banco.Fila.Actual?.Cuenta == cuentaActual.Numero)
                banco.Fila.Terminar();

            cuentaActual = null;
            ActualizarFila();
            MostrarTarjeta("Gracias por usar Cajero Correcaminos. No olvide retirar su tarjeta.", true);
        }

        private void ActualizarFila()
        {
            TurnoCliente? turno = banco.Fila.Actual;
            lblTurno.Text = turno == null
                ? "Sin clientes en espera."
                : $"Turno {turno.Texto} (tarjeta {turno.Cuenta}) · esperan {banco.Fila.Cantidad - 1}";
        }

        // ---------------- MODO TÉCNICO (laboratorio) ----------------
        // Se abre con el botón ⚙ (esquina superior derecha) o con Ctrl + Shift + L. El laboratorio
        // trabaja sobre el MISMO Banco: lo que procesa la cola se ve luego en el cajero.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Shift | Keys.L))
            {
                AbrirLaboratorio();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnTecnico_Click(object? sender, EventArgs e) => AbrirLaboratorio();

        private void AbrirLaboratorio()
        {
            using (FormLaboratorio ventana = new FormLaboratorio(banco, laboratorio))
            {
                ventana.ShowDialog(this);
            }

            // El laboratorio pudo mover la fila de clientes: se refresca lo que está a la vista.
            ActualizarFila();
        }
    }
}
