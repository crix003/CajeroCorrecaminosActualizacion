using CajeroCorrecaminos.Modelos;
using CajeroCorrecaminos.Servicios;

namespace CajeroCorrecaminos
{
    /// Últimos movimientos de la cuenta y búsqueda de un comprobante por código (árbol BST).
    /// Se abre desde el menú de Form1 con ShowDialog.
    public partial class FormMovimientos : Form
    {
        private const int MaxMovimientos = 8;
        private const int DigitosCodigo = 7;

        private readonly Banco banco;
        private readonly Cuenta cuenta;

        public FormMovimientos(Banco banco, Cuenta cuenta)
        {
            InitializeComponent();
            this.banco = banco;
            this.cuenta = cuenta;

            lblSesion.Text = Ui.TextoSesion(cuenta);
            lblListaSub.Text = $"Los {MaxMovimientos} más recientes. Con el código puede buscar su comprobante.";
            tecladoCodigo.PuntoHabilitado = false;
            tecladoCodigo.TeclaPulsada += TeclearCodigo;

            Ui.Centrar(pnlLista, pnlCardLista);
            Ui.Centrar(pnlCodigo, pnlCardCodigo);
            Ui.Centrar(pnlComprobante, pnlCardComprobante);

            CargarLista();
            Ir(pnlLista, null);
        }

        private void Ir(Panel pantalla, IButtonControl? aceptar)
        {
            Ui.Mostrar(pnlContenido, pantalla);
            AcceptButton = aceptar;
        }

        // El historial es una lista doblemente enlazada: se recorre desde el último (el más reciente).
        private void CargarLista()
        {
            lstMovimientos.Items.Clear();
            foreach (Operacion operacion in cuenta.HistorialPila.RecorrerInverso().Take(MaxMovimientos))
                lstMovimientos.Items.Add($"{operacion.CodigoTexto}   {operacion}");

            if (lstMovimientos.Items.Count == 0)
                lstMovimientos.Items.Add("(Aún no tiene movimientos)");
        }

        private void TeclearCodigo(string tecla)
        {
            Ui.EscribirTecla(txtCodigo, tecla, false);
            lblMensajeCodigo.Text = "";
        }

        // ---------------- Lista ----------------

        private void btnBuscarCodigo_Click(object? sender, EventArgs e)
        {
            txtCodigo.Clear();
            lblMensajeCodigo.Text = "";
            Ir(pnlCodigo, btnBuscar);
            txtCodigo.Focus();
        }

        private void btnVolver_Click(object? sender, EventArgs e) => Close();

        // ---------------- Búsqueda por código ----------------

        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            string digitos = new string(txtCodigo.Text.Where(char.IsDigit).ToArray());
            if (digitos.Length != DigitosCodigo || !int.TryParse(digitos, out int codigo))
            {
                txtCodigo.Clear();
                lblMensajeCodigo.Text = $"Escriba un código válido de {DigitosCodigo} dígitos.";
                return;
            }

            // Consulta por el árbol BST: no recorre todo el registro.
            Operacion? operacion = banco.BuscarPorCodigo(codigo, out _);
            bool esDeEstaCuenta = operacion != null
                                  && (operacion.CuentaOrigen == cuenta.Numero || operacion.CuentaDestino == cuenta.Numero);

            if (operacion == null || !esDeEstaCuenta)
            {
                txtCodigo.Clear();
                lblMensajeCodigo.Text = "No se encontró una operación con ese código en su cuenta.";
                return;
            }

            boletaControl.Boleta = operacion;
            lblComprobante.Text = $"Operación {operacion.CodigoTexto}";
            Ir(pnlComprobante, btnAMovimientos);
        }

        private void btnVolverLista_Click(object? sender, EventArgs e) => Ir(pnlLista, null);

        // ---------------- Comprobante ----------------

        private void btnAMovimientos_Click(object? sender, EventArgs e) => Ir(pnlLista, null);
        private void btnAlMenu_Click(object? sender, EventArgs e) => Close();
    }
}
