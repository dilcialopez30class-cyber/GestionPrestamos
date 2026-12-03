namespace GestionPrestamos
{
    partial class FrmTiposPrestamo
    {
        private System.ComponentModel.IContainer components = null;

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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTiposPrestamo));
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlToolbar = new Guna.UI2.WinForms.Guna2Panel();
            this.flpToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNuevo = new Guna.UI2.WinForms.Guna2Button();
            this.btnGuardar = new Guna.UI2.WinForms.Guna2Button();
            this.btnModificar = new Guna.UI2.WinForms.Guna2Button();
            this.btnDesactivar = new Guna.UI2.WinForms.Guna2Button();
            this.btnLimpiar = new Guna.UI2.WinForms.Guna2Button();
            this.sepAcciones = new Guna.UI2.WinForms.Guna2Separator();
            this.btnBuscar = new Guna.UI2.WinForms.Guna2Button();
            this.btnImprimir = new Guna.UI2.WinForms.Guna2Button();
            this.btnCerrar = new Guna.UI2.WinForms.Guna2Button();
            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.pnlFormulario = new Guna.UI2.WinForms.Guna2Panel();
            this.tlpCampos = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCampoNombre = new System.Windows.Forms.Panel();
            this.lblNombreTipo = new System.Windows.Forms.Label();
            this.txtNombreTipo = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlCampoFrecuencia = new System.Windows.Forms.Panel();
            this.lblFrecuencia = new System.Windows.Forms.Label();
            this.cmbFrecuencia = new Guna.UI2.WinForms.Guna2ComboBox();
            this.pnlCampoTasa = new System.Windows.Forms.Panel();
            this.lblTasaInteres = new System.Windows.Forms.Label();
            this.txtTasaInteres = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlCampoPlazo = new System.Windows.Forms.Panel();
            this.lblPlazoMeses = new System.Windows.Forms.Label();
            this.txtPlazoMeses = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlCampoMontoMin = new System.Windows.Forms.Panel();
            this.lblMontoMinimo = new System.Windows.Forms.Label();
            this.txtMontoMinimo = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlCampoMontoMax = new System.Windows.Forms.Panel();
            this.lblMontoMaximo = new System.Windows.Forms.Label();
            this.txtMontoMaximo = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlCampoMora = new System.Windows.Forms.Panel();
            this.lblPorcentajeMora = new System.Windows.Forms.Label();
            this.txtPorcentajeMora = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlCampoEstado = new System.Windows.Forms.Panel();
            this.lblEstado = new System.Windows.Forms.Label();
            this.tglEstado = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.pnlCampoDescripcion = new System.Windows.Forms.Panel();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtDescripcion = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblSeccionDatos = new System.Windows.Forms.Label();
            this.pnlListado = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvTiposPrestamo = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colNombreTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFrecuencia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTasaInteres = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlazoMeses = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMontoRango = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtBuscar = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblSeccionListado = new System.Windows.Forms.Label();
            this.guna2AnimateWindow1 = new Guna.UI2.WinForms.Guna2AnimateWindow(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlEncabezado.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.flpToolbar.SuspendLayout();
            this.tlpPrincipal.SuspendLayout();
            this.pnlFormulario.SuspendLayout();
            this.tlpCampos.SuspendLayout();
            this.pnlCampoNombre.SuspendLayout();
            this.pnlCampoFrecuencia.SuspendLayout();
            this.pnlCampoTasa.SuspendLayout();
            this.pnlCampoPlazo.SuspendLayout();
            this.pnlCampoMontoMin.SuspendLayout();
            this.pnlCampoMontoMax.SuspendLayout();
            this.pnlCampoMora.SuspendLayout();
            this.pnlCampoEstado.SuspendLayout();
            this.pnlCampoDescripcion.SuspendLayout();
            this.pnlListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTiposPrestamo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.pnlEncabezado.Controls.Add(this.pictureBox1);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Padding = new System.Windows.Forms.Padding(36, 22, 36, 22);
            this.pnlEncabezado.Size = new System.Drawing.Size(1800, 126);
            this.pnlEncabezado.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(112, 74);
            this.lblSubtitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(680, 25);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Configura modalidades de crédito, tasas de interés, plazos y recargos por mora.";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(112, 29);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(584, 45);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Mantenimiento de Tipos de Préstamo";
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.Transparent;
            this.pnlToolbar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pnlToolbar.BorderRadius = 8;
            this.pnlToolbar.BorderThickness = 1;
            this.pnlToolbar.Controls.Add(this.flpToolbar);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.FillColor = System.Drawing.Color.White;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 126);
            this.pnlToolbar.Margin = new System.Windows.Forms.Padding(24, 15, 24, 0);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
            this.pnlToolbar.Size = new System.Drawing.Size(1800, 86);
            this.pnlToolbar.TabIndex = 1;
            // 
            // flpToolbar
            // 
            this.flpToolbar.Controls.Add(this.btnNuevo);
            this.flpToolbar.Controls.Add(this.btnGuardar);
            this.flpToolbar.Controls.Add(this.btnModificar);
            this.flpToolbar.Controls.Add(this.btnDesactivar);
            this.flpToolbar.Controls.Add(this.btnLimpiar);
            this.flpToolbar.Controls.Add(this.sepAcciones);
            this.flpToolbar.Controls.Add(this.btnBuscar);
            this.flpToolbar.Controls.Add(this.btnImprimir);
            this.flpToolbar.Controls.Add(this.btnCerrar);
            this.flpToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpToolbar.Location = new System.Drawing.Point(18, 12);
            this.flpToolbar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.flpToolbar.Name = "flpToolbar";
            this.flpToolbar.Size = new System.Drawing.Size(1764, 62);
            this.flpToolbar.TabIndex = 0;
            this.flpToolbar.WrapContents = false;
            // 
            // btnNuevo
            // 
            this.btnNuevo.BorderRadius = 6;
            this.btnNuevo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNuevo.ForeColor = System.Drawing.Color.White;
            this.btnNuevo.Image = ((System.Drawing.Image)(resources.GetObject("btnNuevo.Image")));
            this.btnNuevo.Location = new System.Drawing.Point(0, 0);
            this.btnNuevo.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(162, 55);
            this.btnNuevo.TabIndex = 0;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnGuardar.BorderRadius = 6;
            this.btnGuardar.BorderThickness = 1;
            this.btnGuardar.FillColor = System.Drawing.Color.White;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnGuardar.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.Image")));
            this.btnGuardar.Location = new System.Drawing.Point(174, 0);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(162, 55);
            this.btnGuardar.TabIndex = 1;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnModificar.BorderRadius = 6;
            this.btnModificar.BorderThickness = 1;
            this.btnModificar.FillColor = System.Drawing.Color.White;
            this.btnModificar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnModificar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnModificar.Image = ((System.Drawing.Image)(resources.GetObject("btnModificar.Image")));
            this.btnModificar.Location = new System.Drawing.Point(348, 0);
            this.btnModificar.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(162, 55);
            this.btnModificar.TabIndex = 2;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnDesactivar
            // 
            this.btnDesactivar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnDesactivar.BorderRadius = 6;
            this.btnDesactivar.BorderThickness = 1;
            this.btnDesactivar.FillColor = System.Drawing.Color.White;
            this.btnDesactivar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDesactivar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnDesactivar.Image = ((System.Drawing.Image)(resources.GetObject("btnDesactivar.Image")));
            this.btnDesactivar.Location = new System.Drawing.Point(522, 0);
            this.btnDesactivar.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnDesactivar.Name = "btnDesactivar";
            this.btnDesactivar.Size = new System.Drawing.Size(162, 55);
            this.btnDesactivar.TabIndex = 3;
            this.btnDesactivar.Text = "Desactivar";
            this.btnDesactivar.Click += new System.EventHandler(this.btnDesactivar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnLimpiar.BorderRadius = 6;
            this.btnLimpiar.BorderThickness = 1;
            this.btnLimpiar.FillColor = System.Drawing.Color.White;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnLimpiar.Image = ((System.Drawing.Image)(resources.GetObject("btnLimpiar.Image")));
            this.btnLimpiar.Location = new System.Drawing.Point(696, 0);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(162, 55);
            this.btnLimpiar.TabIndex = 4;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // sepAcciones
            // 
            this.sepAcciones.BackColor = System.Drawing.Color.Transparent;
            this.sepAcciones.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.sepAcciones.Location = new System.Drawing.Point(876, 8);
            this.sepAcciones.Margin = new System.Windows.Forms.Padding(6, 8, 18, 8);
            this.sepAcciones.Name = "sepAcciones";
            this.sepAcciones.Size = new System.Drawing.Size(3, 46);
            this.sepAcciones.TabIndex = 5;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnBuscar.BorderRadius = 6;
            this.btnBuscar.BorderThickness = 1;
            this.btnBuscar.FillColor = System.Drawing.Color.White;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnBuscar.Image = ((System.Drawing.Image)(resources.GetObject("btnBuscar.Image")));
            this.btnBuscar.Location = new System.Drawing.Point(897, 0);
            this.btnBuscar.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(162, 55);
            this.btnBuscar.TabIndex = 6;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnImprimir
            // 
            this.btnImprimir.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnImprimir.BorderRadius = 6;
            this.btnImprimir.BorderThickness = 1;
            this.btnImprimir.FillColor = System.Drawing.Color.White;
            this.btnImprimir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnImprimir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnImprimir.Image = ((System.Drawing.Image)(resources.GetObject("btnImprimir.Image")));
            this.btnImprimir.Location = new System.Drawing.Point(1071, 0);
            this.btnImprimir.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(162, 55);
            this.btnImprimir.TabIndex = 7;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnCerrar.BorderRadius = 6;
            this.btnCerrar.BorderThickness = 1;
            this.btnCerrar.FillColor = System.Drawing.Color.White;
            this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCerrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCerrar.Image = ((System.Drawing.Image)(resources.GetObject("btnCerrar.Image")));
            this.btnCerrar.Location = new System.Drawing.Point(1245, 0);
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(162, 55);
            this.btnCerrar.TabIndex = 8;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // tlpPrincipal
            // 
            this.tlpPrincipal.ColumnCount = 2;
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpPrincipal.Controls.Add(this.pnlFormulario, 0, 0);
            this.tlpPrincipal.Controls.Add(this.pnlListado, 1, 0);
            this.tlpPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrincipal.Location = new System.Drawing.Point(0, 212);
            this.tlpPrincipal.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.Padding = new System.Windows.Forms.Padding(18);
            this.tlpPrincipal.RowCount = 1;
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Size = new System.Drawing.Size(1800, 838);
            this.tlpPrincipal.TabIndex = 2;
            // 
            // pnlFormulario
            // 
            this.pnlFormulario.BackColor = System.Drawing.Color.Transparent;
            this.pnlFormulario.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pnlFormulario.BorderRadius = 10;
            this.pnlFormulario.BorderThickness = 1;
            this.pnlFormulario.Controls.Add(this.tlpCampos);
            this.pnlFormulario.Controls.Add(this.lblSeccionDatos);
            this.pnlFormulario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFormulario.FillColor = System.Drawing.Color.White;
            this.pnlFormulario.Location = new System.Drawing.Point(24, 24);
            this.pnlFormulario.Margin = new System.Windows.Forms.Padding(6, 6, 12, 6);
            this.pnlFormulario.Name = "pnlFormulario";
            this.pnlFormulario.Padding = new System.Windows.Forms.Padding(24, 25, 24, 25);
            this.pnlFormulario.Size = new System.Drawing.Size(775, 790);
            this.pnlFormulario.TabIndex = 0;
            // 
            // tlpCampos
            // 
            this.tlpCampos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpCampos.ColumnCount = 2;
            this.tlpCampos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCampos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCampos.Controls.Add(this.pnlCampoNombre, 0, 0);
            this.tlpCampos.Controls.Add(this.pnlCampoFrecuencia, 1, 0);
            this.tlpCampos.Controls.Add(this.pnlCampoTasa, 0, 1);
            this.tlpCampos.Controls.Add(this.pnlCampoPlazo, 1, 1);
            this.tlpCampos.Controls.Add(this.pnlCampoMontoMin, 0, 2);
            this.tlpCampos.Controls.Add(this.pnlCampoMontoMax, 1, 2);
            this.tlpCampos.Controls.Add(this.pnlCampoMora, 0, 3);
            this.tlpCampos.Controls.Add(this.pnlCampoEstado, 1, 3);
            this.tlpCampos.Controls.Add(this.pnlCampoDescripcion, 0, 4);
            this.tlpCampos.Location = new System.Drawing.Point(24, 65);
            this.tlpCampos.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tlpCampos.Name = "tlpCampos";
            this.tlpCampos.RowCount = 5;
            this.tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 117F));
            this.tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 117F));
            this.tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 117F));
            this.tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 117F));
            this.tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 138F));
            this.tlpCampos.Size = new System.Drawing.Size(727, 701);
            this.tlpCampos.TabIndex = 1;
            // 
            // pnlCampoNombre
            // 
            this.pnlCampoNombre.Controls.Add(this.lblNombreTipo);
            this.pnlCampoNombre.Controls.Add(this.txtNombreTipo);
            this.pnlCampoNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCampoNombre.Location = new System.Drawing.Point(6, 6);
            this.pnlCampoNombre.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCampoNombre.Name = "pnlCampoNombre";
            this.pnlCampoNombre.Size = new System.Drawing.Size(351, 105);
            this.pnlCampoNombre.TabIndex = 0;
            // 
            // lblNombreTipo
            // 
            this.lblNombreTipo.AutoSize = true;
            this.lblNombreTipo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNombreTipo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNombreTipo.Location = new System.Drawing.Point(0, 6);
            this.lblNombreTipo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNombreTipo.Name = "lblNombreTipo";
            this.lblNombreTipo.Size = new System.Drawing.Size(160, 23);
            this.lblNombreTipo.TabIndex = 0;
            this.lblNombreTipo.Text = "Nombre del Tipo *";
            // 
            // txtNombreTipo
            // 
            this.txtNombreTipo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNombreTipo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtNombreTipo.BorderRadius = 6;
            this.txtNombreTipo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNombreTipo.DefaultText = "";
            this.txtNombreTipo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtNombreTipo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNombreTipo.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtNombreTipo.Location = new System.Drawing.Point(0, 37);
            this.txtNombreTipo.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtNombreTipo.Name = "txtNombreTipo";
            this.txtNombreTipo.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtNombreTipo.PlaceholderText = "Ej. Préstamo Personal";
            this.txtNombreTipo.SelectedText = "";
            this.txtNombreTipo.Size = new System.Drawing.Size(351, 52);
            this.txtNombreTipo.TabIndex = 1;
            this.txtNombreTipo.TextChanged += new System.EventHandler(this.txtNombreTipo_TextChanged);
            // 
            // pnlCampoFrecuencia
            // 
            this.pnlCampoFrecuencia.Controls.Add(this.lblFrecuencia);
            this.pnlCampoFrecuencia.Controls.Add(this.cmbFrecuencia);
            this.pnlCampoFrecuencia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCampoFrecuencia.Location = new System.Drawing.Point(369, 6);
            this.pnlCampoFrecuencia.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCampoFrecuencia.Name = "pnlCampoFrecuencia";
            this.pnlCampoFrecuencia.Size = new System.Drawing.Size(352, 105);
            this.pnlCampoFrecuencia.TabIndex = 1;
            // 
            // lblFrecuencia
            // 
            this.lblFrecuencia.AutoSize = true;
            this.lblFrecuencia.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFrecuencia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblFrecuencia.Location = new System.Drawing.Point(0, 6);
            this.lblFrecuencia.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFrecuencia.Name = "lblFrecuencia";
            this.lblFrecuencia.Size = new System.Drawing.Size(177, 23);
            this.lblFrecuencia.TabIndex = 0;
            this.lblFrecuencia.Text = "Frecuencia de Pago *";
            // 
            // cmbFrecuencia
            // 
            this.cmbFrecuencia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbFrecuencia.BackColor = System.Drawing.Color.Transparent;
            this.cmbFrecuencia.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbFrecuencia.BorderRadius = 6;
            this.cmbFrecuencia.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbFrecuencia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFrecuencia.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.cmbFrecuencia.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.cmbFrecuencia.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFrecuencia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbFrecuencia.ItemHeight = 30;
            this.cmbFrecuencia.Location = new System.Drawing.Point(0, 37);
            this.cmbFrecuencia.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbFrecuencia.Name = "cmbFrecuencia";
            this.cmbFrecuencia.Size = new System.Drawing.Size(350, 36);
            this.cmbFrecuencia.TabIndex = 1;
            // 
            // pnlCampoTasa
            // 
            this.pnlCampoTasa.Controls.Add(this.lblTasaInteres);
            this.pnlCampoTasa.Controls.Add(this.txtTasaInteres);
            this.pnlCampoTasa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCampoTasa.Location = new System.Drawing.Point(6, 123);
            this.pnlCampoTasa.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCampoTasa.Name = "pnlCampoTasa";
            this.pnlCampoTasa.Size = new System.Drawing.Size(351, 105);
            this.pnlCampoTasa.TabIndex = 2;
            // 
            // lblTasaInteres
            // 
            this.lblTasaInteres.AutoSize = true;
            this.lblTasaInteres.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTasaInteres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTasaInteres.Location = new System.Drawing.Point(0, 6);
            this.lblTasaInteres.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTasaInteres.Name = "lblTasaInteres";
            this.lblTasaInteres.Size = new System.Drawing.Size(173, 23);
            this.lblTasaInteres.TabIndex = 0;
            this.lblTasaInteres.Text = "Tasa de Interés (%) *";
            // 
            // txtTasaInteres
            // 
            this.txtTasaInteres.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTasaInteres.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtTasaInteres.BorderRadius = 6;
            this.txtTasaInteres.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTasaInteres.DefaultText = "";
            this.txtTasaInteres.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtTasaInteres.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTasaInteres.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtTasaInteres.Location = new System.Drawing.Point(0, 37);
            this.txtTasaInteres.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtTasaInteres.Name = "txtTasaInteres";
            this.txtTasaInteres.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtTasaInteres.PlaceholderText = "Ej. 2.50";
            this.txtTasaInteres.SelectedText = "";
            this.txtTasaInteres.Size = new System.Drawing.Size(351, 52);
            this.txtTasaInteres.TabIndex = 1;
            // 
            // pnlCampoPlazo
            // 
            this.pnlCampoPlazo.Controls.Add(this.lblPlazoMeses);
            this.pnlCampoPlazo.Controls.Add(this.txtPlazoMeses);
            this.pnlCampoPlazo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCampoPlazo.Location = new System.Drawing.Point(369, 123);
            this.pnlCampoPlazo.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCampoPlazo.Name = "pnlCampoPlazo";
            this.pnlCampoPlazo.Size = new System.Drawing.Size(352, 105);
            this.pnlCampoPlazo.TabIndex = 3;
            // 
            // lblPlazoMeses
            // 
            this.lblPlazoMeses.AutoSize = true;
            this.lblPlazoMeses.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPlazoMeses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblPlazoMeses.Location = new System.Drawing.Point(0, 6);
            this.lblPlazoMeses.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPlazoMeses.Name = "lblPlazoMeses";
            this.lblPlazoMeses.Size = new System.Drawing.Size(200, 23);
            this.lblPlazoMeses.TabIndex = 0;
            this.lblPlazoMeses.Text = "Plazo Máximo (Meses) *";
            // 
            // txtPlazoMeses
            // 
            this.txtPlazoMeses.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPlazoMeses.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtPlazoMeses.BorderRadius = 6;
            this.txtPlazoMeses.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPlazoMeses.DefaultText = "";
            this.txtPlazoMeses.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtPlazoMeses.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPlazoMeses.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtPlazoMeses.Location = new System.Drawing.Point(0, 37);
            this.txtPlazoMeses.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtPlazoMeses.Name = "txtPlazoMeses";
            this.txtPlazoMeses.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtPlazoMeses.PlaceholderText = "Ej. 12";
            this.txtPlazoMeses.SelectedText = "";
            this.txtPlazoMeses.Size = new System.Drawing.Size(352, 52);
            this.txtPlazoMeses.TabIndex = 1;
            // 
            // pnlCampoMontoMin
            // 
            this.pnlCampoMontoMin.Controls.Add(this.lblMontoMinimo);
            this.pnlCampoMontoMin.Controls.Add(this.txtMontoMinimo);
            this.pnlCampoMontoMin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCampoMontoMin.Location = new System.Drawing.Point(6, 240);
            this.pnlCampoMontoMin.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCampoMontoMin.Name = "pnlCampoMontoMin";
            this.pnlCampoMontoMin.Size = new System.Drawing.Size(351, 105);
            this.pnlCampoMontoMin.TabIndex = 4;
            // 
            // lblMontoMinimo
            // 
            this.lblMontoMinimo.AutoSize = true;
            this.lblMontoMinimo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMontoMinimo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblMontoMinimo.Location = new System.Drawing.Point(0, 6);
            this.lblMontoMinimo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMontoMinimo.Name = "lblMontoMinimo";
            this.lblMontoMinimo.Size = new System.Drawing.Size(143, 23);
            this.lblMontoMinimo.TabIndex = 0;
            this.lblMontoMinimo.Text = "Monto Mínimo *";
            // 
            // txtMontoMinimo
            // 
            this.txtMontoMinimo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMontoMinimo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtMontoMinimo.BorderRadius = 6;
            this.txtMontoMinimo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMontoMinimo.DefaultText = "";
            this.txtMontoMinimo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtMontoMinimo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMontoMinimo.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtMontoMinimo.Location = new System.Drawing.Point(0, 37);
            this.txtMontoMinimo.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtMontoMinimo.Name = "txtMontoMinimo";
            this.txtMontoMinimo.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtMontoMinimo.PlaceholderText = "0.00";
            this.txtMontoMinimo.SelectedText = "";
            this.txtMontoMinimo.Size = new System.Drawing.Size(351, 52);
            this.txtMontoMinimo.TabIndex = 1;
            // 
            // pnlCampoMontoMax
            // 
            this.pnlCampoMontoMax.Controls.Add(this.lblMontoMaximo);
            this.pnlCampoMontoMax.Controls.Add(this.txtMontoMaximo);
            this.pnlCampoMontoMax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCampoMontoMax.Location = new System.Drawing.Point(369, 240);
            this.pnlCampoMontoMax.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCampoMontoMax.Name = "pnlCampoMontoMax";
            this.pnlCampoMontoMax.Size = new System.Drawing.Size(352, 105);
            this.pnlCampoMontoMax.TabIndex = 5;
            // 
            // lblMontoMaximo
            // 
            this.lblMontoMaximo.AutoSize = true;
            this.lblMontoMaximo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMontoMaximo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblMontoMaximo.Location = new System.Drawing.Point(0, 6);
            this.lblMontoMaximo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMontoMaximo.Name = "lblMontoMaximo";
            this.lblMontoMaximo.Size = new System.Drawing.Size(146, 23);
            this.lblMontoMaximo.TabIndex = 0;
            this.lblMontoMaximo.Text = "Monto Máximo *";
            // 
            // txtMontoMaximo
            // 
            this.txtMontoMaximo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMontoMaximo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtMontoMaximo.BorderRadius = 6;
            this.txtMontoMaximo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMontoMaximo.DefaultText = "";
            this.txtMontoMaximo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtMontoMaximo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMontoMaximo.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtMontoMaximo.Location = new System.Drawing.Point(0, 37);
            this.txtMontoMaximo.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtMontoMaximo.Name = "txtMontoMaximo";
            this.txtMontoMaximo.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtMontoMaximo.PlaceholderText = "0.00";
            this.txtMontoMaximo.SelectedText = "";
            this.txtMontoMaximo.Size = new System.Drawing.Size(352, 52);
            this.txtMontoMaximo.TabIndex = 1;
            // 
            // pnlCampoMora
            // 
            this.pnlCampoMora.Controls.Add(this.lblPorcentajeMora);
            this.pnlCampoMora.Controls.Add(this.txtPorcentajeMora);
            this.pnlCampoMora.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCampoMora.Location = new System.Drawing.Point(6, 357);
            this.pnlCampoMora.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCampoMora.Name = "pnlCampoMora";
            this.pnlCampoMora.Size = new System.Drawing.Size(351, 105);
            this.pnlCampoMora.TabIndex = 6;
            // 
            // lblPorcentajeMora
            // 
            this.lblPorcentajeMora.AutoSize = true;
            this.lblPorcentajeMora.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPorcentajeMora.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblPorcentajeMora.Location = new System.Drawing.Point(0, 6);
            this.lblPorcentajeMora.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPorcentajeMora.Name = "lblPorcentajeMora";
            this.lblPorcentajeMora.Size = new System.Drawing.Size(174, 23);
            this.lblPorcentajeMora.TabIndex = 0;
            this.lblPorcentajeMora.Text = "Mora por Atraso (%)";
            // 
            // txtPorcentajeMora
            // 
            this.txtPorcentajeMora.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPorcentajeMora.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtPorcentajeMora.BorderRadius = 6;
            this.txtPorcentajeMora.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPorcentajeMora.DefaultText = "";
            this.txtPorcentajeMora.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtPorcentajeMora.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPorcentajeMora.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtPorcentajeMora.Location = new System.Drawing.Point(0, 37);
            this.txtPorcentajeMora.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtPorcentajeMora.Name = "txtPorcentajeMora";
            this.txtPorcentajeMora.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtPorcentajeMora.PlaceholderText = "Ej. 5.00";
            this.txtPorcentajeMora.SelectedText = "";
            this.txtPorcentajeMora.Size = new System.Drawing.Size(351, 52);
            this.txtPorcentajeMora.TabIndex = 1;
            // 
            // pnlCampoEstado
            // 
            this.pnlCampoEstado.Controls.Add(this.lblEstado);
            this.pnlCampoEstado.Controls.Add(this.tglEstado);
            this.pnlCampoEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCampoEstado.Location = new System.Drawing.Point(369, 357);
            this.pnlCampoEstado.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCampoEstado.Name = "pnlCampoEstado";
            this.pnlCampoEstado.Size = new System.Drawing.Size(352, 105);
            this.pnlCampoEstado.TabIndex = 7;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblEstado.Location = new System.Drawing.Point(0, 6);
            this.lblEstado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(63, 23);
            this.lblEstado.TabIndex = 0;
            this.lblEstado.Text = "Estado";
            // 
            // tglEstado
            // 
            this.tglEstado.Checked = true;
            this.tglEstado.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.tglEstado.Location = new System.Drawing.Point(0, 40);
            this.tglEstado.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tglEstado.Name = "tglEstado";
            this.tglEstado.Size = new System.Drawing.Size(78, 37);
            this.tglEstado.TabIndex = 1;
            // 
            // pnlCampoDescripcion
            // 
            this.tlpCampos.SetColumnSpan(this.pnlCampoDescripcion, 2);
            this.pnlCampoDescripcion.Controls.Add(this.lblDescripcion);
            this.pnlCampoDescripcion.Controls.Add(this.txtDescripcion);
            this.pnlCampoDescripcion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCampoDescripcion.Location = new System.Drawing.Point(6, 474);
            this.pnlCampoDescripcion.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCampoDescripcion.Name = "pnlCampoDescripcion";
            this.pnlCampoDescripcion.Size = new System.Drawing.Size(715, 221);
            this.pnlCampoDescripcion.TabIndex = 8;
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDescripcion.Location = new System.Drawing.Point(0, 6);
            this.lblDescripcion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(103, 23);
            this.lblDescripcion.TabIndex = 0;
            this.lblDescripcion.Text = "Descripción";
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDescripcion.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtDescripcion.BorderRadius = 6;
            this.txtDescripcion.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDescripcion.DefaultText = "";
            this.txtDescripcion.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtDescripcion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDescripcion.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtDescripcion.Location = new System.Drawing.Point(-1, 48);
            this.txtDescripcion.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtDescripcion.PlaceholderText = "Detalles o requisitos del tipo de préstamo";
            this.txtDescripcion.SelectedText = "";
            this.txtDescripcion.Size = new System.Drawing.Size(715, 55);
            this.txtDescripcion.TabIndex = 1;
            // 
            // lblSeccionDatos
            // 
            this.lblSeccionDatos.AutoSize = true;
            this.lblSeccionDatos.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSeccionDatos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblSeccionDatos.Location = new System.Drawing.Point(24, 22);
            this.lblSeccionDatos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSeccionDatos.Name = "lblSeccionDatos";
            this.lblSeccionDatos.Size = new System.Drawing.Size(300, 30);
            this.lblSeccionDatos.TabIndex = 0;
            this.lblSeccionDatos.Text = "Datos del Tipo de Préstamo";
            // 
            // pnlListado
            // 
            this.pnlListado.BackColor = System.Drawing.Color.Transparent;
            this.pnlListado.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pnlListado.BorderRadius = 10;
            this.pnlListado.BorderThickness = 1;
            this.pnlListado.Controls.Add(this.dgvTiposPrestamo);
            this.pnlListado.Controls.Add(this.txtBuscar);
            this.pnlListado.Controls.Add(this.lblSeccionListado);
            this.pnlListado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlListado.FillColor = System.Drawing.Color.White;
            this.pnlListado.Location = new System.Drawing.Point(823, 24);
            this.pnlListado.Margin = new System.Windows.Forms.Padding(12, 6, 6, 6);
            this.pnlListado.Name = "pnlListado";
            this.pnlListado.Padding = new System.Windows.Forms.Padding(24, 25, 24, 25);
            this.pnlListado.Size = new System.Drawing.Size(953, 790);
            this.pnlListado.TabIndex = 1;
            // 
            // dgvTiposPrestamo
            // 
            dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvTiposPrestamo.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
            this.dgvTiposPrestamo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle17.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.White;
            this.dgvTiposPrestamo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            this.dgvTiposPrestamo.ColumnHeadersHeight = 36;
            this.dgvTiposPrestamo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvTiposPrestamo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNombreTipo,
            this.colFrecuencia,
            this.colTasaInteres,
            this.colPlazoMeses,
            this.colMontoRango,
            this.colEstado});
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTiposPrestamo.DefaultCellStyle = dataGridViewCellStyle18;
            this.dgvTiposPrestamo.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvTiposPrestamo.Location = new System.Drawing.Point(24, 135);
            this.dgvTiposPrestamo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvTiposPrestamo.MultiSelect = false;
            this.dgvTiposPrestamo.Name = "dgvTiposPrestamo";
            this.dgvTiposPrestamo.ReadOnly = true;
            this.dgvTiposPrestamo.RowHeadersVisible = false;
            this.dgvTiposPrestamo.RowHeadersWidth = 62;
            this.dgvTiposPrestamo.Size = new System.Drawing.Size(905, 630);
            this.dgvTiposPrestamo.TabIndex = 2;
            this.dgvTiposPrestamo.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvTiposPrestamo.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvTiposPrestamo.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.dgvTiposPrestamo.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvTiposPrestamo.ThemeStyle.HeaderStyle.Height = 36;
            this.dgvTiposPrestamo.ThemeStyle.ReadOnly = true;
            this.dgvTiposPrestamo.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvTiposPrestamo.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvTiposPrestamo.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.dgvTiposPrestamo.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvTiposPrestamo.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTiposPrestamo_CellClick);
            // 
            // colNombreTipo
            // 
            this.colNombreTipo.HeaderText = "Tipo Préstamo";
            this.colNombreTipo.MinimumWidth = 8;
            this.colNombreTipo.Name = "colNombreTipo";
            this.colNombreTipo.ReadOnly = true;
            // 
            // colFrecuencia
            // 
            this.colFrecuencia.HeaderText = "Frecuencia";
            this.colFrecuencia.MinimumWidth = 8;
            this.colFrecuencia.Name = "colFrecuencia";
            this.colFrecuencia.ReadOnly = true;
            // 
            // colTasaInteres
            // 
            this.colTasaInteres.HeaderText = "Tasa %";
            this.colTasaInteres.MinimumWidth = 8;
            this.colTasaInteres.Name = "colTasaInteres";
            this.colTasaInteres.ReadOnly = true;
            // 
            // colPlazoMeses
            // 
            this.colPlazoMeses.HeaderText = "Plazo (Meses)";
            this.colPlazoMeses.MinimumWidth = 8;
            this.colPlazoMeses.Name = "colPlazoMeses";
            this.colPlazoMeses.ReadOnly = true;
            // 
            // colMontoRango
            // 
            this.colMontoRango.HeaderText = "Rango Monto";
            this.colMontoRango.MinimumWidth = 8;
            this.colMontoRango.Name = "colMontoRango";
            this.colMontoRango.ReadOnly = true;
            // 
            // colEstado
            // 
            this.colEstado.HeaderText = "Estado";
            this.colEstado.MinimumWidth = 8;
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
            // 
            // txtBuscar
            // 
            this.txtBuscar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBuscar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtBuscar.BorderRadius = 6;
            this.txtBuscar.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBuscar.DefaultText = "";
            this.txtBuscar.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBuscar.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtBuscar.Location = new System.Drawing.Point(24, 65);
            this.txtBuscar.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtBuscar.PlaceholderText = "Buscar por nombre o frecuencia de pago...";
            this.txtBuscar.SelectedText = "";
            this.txtBuscar.Size = new System.Drawing.Size(905, 55);
            this.txtBuscar.TabIndex = 1;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // lblSeccionListado
            // 
            this.lblSeccionListado.AutoSize = true;
            this.lblSeccionListado.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSeccionListado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblSeccionListado.Location = new System.Drawing.Point(24, 22);
            this.lblSeccionListado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSeccionListado.Name = "lblSeccionListado";
            this.lblSeccionListado.Size = new System.Drawing.Size(334, 30);
            this.lblSeccionListado.TabIndex = 0;
            this.lblSeccionListado.Text = "Tipos de Préstamo Registrados";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 38);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(93, 88);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // FrmTiposPrestamo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1800, 1050);
            this.Controls.Add(this.tlpPrincipal);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlEncabezado);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FrmTiposPrestamo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mantenimiento de Tipos de Préstamo";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmTiposPrestamo_Load);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.flpToolbar.ResumeLayout(false);
            this.tlpPrincipal.ResumeLayout(false);
            this.pnlFormulario.ResumeLayout(false);
            this.pnlFormulario.PerformLayout();
            this.tlpCampos.ResumeLayout(false);
            this.pnlCampoNombre.ResumeLayout(false);
            this.pnlCampoNombre.PerformLayout();
            this.pnlCampoFrecuencia.ResumeLayout(false);
            this.pnlCampoFrecuencia.PerformLayout();
            this.pnlCampoTasa.ResumeLayout(false);
            this.pnlCampoTasa.PerformLayout();
            this.pnlCampoPlazo.ResumeLayout(false);
            this.pnlCampoPlazo.PerformLayout();
            this.pnlCampoMontoMin.ResumeLayout(false);
            this.pnlCampoMontoMin.PerformLayout();
            this.pnlCampoMontoMax.ResumeLayout(false);
            this.pnlCampoMontoMax.PerformLayout();
            this.pnlCampoMora.ResumeLayout(false);
            this.pnlCampoMora.PerformLayout();
            this.pnlCampoEstado.ResumeLayout(false);
            this.pnlCampoEstado.PerformLayout();
            this.pnlCampoDescripcion.ResumeLayout(false);
            this.pnlCampoDescripcion.PerformLayout();
            this.pnlListado.ResumeLayout(false);
            this.pnlListado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTiposPrestamo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private Guna.UI2.WinForms.Guna2Panel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpToolbar;
        private Guna.UI2.WinForms.Guna2Button btnNuevo;
        private Guna.UI2.WinForms.Guna2Button btnGuardar;
        private Guna.UI2.WinForms.Guna2Button btnModificar;
        private Guna.UI2.WinForms.Guna2Button btnDesactivar;
        private Guna.UI2.WinForms.Guna2Button btnLimpiar;
        private Guna.UI2.WinForms.Guna2Separator sepAcciones;
        private Guna.UI2.WinForms.Guna2Button btnBuscar;
        private Guna.UI2.WinForms.Guna2Button btnImprimir;
        private Guna.UI2.WinForms.Guna2Button btnCerrar;
        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;
        private Guna.UI2.WinForms.Guna2Panel pnlFormulario;
        private System.Windows.Forms.Label lblSeccionDatos;
        private System.Windows.Forms.TableLayoutPanel tlpCampos;
        private System.Windows.Forms.Panel pnlCampoNombre;
        private System.Windows.Forms.Label lblNombreTipo;
        private Guna.UI2.WinForms.Guna2TextBox txtNombreTipo;
        private System.Windows.Forms.Panel pnlCampoFrecuencia;
        private System.Windows.Forms.Label lblFrecuencia;
        private Guna.UI2.WinForms.Guna2ComboBox cmbFrecuencia;
        private System.Windows.Forms.Panel pnlCampoTasa;
        private System.Windows.Forms.Label lblTasaInteres;
        private Guna.UI2.WinForms.Guna2TextBox txtTasaInteres;
        private System.Windows.Forms.Panel pnlCampoPlazo;
        private System.Windows.Forms.Label lblPlazoMeses;
        private Guna.UI2.WinForms.Guna2TextBox txtPlazoMeses;
        private System.Windows.Forms.Panel pnlCampoMora;
        private System.Windows.Forms.Label lblPorcentajeMora;
        private Guna.UI2.WinForms.Guna2TextBox txtPorcentajeMora;
        private System.Windows.Forms.Panel pnlCampoEstado;
        private System.Windows.Forms.Label lblEstado;
        private Guna.UI2.WinForms.Guna2ToggleSwitch tglEstado;
        private System.Windows.Forms.Panel pnlCampoMontoMin;
        private System.Windows.Forms.Label lblMontoMinimo;
        private Guna.UI2.WinForms.Guna2TextBox txtMontoMinimo;
        private System.Windows.Forms.Panel pnlCampoMontoMax;
        private System.Windows.Forms.Label lblMontoMaximo;
        private Guna.UI2.WinForms.Guna2TextBox txtMontoMaximo;
        private System.Windows.Forms.Panel pnlCampoDescripcion;
        private System.Windows.Forms.Label lblDescripcion;
        private Guna.UI2.WinForms.Guna2TextBox txtDescripcion;
        private Guna.UI2.WinForms.Guna2Panel pnlListado;
        private System.Windows.Forms.Label lblSeccionListado;
        private Guna.UI2.WinForms.Guna2TextBox txtBuscar;
        private Guna.UI2.WinForms.Guna2DataGridView dgvTiposPrestamo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombreTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFrecuencia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTasaInteres;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlazoMeses;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMontoRango;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private Guna.UI2.WinForms.Guna2AnimateWindow guna2AnimateWindow1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}