using System.ComponentModel;
using CajeroCorrecaminos.Modelos;

namespace CajeroCorrecaminos
{
    /// Comprobante (boleta) de una operación. Se coloca en el formulario y se le asigna la propiedad Boleta.
    public class BoletaControl : Control
    {
        private Operacion? boleta;

        public BoletaControl()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
            Size = new Size(300, 160);
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Operacion? Boleta
        {
            get => boleta;
            set
            {
                boleta = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (boleta != null)
            {
                Dibujar(e.Graphics, ClientRectangle, boleta);
            }
            else if (DesignMode)
            {
                // Vista previa en el diseñador de Visual Studio.
                e.Graphics.DrawRectangle(Pens.LightGray, 0, 0, Width - 1, Height - 1);
                TextRenderer.DrawText(e.Graphics, "Comprobante", Font, ClientRectangle, Color.Gray,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private static void Dibujar(Graphics graphics, Rectangle limites, Operacion operacion)
        {
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Rectangle area = new Rectangle(limites.X + 5, limites.Y + 5, limites.Width - 10, limites.Height - 10);

            using SolidBrush fondo = new SolidBrush(Color.WhiteSmoke);
            using Pen borde = new Pen(Color.LightGray);
            using Font titulo = new Font("Segoe UI", 9F, FontStyle.Bold);
            using Font texto = new Font("Segoe UI", 8F);
            using Font monto = new Font("Segoe UI", 10F, FontStyle.Bold);

            graphics.FillRectangle(fondo, area);
            graphics.DrawRectangle(borde, area);

            int posicionY = area.Y + 8;

            TextRenderer.DrawText(graphics, "CAJERO CORRECAMINOS", titulo,
                new Point(area.X + 8, posicionY), Ui.Azul);

            posicionY += 19;

            graphics.DrawLine(borde, area.X + 8, posicionY + 7, area.Right - 8, posicionY + 7);

            posicionY += 17;

            TextRenderer.DrawText(graphics, $"Operación: #{operacion.Id:000}", texto,
                new Point(area.X + 8, posicionY), Color.DimGray);

            if (operacion.Revertida)
            {
                TextRenderer.DrawText(graphics, "REVERTIDA", texto,
                    new Point(area.X + 125, posicionY), Ui.Rojo);
            }

            posicionY += 16;

            TextRenderer.DrawText(graphics, operacion.Fecha.ToString("dd/MM/yyyy HH:mm"), texto,
                new Point(area.X + 8, posicionY), Color.DimGray);

            TextRenderer.DrawText(graphics, operacion.CodigoTexto, texto,
                new Point(area.X + 135, posicionY), Color.DimGray);

            posicionY += 18;

            TextRenderer.DrawText(graphics, NombreOperacion(operacion.Tipo), titulo,
                new Point(area.X + 8, posicionY), ColorOperacion(operacion.Tipo));

            posicionY += 19;

            string cuentas = operacion.Tipo == TipoOperacion.Transferencia
                ? $"De: {operacion.CuentaOrigen}  A: {operacion.CuentaDestino}"
                : $"Cuenta: {operacion.CuentaOrigen}";

            TextRenderer.DrawText(graphics, cuentas, texto,
                new Point(area.X + 8, posicionY), Color.DimGray);

            posicionY += 20;

            TextRenderer.DrawText(graphics, $"MONTO: S/ {operacion.Monto:0.00}", monto,
                new Point(area.X + 8, posicionY), Ui.Azul);
        }

        private static string NombreOperacion(TipoOperacion tipo) => tipo switch
        {
            TipoOperacion.Deposito => "DEPÓSITO",
            TipoOperacion.Retiro => "RETIRO",
            TipoOperacion.Transferencia => "TRANSFERENCIA",
            TipoOperacion.Reversa => "REVERSA",
            _ => "OPERACIÓN"
        };

        private static Color ColorOperacion(TipoOperacion tipo) => tipo switch
        {
            TipoOperacion.Deposito => Color.SeaGreen,
            TipoOperacion.Retiro => Color.FromArgb(70, 100, 160),
            TipoOperacion.Transferencia => Color.DarkOrange,
            TipoOperacion.Reversa => Color.Firebrick,
            _ => Color.Black
        };
    }
}
