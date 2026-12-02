using CajeroCorrecaminos.Modelos;

namespace CajeroCorrecaminos
{
    /// Consulta de saldo. Se abre desde el menú de Form1 con ShowDialog.
    public partial class FormSaldo : Form, IFormOperacion
    {
        public bool RetirarTarjeta { get; private set; }

        public FormSaldo(Cuenta cuenta)
        {
            InitializeComponent();

            lblSesion.Text = Ui.TextoSesion(cuenta);
            lblSaldo.Text = $"S/ {cuenta.Saldo:0.00}";
            lblTitularSaldo.Text = cuenta.Titular;

            Ui.Centrar(pnlContenido, pnlCardSaldo);
            AcceptButton = btnVolver;
        }

        private void btnVolver_Click(object? sender, EventArgs e) => Close();

        private void btnTerminar_Click(object? sender, EventArgs e)
        {
            RetirarTarjeta = true;
            Close();
        }
    }
}
