namespace CajeroCorrecaminos
{
    partial class FormRetiro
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
            pnlEntrada = new Panel();
            pnlCardEntrada = new Panel();
            lblEntradaTitulo = new Label();
            lblEntradaSub = new Label();
            txtMonto = new TextBox();
            btnRapido20 = new Button();
            btnRapido50 = new Button();
            btnRapido100 = new Button();
            btnRapido200 = new Button();
            teclado = new TecladoNumerico();
            lblMensaje = new Label();
            btnVolver = new Button();
            btnAceptar = new Button();
            pnlConfirmar = new Panel();
            pnlCardConfirmar = new Panel();
            lblConfirmarTitulo = new Label();
            lblConfirmar = new Label();
            btnConfirmarNo = new Button();
            btnConfirmarSi = new Button();
            pnlResultado = new Panel();
            pnlCardResultado = new Panel();
            lblResultadoTitulo = new Label();
            lblResultado = new Label();
            boletaControl = new BoletaControl();
            btnOtra = new Button();
            btnTerminar = new Button();
            pnlHeader.SuspendLayout();
            pnlContenido.SuspendLayout();
            pnlEntrada.SuspendLayout();
            pnlCardEntrada.SuspendLayout();
            pnlConfirmar.SuspendLayout();
            pnlCardConfirmar.SuspendLayout();
            pnlResultado.SuspendLayout();
            pnlCardResultado.SuspendLayout();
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
            lblTitulo.Text = "RETIRO DE EFECTIVO";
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
            pnlContenido.Controls.Add(pnlEntrada);
            pnlContenido.Controls.Add(pnlConfirmar);
            pnlContenido.Controls.Add(pnlResultado);
            pnlContenido.BackColor = Color.FromArgb(238, 242, 247);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Name = "pnlContenido";
            //
            // pnlEntrada
            //
            pnlEntrada.Controls.Add(pnlCardEntrada);
            pnlEntrada.BackColor = Color.FromArgb(238, 242, 247);
            pnlEntrada.Dock = DockStyle.Fill;
            pnlEntrada.Name = "pnlEntrada";
            //
            // pnlCardEntrada
            //
            pnlCardEntrada.Controls.Add(lblEntradaTitulo);
            pnlCardEntrada.Controls.Add(lblEntradaSub);
            pnlCardEntrada.Controls.Add(txtMonto);
            pnlCardEntrada.Controls.Add(btnRapido20);
            pnlCardEntrada.Controls.Add(btnRapido50);
            pnlCardEntrada.Controls.Add(btnRapido100);
            pnlCardEntrada.Controls.Add(btnRapido200);
            pnlCardEntrada.Controls.Add(teclado);
            pnlCardEntrada.Controls.Add(lblMensaje);
            pnlCardEntrada.Controls.Add(btnVolver);
            pnlCardEntrada.Controls.Add(btnAceptar);
            pnlCardEntrada.BackColor = Color.White;
            pnlCardEntrada.BorderStyle = BorderStyle.FixedSingle;
            pnlCardEntrada.Location = new Point(220, 50);
            pnlCardEntrada.Size = new Size(560, 490);
            pnlCardEntrada.Name = "pnlCardEntrada";
            //
            // lblEntradaTitulo
            //
            lblEntradaTitulo.AutoSize = false;
            lblEntradaTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblEntradaTitulo.ForeColor = Color.FromArgb(30, 42, 68);
            lblEntradaTitulo.Location = new Point(20, 12);
            lblEntradaTitulo.Size = new Size(520, 40);
            lblEntradaTitulo.Text = "Retiro de efectivo";
            lblEntradaTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblEntradaTitulo.Name = "lblEntradaTitulo";
            //
            // lblEntradaSub
            //
            lblEntradaSub.AutoSize = false;
            lblEntradaSub.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblEntradaSub.ForeColor = Color.DimGray;
            lblEntradaSub.Location = new Point(20, 50);
            lblEntradaSub.Size = new Size(520, 40);
            lblEntradaSub.Text = "Elija un monto o escriba otro (múltiplos de S/ 10, máx. S/ 500)";
            lblEntradaSub.TextAlign = ContentAlignment.MiddleCenter;
            lblEntradaSub.Name = "lblEntradaSub";
            //
            // txtMonto
            //
            txtMonto.BorderStyle = BorderStyle.FixedSingle;
            txtMonto.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            txtMonto.Location = new Point(130, 94);
            txtMonto.MaxLength = 4;
            txtMonto.Size = new Size(300, 41);
            txtMonto.TextAlign = HorizontalAlignment.Center;
            txtMonto.Name = "txtMonto";
            //
            // btnRapido20
            //
            btnRapido20.BackColor = Color.FromArgb(0, 128, 128);
            btnRapido20.Cursor = Cursors.Hand;
            btnRapido20.FlatStyle = FlatStyle.Flat;
            btnRapido20.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRapido20.ForeColor = Color.White;
            btnRapido20.Location = new Point(20, 148);
            btnRapido20.Size = new Size(120, 44);
            btnRapido20.Text = "S/ 20";
            btnRapido20.UseVisualStyleBackColor = false;
            btnRapido20.Tag = "20";
            btnRapido20.Name = "btnRapido20";
            btnRapido20.Click += Rapido_Click;
            //
            // btnRapido50
            //
            btnRapido50.BackColor = Color.FromArgb(0, 128, 128);
            btnRapido50.Cursor = Cursors.Hand;
            btnRapido50.FlatStyle = FlatStyle.Flat;
            btnRapido50.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRapido50.ForeColor = Color.White;
            btnRapido50.Location = new Point(153, 148);
            btnRapido50.Size = new Size(120, 44);
            btnRapido50.Text = "S/ 50";
            btnRapido50.UseVisualStyleBackColor = false;
            btnRapido50.Tag = "50";
            btnRapido50.Name = "btnRapido50";
            btnRapido50.Click += Rapido_Click;
            //
            // btnRapido100
            //
            btnRapido100.BackColor = Color.FromArgb(0, 128, 128);
            btnRapido100.Cursor = Cursors.Hand;
            btnRapido100.FlatStyle = FlatStyle.Flat;
            btnRapido100.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRapido100.ForeColor = Color.White;
            btnRapido100.Location = new Point(286, 148);
            btnRapido100.Size = new Size(120, 44);
            btnRapido100.Text = "S/ 100";
            btnRapido100.UseVisualStyleBackColor = false;
            btnRapido100.Tag = "100";
            btnRapido100.Name = "btnRapido100";
            btnRapido100.Click += Rapido_Click;
            //
            // btnRapido200
            //
            btnRapido200.BackColor = Color.FromArgb(0, 128, 128);
            btnRapido200.Cursor = Cursors.Hand;
            btnRapido200.FlatStyle = FlatStyle.Flat;
            btnRapido200.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRapido200.ForeColor = Color.White;
            btnRapido200.Location = new Point(419, 148);
            btnRapido200.Size = new Size(120, 44);
            btnRapido200.Text = "S/ 200";
            btnRapido200.UseVisualStyleBackColor = false;
            btnRapido200.Tag = "200";
            btnRapido200.Name = "btnRapido200";
            btnRapido200.Click += Rapido_Click;
            //
            // teclado
            //
            teclado.Location = new Point(150, 202);
            teclado.Size = new Size(260, 194);
            teclado.Name = "teclado";
            //
            // lblMensaje
            //
            lblMensaje.AutoSize = false;
            lblMensaje.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMensaje.ForeColor = Color.Firebrick;
            lblMensaje.Location = new Point(20, 404);
            lblMensaje.Size = new Size(520, 28);
            lblMensaje.Text = "";
            lblMensaje.TextAlign = ContentAlignment.MiddleCenter;
            lblMensaje.Name = "lblMensaje";
            //
            // btnVolver
            //
            btnVolver.BackColor = Color.Firebrick;
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(40, 438);
            btnVolver.Size = new Size(220, 42);
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Name = "btnVolver";
            btnVolver.Click += btnVolver_Click;
            //
            // btnAceptar
            //
            btnAceptar.BackColor = Color.SeaGreen;
            btnAceptar.Cursor = Cursors.Hand;
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAceptar.ForeColor = Color.White;
            btnAceptar.Location = new Point(300, 438);
            btnAceptar.Size = new Size(220, 42);
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Click += btnAceptar_Click;
            //
            // pnlConfirmar
            //
            pnlConfirmar.Controls.Add(pnlCardConfirmar);
            pnlConfirmar.BackColor = Color.FromArgb(238, 242, 247);
            pnlConfirmar.Dock = DockStyle.Fill;
            pnlConfirmar.Name = "pnlConfirmar";
            //
            // pnlCardConfirmar
            //
            pnlCardConfirmar.Controls.Add(lblConfirmarTitulo);
            pnlCardConfirmar.Controls.Add(lblConfirmar);
            pnlCardConfirmar.Controls.Add(btnConfirmarNo);
            pnlCardConfirmar.Controls.Add(btnConfirmarSi);
            pnlCardConfirmar.BackColor = Color.White;
            pnlCardConfirmar.BorderStyle = BorderStyle.FixedSingle;
            pnlCardConfirmar.Location = new Point(220, 135);
            pnlCardConfirmar.Size = new Size(560, 320);
            pnlCardConfirmar.Name = "pnlCardConfirmar";
            //
            // lblConfirmarTitulo
            //
            lblConfirmarTitulo.AutoSize = false;
            lblConfirmarTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblConfirmarTitulo.ForeColor = Color.FromArgb(30, 42, 68);
            lblConfirmarTitulo.Location = new Point(20, 20);
            lblConfirmarTitulo.Size = new Size(520, 40);
            lblConfirmarTitulo.Text = "Confirmar operación";
            lblConfirmarTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblConfirmarTitulo.Name = "lblConfirmarTitulo";
            //
            // lblConfirmar
            //
            lblConfirmar.AutoSize = false;
            lblConfirmar.Font = new Font("Segoe UI", 16F, FontStyle.Regular);
            lblConfirmar.ForeColor = Color.Black;
            lblConfirmar.Location = new Point(20, 80);
            lblConfirmar.Size = new Size(520, 120);
            lblConfirmar.Text = "¿Confirma la operación?";
            lblConfirmar.TextAlign = ContentAlignment.MiddleCenter;
            lblConfirmar.Name = "lblConfirmar";
            //
            // btnConfirmarNo
            //
            btnConfirmarNo.BackColor = Color.Firebrick;
            btnConfirmarNo.Cursor = Cursors.Hand;
            btnConfirmarNo.FlatStyle = FlatStyle.Flat;
            btnConfirmarNo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnConfirmarNo.ForeColor = Color.White;
            btnConfirmarNo.Location = new Point(40, 230);
            btnConfirmarNo.Size = new Size(220, 56);
            btnConfirmarNo.Text = "Cancelar";
            btnConfirmarNo.UseVisualStyleBackColor = false;
            btnConfirmarNo.Name = "btnConfirmarNo";
            btnConfirmarNo.Click += btnConfirmarNo_Click;
            //
            // btnConfirmarSi
            //
            btnConfirmarSi.BackColor = Color.SeaGreen;
            btnConfirmarSi.Cursor = Cursors.Hand;
            btnConfirmarSi.FlatStyle = FlatStyle.Flat;
            btnConfirmarSi.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnConfirmarSi.ForeColor = Color.White;
            btnConfirmarSi.Location = new Point(300, 230);
            btnConfirmarSi.Size = new Size(220, 56);
            btnConfirmarSi.Text = "Confirmar";
            btnConfirmarSi.UseVisualStyleBackColor = false;
            btnConfirmarSi.Name = "btnConfirmarSi";
            btnConfirmarSi.Click += btnConfirmarSi_Click;
            //
            // pnlResultado
            //
            pnlResultado.Controls.Add(pnlCardResultado);
            pnlResultado.BackColor = Color.FromArgb(238, 242, 247);
            pnlResultado.Dock = DockStyle.Fill;
            pnlResultado.Name = "pnlResultado";
            //
            // pnlCardResultado
            //
            pnlCardResultado.Controls.Add(lblResultadoTitulo);
            pnlCardResultado.Controls.Add(lblResultado);
            pnlCardResultado.Controls.Add(boletaControl);
            pnlCardResultado.Controls.Add(btnOtra);
            pnlCardResultado.Controls.Add(btnTerminar);
            pnlCardResultado.BackColor = Color.White;
            pnlCardResultado.BorderStyle = BorderStyle.FixedSingle;
            pnlCardResultado.Location = new Point(150, 60);
            pnlCardResultado.Size = new Size(700, 470);
            pnlCardResultado.Name = "pnlCardResultado";
            //
            // lblResultadoTitulo
            //
            lblResultadoTitulo.AutoSize = false;
            lblResultadoTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblResultadoTitulo.ForeColor = Color.FromArgb(30, 42, 68);
            lblResultadoTitulo.Location = new Point(20, 16);
            lblResultadoTitulo.Size = new Size(660, 40);
            lblResultadoTitulo.Text = "Resultado";
            lblResultadoTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblResultadoTitulo.Name = "lblResultadoTitulo";
            //
            // lblResultado
            //
            lblResultado.AutoSize = false;
            lblResultado.Font = new Font("Segoe UI", 14F, FontStyle.Regular);
            lblResultado.ForeColor = Color.Black;
            lblResultado.Location = new Point(30, 60);
            lblResultado.Size = new Size(640, 90);
            lblResultado.Text = "";
            lblResultado.TextAlign = ContentAlignment.MiddleCenter;
            lblResultado.Name = "lblResultado";
            //
            // boletaControl
            //
            boletaControl.Location = new Point(200, 156);
            boletaControl.Size = new Size(300, 160);
            boletaControl.Name = "boletaControl";
            //
            // btnOtra
            //
            btnOtra.BackColor = Color.FromArgb(70, 100, 160);
            btnOtra.Cursor = Cursors.Hand;
            btnOtra.FlatStyle = FlatStyle.Flat;
            btnOtra.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnOtra.ForeColor = Color.White;
            btnOtra.Location = new Point(60, 390);
            btnOtra.Size = new Size(270, 56);
            btnOtra.Text = "Volver al menú";
            btnOtra.UseVisualStyleBackColor = false;
            btnOtra.Name = "btnOtra";
            btnOtra.Click += btnOtra_Click;
            //
            // btnTerminar
            //
            btnTerminar.BackColor = Color.Firebrick;
            btnTerminar.Cursor = Cursors.Hand;
            btnTerminar.FlatStyle = FlatStyle.Flat;
            btnTerminar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnTerminar.ForeColor = Color.White;
            btnTerminar.Location = new Point(370, 390);
            btnTerminar.Size = new Size(270, 56);
            btnTerminar.Text = "Retirar tarjeta";
            btnTerminar.UseVisualStyleBackColor = false;
            btnTerminar.Name = "btnTerminar";
            btnTerminar.Click += btnTerminar_Click;
            //
            // FormRetiro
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
            Name = "FormRetiro";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Retiro de efectivo";
            pnlCardResultado.ResumeLayout(false);
            pnlResultado.ResumeLayout(false);
            pnlCardConfirmar.ResumeLayout(false);
            pnlConfirmar.ResumeLayout(false);
            pnlCardEntrada.ResumeLayout(false);
            pnlEntrada.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitulo;
        private Label lblSesion;
        private Panel pnlContenido;
        private Panel pnlEntrada;
        private Panel pnlCardEntrada;
        private Label lblEntradaTitulo;
        private Label lblEntradaSub;
        private TextBox txtMonto;
        private Button btnRapido20;
        private Button btnRapido50;
        private Button btnRapido100;
        private Button btnRapido200;
        private TecladoNumerico teclado;
        private Label lblMensaje;
        private Button btnVolver;
        private Button btnAceptar;
        private Panel pnlConfirmar;
        private Panel pnlCardConfirmar;
        private Label lblConfirmarTitulo;
        private Label lblConfirmar;
        private Button btnConfirmarNo;
        private Button btnConfirmarSi;
        private Panel pnlResultado;
        private Panel pnlCardResultado;
        private Label lblResultadoTitulo;
        private Label lblResultado;
        private BoletaControl boletaControl;
        private Button btnOtra;
        private Button btnTerminar;
    }
}
