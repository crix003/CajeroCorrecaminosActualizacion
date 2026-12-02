namespace CajeroCorrecaminos
{
    partial class FormMovimientos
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
            pnlLista = new Panel();
            pnlCardLista = new Panel();
            lblListaTitulo = new Label();
            lblListaSub = new Label();
            lstMovimientos = new ListBox();
            btnBuscarCodigo = new Button();
            btnVolver = new Button();
            pnlCodigo = new Panel();
            pnlCardCodigo = new Panel();
            lblCodigoTitulo = new Label();
            lblCodigoSub = new Label();
            txtCodigo = new TextBox();
            tecladoCodigo = new TecladoNumerico();
            lblMensajeCodigo = new Label();
            btnVolverLista = new Button();
            btnBuscar = new Button();
            pnlComprobante = new Panel();
            pnlCardComprobante = new Panel();
            lblComprobanteTitulo = new Label();
            lblComprobante = new Label();
            boletaControl = new BoletaControl();
            btnAMovimientos = new Button();
            btnAlMenu = new Button();
            pnlHeader.SuspendLayout();
            pnlContenido.SuspendLayout();
            pnlLista.SuspendLayout();
            pnlCardLista.SuspendLayout();
            pnlCodigo.SuspendLayout();
            pnlCardCodigo.SuspendLayout();
            pnlComprobante.SuspendLayout();
            pnlCardComprobante.SuspendLayout();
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
            lblTitulo.Text = "ÚLTIMOS MOVIMIENTOS";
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
            pnlContenido.Controls.Add(pnlLista);
            pnlContenido.Controls.Add(pnlCodigo);
            pnlContenido.Controls.Add(pnlComprobante);
            pnlContenido.BackColor = Color.FromArgb(238, 242, 247);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Name = "pnlContenido";
            //
            // pnlLista
            //
            pnlLista.Controls.Add(pnlCardLista);
            pnlLista.BackColor = Color.FromArgb(238, 242, 247);
            pnlLista.Dock = DockStyle.Fill;
            pnlLista.Name = "pnlLista";
            //
            // pnlCardLista
            //
            pnlCardLista.Controls.Add(lblListaTitulo);
            pnlCardLista.Controls.Add(lblListaSub);
            pnlCardLista.Controls.Add(lstMovimientos);
            pnlCardLista.Controls.Add(btnBuscarCodigo);
            pnlCardLista.Controls.Add(btnVolver);
            pnlCardLista.BackColor = Color.White;
            pnlCardLista.BorderStyle = BorderStyle.FixedSingle;
            pnlCardLista.Location = new Point(120, 50);
            pnlCardLista.Size = new Size(760, 490);
            pnlCardLista.Name = "pnlCardLista";
            //
            // lblListaTitulo
            //
            lblListaTitulo.AutoSize = false;
            lblListaTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblListaTitulo.ForeColor = Color.FromArgb(30, 42, 68);
            lblListaTitulo.Location = new Point(20, 14);
            lblListaTitulo.Size = new Size(720, 40);
            lblListaTitulo.Text = "Últimos movimientos";
            lblListaTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblListaTitulo.Name = "lblListaTitulo";
            //
            // lblListaSub
            //
            lblListaSub.AutoSize = false;
            lblListaSub.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblListaSub.ForeColor = Color.DimGray;
            lblListaSub.Location = new Point(20, 54);
            lblListaSub.Size = new Size(720, 28);
            lblListaSub.Text = "Los 8 más recientes. Con el código puede buscar su comprobante.";
            lblListaSub.TextAlign = ContentAlignment.MiddleCenter;
            lblListaSub.Name = "lblListaSub";
            //
            // lstMovimientos
            //
            lstMovimientos.BorderStyle = BorderStyle.FixedSingle;
            lstMovimientos.Font = new Font("Segoe UI", 11F);
            lstMovimientos.HorizontalScrollbar = true;
            lstMovimientos.IntegralHeight = false;
            lstMovimientos.Location = new Point(20, 90);
            lstMovimientos.Size = new Size(720, 300);
            lstMovimientos.Name = "lstMovimientos";
            //
            // btnBuscarCodigo
            //
            btnBuscarCodigo.BackColor = Color.FromArgb(70, 100, 160);
            btnBuscarCodigo.Cursor = Cursors.Hand;
            btnBuscarCodigo.FlatStyle = FlatStyle.Flat;
            btnBuscarCodigo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnBuscarCodigo.ForeColor = Color.White;
            btnBuscarCodigo.Location = new Point(20, 410);
            btnBuscarCodigo.Size = new Size(360, 56);
            btnBuscarCodigo.Text = "Buscar comprobante por código";
            btnBuscarCodigo.UseVisualStyleBackColor = false;
            btnBuscarCodigo.Name = "btnBuscarCodigo";
            btnBuscarCodigo.Click += btnBuscarCodigo_Click;
            //
            // btnVolver
            //
            btnVolver.BackColor = Color.Firebrick;
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(400, 410);
            btnVolver.Size = new Size(340, 56);
            btnVolver.Text = "Volver al menú";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Name = "btnVolver";
            btnVolver.Click += btnVolver_Click;
            //
            // pnlCodigo
            //
            pnlCodigo.Controls.Add(pnlCardCodigo);
            pnlCodigo.BackColor = Color.FromArgb(238, 242, 247);
            pnlCodigo.Dock = DockStyle.Fill;
            pnlCodigo.Name = "pnlCodigo";
            //
            // pnlCardCodigo
            //
            pnlCardCodigo.Controls.Add(lblCodigoTitulo);
            pnlCardCodigo.Controls.Add(lblCodigoSub);
            pnlCardCodigo.Controls.Add(txtCodigo);
            pnlCardCodigo.Controls.Add(tecladoCodigo);
            pnlCardCodigo.Controls.Add(lblMensajeCodigo);
            pnlCardCodigo.Controls.Add(btnVolverLista);
            pnlCardCodigo.Controls.Add(btnBuscar);
            pnlCardCodigo.BackColor = Color.White;
            pnlCardCodigo.BorderStyle = BorderStyle.FixedSingle;
            pnlCardCodigo.Location = new Point(220, 50);
            pnlCardCodigo.Size = new Size(560, 490);
            pnlCardCodigo.Name = "pnlCardCodigo";
            //
            // lblCodigoTitulo
            //
            lblCodigoTitulo.AutoSize = false;
            lblCodigoTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblCodigoTitulo.ForeColor = Color.FromArgb(30, 42, 68);
            lblCodigoTitulo.Location = new Point(20, 12);
            lblCodigoTitulo.Size = new Size(520, 40);
            lblCodigoTitulo.Text = "Buscar comprobante";
            lblCodigoTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblCodigoTitulo.Name = "lblCodigoTitulo";
            //
            // lblCodigoSub
            //
            lblCodigoSub.AutoSize = false;
            lblCodigoSub.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblCodigoSub.ForeColor = Color.DimGray;
            lblCodigoSub.Location = new Point(20, 50);
            lblCodigoSub.Size = new Size(520, 40);
            lblCodigoSub.Text = "Escriba el código de la operación (los 7 dígitos)";
            lblCodigoSub.TextAlign = ContentAlignment.MiddleCenter;
            lblCodigoSub.Name = "lblCodigoSub";
            //
            // txtCodigo
            //
            txtCodigo.BorderStyle = BorderStyle.FixedSingle;
            txtCodigo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            txtCodigo.Location = new Point(130, 94);
            txtCodigo.MaxLength = 14;
            txtCodigo.Size = new Size(300, 41);
            txtCodigo.TextAlign = HorizontalAlignment.Center;
            txtCodigo.Name = "txtCodigo";
            //
            // tecladoCodigo
            //
            tecladoCodigo.Location = new Point(150, 202);
            tecladoCodigo.Size = new Size(260, 194);
            tecladoCodigo.Name = "tecladoCodigo";
            //
            // lblMensajeCodigo
            //
            lblMensajeCodigo.AutoSize = false;
            lblMensajeCodigo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMensajeCodigo.ForeColor = Color.Firebrick;
            lblMensajeCodigo.Location = new Point(20, 404);
            lblMensajeCodigo.Size = new Size(520, 28);
            lblMensajeCodigo.Text = "";
            lblMensajeCodigo.TextAlign = ContentAlignment.MiddleCenter;
            lblMensajeCodigo.Name = "lblMensajeCodigo";
            //
            // btnVolverLista
            //
            btnVolverLista.BackColor = Color.Firebrick;
            btnVolverLista.Cursor = Cursors.Hand;
            btnVolverLista.FlatStyle = FlatStyle.Flat;
            btnVolverLista.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnVolverLista.ForeColor = Color.White;
            btnVolverLista.Location = new Point(40, 438);
            btnVolverLista.Size = new Size(220, 42);
            btnVolverLista.Text = "Volver";
            btnVolverLista.UseVisualStyleBackColor = false;
            btnVolverLista.Name = "btnVolverLista";
            btnVolverLista.Click += btnVolverLista_Click;
            //
            // btnBuscar
            //
            btnBuscar.BackColor = Color.SeaGreen;
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(300, 438);
            btnBuscar.Size = new Size(220, 42);
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Click += btnBuscar_Click;
            //
            // pnlComprobante
            //
            pnlComprobante.Controls.Add(pnlCardComprobante);
            pnlComprobante.BackColor = Color.FromArgb(238, 242, 247);
            pnlComprobante.Dock = DockStyle.Fill;
            pnlComprobante.Name = "pnlComprobante";
            //
            // pnlCardComprobante
            //
            pnlCardComprobante.Controls.Add(lblComprobanteTitulo);
            pnlCardComprobante.Controls.Add(lblComprobante);
            pnlCardComprobante.Controls.Add(boletaControl);
            pnlCardComprobante.Controls.Add(btnAMovimientos);
            pnlCardComprobante.Controls.Add(btnAlMenu);
            pnlCardComprobante.BackColor = Color.White;
            pnlCardComprobante.BorderStyle = BorderStyle.FixedSingle;
            pnlCardComprobante.Location = new Point(150, 60);
            pnlCardComprobante.Size = new Size(700, 470);
            pnlCardComprobante.Name = "pnlCardComprobante";
            //
            // lblComprobanteTitulo
            //
            lblComprobanteTitulo.AutoSize = false;
            lblComprobanteTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblComprobanteTitulo.ForeColor = Color.FromArgb(30, 42, 68);
            lblComprobanteTitulo.Location = new Point(20, 16);
            lblComprobanteTitulo.Size = new Size(660, 40);
            lblComprobanteTitulo.Text = "Comprobante encontrado";
            lblComprobanteTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblComprobanteTitulo.Name = "lblComprobanteTitulo";
            //
            // lblComprobante
            //
            lblComprobante.AutoSize = false;
            lblComprobante.Font = new Font("Segoe UI", 14F, FontStyle.Regular);
            lblComprobante.ForeColor = Color.Black;
            lblComprobante.Location = new Point(30, 60);
            lblComprobante.Size = new Size(640, 60);
            lblComprobante.Text = "";
            lblComprobante.TextAlign = ContentAlignment.MiddleCenter;
            lblComprobante.Name = "lblComprobante";
            //
            // boletaControl
            //
            boletaControl.Location = new Point(200, 156);
            boletaControl.Size = new Size(300, 160);
            boletaControl.Name = "boletaControl";
            //
            // btnAMovimientos
            //
            btnAMovimientos.BackColor = Color.FromArgb(70, 100, 160);
            btnAMovimientos.Cursor = Cursors.Hand;
            btnAMovimientos.FlatStyle = FlatStyle.Flat;
            btnAMovimientos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAMovimientos.ForeColor = Color.White;
            btnAMovimientos.Location = new Point(60, 390);
            btnAMovimientos.Size = new Size(270, 56);
            btnAMovimientos.Text = "Volver a movimientos";
            btnAMovimientos.UseVisualStyleBackColor = false;
            btnAMovimientos.Name = "btnAMovimientos";
            btnAMovimientos.Click += btnAMovimientos_Click;
            //
            // btnAlMenu
            //
            btnAlMenu.BackColor = Color.Firebrick;
            btnAlMenu.Cursor = Cursors.Hand;
            btnAlMenu.FlatStyle = FlatStyle.Flat;
            btnAlMenu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAlMenu.ForeColor = Color.White;
            btnAlMenu.Location = new Point(370, 390);
            btnAlMenu.Size = new Size(270, 56);
            btnAlMenu.Text = "Volver al menú";
            btnAlMenu.UseVisualStyleBackColor = false;
            btnAlMenu.Name = "btnAlMenu";
            btnAlMenu.Click += btnAlMenu_Click;
            //
            // FormMovimientos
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
            Name = "FormMovimientos";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Últimos movimientos";
            pnlCardComprobante.ResumeLayout(false);
            pnlComprobante.ResumeLayout(false);
            pnlCardCodigo.ResumeLayout(false);
            pnlCodigo.ResumeLayout(false);
            pnlCardLista.ResumeLayout(false);
            pnlLista.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitulo;
        private Label lblSesion;
        private Panel pnlContenido;
        private Panel pnlLista;
        private Panel pnlCardLista;
        private Label lblListaTitulo;
        private Label lblListaSub;
        private ListBox lstMovimientos;
        private Button btnBuscarCodigo;
        private Button btnVolver;
        private Panel pnlCodigo;
        private Panel pnlCardCodigo;
        private Label lblCodigoTitulo;
        private Label lblCodigoSub;
        private TextBox txtCodigo;
        private TecladoNumerico tecladoCodigo;
        private Label lblMensajeCodigo;
        private Button btnVolverLista;
        private Button btnBuscar;
        private Panel pnlComprobante;
        private Panel pnlCardComprobante;
        private Label lblComprobanteTitulo;
        private Label lblComprobante;
        private BoletaControl boletaControl;
        private Button btnAMovimientos;
        private Button btnAlMenu;
    }
}
