using CajeroCorrecaminos.Modelos;
using CajeroCorrecaminos.Servicios;

namespace CajeroCorrecaminos
{
    /// Transferencia: cuenta destino -> monto -> confirmar -> resultado con comprobante.
    /// Se abre desde el menú de Form1 con ShowDialog.
    public partial class FormTransferencia : Form, IFormOperacion
    {
        private readonly Banco banco;
        private readonly Cuenta cuenta;
        private Cuenta? destino;
        private decimal montoPendiente;

        public bool RetirarTarjeta { get; private set; }

        public FormTransferencia(Banco banco, Cuenta cuenta)
        {
            InitializeComponent();
            this.banco = banco;
            this.cuenta = cuenta;

            lblSesion.Text = Ui.TextoSesion(cuenta);
            tecladoDestino.PuntoHabilitado = false;
            tecladoDestino.TeclaPulsada += TeclearDestino;
            tecladoMonto.TeclaPulsada += TeclearMonto;

            Ui.Centrar(pnlDestino, pnlCardDestino);
            Ui.Centrar(pnlMonto, pnlCardMonto);
            Ui.Centrar(pnlConfirmar, pnlCardConfirmar);
            Ui.Centrar(pnlResultado, pnlCardResultado);

            Ir(pnlDestino, btnSiguiente);
            Shown += (_, _) => txtDestino.Focus();
        }

        private void Ir(Panel pantalla, IButtonControl aceptar)
        {
            Ui.Mostrar(pnlContenido, pantalla);
            AcceptButton = aceptar;
        }

        private void TeclearDestino(string tecla)
        {
            Ui.EscribirTecla(txtDestino, tecla, false);
            lblMensajeDestino.Text = "";
        }

        private void TeclearMonto(string tecla)
        {
            Ui.EscribirTecla(txtMonto, tecla, true);
            lblMensaje.Text = "";
        }

        // ---------------- Paso 1: cuenta destino ----------------

        private void btnSiguiente_Click(object? sender, EventArgs e)
        {
            string numero = txtDestino.Text.Trim();
            if (numero.Length == 0)
            {
                lblMensajeDestino.Text = "Escriba la cuenta destino.";
                return;
            }

            if (numero == cuenta.Numero)
            {
                txtDestino.Clear();
                lblMensajeDestino.Text = "No puede transferir a su propia cuenta.";
                return;
            }

            Cuenta? encontrada = banco.BuscarCuenta(numero);
            if (encontrada == null)
            {
                txtDestino.Clear();
                lblMensajeDestino.Text = "La cuenta destino no existe.";
                return;
            }

            destino = encontrada;
            lblMontoSub.Text = $"Destino: {encontrada.Titular} ({encontrada.Numero}). Elija o escriba el monto";
            txtMonto.Clear();
            lblMensaje.Text = "";
            Ir(pnlMonto, btnAceptar);
            txtMonto.Focus();
        }

        private void btnVolver_Click(object? sender, EventArgs e) => Close();

        // ---------------- Paso 2: monto ----------------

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
            if (destino == null) return;

            if (!Ui.TryLeerMonto(txtMonto.Text, out decimal monto))
            {
                txtMonto.Clear();
                lblMensaje.Text = "Ingrese un monto válido (mayor a 0, máximo 2 decimales).";
                txtMonto.Focus();
                return;
            }

            montoPendiente = monto;
            lblConfirmar.Text = $"¿Confirma transferir S/ {monto:0.00}\na la cuenta {destino.Numero}?";
            Ir(pnlConfirmar, btnConfirmarSi);
        }

        private void btnAtras_Click(object? sender, EventArgs e)
        {
            Ir(pnlDestino, btnSiguiente);
            txtDestino.Focus();
        }

        // ---------------- Paso 3: confirmar y resultado ----------------

        private void btnConfirmarSi_Click(object? sender, EventArgs e)
        {
            if (destino == null) return;

            Resultado r = banco.Transferir(cuenta, destino.Numero, montoPendiente);
            Operacion? boleta = r.Exito ? Ui.UltimaOperacion(cuenta, TipoOperacion.Transferencia, montoPendiente) : null;

            Ui.MostrarResultado(lblResultadoTitulo, lblResultado, boletaControl,
                r.Exito ? "Operación exitosa" : "No se pudo realizar la operación", r.Mensaje, r.Exito, boleta);
            Ir(pnlResultado, btnOtra);
        }

        private void btnConfirmarNo_Click(object? sender, EventArgs e) => Close();
        private void btnOtra_Click(object? sender, EventArgs e) => Close();

        private void btnTerminar_Click(object? sender, EventArgs e)
        {
            RetirarTarjeta = true;
            Close();
        }
    }
}
