namespace CajeroCorrecaminos
{
    partial class FormSaldo
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        // Si hay varias pantallas (paneles Dock = Fill) están una sobre otra: para editar una, selecciónala
        // en "Esquema del documento" (Ver > Otras ventanas) y usa "Traer al frente".
        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitulo = new Label();
            lblSesion = new Label();
            pnlContenido = new Panel();
            pnlCardSaldo = new Panel();
            lblSaldoTitulo = new Label();
            lblSaldoSub = new Label();
            lblSaldo = new Label();
            lblTitularSaldo = new Label();
            btnVolver = new Button();
            btnTerminar = new Button();
            pnlHeader.SuspendLayout();
            pnlContenido.SuspendLayout();
            pnlCardSaldo.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(lblSesion);
            pnlHeader.BackColor = Color.FromArgb(30, 42, 68);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(1000, 70);
            pnlHeader.Name = "pnlHeader";
            //
            // lblTitulo
            //
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 16);
            lblTitulo.Text = "CONSULTA DE SALDO";
            lblTitulo.Name = "lblTitulo";
            //
            // lblSesion
            //
            lblSesion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSesion.Font = new Font("Segoe UI", 11F);
            lblSesion.ForeColor = Color.FromArgb(200, 210, 230);
            lblSesion.Location = new Point(556, 20);
            lblSesion.Size = new Size(420, 30);
            lblSesion.TextAlign = ContentAlignment.MiddleRight;
            lblSesion.Name = "lblSesion";
            //
            // pnlContenido
            //
            pnlContenido.Controls.Add(pnlCardSaldo);
            pnlContenido.BackColor = Color.FromArgb(238, 242, 247);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Name = "pnlContenido";
            //
            // pnlCardSaldo
            //
            pnlCardSaldo.Controls.Add(lblSaldoTitulo);
            pnlCardSaldo.Controls.Add(lblSaldoSub);
            pnlCardSaldo.Controls.Add(lblSaldo);
            pnlCardSaldo.Controls.Add(lblTitularSaldo);
            pnlCardSaldo.Controls.Add(btnVolver);
            pnlCardSaldo.Controls.Add(btnTerminar);
            pnlCardSaldo.BackColor = Color.White;
            pnlCardSaldo.BorderStyle = BorderStyle.FixedSingle;
            pnlCardSaldo.Location = new Point(220, 105);
            pnlCardSaldo.Size = new Size(560, 380);
            pnlCardSaldo.Name = "pnlCardSaldo";
            //
            // lblSaldoTitulo
            //
            lblSaldoTitulo.AutoSize = false;
            lblSaldoTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblSaldoTitulo.ForeColor = Color.FromArgb(30, 42, 68);
            lblSaldoTitulo.Location = new Point(20, 16);
            lblSaldoTitulo.Size = new Size(520, 40);
            lblSaldoTitulo.Text = "Consulta de saldo";
            lblSaldoTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblSaldoTitulo.Name = "lblSaldoTitulo";
            //
            // lblSaldoSub
            //
            lblSaldoSub.AutoSize = false;
            lblSaldoSub.Font = new Font("Segoe UI", 13F, FontStyle.Regular);
            lblSaldoSub.ForeColor = Color.DimGray;
            lblSaldoSub.Location = new Point(20, 70);
            lblSaldoSub.Size = new Size(520, 30);
            lblSaldoSub.Text = "Su saldo disponible es";
            lblSaldoSub.TextAlign = ContentAlignment.MiddleCenter;
            lblSaldoSub.Name = "lblSaldoSub";
            //
            // lblSaldo
            //
            lblSaldo.AutoSize = false;
            lblSaldo.Font = new Font("Segoe UI", 40F, FontStyle.Bold);
            lblSaldo.ForeColor = Color.FromArgb(30, 42, 68);
            lblSaldo.Location = new Point(20, 110);
            lblSaldo.Size = new Size(520, 90);
            lblSaldo.Text = "S/ 0.00";
            lblSaldo.TextAlign = ContentAlignment.MiddleCenter;
            lblSaldo.Name = "lblSaldo";
            //
            // lblTitularSaldo
            //
            lblTitularSaldo.AutoSize = false;
            lblTitularSaldo.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblTitularSaldo.ForeColor = Color.DimGray;
            lblTitularSaldo.Location = new Point(20, 205);
            lblTitularSaldo.Size = new Size(520, 28);
            lblTitularSaldo.Text = "";
            lblTitularSaldo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitularSaldo.Name = "lblTitularSaldo";
            //
            // btnVolver
            //
            btnVolver.BackColor = Color.FromArgb(70, 100, 160);
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(40, 290);
            btnVolver.Size = new Size(220, 56);
            btnVolver.Text = "Volver al menú";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Name = "btnVolver";
            btnVolver.Click += btnVolver_Click;
            //
            // btnTerminar
            //
            btnTerminar.BackColor = Color.Firebrick;
            btnTerminar.Cursor = Cursors.Hand;
            btnTerminar.FlatStyle = FlatStyle.Flat;
            btnTerminar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnTerminar.ForeColor = Color.White;
            btnTerminar.Location = new Point(300, 290);
            btnTerminar.Size = new Size(220, 56);
            btnTerminar.Text = "Retirar tarjeta";
            btnTerminar.UseVisualStyleBackColor = false;
            btnTerminar.Name = "btnTerminar";
            btnTerminar.Click += btnTerminar_Click;
            //
            // FormSaldo
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 660);
            Controls.Add(pnlContenido);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSaldo";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Consulta de saldo";
            pnlCardSaldo.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitulo;
        private Label lblSesion;
        private Panel pnlContenido;
        private Panel pnlCardSaldo;
        private Label lblSaldoTitulo;
        private Label lblSaldoSub;
        private Label lblSaldo;
        private Label lblTitularSaldo;
        private Button btnVolver;
        private Button btnTerminar;
    }
}
