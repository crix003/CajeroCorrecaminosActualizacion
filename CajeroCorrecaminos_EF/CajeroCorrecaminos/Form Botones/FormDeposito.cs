using CajeroCorrecaminos.Modelos;
using CajeroCorrecaminos.Servicios;

namespace CajeroCorrecaminos
{
    /// Depósito: monto -> confirmar -> resultado con comprobante.
    /// Se abre desde el menú de Form1 con ShowDialog.
    public partial class FormDeposito : Form, IFormOperacion
    {
        private readonly Banco banco;
        private readonly Cuenta cuenta;
        private decimal montoPendiente;

        public bool RetirarTarjeta { get; private set; }

        public FormDeposito(Banco banco, Cuenta cuenta)
        {
            InitializeComponent();
            this.banco = banco;
            this.cuenta = cuenta;

            lblSesion.Text = Ui.TextoSesion(cuenta);
            teclado.TeclaPulsada += Teclear;

            Ui.Centrar(pnlEntrada, pnlCardEntrada);
            Ui.Centrar(pnlConfirmar, pnlCardConfirmar);
            Ui.Centrar(pnlResultado, pnlCardResultado);

            Ir(pnlEntrada, btnAceptar);
            Shown += (_, _) => txtMonto.Focus();
        }

        private void Ir(Panel pantalla, IButtonControl aceptar)
        {
            Ui.Mostrar(pnlContenido, pantalla);
            AcceptButton = aceptar;
        }

        private void Teclear(string tecla)
        {
            Ui.EscribirTecla(txtMonto, tecla, true);
            lblMensaje.Text = "";
        }

        private void Rapido_Click(object? sender, EventArgs e)
        {
            if (sender is Button boton && boton.Tag is string valor)
            {
                txtMonto.Text = valor;
                btnAceptar.PerformClick();
            }
        }

        private void btnAceptar_Click(object? sender, EventArgs e)
        {
            if (!Ui.TryLeerMonto(txtMonto.Text, out decimal monto))
            {
                txtMonto.Clear();
                lblMensaje.Text = "Ingrese un monto válido (mayor a 0, máximo 2 decimales).";
                txtMonto.Focus();
                return;
            }

            montoPendiente = monto;
            lblConfirmar.Text = $"¿Confirma el depósito de\nS/ {monto:0.00}?";
            Ir(pnlConfirmar, btnConfirmarSi);
        }

        private void btnConfirmarSi_Click(object? sender, EventArgs e)
        {
            Resultado r = banco.Depositar(cuenta, montoPendiente);
            Operacion? boleta = r.Exito ? Ui.UltimaOperacion(cuenta, TipoOperacion.Deposito, montoPendiente) : null;

            Ui.MostrarResultado(lblResultadoTitulo, lblResultado, boletaControl,
                r.Exito ? "Operación exitosa" : "No se pudo realizar la operación", r.Mensaje, r.Exito, boleta);
            Ir(pnlResultado, btnOtra);
        }

        private void btnConfirmarNo_Click(object? sender, EventArgs e) => Close();
        private void btnVolver_Click(object? sender, EventArgs e) => Close();
        private void btnOtra_Click(object? sender, EventArgs e) => Close();

        private void btnTerminar_Click(object? sender, EventArgs e)
        {
            RetirarTarjeta = true;
            Close();
        }
    }
}
