using System.ComponentModel;

namespace CajeroCorrecaminos
{
    /// Teclado numérico en pantalla (1-9, punto, 0 y borrar). Lo reutilizan todos los formularios:
    /// avisa con el evento TeclaPulsada y cada formulario decide en qué cuadro de texto escribe.
    public partial class TecladoNumerico : UserControl
    {
        public event Action<string>? TeclaPulsada;

        public TecladoNumerico()
        {
            InitializeComponent();
        }

        /// false = la tecla "." queda desactivada (tarjeta, PIN, retiros).
        [DefaultValue(true)]
        public bool PuntoHabilitado
        {
            get => btnPunto.Enabled;
            set => btnPunto.Enabled = value;
        }

        // Los 12 botones usan este mismo manejador; la tecla es el texto del botón.
        private void Tecla_Click(object? sender, EventArgs e)
        {
            if (sender is Button boton) TeclaPulsada?.Invoke(boton.Text);
        }
    }
}
