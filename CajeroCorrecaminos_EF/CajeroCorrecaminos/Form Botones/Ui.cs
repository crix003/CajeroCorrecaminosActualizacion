using System.Globalization;
using CajeroCorrecaminos.Modelos;

namespace CajeroCorrecaminos
{
    /// Todo formulario de operación (retiro, depósito, transferencia, saldo) le avisa a Form1
    /// si el cliente eligió "Retirar tarjeta" para que cierre la sesión al volver.
    public interface IFormOperacion
    {
        bool RetirarTarjeta { get; }
    }

    /// Utilidades de interfaz compartidas por todos los formularios del cajero.
    internal static class Ui
    {
        public static readonly Color Azul = Color.FromArgb(30, 42, 68);
        public static readonly Color Verde = Color.SeaGreen;
        public static readonly Color VerdeOscuro = Color.FromArgb(20, 90, 50);
        public static readonly Color Rojo = Color.Firebrick;

        public static string TextoSesion(Cuenta cuenta) => $"Cuenta {cuenta.Numero} · {cuenta.Titular}";

        /// Muestra solo la pantalla (panel) indicada dentro del contenedor.
        public static void Mostrar(Control contenedor, Control pantalla)
        {
            foreach (Control c in contenedor.Controls)
                c.Visible = ReferenceEquals(c, pantalla);
        }

        /// Centra la tarjeta blanca dentro de su pantalla.
        public static void Centrar(Panel pantalla, Panel tarjeta)
        {
            void Ajustar() => tarjeta.Location = new Point(
                Math.Max(0, (pantalla.ClientSize.Width - tarjeta.Width) / 2),
                Math.Max(0, (pantalla.ClientSize.Height - tarjeta.Height) / 2));

            pantalla.Resize += (_, _) => Ajustar();
            pantalla.VisibleChanged += (_, _) => Ajustar();
            Ajustar();
        }

        /// Aplica una tecla del teclado en pantalla (dígito, punto o borrar) a un cuadro de texto.
        /// Con punto permitido, no deja escribir más de 2 decimales.
        public static void EscribirTecla(TextBox caja, string tecla, bool permitirPunto)
        {
            if (tecla == "←")
            {
                if (caja.TextLength > 0) caja.Text = caja.Text[..^1];
            }
            else if (tecla == ".")
            {
                if (permitirPunto && caja.TextLength > 0 && !caja.Text.Contains('.')) caja.Text += ".";
            }
            else if (caja.TextLength < caja.MaxLength)
            {
                int punto = caja.Text.IndexOf('.');
                bool decimalesCompletos = punto >= 0 && caja.TextLength - punto > 2;
                if (!decimalesCompletos) caja.Text += tecla;
            }

            caja.Focus();
            caja.SelectionStart = caja.TextLength;
        }

        /// Condición: el monto debe ser un número decimal mayor a 0 y con máximo 2 decimales.
        public static bool TryLeerMonto(string texto, out decimal monto)
        {
            string limpio = texto.Trim().Replace(',', '.');
            if (!decimal.TryParse(limpio, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out monto)
                || monto <= 0
                || Math.Round(monto, 2) != monto)
            {
                monto = 0;
                return false;
            }
            return true;
        }

        /// Operación que Banco acaba de registrar en la cuenta (queda en el tope de la pila de reversas).
        /// Si el tope no coincide con lo pedido devuelve null, para no mostrar la boleta de otra operación.
        public static Operacion? UltimaOperacion(Cuenta cuenta, TipoOperacion tipo, decimal monto)
        {
            if (cuenta.PilaReversas.EstaVacia) return null;

            Operacion tope = cuenta.PilaReversas.VerTope();
            return tope.Tipo == tipo && tope.Monto == monto ? tope : null;
        }

        /// Rellena la pantalla de resultado de una operación (título, mensaje y comprobante).
        public static void MostrarResultado(Label titulo, Label mensaje, BoletaControl boleta,
                                            string textoTitulo, string texto, bool exito, Operacion? operacion)
        {
            titulo.Text = textoTitulo;
            mensaje.ForeColor = exito ? VerdeOscuro : Rojo;
            mensaje.Text = texto;
            boleta.Boleta = operacion;
            boleta.Visible = operacion != null;
        }
    }
}
