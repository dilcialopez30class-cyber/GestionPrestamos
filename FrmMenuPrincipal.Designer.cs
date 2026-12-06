namespace GestionPrestamos
{
    partial class FrmMenuPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        private Guna.UI2.WinForms.Guna2Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Label lblLogoIcono;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblSubLogo;

        private System.Windows.Forms.FlowLayoutPanel flpMenuLateral;

        // 1. Mantenimientos
        private Guna.UI2.WinForms.Guna2Button btnSecMantenimientos;
        private System.Windows.Forms.FlowLayoutPanel flpMantenimientos;
        private Guna.UI2.WinForms.Guna2Button btnClientes;
        private Guna.UI2.WinForms.Guna2Button btnTiposDoc;
        private Guna.UI2.WinForms.Guna2Button btnNacionalidades;
        private Guna.UI2.WinForms.Guna2Button btnTiposPlazo;
        private Guna.UI2.WinForms.Guna2Button btnTiposPrestamo;
        private Guna.UI2.WinForms.Guna2Button btnTiposAmort;
        private Guna.UI2.WinForms.Guna2Button btnUsuarios;

        // 2. Operaciones
        private Guna.UI2.WinForms.Guna2Button btnSecOperaciones;
        private System.Windows.Forms.FlowLayoutPanel flpOperaciones;
        private Guna.UI2.WinForms.Guna2Button btnAperturaPrestamo;
        private Guna.UI2.WinForms.Guna2Button btnRecibos;
        private Guna.UI2.WinForms.Guna2Button btnRenovacion;

        // 3. Consultas
        private Guna.UI2.WinForms.Guna2Button btnConsultas;
        private System.Windows.Forms.FlowLayoutPanel flpConsultas;
        private Guna.UI2.WinForms.Guna2Button btnConsultaCliente;
        private Guna.UI2.WinForms.Guna2Button btnConsultaPrestamos;
        private Guna.UI2.WinForms.Guna2Button btnConsultaTiposPrestamos;
        private Guna.UI2.WinForms.Guna2Button btnConsultaGarantes;
        private Guna.UI2.WinForms.Guna2Button btnConsultaUsuarios;
        private Guna.UI2.WinForms.Guna2Button btnConsultaMora;

        // 4. Reportes
        private Guna.UI2.WinForms.Guna2Button btnReportes;
        private System.Windows.Forms.FlowLayoutPanel flpReportes;
        private Guna.UI2.WinForms.Guna2Button btnReportePrestamos;
        private Guna.UI2.WinForms.Guna2Button btnReporteCartera;
        private Guna.UI2.WinForms.Guna2Button btnReporteIngresos;

        // Pie de usuario
        private System.Windows.Forms.Panel pnlPieUsuario;
        private System.Windows.Forms.Label lblUsuarioIcono;
        private System.Windows.Forms.Label lblUsuarioActual;
        private System.Windows.Forms.Label lblRolActual;
        private Guna.UI2.WinForms.Guna2Button btnCerrarSesion;
        private Guna.UI2.WinForms.Guna2Button btnSalir;

        // Área principal derecha
        private System.Windows.Forms.Panel pnlContenido;
        private Guna.UI2.WinForms.Guna2Panel pnlBienvenida;
        private System.Windows.Forms.Label lblTituloBienvenida;
        private System.Windows.Forms.Label lblSubtituloBienvenida;
        private System.Windows.Forms.Label lblIndicadorModulo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlSidebar = new Guna.UI2.WinForms.Guna2Panel();
            this.flpMenuLateral = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSecMantenimientos = new Guna.UI2.WinForms.Guna2Button();
            this.flpMantenimientos = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClientes = new Guna.UI2.WinForms.Guna2Button();
            this.btnTiposDoc = new Guna.UI2.WinForms.Guna2Button();
            this.btnNacionalidades = new Guna.UI2.WinForms.Guna2Button();
            this.btnTiposPlazo = new Guna.UI2.WinForms.Guna2Button();
            this.btnTiposPrestamo = new Guna.UI2.WinForms.Guna2Button();
            this.btnTiposAmort = new Guna.UI2.WinForms.Guna2Button();
            this.btnUsuarios = new Guna.UI2.WinForms.Guna2Button();
            this.btnSecOperaciones = new Guna.UI2.WinForms.Guna2Button();
            this.flpOperaciones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAperturaPrestamo = new Guna.UI2.WinForms.Guna2Button();
            this.btnRecibos = new Guna.UI2.WinForms.Guna2Button();
            this.btnRenovacion = new Guna.UI2.WinForms.Guna2Button();
            this.btnConsultas = new Guna.UI2.WinForms.Guna2Button();
            this.flpConsultas = new System.Windows.Forms.FlowLayoutPanel();
            this.btnConsultaCliente = new Guna.UI2.WinForms.Guna2Button();
            this.btnConsultaPrestamos = new Guna.UI2.WinForms.Guna2Button();
            this.btnConsultaTiposPrestamos = new Guna.UI2.WinForms.Guna2Button();
            this.btnConsultaGarantes = new Guna.UI2.WinForms.Guna2Button();
            this.btnConsultaUsuarios = new Guna.UI2.WinForms.Guna2Button();
            this.btnConsultaMora = new Guna.UI2.WinForms.Guna2Button();
            this.btnReportes = new Guna.UI2.WinForms.Guna2Button();
            this.flpReportes = new System.Windows.Forms.FlowLayoutPanel();
            this.btnReportePrestamos = new Guna.UI2.WinForms.Guna2Button();
            this.btnReporteCartera = new Guna.UI2.WinForms.Guna2Button();
            this.btnReporteIngresos = new Guna.UI2.WinForms.Guna2Button();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.lblLogoIcono = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblSubLogo = new System.Windows.Forms.Label();
            this.pnlPieUsuario = new System.Windows.Forms.Panel();
            this.lblUsuarioIcono = new System.Windows.Forms.Label();
            this.lblUsuarioActual = new System.Windows.Forms.Label();
            this.lblRolActual = new System.Windows.Forms.Label();
            this.btnCerrarSesion = new Guna.UI2.WinForms.Guna2Button();
            this.btnSalir = new Guna.UI2.WinForms.Guna2Button();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlBienvenida = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTituloBienvenida = new System.Windows.Forms.Label();
            this.lblSubtituloBienvenida = new System.Windows.Forms.Label();
            this.lblIndicadorModulo = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.flpMenuLateral.SuspendLayout();
            this.flpMantenimientos.SuspendLayout();
            this.flpOperaciones.SuspendLayout();
            this.flpConsultas.SuspendLayout();
            this.flpReportes.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlPieUsuario.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.pnlBienvenida.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.pnlSidebar.Controls.Add(this.flpMenuLateral);
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.pnlSidebar.Controls.Add(this.pnlPieUsuario);
            this.pnlSidebar.Controls.Add(this.btnSalir);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(390, 1050);
            this.pnlSidebar.TabIndex = 0;
            // 
            // flpMenuLateral
            // 
            this.flpMenuLateral.AutoScroll = true;
            this.flpMenuLateral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.flpMenuLateral.Controls.Add(this.btnSecMantenimientos);
            this.flpMenuLateral.Controls.Add(this.flpMantenimientos);
            this.flpMenuLateral.Controls.Add(this.btnSecOperaciones);
            this.flpMenuLateral.Controls.Add(this.flpOperaciones);
            this.flpMenuLateral.Controls.Add(this.btnConsultas);
            this.flpMenuLateral.Controls.Add(this.flpConsultas);
            this.flpMenuLateral.Controls.Add(this.btnReportes);
            this.flpMenuLateral.Controls.Add(this.flpReportes);
            this.flpMenuLateral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMenuLateral.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMenuLateral.Location = new System.Drawing.Point(0, 203);
            this.flpMenuLateral.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.flpMenuLateral.Name = "flpMenuLateral";
            this.flpMenuLateral.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
            this.flpMenuLateral.Size = new System.Drawing.Size(390, 687);
            this.flpMenuLateral.TabIndex = 0;
            this.flpMenuLateral.WrapContents = false;
            // 
            // btnSecMantenimientos
            // 
            this.btnSecMantenimientos.BorderRadius = 8;
            this.btnSecMantenimientos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSecMantenimientos.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(92)))), ((int)(((byte)(66)))));
            this.btnSecMantenimientos.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSecMantenimientos.ForeColor = System.Drawing.Color.White;
            this.btnSecMantenimientos.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnSecMantenimientos.Location = new System.Drawing.Point(18, 18);
            this.btnSecMantenimientos.Margin = new System.Windows.Forms.Padding(0, 6, 0, 3);
            this.btnSecMantenimientos.Name = "btnSecMantenimientos";
            this.btnSecMantenimientos.Size = new System.Drawing.Size(351, 58);
            this.btnSecMantenimientos.TabIndex = 0;
            this.btnSecMantenimientos.Text = "  ⚙   Mantenimientos          ›";
            this.btnSecMantenimientos.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // flpMantenimientos
            // 
            this.flpMantenimientos.AutoSize = true;
            this.flpMantenimientos.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpMantenimientos.Controls.Add(this.btnClientes);
            this.flpMantenimientos.Controls.Add(this.btnTiposDoc);
            this.flpMantenimientos.Controls.Add(this.btnNacionalidades);
            this.flpMantenimientos.Controls.Add(this.btnTiposPlazo);
            this.flpMantenimientos.Controls.Add(this.btnTiposPrestamo);
            this.flpMantenimientos.Controls.Add(this.btnTiposAmort);
            this.flpMantenimientos.Controls.Add(this.btnUsuarios);
            this.flpMantenimientos.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMantenimientos.Location = new System.Drawing.Point(30, 82);
            this.flpMantenimientos.Margin = new System.Windows.Forms.Padding(12, 3, 0, 9);
            this.flpMantenimientos.Name = "flpMantenimientos";
            this.flpMantenimientos.Size = new System.Drawing.Size(333, 385);
            this.flpMantenimientos.TabIndex = 1;
            this.flpMantenimientos.Visible = false;
            this.flpMantenimientos.WrapContents = false;
            // 
            // btnClientes
            // 
            this.btnClientes.BorderRadius = 6;
            this.btnClientes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClientes.FillColor = System.Drawing.Color.Transparent;
            this.btnClientes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnClientes.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnClientes.Location = new System.Drawing.Point(0, 2);
            this.btnClientes.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.Size = new System.Drawing.Size(333, 51);
            this.btnClientes.TabIndex = 0;
            this.btnClientes.Text = "   👥   Clientes";
            this.btnClientes.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);
            // 
            // btnTiposDoc
            // 
            this.btnTiposDoc.BorderRadius = 6;
            this.btnTiposDoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTiposDoc.FillColor = System.Drawing.Color.Transparent;
            this.btnTiposDoc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnTiposDoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnTiposDoc.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnTiposDoc.Location = new System.Drawing.Point(0, 57);
            this.btnTiposDoc.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnTiposDoc.Name = "btnTiposDoc";
            this.btnTiposDoc.Size = new System.Drawing.Size(333, 51);
            this.btnTiposDoc.TabIndex = 1;
            this.btnTiposDoc.Text = "  📄   Tipos de Documentos";
            this.btnTiposDoc.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnNacionalidades
            // 
            this.btnNacionalidades.BorderRadius = 6;
            this.btnNacionalidades.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNacionalidades.FillColor = System.Drawing.Color.Transparent;
            this.btnNacionalidades.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNacionalidades.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnNacionalidades.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnNacionalidades.Location = new System.Drawing.Point(0, 112);
            this.btnNacionalidades.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnNacionalidades.Name = "btnNacionalidades";
            this.btnNacionalidades.Size = new System.Drawing.Size(333, 51);
            this.btnNacionalidades.TabIndex = 2;
            this.btnNacionalidades.Text = "  🌐   Nacionalidades";
            this.btnNacionalidades.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnTiposPlazo
            // 
            this.btnTiposPlazo.BorderRadius = 6;
            this.btnTiposPlazo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTiposPlazo.FillColor = System.Drawing.Color.Transparent;
            this.btnTiposPlazo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnTiposPlazo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnTiposPlazo.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnTiposPlazo.Location = new System.Drawing.Point(0, 167);
            this.btnTiposPlazo.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnTiposPlazo.Name = "btnTiposPlazo";
            this.btnTiposPlazo.Size = new System.Drawing.Size(333, 51);
            this.btnTiposPlazo.TabIndex = 3;
            this.btnTiposPlazo.Text = "  📁   Tipos de Plazo";
            this.btnTiposPlazo.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnTiposPrestamo
            // 
            this.btnTiposPrestamo.BorderRadius = 6;
            this.btnTiposPrestamo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTiposPrestamo.FillColor = System.Drawing.Color.Transparent;
            this.btnTiposPrestamo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnTiposPrestamo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnTiposPrestamo.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnTiposPrestamo.Location = new System.Drawing.Point(0, 222);
            this.btnTiposPrestamo.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnTiposPrestamo.Name = "btnTiposPrestamo";
            this.btnTiposPrestamo.Size = new System.Drawing.Size(333, 51);
            this.btnTiposPrestamo.TabIndex = 4;
            this.btnTiposPrestamo.Text = "  🏷   Tipos de Préstamo";
            this.btnTiposPrestamo.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnTiposPrestamo.Click += new System.EventHandler(this.btnTiposPrestamo_Click);
            // 
            // btnTiposAmort
            // 
            this.btnTiposAmort.BorderRadius = 6;
            this.btnTiposAmort.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTiposAmort.FillColor = System.Drawing.Color.Transparent;
            this.btnTiposAmort.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnTiposAmort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnTiposAmort.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnTiposAmort.Location = new System.Drawing.Point(0, 277);
            this.btnTiposAmort.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnTiposAmort.Name = "btnTiposAmort";
            this.btnTiposAmort.Size = new System.Drawing.Size(333, 51);
            this.btnTiposAmort.TabIndex = 5;
            this.btnTiposAmort.Text = "  🧾   Tipos de Amortización";
            this.btnTiposAmort.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnUsuarios
            // 
            this.btnUsuarios.BorderRadius = 6;
            this.btnUsuarios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsuarios.FillColor = System.Drawing.Color.Transparent;
            this.btnUsuarios.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnUsuarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnUsuarios.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnUsuarios.Location = new System.Drawing.Point(0, 332);
            this.btnUsuarios.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnUsuarios.Name = "btnUsuarios";
            this.btnUsuarios.Size = new System.Drawing.Size(333, 51);
            this.btnUsuarios.TabIndex = 6;
            this.btnUsuarios.Text = "  👥   Usuarios";
            this.btnUsuarios.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnUsuarios.Click += new System.EventHandler(this.btnUsuarios_Click);
            // 
            // btnSecOperaciones
            // 
            this.btnSecOperaciones.BorderRadius = 8;
            this.btnSecOperaciones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSecOperaciones.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(92)))), ((int)(((byte)(66)))));
            this.btnSecOperaciones.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSecOperaciones.ForeColor = System.Drawing.Color.White;
            this.btnSecOperaciones.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnSecOperaciones.Location = new System.Drawing.Point(18, 485);
            this.btnSecOperaciones.Margin = new System.Windows.Forms.Padding(0, 9, 0, 3);
            this.btnSecOperaciones.Name = "btnSecOperaciones";
            this.btnSecOperaciones.Size = new System.Drawing.Size(351, 58);
            this.btnSecOperaciones.TabIndex = 2;
            this.btnSecOperaciones.Text = "  ⚙   Operaciones               ›";
            this.btnSecOperaciones.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // flpOperaciones
            // 
            this.flpOperaciones.AutoSize = true;
            this.flpOperaciones.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpOperaciones.Controls.Add(this.btnAperturaPrestamo);
            this.flpOperaciones.Controls.Add(this.btnRecibos);
            this.flpOperaciones.Controls.Add(this.btnRenovacion);
            this.flpOperaciones.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpOperaciones.Location = new System.Drawing.Point(30, 549);
            this.flpOperaciones.Margin = new System.Windows.Forms.Padding(12, 3, 0, 9);
            this.flpOperaciones.Name = "flpOperaciones";
            this.flpOperaciones.Size = new System.Drawing.Size(333, 165);
            this.flpOperaciones.TabIndex = 3;
            this.flpOperaciones.Visible = false;
            this.flpOperaciones.WrapContents = false;
            // 
            // btnAperturaPrestamo
            // 
            this.btnAperturaPrestamo.BorderRadius = 6;
            this.btnAperturaPrestamo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAperturaPrestamo.FillColor = System.Drawing.Color.Transparent;
            this.btnAperturaPrestamo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAperturaPrestamo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnAperturaPrestamo.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnAperturaPrestamo.Location = new System.Drawing.Point(0, 2);
            this.btnAperturaPrestamo.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnAperturaPrestamo.Name = "btnAperturaPrestamo";
            this.btnAperturaPrestamo.Size = new System.Drawing.Size(333, 51);
            this.btnAperturaPrestamo.TabIndex = 0;
            this.btnAperturaPrestamo.Text = "  📄   Apertura de Préstamos";
            this.btnAperturaPrestamo.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnAperturaPrestamo.Click += new System.EventHandler(this.btnAperturaPrestamo_Click);
            // 
            // btnRecibos
            // 
            this.btnRecibos.BorderRadius = 6;
            this.btnRecibos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecibos.FillColor = System.Drawing.Color.Transparent;
            this.btnRecibos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRecibos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnRecibos.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnRecibos.Location = new System.Drawing.Point(0, 57);
            this.btnRecibos.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnRecibos.Name = "btnRecibos";
            this.btnRecibos.Size = new System.Drawing.Size(333, 51);
            this.btnRecibos.TabIndex = 1;
            this.btnRecibos.Text = "  🧾   Recibos de Ingresos";
            this.btnRecibos.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnRecibos.Click += new System.EventHandler(this.btnRecibos_Click);
            // 
            // btnRenovacion
            // 
            this.btnRenovacion.BorderRadius = 6;
            this.btnRenovacion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRenovacion.FillColor = System.Drawing.Color.Transparent;
            this.btnRenovacion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRenovacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnRenovacion.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnRenovacion.Location = new System.Drawing.Point(0, 112);
            this.btnRenovacion.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnRenovacion.Name = "btnRenovacion";
            this.btnRenovacion.Size = new System.Drawing.Size(333, 51);
            this.btnRenovacion.TabIndex = 2;
            this.btnRenovacion.Text = "  🔄   Renovación de Préstamos";
            this.btnRenovacion.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnRenovacion.Click += new System.EventHandler(this.btnRenovacion_Click);
            // 
            // btnConsultas
            // 
            this.btnConsultas.BorderRadius = 8;
            this.btnConsultas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultas.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(92)))), ((int)(((byte)(66)))));
            this.btnConsultas.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnConsultas.ForeColor = System.Drawing.Color.White;
            this.btnConsultas.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnConsultas.Location = new System.Drawing.Point(18, 732);
            this.btnConsultas.Margin = new System.Windows.Forms.Padding(0, 9, 0, 3);
            this.btnConsultas.Name = "btnConsultas";
            this.btnConsultas.Size = new System.Drawing.Size(351, 58);
            this.btnConsultas.TabIndex = 4;
            this.btnConsultas.Text = "  🔍   Consultas                    ›";
            this.btnConsultas.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // flpConsultas
            // 
            this.flpConsultas.AutoSize = true;
            this.flpConsultas.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpConsultas.Controls.Add(this.btnConsultaCliente);
            this.flpConsultas.Controls.Add(this.btnConsultaPrestamos);
            this.flpConsultas.Controls.Add(this.btnConsultaTiposPrestamos);
            this.flpConsultas.Controls.Add(this.btnConsultaGarantes);
            this.flpConsultas.Controls.Add(this.btnConsultaUsuarios);
            this.flpConsultas.Controls.Add(this.btnConsultaMora);
            this.flpConsultas.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpConsultas.Location = new System.Drawing.Point(30, 796);
            this.flpConsultas.Margin = new System.Windows.Forms.Padding(12, 3, 0, 9);
            this.flpConsultas.Name = "flpConsultas";
            this.flpConsultas.Size = new System.Drawing.Size(333, 330);
            this.flpConsultas.TabIndex = 5;
            this.flpConsultas.Visible = false;
            this.flpConsultas.WrapContents = false;
            // 
            // btnConsultaCliente
            // 
            this.btnConsultaCliente.BorderRadius = 6;
            this.btnConsultaCliente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultaCliente.FillColor = System.Drawing.Color.Transparent;
            this.btnConsultaCliente.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConsultaCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnConsultaCliente.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnConsultaCliente.Location = new System.Drawing.Point(0, 2);
            this.btnConsultaCliente.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnConsultaCliente.Name = "btnConsultaCliente";
            this.btnConsultaCliente.Size = new System.Drawing.Size(333, 51);
            this.btnConsultaCliente.TabIndex = 1;
            this.btnConsultaCliente.Text = "    Consulta Clientes";
            this.btnConsultaCliente.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnConsultaCliente.Click += new System.EventHandler(this.btnConsultaCliente_Click);
            // 
            // btnConsultaPrestamos
            // 
            this.btnConsultaPrestamos.BorderRadius = 6;
            this.btnConsultaPrestamos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultaPrestamos.FillColor = System.Drawing.Color.Transparent;
            this.btnConsultaPrestamos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConsultaPrestamos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnConsultaPrestamos.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnConsultaPrestamos.Location = new System.Drawing.Point(0, 57);
            this.btnConsultaPrestamos.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnConsultaPrestamos.Name = "btnConsultaPrestamos";
            this.btnConsultaPrestamos.Size = new System.Drawing.Size(333, 51);
            this.btnConsultaPrestamos.TabIndex = 2;
            this.btnConsultaPrestamos.Text = "   Consulta Préstamos";
            this.btnConsultaPrestamos.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnConsultaPrestamos.Click += new System.EventHandler(this.btnConsultaPrestamos_Click);
            // 
            // btnConsultaTiposPrestamos
            // 
            this.btnConsultaTiposPrestamos.BorderRadius = 6;
            this.btnConsultaTiposPrestamos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultaTiposPrestamos.FillColor = System.Drawing.Color.Transparent;
            this.btnConsultaTiposPrestamos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConsultaTiposPrestamos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnConsultaTiposPrestamos.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnConsultaTiposPrestamos.Location = new System.Drawing.Point(0, 112);
            this.btnConsultaTiposPrestamos.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnConsultaTiposPrestamos.Name = "btnConsultaTiposPrestamos";
            this.btnConsultaTiposPrestamos.Size = new System.Drawing.Size(333, 51);
            this.btnConsultaTiposPrestamos.TabIndex = 3;
            this.btnConsultaTiposPrestamos.Text = "   Tipos de Préstamo";
            this.btnConsultaTiposPrestamos.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnConsultaTiposPrestamos.Click += new System.EventHandler(this.btnConsultaTiposPrestamos_Click);
            // 
            // btnConsultaGarantes
            // 
            this.btnConsultaGarantes.BorderRadius = 6;
            this.btnConsultaGarantes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultaGarantes.FillColor = System.Drawing.Color.Transparent;
            this.btnConsultaGarantes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConsultaGarantes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnConsultaGarantes.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnConsultaGarantes.Location = new System.Drawing.Point(0, 167);
            this.btnConsultaGarantes.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnConsultaGarantes.Name = "btnConsultaGarantes";
            this.btnConsultaGarantes.Size = new System.Drawing.Size(333, 51);
            this.btnConsultaGarantes.TabIndex = 4;
            this.btnConsultaGarantes.Text = "    Consulta Garantes";
            this.btnConsultaGarantes.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnConsultaUsuarios
            // 
            this.btnConsultaUsuarios.BorderRadius = 6;
            this.btnConsultaUsuarios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultaUsuarios.FillColor = System.Drawing.Color.Transparent;
            this.btnConsultaUsuarios.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConsultaUsuarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnConsultaUsuarios.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnConsultaUsuarios.Location = new System.Drawing.Point(0, 222);
            this.btnConsultaUsuarios.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnConsultaUsuarios.Name = "btnConsultaUsuarios";
            this.btnConsultaUsuarios.Size = new System.Drawing.Size(333, 51);
            this.btnConsultaUsuarios.TabIndex = 5;
            this.btnConsultaUsuarios.Text = "    Consulta Usuarios";
            this.btnConsultaUsuarios.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnConsultaMora
            // 
            this.btnConsultaMora.BorderRadius = 6;
            this.btnConsultaMora.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultaMora.FillColor = System.Drawing.Color.Transparent;
            this.btnConsultaMora.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConsultaMora.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnConsultaMora.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnConsultaMora.Location = new System.Drawing.Point(0, 277);
            this.btnConsultaMora.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnConsultaMora.Name = "btnConsultaMora";
            this.btnConsultaMora.Size = new System.Drawing.Size(333, 51);
            this.btnConsultaMora.TabIndex = 6;
            this.btnConsultaMora.Text = "   Consulta Cartera y Mora";
            this.btnConsultaMora.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnReportes
            // 
            this.btnReportes.BorderRadius = 8;
            this.btnReportes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReportes.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(92)))), ((int)(((byte)(66)))));
            this.btnReportes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnReportes.ForeColor = System.Drawing.Color.White;
            this.btnReportes.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnReportes.Location = new System.Drawing.Point(18, 1144);
            this.btnReportes.Margin = new System.Windows.Forms.Padding(0, 9, 0, 3);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Size = new System.Drawing.Size(351, 58);
            this.btnReportes.TabIndex = 6;
            this.btnReportes.Text = "  📊   Reportes                    ›";
            this.btnReportes.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // flpReportes
            // 
            this.flpReportes.AutoSize = true;
            this.flpReportes.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpReportes.Controls.Add(this.btnReportePrestamos);
            this.flpReportes.Controls.Add(this.btnReporteCartera);
            this.flpReportes.Controls.Add(this.btnReporteIngresos);
            this.flpReportes.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpReportes.Location = new System.Drawing.Point(30, 1208);
            this.flpReportes.Margin = new System.Windows.Forms.Padding(12, 3, 0, 18);
            this.flpReportes.Name = "flpReportes";
            this.flpReportes.Size = new System.Drawing.Size(333, 165);
            this.flpReportes.TabIndex = 7;
            this.flpReportes.Visible = false;
            this.flpReportes.WrapContents = false;
            // 
            // btnReportePrestamos
            // 
            this.btnReportePrestamos.BorderRadius = 6;
            this.btnReportePrestamos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReportePrestamos.FillColor = System.Drawing.Color.Transparent;
            this.btnReportePrestamos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnReportePrestamos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnReportePrestamos.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnReportePrestamos.Location = new System.Drawing.Point(0, 2);
            this.btnReportePrestamos.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnReportePrestamos.Name = "btnReportePrestamos";
            this.btnReportePrestamos.Size = new System.Drawing.Size(333, 51);
            this.btnReportePrestamos.TabIndex = 0;
            this.btnReportePrestamos.Text = "  •  Reporte de Préstamos";
            this.btnReportePrestamos.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnReportePrestamos.Click += new System.EventHandler(this.btnConsultaPrestamos_Click);
            // 
            // btnReporteCartera
            // 
            this.btnReporteCartera.BorderRadius = 6;
            this.btnReporteCartera.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReporteCartera.FillColor = System.Drawing.Color.Transparent;
            this.btnReporteCartera.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnReporteCartera.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnReporteCartera.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnReporteCartera.Location = new System.Drawing.Point(0, 57);
            this.btnReporteCartera.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnReporteCartera.Name = "btnReporteCartera";
            this.btnReporteCartera.Size = new System.Drawing.Size(333, 51);
            this.btnReporteCartera.TabIndex = 1;
            this.btnReporteCartera.Text = "  •  Reporte de Cartera";
            this.btnReporteCartera.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnReporteCartera.Click += new System.EventHandler(this.btnConsultaCliente_Click);
            // 
            // btnReporteIngresos
            // 
            this.btnReporteIngresos.BorderRadius = 6;
            this.btnReporteIngresos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReporteIngresos.FillColor = System.Drawing.Color.Transparent;
            this.btnReporteIngresos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnReporteIngresos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.btnReporteIngresos.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnReporteIngresos.Location = new System.Drawing.Point(0, 112);
            this.btnReporteIngresos.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnReporteIngresos.Name = "btnReporteIngresos";
            this.btnReporteIngresos.Size = new System.Drawing.Size(333, 51);
            this.btnReporteIngresos.TabIndex = 2;
            this.btnReporteIngresos.Text = "  •  Reporte de Ingresos";
            this.btnReporteIngresos.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // pnlLogo
            // 
            this.pnlLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.pnlLogo.Controls.Add(this.lblLogoIcono);
            this.pnlLogo.Controls.Add(this.lblLogo);
            this.pnlLogo.Controls.Add(this.lblSubLogo);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(390, 203);
            this.pnlLogo.TabIndex = 1;
            // 
            // lblLogoIcono
            // 
            this.lblLogoIcono.Font = new System.Drawing.Font("Segoe UI Emoji", 19F);
            this.lblLogoIcono.ForeColor = System.Drawing.Color.White;
            this.lblLogoIcono.Location = new System.Drawing.Point(0, 15);
            this.lblLogoIcono.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLogoIcono.Name = "lblLogoIcono";
            this.lblLogoIcono.Size = new System.Drawing.Size(390, 52);
            this.lblLogoIcono.TabIndex = 0;
            this.lblLogoIcono.Text = "🏛";
            this.lblLogoIcono.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLogo
            // 
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(0, 71);
            this.lblLogo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(390, 80);
            this.lblLogo.TabIndex = 1;
            this.lblLogo.Text = "Gestión de\nPréstamos";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubLogo
            // 
            this.lblSubLogo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.lblSubLogo.Location = new System.Drawing.Point(0, 160);
            this.lblSubLogo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubLogo.Name = "lblSubLogo";
            this.lblSubLogo.Size = new System.Drawing.Size(390, 31);
            this.lblSubLogo.TabIndex = 2;
            this.lblSubLogo.Text = "Panel de Administración";
            this.lblSubLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSubLogo.Visible = false;
            // 
            // pnlPieUsuario
            // 
            this.pnlPieUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(92)))), ((int)(((byte)(66)))));
            this.pnlPieUsuario.Controls.Add(this.lblUsuarioIcono);
            this.pnlPieUsuario.Controls.Add(this.lblUsuarioActual);
            this.pnlPieUsuario.Controls.Add(this.lblRolActual);
            this.pnlPieUsuario.Controls.Add(this.btnCerrarSesion);
            this.pnlPieUsuario.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPieUsuario.Location = new System.Drawing.Point(0, 890);
            this.pnlPieUsuario.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlPieUsuario.Name = "pnlPieUsuario";
            this.pnlPieUsuario.Size = new System.Drawing.Size(390, 160);
            this.pnlPieUsuario.TabIndex = 2;
            // 
            // lblUsuarioIcono
            // 
            this.lblUsuarioIcono.Font = new System.Drawing.Font("Segoe UI Emoji", 14F);
            this.lblUsuarioIcono.ForeColor = System.Drawing.Color.White;
            this.lblUsuarioIcono.Location = new System.Drawing.Point(27, 18);
            this.lblUsuarioIcono.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUsuarioIcono.Name = "lblUsuarioIcono";
            this.lblUsuarioIcono.Size = new System.Drawing.Size(51, 52);
            this.lblUsuarioIcono.TabIndex = 0;
            this.lblUsuarioIcono.Text = "👤";
            // 
            // lblUsuarioActual
            // 
            this.lblUsuarioActual.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUsuarioActual.ForeColor = System.Drawing.Color.White;
            this.lblUsuarioActual.Location = new System.Drawing.Point(84, 15);
            this.lblUsuarioActual.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUsuarioActual.Name = "lblUsuarioActual";
            this.lblUsuarioActual.Size = new System.Drawing.Size(285, 31);
            this.lblUsuarioActual.TabIndex = 1;
            this.lblUsuarioActual.Text = "admin";
            // 
            // lblRolActual
            // 
            this.lblRolActual.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRolActual.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.lblRolActual.Location = new System.Drawing.Point(84, 45);
            this.lblRolActual.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRolActual.Name = "lblRolActual";
            this.lblRolActual.Size = new System.Drawing.Size(285, 28);
            this.lblRolActual.TabIndex = 2;
            this.lblRolActual.Text = "Administrador";
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.BorderRadius = 6;
            this.btnCerrarSesion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrarSesion.FillColor = System.Drawing.Color.Transparent;
            this.btnCerrarSesion.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.White;
            this.btnCerrarSesion.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnCerrarSesion.Location = new System.Drawing.Point(18, 89);
            this.btnCerrarSesion.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(351, 55);
            this.btnCerrarSesion.TabIndex = 3;
            this.btnCerrarSesion.Text = "  ↪   Cerrar Sesión";
            this.btnCerrarSesion.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(0, 0);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(270, 69);
            this.btnSalir.TabIndex = 3;
            this.btnSalir.Visible = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // pnlContenido
            // 
            this.pnlContenido.AutoScroll = true;
            this.pnlContenido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlContenido.Controls.Add(this.pnlBienvenida);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(390, 0);
            this.pnlContenido.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(48, 37, 48, 37);
            this.pnlContenido.Size = new System.Drawing.Size(1534, 1050);
            this.pnlContenido.TabIndex = 1;
            // 
            // pnlBienvenida
            // 
            this.pnlBienvenida.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBienvenida.BackColor = System.Drawing.Color.Transparent;
            this.pnlBienvenida.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pnlBienvenida.BorderRadius = 12;
            this.pnlBienvenida.BorderThickness = 1;
            this.pnlBienvenida.Controls.Add(this.lblTituloBienvenida);
            this.pnlBienvenida.Controls.Add(this.lblSubtituloBienvenida);
            this.pnlBienvenida.Controls.Add(this.lblIndicadorModulo);
            this.pnlBienvenida.FillColor = System.Drawing.Color.White;
            this.pnlBienvenida.Location = new System.Drawing.Point(48, 37);
            this.pnlBienvenida.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlBienvenida.Name = "pnlBienvenida";
            this.pnlBienvenida.Size = new System.Drawing.Size(1429, 269);
            this.pnlBienvenida.TabIndex = 0;
            // 
            // lblTituloBienvenida
            // 
            this.lblTituloBienvenida.AutoSize = true;
            this.lblTituloBienvenida.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTituloBienvenida.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblTituloBienvenida.Location = new System.Drawing.Point(42, 40);
            this.lblTituloBienvenida.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTituloBienvenida.Name = "lblTituloBienvenida";
            this.lblTituloBienvenida.Size = new System.Drawing.Size(728, 45);
            this.lblTituloBienvenida.TabIndex = 0;
            this.lblTituloBienvenida.Text = "Bienvenido al Sistema de Gestión de Préstamos";
            // 
            // lblSubtituloBienvenida
            // 
            this.lblSubtituloBienvenida.AutoSize = true;
            this.lblSubtituloBienvenida.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblSubtituloBienvenida.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSubtituloBienvenida.Location = new System.Drawing.Point(45, 105);
            this.lblSubtituloBienvenida.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtituloBienvenida.Name = "lblSubtituloBienvenida";
            this.lblSubtituloBienvenida.Size = new System.Drawing.Size(775, 30);
            this.lblSubtituloBienvenida.TabIndex = 1;
            this.lblSubtituloBienvenida.Text = "Seleccione una opción del menú lateral para abrir la ventana o módulo que desee.";
            // 
            // lblIndicadorModulo
            // 
            this.lblIndicadorModulo.AutoSize = true;
            this.lblIndicadorModulo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblIndicadorModulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.lblIndicadorModulo.Location = new System.Drawing.Point(45, 172);
            this.lblIndicadorModulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIndicadorModulo.Name = "lblIndicadorModulo";
            this.lblIndicadorModulo.Size = new System.Drawing.Size(368, 25);
            this.lblIndicadorModulo.TabIndex = 2;
            this.lblIndicadorModulo.Text = "Aquí se mostrará la ventana que seleccione.";
            // 
            // FrmMenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1924, 1050);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlSidebar);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MinimumSize = new System.Drawing.Size(1639, 1006);
            this.Name = "FrmMenuPrincipal";
            this.Text = "Menú Principal - Gestión de Préstamos";
            this.Load += new System.EventHandler(this.FrmMenuPrincipal_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.flpMenuLateral.ResumeLayout(false);
            this.flpMenuLateral.PerformLayout();
            this.flpMantenimientos.ResumeLayout(false);
            this.flpOperaciones.ResumeLayout(false);
            this.flpConsultas.ResumeLayout(false);
            this.flpReportes.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlPieUsuario.ResumeLayout(false);
            this.pnlContenido.ResumeLayout(false);
            this.pnlBienvenida.ResumeLayout(false);
            this.pnlBienvenida.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
    }
}