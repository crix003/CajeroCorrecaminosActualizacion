namespace CajeroCorrecaminos
{
    partial class FormTransferencia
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
            pnlDestino = new Panel();
            pnlCardDestino = new Panel();
            lblDestinoTitulo = new Label();
            lblDestinoSub = new Label();
            txtDestino = new TextBox();
            tecladoDestino = new TecladoNumerico();
            lblMensajeDestino = new Label();
            btnVolver = new Button();
            btnSiguiente = new Button();
            pnlMonto = new Panel();
            pnlCardMonto = new Panel();
            lblMontoTitulo = new Label();
            lblMontoSub = new Label();
            txtMonto = new TextBox();
            btnRapido20 = new Button();
            btnRapido50 = new Button();
            btnRapido100 = new Button();
            btnRapido200 = new Button();
            tecladoMonto = new TecladoNumerico();
            lblMensaje = new Label();
            btnAtras = new Button();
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
            pnlDestino.SuspendLayout();
            pnlCardDestino.SuspendLayout();
            pnlMonto.SuspendLayout();
            pnlCardMonto.SuspendLayout();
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
            lblTitulo.Text = "TRANSFERENCIA";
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
            pnlContenido.Controls.Add(pnlDestino);
            pnlContenido.Controls.Add(pnlMonto);
            pnlContenido.Controls.Add(pnlConfirmar);
            pnlContenido.Controls.Add(pnlResultado);
            pnlContenido.BackColor = Color.FromArgb(238, 242, 247);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Name = "pnlContenido";
            //
            // pnlDestino
            //
            pnlDestino.Controls.Add(pnlCardDestino);
            pnlDestino.BackColor = Color.FromArgb(238, 242, 247);
            pnlDestino.Dock = DockStyle.Fill;
            pnlDestino.Name = "pnlDestino";
            //
            // pnlCardDestino
            //
            pnlCardDestino.Controls.Add(lblDestinoTitulo);
            pnlCardDestino.Controls.Add(lblDestinoSub);
            pnlCardDestino.Controls.Add(txtDestino);
            pnlCardDestino.Controls.Add(tecladoDestino);
            pnlCardDestino.Controls.Add(lblMensajeDestino);
            pnlCardDestino.Controls.Add(btnVolver);
            pnlCardDestino.Controls.Add(btnSiguiente);
            pnlCardDestino.BackColor = Color.White;
            pnlCardDestino.BorderStyle = BorderStyle.FixedSingle;
            pnlCardDestino.Location = new Point(220, 50);
            pnlCardDestino.Size = new Size(560, 490);
            pnlCardDestino.Name = "pnlCardDestino";
            //
            // lblDestinoTitulo
            //
            lblDestinoTitulo.AutoSize = false;
            lblDestinoTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblDestinoTitulo.ForeColor = Color.FromArgb(30, 42, 68);
            lblDestinoTitulo.Location = new Point(20, 12);
            lblDestinoTitulo.Size = new Size(520, 40);
            lblDestinoTitulo.Text = "Transferencia";
            lblDestinoTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblDestinoTitulo.Name = "lblDestinoTitulo";
            //
            // lblDestinoSub
            //
            lblDestinoSub.AutoSize = false;
            lblDestinoSub.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblDestinoSub.ForeColor = Color.DimGray;
            lblDestinoSub.Location = new Point(20, 50);
            lblDestinoSub.Size = new Size(520, 40);
            lblDestinoSub.Text = "Escriba el número de la cuenta destino";
            lblDestinoSub.TextAlign = ContentAlignment.MiddleCenter;
            lblDestinoSub.Name = "lblDestinoSub";
            //
            // txtDestino
            //
            txtDestino.BorderStyle = BorderStyle.FixedSingle;
            txtDestino.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            txtDestino.Location = new Point(130, 94);
            txtDestino.MaxLength = 12;
            txtDestino.Size = new Size(300, 41);
            txtDestino.TextAlign = HorizontalAlignment.Center;
            txtDestino.Name = "txtDestino";
            //
            // tecladoDestino
            //
            tecladoDestino.Location = new Point(150, 202);
            tecladoDestino.Size = new Size(260, 194);
            tecladoDestino.Name = "tecladoDestino";
            //
            // lblMensajeDestino
            //
            lblMensajeDestino.AutoSize = false;
            lblMensajeDestino.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMensajeDestino.ForeColor = Color.Firebrick;
            lblMensajeDestino.Location = new Point(20, 404);
            lblMensajeDestino.Size = new Size(520, 28);
            lblMensajeDestino.Text = "";
            lblMensajeDestino.TextAlign = ContentAlignment.MiddleCenter;
            lblMensajeDestino.Name = "lblMensajeDestino";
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
            // btnSiguiente
            //
            btnSiguiente.BackColor = Color.SeaGreen;
            btnSiguiente.Cursor = Cursors.Hand;
            btnSiguiente.FlatStyle = FlatStyle.Flat;
            btnSiguiente.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSiguiente.ForeColor = Color.White;
            btnSiguiente.Location = new Point(300, 438);
            btnSiguiente.Size = new Size(220, 42);
            btnSiguiente.Text = "Siguiente";
            btnSiguiente.UseVisualStyleBackColor = false;
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Click += btnSiguiente_Click;
            //
            // pnlMonto
            //
            pnlMonto.Controls.Add(pnlCardMonto);
            pnlMonto.BackColor = Color.FromArgb(238, 242, 247);
            pnlMonto.Dock = DockStyle.Fill;
            pnlMonto.Name = "pnlMonto";
            //
            // pnlCardMonto
            //
            pnlCardMonto.Controls.Add(lblMontoTitulo);
            pnlCardMonto.Controls.Add(lblMontoSub);
            pnlCardMonto.Controls.Add(txtMonto);
            pnlCardMonto.Controls.Add(btnRapido20);
            pnlCardMonto.Controls.Add(btnRapido50);
            pnlCardMonto.Controls.Add(btnRapido100);
            pnlCardMonto.Controls.Add(btnRapido200);
            pnlCardMonto.Controls.Add(tecladoMonto);
            pnlCardMonto.Controls.Add(lblMensaje);
            pnlCardMonto.Controls.Add(btnAtras);
            pnlCardMonto.Controls.Add(btnAceptar);
            pnlCardMonto.BackColor = Color.White;
            pnlCardMonto.BorderStyle = BorderStyle.FixedSingle;
            pnlCardMonto.Location = new Point(220, 50);
            pnlCardMonto.Size = new Size(560, 490);
            pnlCardMonto.Name = "pnlCardMonto";
            //
            // lblMontoTitulo
            //
            lblMontoTitulo.AutoSize = false;
            lblMontoTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblMontoTitulo.ForeColor = Color.FromArgb(30, 42, 68);
            lblMontoTitulo.Location = new Point(20, 12);
            lblMontoTitulo.Size = new Size(520, 40);
            lblMontoTitulo.Text = "Transferencia";
            lblMontoTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblMontoTitulo.Name = "lblMontoTitulo";
            //
            // lblMontoSub
            //
            lblMontoSub.AutoSize = false;
            lblMontoSub.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblMontoSub.ForeColor = Color.DimGray;
            lblMontoSub.Location = new Point(20, 50);
            lblMontoSub.Size = new Size(520, 40);
            lblMontoSub.Text = "Elija o escriba el monto";
            lblMontoSub.TextAlign = ContentAlignment.MiddleCenter;
            lblMontoSub.Name = "lblMontoSub";
            //
            // txtMonto
            //
            txtMonto.BorderStyle = BorderStyle.FixedSingle;
            txtMonto.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            txtMonto.Location = new Point(130, 94);
            txtMonto.MaxLength = 9;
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
            // tecladoMonto
            //
            tecladoMonto.Location = new Point(150, 202);
            tecladoMonto.Size = new Size(260, 194);
            tecladoMonto.Name = "tecladoMonto";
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
            // btnAtras
            //
            btnAtras.BackColor = Color.Firebrick;
            btnAtras.Cursor = Cursors.Hand;
            btnAtras.FlatStyle = FlatStyle.Flat;
            btnAtras.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAtras.ForeColor = Color.White;
            btnAtras.Location = new Point(40, 438);
            btnAtras.Size = new Size(220, 42);
            btnAtras.Text = "Atrás";
            btnAtras.UseVisualStyleBackColor = false;
            btnAtras.Name = "btnAtras";
            btnAtras.Click += btnAtras_Click;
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
            // FormTransferencia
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
            Name = "FormTransferencia";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Transferencia";
            pnlCardResultado.ResumeLayout(false);
            pnlResultado.ResumeLayout(false);
            pnlCardConfirmar.ResumeLayout(false);
            pnlConfirmar.ResumeLayout(false);
            pnlCardMonto.ResumeLayout(false);
            pnlMonto.ResumeLayout(false);
            pnlCardDestino.ResumeLayout(false);
            pnlDestino.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitulo;
        private Label lblSesion;
        private Panel pnlContenido;
        private Panel pnlDestino;
        private Panel pnlCardDestino;
        private Label lblDestinoTitulo;
        private Label lblDestinoSub;
        private TextBox txtDestino;
        private TecladoNumerico tecladoDestino;
        private Label lblMensajeDestino;
        private Button btnVolver;
        private Button btnSiguiente;
        private Panel pnlMonto;
        private Panel pnlCardMonto;
        private Label lblMontoTitulo;
        private Label lblMontoSub;
        private TextBox txtMonto;
        private Button btnRapido20;
        private Button btnRapido50;
        private Button btnRapido100;
        private Button btnRapido200;
        private TecladoNumerico tecladoMonto;
        private Label lblMensaje;
        private Button btnAtras;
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
