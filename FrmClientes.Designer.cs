namespace GestionPrestamos
{
    partial class FrmClientes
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
            this.pnlWorkspace = new System.Windows.Forms.Panel();
            this.pnlNavSidebar = new Guna.UI2.WinForms.Guna2Panel();
            this.lblNavTitulo = new System.Windows.Forms.Label();
            this.btnNavMantenimientos = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavClientes = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavTiposDoc = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavNacionalidades = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavTiposPlazo = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavTiposPrestamo = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavTiposAmort = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavUsuarios = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavOperaciones = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavApertura = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavRecibos = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavRenovacion = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavConsultas = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavReportes = new Guna.UI2.WinForms.Guna2Button();
            this.lblUsuarioNombre = new System.Windows.Forms.Label();
            this.lblUsuarioRol = new System.Windows.Forms.Label();
            this.btnCerrarSesion = new Guna.UI2.WinForms.Guna2Button();
            this.pnlMainBody = new System.Windows.Forms.Panel();
            this.pnlTopHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTituloHeader = new System.Windows.Forms.Label();
            this.lblSubtituloHeader = new System.Windows.Forms.Label();
            this.txtBuscarGlobal = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnActualizar = new Guna.UI2.WinForms.Guna2Button();
            this.pnlCenterForm = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlLeftLista = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlBottomDetalle = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvClientes = new System.Windows.Forms.DataGridView();
            this.lblResumenLista = new System.Windows.Forms.Label();
            this.txtBuscarLista = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlHeaderLista = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTituloLista = new System.Windows.Forms.Label();
            this.btnTabFamiliares = new Guna.UI2.WinForms.Guna2Button();
            this.btnTabLaboral = new Guna.UI2.WinForms.Guna2Button();
            this.btnTabReferencias = new Guna.UI2.WinForms.Guna2Button();
            this.btnAgregarDetalle = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuitarDetalle = new Guna.UI2.WinForms.Guna2Button();
            this.dgvDetalleSecundario = new System.Windows.Forms.DataGridView();
            this.pnlSeccionDatosGenerales = new System.Windows.Forms.Panel();
            this.pnlSeccionDireccion = new System.Windows.Forms.Panel();
            this.pnlSeccionTelefonos = new System.Windows.Forms.Panel();
            this.pnlSeccionCrediticios = new System.Windows.Forms.Panel();
            this.pnlSeccionMasInfo = new System.Windows.Forms.Panel();
            this.pnlAccionesCrud = new System.Windows.Forms.Panel();
            this.pnlSubTabs = new System.Windows.Forms.Panel();
            this.btnSubDatosGenerales = new Guna.UI2.WinForms.Guna2Button();
            this.btnSubDireccion = new Guna.UI2.WinForms.Guna2Button();
            this.btnSubTelefonos = new Guna.UI2.WinForms.Guna2Button();
            this.btnSubCrediticios = new Guna.UI2.WinForms.Guna2Button();
            this.btnSubMasInfo = new Guna.UI2.WinForms.Guna2Button();
            this.btnGuardar = new Guna.UI2.WinForms.Guna2Button();
            this.btnModificar = new Guna.UI2.WinForms.Guna2Button();
            this.btnNuevo = new Guna.UI2.WinForms.Guna2Button();
            this.btnLimpiar = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancelar = new Guna.UI2.WinForms.Guna2Button();
            this.lblTipoDoc = new System.Windows.Forms.Label();
            this.lblNumDoc = new System.Windows.Forms.Label();
            this.lblNombres = new System.Windows.Forms.Label();
            this.lblApellidos = new System.Windows.Forms.Label();
            this.lblNacionalidad = new System.Windows.Forms.Label();
            this.lblFechaNac = new System.Windows.Forms.Label();
            this.lblEstadoCivil = new System.Windows.Forms.Label();
            this.lblCorreo = new System.Windows.Forms.Label();
            this.cmbTipoDocumento = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblDocOk = new System.Windows.Forms.Label();
            this.txtNumeroDocumento = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtNombres = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtApellidos = new Guna.UI2.WinForms.Guna2TextBox();
            this.cmbNacionalidad = new Guna.UI2.WinForms.Guna2ComboBox();
            this.dtpFechaNacimiento = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.cmbEstadoCivil = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtCorreo = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblGarante = new System.Windows.Forms.Label();
            this.lblDocGaranteDG = new System.Windows.Forms.Label();
            this.txtDocGarante = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnBuscarGaranteDG = new Guna.UI2.WinForms.Guna2Button();
            this.pnlGaranteEncontrado = new Guna.UI2.WinForms.Guna2Panel();
            this.lblGaranteTitulo = new System.Windows.Forms.Label();
            this.lblGaranteNombre = new System.Windows.Forms.Label();
            this.btnVerGarante = new Guna.UI2.WinForms.Guna2Button();
            this.lblEstadoClienteDG = new System.Windows.Forms.Label();
            this.swEstadoClienteDG = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.lblEstadoTextoDG = new System.Windows.Forms.Label();
            this.lblLimiteCreditoDG = new System.Windows.Forms.Label();
            this.lblPrefijoRDDG = new System.Windows.Forms.Label();
            this.txtLimiteCreditoDG = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblClasificacionDG = new System.Windows.Forms.Label();
            this.cmbClasificacionDG = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblTituloSeccionDir = new System.Windows.Forms.Label();
            this.pnlDirInputsCard = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDirProvincia = new System.Windows.Forms.Label();
            this.cmbProvincia = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblDirMunicipio = new System.Windows.Forms.Label();
            this.cmbMunicipio = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblDirSector = new System.Windows.Forms.Label();
            this.txtSector = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.txtDireccion = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblReferenciaDir = new System.Windows.Forms.Label();
            this.txtReferenciaDireccion = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlDirResumenCard = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTituloDirRegistrada = new System.Windows.Forms.Label();
            this.lblResDirProvincia = new System.Windows.Forms.Label();
            this.lblResDirMunicipio = new System.Windows.Forms.Label();
            this.lblResDirSector = new System.Windows.Forms.Label();
            this.lblResDirCalle = new System.Windows.Forms.Label();
            this.lblResDirReferencia = new System.Windows.Forms.Label();
            this.btnDirGuardar = new Guna.UI2.WinForms.Guna2Button();
            this.btnDirLimpiar = new Guna.UI2.WinForms.Guna2Button();
            this.lblTituloSeccionTel = new System.Windows.Forms.Label();
            this.pnlTelFormCard = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTipoTel = new System.Windows.Forms.Label();
            this.cmbTipoTelefono = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblNumTel = new System.Windows.Forms.Label();
            this.txtNumeroTelefono = new Guna.UI2.WinForms.Guna2TextBox();
            this.chkTelefonoPrincipal = new System.Windows.Forms.CheckBox();
            this.btnAgregarTelefono = new Guna.UI2.WinForms.Guna2Button();
            this.btnModificarTelefono = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuitarTelefono = new Guna.UI2.WinForms.Guna2Button();
            this.lblListaTelefonos = new System.Windows.Forms.Label();
            this.dgvTelefonos = new System.Windows.Forms.DataGridView();
            this.lblTituloSeccionCred = new System.Windows.Forms.Label();
            this.pnlCredFormCard = new Guna.UI2.WinForms.Guna2Panel();
            this.lblLimiteCredito = new System.Windows.Forms.Label();
            this.lblPrefijoRD = new System.Windows.Forms.Label();
            this.txtLimiteCredito = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblClasificacion = new System.Windows.Forms.Label();
            this.cmbClasificacion = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblEstadoCliente = new System.Windows.Forms.Label();
            this.swEstadoCliente = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.lblEstadoTexto = new System.Windows.Forms.Label();
            this.pnlCredInfoCard = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTituloInfoCliente = new System.Windows.Forms.Label();
            this.lblInfoLimite = new System.Windows.Forms.Label();
            this.lblInfoClasificacion = new System.Windows.Forms.Label();
            this.lblInfoEstado = new System.Windows.Forms.Label();
            this.lblInfoFechaCreacion = new System.Windows.Forms.Label();
            this.lblInfoUltimaMod = new System.Windows.Forms.Label();
            this.pnlCredNota = new Guna.UI2.WinForms.Guna2Panel();
            this.lblCredNotaIcono = new System.Windows.Forms.Label();
            this.lblCredNota = new System.Windows.Forms.Label();
            this.btnCredGuardar = new Guna.UI2.WinForms.Guna2Button();
            this.btnCredLimpiar = new Guna.UI2.WinForms.Guna2Button();
            this.pnlSubGarante = new System.Windows.Forms.Panel();
            this.pnlSubFamiliares = new System.Windows.Forms.Panel();
            this.pnlSubLaboral = new System.Windows.Forms.Panel();
            this.pnlMasInfoSubTabs = new System.Windows.Forms.Panel();
            this.btnSubTabGarante = new Guna.UI2.WinForms.Guna2Button();
            this.btnSubTabFamiliares = new Guna.UI2.WinForms.Guna2Button();
            this.btnSubTabLaboral = new Guna.UI2.WinForms.Guna2Button();
            this.lblTituloDatosGarante = new System.Windows.Forms.Label();
            this.lblTipoDocGarante = new System.Windows.Forms.Label();
            this.cmbTipoDocGarante = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblDocGarante = new System.Windows.Forms.Label();
            this.txtDocumentoGarante = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnBuscarGarante = new Guna.UI2.WinForms.Guna2Button();
            this.lblNombreGaranteCampo = new System.Windows.Forms.Label();
            this.txtNombreGarante = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblTelefonoGaranteCampo = new System.Windows.Forms.Label();
            this.txtTelefonoGarante = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSeleccionarGarante = new Guna.UI2.WinForms.Guna2Button();
            this.btnRegistrarNuevaPersona = new Guna.UI2.WinForms.Guna2Button();
            this.lblGaranteAsignadoTitulo = new System.Windows.Forms.Label();
            this.dgvGaranteAsignado = new System.Windows.Forms.DataGridView();
            this.btnAgregarFamiliar = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuitarFamiliar = new Guna.UI2.WinForms.Guna2Button();
            this.dgvFamiliares = new System.Windows.Forms.DataGridView();
            this.lblEmpresa = new System.Windows.Forms.Label();
            this.txtEmpresa = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblCargoOcupacion = new System.Windows.Forms.Label();
            this.txtCargoOcupacion = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblTiempoLaborando = new System.Windows.Forms.Label();
            this.txtTiempoLaborando = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblSueldo = new System.Windows.Forms.Label();
            this.txtSueldo = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblTelefonoEmpresa = new System.Windows.Forms.Label();
            this.txtTelefonoEmpresa = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblDireccionEmpresa = new System.Windows.Forms.Label();
            this.txtDireccionEmpresa = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlWorkspace.SuspendLayout();
            this.pnlNavSidebar.SuspendLayout();
            this.pnlMainBody.SuspendLayout();
            this.pnlTopHeader.SuspendLayout();
            this.pnlCenterForm.SuspendLayout();
            this.pnlLeftLista.SuspendLayout();
            this.pnlBottomDetalle.SuspendLayout();
            this.pnlHeaderLista.SuspendLayout();
            this.pnlSeccionDatosGenerales.SuspendLayout();
            this.pnlSeccionDireccion.SuspendLayout();
            this.pnlSeccionTelefonos.SuspendLayout();
            this.pnlSeccionCrediticios.SuspendLayout();
            this.pnlSeccionMasInfo.SuspendLayout();
            this.pnlAccionesCrud.SuspendLayout();
            this.pnlSubTabs.SuspendLayout();
            this.pnlGaranteEncontrado.SuspendLayout();
            this.pnlDirInputsCard.SuspendLayout();
            this.pnlDirResumenCard.SuspendLayout();
            this.pnlTelFormCard.SuspendLayout();
            this.pnlCredFormCard.SuspendLayout();
            this.pnlCredInfoCard.SuspendLayout();
            this.pnlCredNota.SuspendLayout();
            this.pnlSubGarante.SuspendLayout();
            this.pnlSubFamiliares.SuspendLayout();
            this.pnlSubLaboral.SuspendLayout();
            this.pnlMasInfoSubTabs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleSecundario)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTelefonos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGaranteAsignado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFamiliares)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlWorkspace
            // 
            this.pnlWorkspace.Location = new System.Drawing.Point(242, 0);
            this.pnlWorkspace.Size = new System.Drawing.Size(1423, 1050);
            this.pnlWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlWorkspace.Name = "pnlWorkspace";
            this.pnlWorkspace.TabIndex = 0;
            this.pnlWorkspace.Controls.Add(this.pnlMainBody);
            this.pnlWorkspace.Controls.Add(this.pnlTopHeader);
            // 
            // pnlNavSidebar
            // 
            this.pnlNavSidebar.BackColor = System.Drawing.Color.Transparent;
            this.pnlNavSidebar.BorderRadius = 0;
            this.pnlNavSidebar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.pnlNavSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlNavSidebar.Size = new System.Drawing.Size(242, 1050);
            this.pnlNavSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlNavSidebar.Name = "pnlNavSidebar";
            this.pnlNavSidebar.TabIndex = 1;
            this.pnlNavSidebar.Controls.Add(this.lblNavTitulo);
            this.pnlNavSidebar.Controls.Add(this.btnNavMantenimientos);
            this.pnlNavSidebar.Controls.Add(this.btnNavClientes);
            this.pnlNavSidebar.Controls.Add(this.btnNavTiposDoc);
            this.pnlNavSidebar.Controls.Add(this.btnNavNacionalidades);
            this.pnlNavSidebar.Controls.Add(this.btnNavTiposPlazo);
            this.pnlNavSidebar.Controls.Add(this.btnNavTiposPrestamo);
            this.pnlNavSidebar.Controls.Add(this.btnNavTiposAmort);
            this.pnlNavSidebar.Controls.Add(this.btnNavUsuarios);
            this.pnlNavSidebar.Controls.Add(this.btnNavOperaciones);
            this.pnlNavSidebar.Controls.Add(this.btnNavApertura);
            this.pnlNavSidebar.Controls.Add(this.btnNavRecibos);
            this.pnlNavSidebar.Controls.Add(this.btnNavRenovacion);
            this.pnlNavSidebar.Controls.Add(this.btnNavConsultas);
            this.pnlNavSidebar.Controls.Add(this.btnNavReportes);
            this.pnlNavSidebar.Controls.Add(this.lblUsuarioNombre);
            this.pnlNavSidebar.Controls.Add(this.lblUsuarioRol);
            this.pnlNavSidebar.Controls.Add(this.btnCerrarSesion);
            // 
            // lblNavTitulo
            // 
            this.lblNavTitulo.AutoSize = true;
            this.lblNavTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblNavTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblNavTitulo.Location = new System.Drawing.Point(18, 25);
            this.lblNavTitulo.Text = "Gestión de\r\nPréstamos";
            this.lblNavTitulo.Name = "lblNavTitulo";
            this.lblNavTitulo.TabIndex = 0;
            // 
            // btnNavMantenimientos
            // 
            this.btnNavMantenimientos.BorderRadius = 6;
            this.btnNavMantenimientos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavMantenimientos.FillColor = System.Drawing.Color.Transparent;
            this.btnNavMantenimientos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNavMantenimientos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.btnNavMantenimientos.Location = new System.Drawing.Point(11, 102);
            this.btnNavMantenimientos.Size = new System.Drawing.Size(219, 38);
            this.btnNavMantenimientos.Text = "⚙ Mantenimientos";
            this.btnNavMantenimientos.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavMantenimientos.Name = "btnNavMantenimientos";
            this.btnNavMantenimientos.TabIndex = 1;
            // 
            // btnNavClientes
            // 
            this.btnNavClientes.BorderRadius = 6;
            this.btnNavClientes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavClientes.FillColor = System.Drawing.Color.Transparent;
            this.btnNavClientes.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavClientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavClientes.Location = new System.Drawing.Point(16, 145);
            this.btnNavClientes.Size = new System.Drawing.Size(214, 35);
            this.btnNavClientes.Text = "  Clientes";
            this.btnNavClientes.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavClientes.Name = "btnNavClientes";
            this.btnNavClientes.TabIndex = 2;
            // 
            // btnNavTiposDoc
            // 
            this.btnNavTiposDoc.BorderRadius = 6;
            this.btnNavTiposDoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavTiposDoc.FillColor = System.Drawing.Color.Transparent;
            this.btnNavTiposDoc.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavTiposDoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavTiposDoc.Location = new System.Drawing.Point(16, 185);
            this.btnNavTiposDoc.Size = new System.Drawing.Size(214, 35);
            this.btnNavTiposDoc.Text = "  Tipos de Documentos";
            this.btnNavTiposDoc.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavTiposDoc.Name = "btnNavTiposDoc";
            this.btnNavTiposDoc.TabIndex = 3;
            // 
            // btnNavNacionalidades
            // 
            this.btnNavNacionalidades.BorderRadius = 6;
            this.btnNavNacionalidades.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavNacionalidades.FillColor = System.Drawing.Color.Transparent;
            this.btnNavNacionalidades.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavNacionalidades.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavNacionalidades.Location = new System.Drawing.Point(16, 222);
            this.btnNavNacionalidades.Size = new System.Drawing.Size(214, 35);
            this.btnNavNacionalidades.Text = "  Nacionalidades";
            this.btnNavNacionalidades.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavNacionalidades.Name = "btnNavNacionalidades";
            this.btnNavNacionalidades.TabIndex = 4;
            // 
            // btnNavTiposPlazo
            // 
            this.btnNavTiposPlazo.BorderRadius = 6;
            this.btnNavTiposPlazo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavTiposPlazo.FillColor = System.Drawing.Color.Transparent;
            this.btnNavTiposPlazo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavTiposPlazo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavTiposPlazo.Location = new System.Drawing.Point(16, 260);
            this.btnNavTiposPlazo.Size = new System.Drawing.Size(214, 35);
            this.btnNavTiposPlazo.Text = "  Tipos de Plazo";
            this.btnNavTiposPlazo.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavTiposPlazo.Name = "btnNavTiposPlazo";
            this.btnNavTiposPlazo.TabIndex = 5;
            // 
            // btnNavTiposPrestamo
            // 
            this.btnNavTiposPrestamo.BorderRadius = 6;
            this.btnNavTiposPrestamo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavTiposPrestamo.FillColor = System.Drawing.Color.Transparent;
            this.btnNavTiposPrestamo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavTiposPrestamo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavTiposPrestamo.Location = new System.Drawing.Point(16, 298);
            this.btnNavTiposPrestamo.Size = new System.Drawing.Size(214, 35);
            this.btnNavTiposPrestamo.Text = "  Tipos de Préstamo";
            this.btnNavTiposPrestamo.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavTiposPrestamo.Name = "btnNavTiposPrestamo";
            this.btnNavTiposPrestamo.TabIndex = 6;
            // 
            // btnNavTiposAmort
            // 
            this.btnNavTiposAmort.BorderRadius = 6;
            this.btnNavTiposAmort.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavTiposAmort.FillColor = System.Drawing.Color.Transparent;
            this.btnNavTiposAmort.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavTiposAmort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavTiposAmort.Location = new System.Drawing.Point(16, 335);
            this.btnNavTiposAmort.Size = new System.Drawing.Size(214, 35);
            this.btnNavTiposAmort.Text = "  Tipos de Amortización";
            this.btnNavTiposAmort.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavTiposAmort.Name = "btnNavTiposAmort";
            this.btnNavTiposAmort.TabIndex = 7;
            // 
            // btnNavUsuarios
            // 
            this.btnNavUsuarios.BorderRadius = 6;
            this.btnNavUsuarios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavUsuarios.FillColor = System.Drawing.Color.Transparent;
            this.btnNavUsuarios.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavUsuarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavUsuarios.Location = new System.Drawing.Point(16, 372);
            this.btnNavUsuarios.Size = new System.Drawing.Size(214, 35);
            this.btnNavUsuarios.Text = "  Usuarios";
            this.btnNavUsuarios.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavUsuarios.Name = "btnNavUsuarios";
            this.btnNavUsuarios.TabIndex = 8;
            // 
            // btnNavOperaciones
            // 
            this.btnNavOperaciones.BorderRadius = 6;
            this.btnNavOperaciones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavOperaciones.FillColor = System.Drawing.Color.Transparent;
            this.btnNavOperaciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNavOperaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.btnNavOperaciones.Location = new System.Drawing.Point(11, 422);
            this.btnNavOperaciones.Size = new System.Drawing.Size(219, 38);
            this.btnNavOperaciones.Text = "⚙ Operaciones";
            this.btnNavOperaciones.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavOperaciones.Name = "btnNavOperaciones";
            this.btnNavOperaciones.TabIndex = 9;
            // 
            // btnNavApertura
            // 
            this.btnNavApertura.BorderRadius = 6;
            this.btnNavApertura.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavApertura.FillColor = System.Drawing.Color.Transparent;
            this.btnNavApertura.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavApertura.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavApertura.Location = new System.Drawing.Point(16, 465);
            this.btnNavApertura.Size = new System.Drawing.Size(214, 35);
            this.btnNavApertura.Text = "  Apertura de Préstamos";
            this.btnNavApertura.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavApertura.Name = "btnNavApertura";
            this.btnNavApertura.TabIndex = 10;
            // 
            // btnNavRecibos
            // 
            this.btnNavRecibos.BorderRadius = 6;
            this.btnNavRecibos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavRecibos.FillColor = System.Drawing.Color.Transparent;
            this.btnNavRecibos.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavRecibos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavRecibos.Location = new System.Drawing.Point(16, 502);
            this.btnNavRecibos.Size = new System.Drawing.Size(214, 35);
            this.btnNavRecibos.Text = "  Recibos de Ingresos";
            this.btnNavRecibos.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavRecibos.Name = "btnNavRecibos";
            this.btnNavRecibos.TabIndex = 11;
            // 
            // btnNavRenovacion
            // 
            this.btnNavRenovacion.BorderRadius = 6;
            this.btnNavRenovacion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavRenovacion.FillColor = System.Drawing.Color.Transparent;
            this.btnNavRenovacion.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavRenovacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavRenovacion.Location = new System.Drawing.Point(16, 540);
            this.btnNavRenovacion.Size = new System.Drawing.Size(214, 35);
            this.btnNavRenovacion.Text = "  Renovación de Préstamos";
            this.btnNavRenovacion.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavRenovacion.Name = "btnNavRenovacion";
            this.btnNavRenovacion.TabIndex = 12;
            // 
            // btnNavConsultas
            // 
            this.btnNavConsultas.BorderRadius = 6;
            this.btnNavConsultas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavConsultas.FillColor = System.Drawing.Color.Transparent;
            this.btnNavConsultas.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavConsultas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavConsultas.Location = new System.Drawing.Point(11, 590);
            this.btnNavConsultas.Size = new System.Drawing.Size(219, 38);
            this.btnNavConsultas.Text = "🔍 Consultas";
            this.btnNavConsultas.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavConsultas.Name = "btnNavConsultas";
            this.btnNavConsultas.TabIndex = 13;
            // 
            // btnNavReportes
            // 
            this.btnNavReportes.BorderRadius = 6;
            this.btnNavReportes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavReportes.FillColor = System.Drawing.Color.Transparent;
            this.btnNavReportes.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavReportes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavReportes.Location = new System.Drawing.Point(11, 635);
            this.btnNavReportes.Size = new System.Drawing.Size(219, 38);
            this.btnNavReportes.Text = "📊 Reportes";
            this.btnNavReportes.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavReportes.Name = "btnNavReportes";
            this.btnNavReportes.TabIndex = 14;
            // 
            // lblUsuarioNombre
            // 
            this.lblUsuarioNombre.AutoSize = true;
            this.lblUsuarioNombre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsuarioNombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblUsuarioNombre.Location = new System.Drawing.Point(18, 930);
            this.lblUsuarioNombre.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblUsuarioNombre.Text = "admin";
            this.lblUsuarioNombre.Name = "lblUsuarioNombre";
            this.lblUsuarioNombre.TabIndex = 15;
            // 
            // lblUsuarioRol
            // 
            this.lblUsuarioRol.AutoSize = true;
            this.lblUsuarioRol.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblUsuarioRol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.lblUsuarioRol.Location = new System.Drawing.Point(18, 956);
            this.lblUsuarioRol.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblUsuarioRol.Text = "Administrador";
            this.lblUsuarioRol.Name = "lblUsuarioRol";
            this.lblUsuarioRol.TabIndex = 16;
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.BorderRadius = 6;
            this.btnCerrarSesion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrarSesion.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(88)))), ((int)(((byte)(63)))));
            this.btnCerrarSesion.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCerrarSesion.Location = new System.Drawing.Point(14, 988);
            this.btnCerrarSesion.Size = new System.Drawing.Size(214, 42);
            this.btnCerrarSesion.Text = "Cerrar Sesión";
            this.btnCerrarSesion.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnCerrarSesion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.TabIndex = 17;
            // 
            // pnlMainBody
            // 
            this.pnlMainBody.Location = new System.Drawing.Point(0, 92);
            this.pnlMainBody.Size = new System.Drawing.Size(1423, 958);
            this.pnlMainBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainBody.Name = "pnlMainBody";
            this.pnlMainBody.TabIndex = 0;
            this.pnlMainBody.Controls.Add(this.pnlCenterForm);
            this.pnlMainBody.Controls.Add(this.pnlLeftLista);
            this.pnlMainBody.Controls.Add(this.pnlBottomDetalle);
            // 
            // pnlTopHeader
            // 
            this.pnlTopHeader.BackColor = System.Drawing.Color.Transparent;
            this.pnlTopHeader.BorderRadius = 0;
            this.pnlTopHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTopHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlTopHeader.Size = new System.Drawing.Size(1423, 92);
            this.pnlTopHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopHeader.Name = "pnlTopHeader";
            this.pnlTopHeader.TabIndex = 1;
            this.pnlTopHeader.Controls.Add(this.lblTituloHeader);
            this.pnlTopHeader.Controls.Add(this.lblSubtituloHeader);
            this.pnlTopHeader.Controls.Add(this.txtBuscarGlobal);
            this.pnlTopHeader.Controls.Add(this.btnActualizar);
            // 
            // lblTituloHeader
            // 
            this.lblTituloHeader.AutoSize = true;
            this.lblTituloHeader.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTituloHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTituloHeader.Location = new System.Drawing.Point(20, 12);
            this.lblTituloHeader.Text = "Mantenimiento de Clientes";
            this.lblTituloHeader.Name = "lblTituloHeader";
            this.lblTituloHeader.TabIndex = 0;
            // 
            // lblSubtituloHeader
            // 
            this.lblSubtituloHeader.AutoSize = true;
            this.lblSubtituloHeader.Font = new System.Drawing.Font("Segoe UI", 8.8F);
            this.lblSubtituloHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtituloHeader.Location = new System.Drawing.Point(22, 52);
            this.lblSubtituloHeader.Text = "Registre, modifique y administre la información de sus clientes";
            this.lblSubtituloHeader.Name = "lblSubtituloHeader";
            this.lblSubtituloHeader.TabIndex = 1;
            // 
            // txtBuscarGlobal
            // 
            this.txtBuscarGlobal.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtBuscarGlobal.BorderRadius = 6;
            this.txtBuscarGlobal.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBuscarGlobal.DefaultText = "";
            this.txtBuscarGlobal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBuscarGlobal.Location = new System.Drawing.Point(894, 22);
            this.txtBuscarGlobal.PlaceholderText = "Buscar por nombre o documento...";
            this.txtBuscarGlobal.SelectedText = "";
            this.txtBuscarGlobal.Size = new System.Drawing.Size(360, 45);
            this.txtBuscarGlobal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBuscarGlobal.Name = "txtBuscarGlobal";
            this.txtBuscarGlobal.TabIndex = 2;
            // 
            // btnActualizar
            // 
            this.btnActualizar.BorderRadius = 8;
            this.btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActualizar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnActualizar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnActualizar.Location = new System.Drawing.Point(1268, 22);
            this.btnActualizar.Size = new System.Drawing.Size(130, 45);
            this.btnActualizar.Text = "⟳  Actualizar";
            this.btnActualizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.TabIndex = 3;
            // 
            // pnlCenterForm
            // 
            this.pnlCenterForm.BackColor = System.Drawing.Color.Transparent;
            this.pnlCenterForm.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pnlCenterForm.BorderThickness = 1;
            this.pnlCenterForm.BorderRadius = 10;
            this.pnlCenterForm.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCenterForm.Location = new System.Drawing.Point(315, 12);
            this.pnlCenterForm.Size = new System.Drawing.Size(1097, 692);
            this.pnlCenterForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCenterForm.Name = "pnlCenterForm";
            this.pnlCenterForm.TabIndex = 0;
            this.pnlCenterForm.Controls.Add(this.pnlSeccionDatosGenerales);
            this.pnlCenterForm.Controls.Add(this.pnlSeccionDireccion);
            this.pnlCenterForm.Controls.Add(this.pnlSeccionTelefonos);
            this.pnlCenterForm.Controls.Add(this.pnlSeccionCrediticios);
            this.pnlCenterForm.Controls.Add(this.pnlSeccionMasInfo);
            this.pnlCenterForm.Controls.Add(this.pnlAccionesCrud);
            this.pnlCenterForm.Controls.Add(this.pnlSubTabs);
            // 
            // pnlLeftLista
            // 
            this.pnlLeftLista.BackColor = System.Drawing.Color.Transparent;
            this.pnlLeftLista.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pnlLeftLista.BorderThickness = 1;
            this.pnlLeftLista.BorderRadius = 10;
            this.pnlLeftLista.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlLeftLista.Location = new System.Drawing.Point(11, 12);
            this.pnlLeftLista.Size = new System.Drawing.Size(304, 692);
            this.pnlLeftLista.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeftLista.Name = "pnlLeftLista";
            this.pnlLeftLista.TabIndex = 1;
            this.pnlLeftLista.Controls.Add(this.dgvClientes);
            this.pnlLeftLista.Controls.Add(this.lblResumenLista);
            this.pnlLeftLista.Controls.Add(this.txtBuscarLista);
            this.pnlLeftLista.Controls.Add(this.pnlHeaderLista);
            // 
            // pnlBottomDetalle
            // 
            this.pnlBottomDetalle.BackColor = System.Drawing.Color.Transparent;
            this.pnlBottomDetalle.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pnlBottomDetalle.BorderThickness = 1;
            this.pnlBottomDetalle.BorderRadius = 10;
            this.pnlBottomDetalle.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlBottomDetalle.Location = new System.Drawing.Point(11, 704);
            this.pnlBottomDetalle.Size = new System.Drawing.Size(1401, 242);
            this.pnlBottomDetalle.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottomDetalle.Name = "pnlBottomDetalle";
            this.pnlBottomDetalle.TabIndex = 2;
            this.pnlBottomDetalle.Controls.Add(this.btnTabFamiliares);
            this.pnlBottomDetalle.Controls.Add(this.btnTabLaboral);
            this.pnlBottomDetalle.Controls.Add(this.btnTabReferencias);
            this.pnlBottomDetalle.Controls.Add(this.btnAgregarDetalle);
            this.pnlBottomDetalle.Controls.Add(this.btnQuitarDetalle);
            this.pnlBottomDetalle.Controls.Add(this.dgvDetalleSecundario);
            // 
            // dgvClientes
            // 
            this.dgvClientes.AllowUserToAddRows = false;
            this.dgvClientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClientes.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvClientes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvClientes.ColumnHeadersHeight = 36;
            this.dgvClientes.Location = new System.Drawing.Point(0, 90);
            this.dgvClientes.MultiSelect = false;
            this.dgvClientes.ReadOnly = true;
            this.dgvClientes.RowHeadersVisible = false;
            this.dgvClientes.RowHeadersWidth = 62;
            this.dgvClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClientes.Size = new System.Drawing.Size(304, 560);
            this.dgvClientes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClientes.Name = "dgvClientes";
            this.dgvClientes.TabIndex = 0;
            // 
            // lblResumenLista
            // 
            this.lblResumenLista.AutoSize = false;
            this.lblResumenLista.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblResumenLista.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblResumenLista.Location = new System.Drawing.Point(0, 657);
            this.lblResumenLista.Size = new System.Drawing.Size(304, 35);
            this.lblResumenLista.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblResumenLista.Text = "Mostrando 0 registros";
            this.lblResumenLista.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblResumenLista.Padding = new System.Windows.Forms.Padding(9, 0, 9, 0);
            this.lblResumenLista.Name = "lblResumenLista";
            this.lblResumenLista.TabIndex = 1;
            // 
            // txtBuscarLista
            // 
            this.txtBuscarLista.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtBuscarLista.BorderRadius = 6;
            this.txtBuscarLista.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBuscarLista.DefaultText = "";
            this.txtBuscarLista.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBuscarLista.Location = new System.Drawing.Point(0, 48);
            this.txtBuscarLista.PlaceholderText = "Buscar cliente...";
            this.txtBuscarLista.SelectedText = "";
            this.txtBuscarLista.Size = new System.Drawing.Size(304, 42);
            this.txtBuscarLista.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtBuscarLista.Name = "txtBuscarLista";
            this.txtBuscarLista.TabIndex = 2;
            // 
            // pnlHeaderLista
            // 
            this.pnlHeaderLista.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeaderLista.BorderRadius = 0;
            this.pnlHeaderLista.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.pnlHeaderLista.Location = new System.Drawing.Point(0, 0);
            this.pnlHeaderLista.Size = new System.Drawing.Size(304, 48);
            this.pnlHeaderLista.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderLista.Name = "pnlHeaderLista";
            this.pnlHeaderLista.TabIndex = 3;
            this.pnlHeaderLista.Controls.Add(this.lblTituloLista);
            // 
            // lblTituloLista
            // 
            this.lblTituloLista.AutoSize = true;
            this.lblTituloLista.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTituloLista.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblTituloLista.Location = new System.Drawing.Point(14, 11);
            this.lblTituloLista.Text = "👥  Lista de Clientes";
            this.lblTituloLista.Name = "lblTituloLista";
            this.lblTituloLista.TabIndex = 0;
            // 
            // btnTabFamiliares
            // 
            this.btnTabFamiliares.BorderRadius = 6;
            this.btnTabFamiliares.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabFamiliares.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnTabFamiliares.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnTabFamiliares.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnTabFamiliares.Location = new System.Drawing.Point(16, 12);
            this.btnTabFamiliares.Size = new System.Drawing.Size(150, 40);
            this.btnTabFamiliares.Text = "👥  Familiares";
            this.btnTabFamiliares.Name = "btnTabFamiliares";
            this.btnTabFamiliares.TabIndex = 0;
            // 
            // btnTabLaboral
            // 
            this.btnTabLaboral.BorderRadius = 6;
            this.btnTabLaboral.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabLaboral.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnTabLaboral.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnTabLaboral.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnTabLaboral.Location = new System.Drawing.Point(174, 12);
            this.btnTabLaboral.Size = new System.Drawing.Size(150, 40);
            this.btnTabLaboral.Text = "💼  Laboral";
            this.btnTabLaboral.Name = "btnTabLaboral";
            this.btnTabLaboral.TabIndex = 1;
            // 
            // btnTabReferencias
            // 
            this.btnTabReferencias.BorderRadius = 6;
            this.btnTabReferencias.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabReferencias.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnTabReferencias.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnTabReferencias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnTabReferencias.Location = new System.Drawing.Point(332, 12);
            this.btnTabReferencias.Size = new System.Drawing.Size(150, 40);
            this.btnTabReferencias.Text = "★  Referencias";
            this.btnTabReferencias.Name = "btnTabReferencias";
            this.btnTabReferencias.TabIndex = 2;
            // 
            // btnAgregarDetalle
            // 
            this.btnAgregarDetalle.BorderRadius = 8;
            this.btnAgregarDetalle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarDetalle.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnAgregarDetalle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAgregarDetalle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAgregarDetalle.Location = new System.Drawing.Point(1090, 12);
            this.btnAgregarDetalle.Size = new System.Drawing.Size(194, 40);
            this.btnAgregarDetalle.Text = "+ Agregar Familiar";
            this.btnAgregarDetalle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAgregarDetalle.Name = "btnAgregarDetalle";
            this.btnAgregarDetalle.TabIndex = 3;
            // 
            // btnQuitarDetalle
            // 
            this.btnQuitarDetalle.BorderRadius = 8;
            this.btnQuitarDetalle.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(202)))), ((int)(((byte)(202)))));
            this.btnQuitarDetalle.BorderThickness = 1;
            this.btnQuitarDetalle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuitarDetalle.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnQuitarDetalle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnQuitarDetalle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnQuitarDetalle.Location = new System.Drawing.Point(1292, 12);
            this.btnQuitarDetalle.Size = new System.Drawing.Size(92, 40);
            this.btnQuitarDetalle.Text = "Quitar";
            this.btnQuitarDetalle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuitarDetalle.Name = "btnQuitarDetalle";
            this.btnQuitarDetalle.TabIndex = 4;
            // 
            // dgvDetalleSecundario
            // 
            this.dgvDetalleSecundario.AllowUserToAddRows = false;
            this.dgvDetalleSecundario.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalleSecundario.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvDetalleSecundario.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDetalleSecundario.ColumnHeadersHeight = 36;
            this.dgvDetalleSecundario.Location = new System.Drawing.Point(16, 60);
            this.dgvDetalleSecundario.MultiSelect = false;
            this.dgvDetalleSecundario.ReadOnly = false;
            this.dgvDetalleSecundario.RowHeadersVisible = false;
            this.dgvDetalleSecundario.RowHeadersWidth = 62;
            this.dgvDetalleSecundario.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalleSecundario.Size = new System.Drawing.Size(1368, 170);
            this.dgvDetalleSecundario.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom)));
            this.dgvDetalleSecundario.Name = "dgvDetalleSecundario";
            this.dgvDetalleSecundario.TabIndex = 5;
            // 
            // pnlSeccionDatosGenerales
            // 
            this.pnlSeccionDatosGenerales.Location = new System.Drawing.Point(0, 55);
            this.pnlSeccionDatosGenerales.Size = new System.Drawing.Size(1097, 577);
            this.pnlSeccionDatosGenerales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSeccionDatosGenerales.Name = "pnlSeccionDatosGenerales";
            this.pnlSeccionDatosGenerales.TabIndex = 0;
            this.pnlSeccionDatosGenerales.Controls.Add(this.lblTipoDoc);
            this.pnlSeccionDatosGenerales.Controls.Add(this.lblNumDoc);
            this.pnlSeccionDatosGenerales.Controls.Add(this.lblNombres);
            this.pnlSeccionDatosGenerales.Controls.Add(this.lblApellidos);
            this.pnlSeccionDatosGenerales.Controls.Add(this.lblNacionalidad);
            this.pnlSeccionDatosGenerales.Controls.Add(this.lblFechaNac);
            this.pnlSeccionDatosGenerales.Controls.Add(this.lblEstadoCivil);
            this.pnlSeccionDatosGenerales.Controls.Add(this.lblCorreo);
            this.pnlSeccionDatosGenerales.Controls.Add(this.cmbTipoDocumento);
            this.pnlSeccionDatosGenerales.Controls.Add(this.lblDocOk);
            this.pnlSeccionDatosGenerales.Controls.Add(this.txtNumeroDocumento);
            this.pnlSeccionDatosGenerales.Controls.Add(this.txtNombres);
            this.pnlSeccionDatosGenerales.Controls.Add(this.txtApellidos);
            this.pnlSeccionDatosGenerales.Controls.Add(this.cmbNacionalidad);
            this.pnlSeccionDatosGenerales.Controls.Add(this.dtpFechaNacimiento);
            this.pnlSeccionDatosGenerales.Controls.Add(this.cmbEstadoCivil);
            this.pnlSeccionDatosGenerales.Controls.Add(this.txtCorreo);
            this.pnlSeccionDatosGenerales.Controls.Add(this.lblGarante);
            this.pnlSeccionDatosGenerales.Controls.Add(this.lblDocGaranteDG);
            this.pnlSeccionDatosGenerales.Controls.Add(this.txtDocGarante);
            this.pnlSeccionDatosGenerales.Controls.Add(this.btnBuscarGaranteDG);
            this.pnlSeccionDatosGenerales.Controls.Add(this.pnlGaranteEncontrado);
            this.pnlSeccionDatosGenerales.Controls.Add(this.lblEstadoClienteDG);
            this.pnlSeccionDatosGenerales.Controls.Add(this.swEstadoClienteDG);
            this.pnlSeccionDatosGenerales.Controls.Add(this.lblEstadoTextoDG);
            this.pnlSeccionDatosGenerales.Controls.Add(this.lblLimiteCreditoDG);
            this.pnlSeccionDatosGenerales.Controls.Add(this.lblPrefijoRDDG);
            this.pnlSeccionDatosGenerales.Controls.Add(this.txtLimiteCreditoDG);
            this.pnlSeccionDatosGenerales.Controls.Add(this.lblClasificacionDG);
            this.pnlSeccionDatosGenerales.Controls.Add(this.cmbClasificacionDG);
            // 
            // pnlSeccionDireccion
            // 
            this.pnlSeccionDireccion.Location = new System.Drawing.Point(0, 55);
            this.pnlSeccionDireccion.Size = new System.Drawing.Size(1097, 577);
            this.pnlSeccionDireccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSeccionDireccion.Visible = false;
            this.pnlSeccionDireccion.Name = "pnlSeccionDireccion";
            this.pnlSeccionDireccion.TabIndex = 1;
            this.pnlSeccionDireccion.Controls.Add(this.lblTituloSeccionDir);
            this.pnlSeccionDireccion.Controls.Add(this.pnlDirInputsCard);
            this.pnlSeccionDireccion.Controls.Add(this.pnlDirResumenCard);
            this.pnlSeccionDireccion.Controls.Add(this.btnDirGuardar);
            this.pnlSeccionDireccion.Controls.Add(this.btnDirLimpiar);
            // 
            // pnlSeccionTelefonos
            // 
            this.pnlSeccionTelefonos.Location = new System.Drawing.Point(0, 55);
            this.pnlSeccionTelefonos.Size = new System.Drawing.Size(1097, 577);
            this.pnlSeccionTelefonos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSeccionTelefonos.Visible = false;
            this.pnlSeccionTelefonos.Name = "pnlSeccionTelefonos";
            this.pnlSeccionTelefonos.TabIndex = 2;
            this.pnlSeccionTelefonos.Controls.Add(this.lblTituloSeccionTel);
            this.pnlSeccionTelefonos.Controls.Add(this.pnlTelFormCard);
            this.pnlSeccionTelefonos.Controls.Add(this.btnAgregarTelefono);
            this.pnlSeccionTelefonos.Controls.Add(this.btnModificarTelefono);
            this.pnlSeccionTelefonos.Controls.Add(this.btnQuitarTelefono);
            this.pnlSeccionTelefonos.Controls.Add(this.lblListaTelefonos);
            this.pnlSeccionTelefonos.Controls.Add(this.dgvTelefonos);
            // 
            // pnlSeccionCrediticios
            // 
            this.pnlSeccionCrediticios.Location = new System.Drawing.Point(0, 55);
            this.pnlSeccionCrediticios.Size = new System.Drawing.Size(1097, 577);
            this.pnlSeccionCrediticios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSeccionCrediticios.Visible = false;
            this.pnlSeccionCrediticios.Name = "pnlSeccionCrediticios";
            this.pnlSeccionCrediticios.TabIndex = 3;
            this.pnlSeccionCrediticios.Controls.Add(this.lblTituloSeccionCred);
            this.pnlSeccionCrediticios.Controls.Add(this.pnlCredFormCard);
            this.pnlSeccionCrediticios.Controls.Add(this.pnlCredInfoCard);
            this.pnlSeccionCrediticios.Controls.Add(this.pnlCredNota);
            this.pnlSeccionCrediticios.Controls.Add(this.btnCredGuardar);
            this.pnlSeccionCrediticios.Controls.Add(this.btnCredLimpiar);
            // 
            // pnlSeccionMasInfo
            // 
            this.pnlSeccionMasInfo.Location = new System.Drawing.Point(0, 55);
            this.pnlSeccionMasInfo.Size = new System.Drawing.Size(1097, 577);
            this.pnlSeccionMasInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSeccionMasInfo.Visible = false;
            this.pnlSeccionMasInfo.Name = "pnlSeccionMasInfo";
            this.pnlSeccionMasInfo.TabIndex = 4;
            this.pnlSeccionMasInfo.Controls.Add(this.pnlSubGarante);
            this.pnlSeccionMasInfo.Controls.Add(this.pnlSubFamiliares);
            this.pnlSeccionMasInfo.Controls.Add(this.pnlSubLaboral);
            this.pnlSeccionMasInfo.Controls.Add(this.pnlMasInfoSubTabs);
            // 
            // pnlAccionesCrud
            // 
            this.pnlAccionesCrud.Location = new System.Drawing.Point(0, 632);
            this.pnlAccionesCrud.Size = new System.Drawing.Size(1097, 60);
            this.pnlAccionesCrud.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAccionesCrud.Name = "pnlAccionesCrud";
            this.pnlAccionesCrud.TabIndex = 5;
            this.pnlAccionesCrud.Controls.Add(this.btnGuardar);
            this.pnlAccionesCrud.Controls.Add(this.btnModificar);
            this.pnlAccionesCrud.Controls.Add(this.btnNuevo);
            this.pnlAccionesCrud.Controls.Add(this.btnLimpiar);
            this.pnlAccionesCrud.Controls.Add(this.btnCancelar);
            // 
            // pnlSubTabs
            // 
            this.pnlSubTabs.Location = new System.Drawing.Point(0, 0);
            this.pnlSubTabs.Size = new System.Drawing.Size(1097, 55);
            this.pnlSubTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSubTabs.Name = "pnlSubTabs";
            this.pnlSubTabs.TabIndex = 6;
            this.pnlSubTabs.Controls.Add(this.btnSubDatosGenerales);
            this.pnlSubTabs.Controls.Add(this.btnSubDireccion);
            this.pnlSubTabs.Controls.Add(this.btnSubTelefonos);
            this.pnlSubTabs.Controls.Add(this.btnSubCrediticios);
            this.pnlSubTabs.Controls.Add(this.btnSubMasInfo);
            // 
            // btnSubDatosGenerales
            // 
            this.btnSubDatosGenerales.BorderRadius = 6;
            this.btnSubDatosGenerales.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubDatosGenerales.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnSubDatosGenerales.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSubDatosGenerales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSubDatosGenerales.Location = new System.Drawing.Point(14, 8);
            this.btnSubDatosGenerales.Size = new System.Drawing.Size(205, 40);
            this.btnSubDatosGenerales.Text = "Datos Generales";
            this.btnSubDatosGenerales.Name = "btnSubDatosGenerales";
            this.btnSubDatosGenerales.TabIndex = 0;
            // 
            // btnSubDireccion
            // 
            this.btnSubDireccion.BorderRadius = 6;
            this.btnSubDireccion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubDireccion.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnSubDireccion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSubDireccion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSubDireccion.Location = new System.Drawing.Point(229, 8);
            this.btnSubDireccion.Size = new System.Drawing.Size(205, 40);
            this.btnSubDireccion.Text = "Dirección";
            this.btnSubDireccion.Name = "btnSubDireccion";
            this.btnSubDireccion.TabIndex = 1;
            // 
            // btnSubTelefonos
            // 
            this.btnSubTelefonos.BorderRadius = 6;
            this.btnSubTelefonos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubTelefonos.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnSubTelefonos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSubTelefonos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSubTelefonos.Location = new System.Drawing.Point(444, 8);
            this.btnSubTelefonos.Size = new System.Drawing.Size(205, 40);
            this.btnSubTelefonos.Text = "Teléfonos";
            this.btnSubTelefonos.Name = "btnSubTelefonos";
            this.btnSubTelefonos.TabIndex = 2;
            // 
            // btnSubCrediticios
            // 
            this.btnSubCrediticios.BorderRadius = 6;
            this.btnSubCrediticios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubCrediticios.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnSubCrediticios.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSubCrediticios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSubCrediticios.Location = new System.Drawing.Point(659, 8);
            this.btnSubCrediticios.Size = new System.Drawing.Size(205, 40);
            this.btnSubCrediticios.Text = "Datos Crediticios";
            this.btnSubCrediticios.Name = "btnSubCrediticios";
            this.btnSubCrediticios.TabIndex = 3;
            // 
            // btnSubMasInfo
            // 
            this.btnSubMasInfo.BorderRadius = 6;
            this.btnSubMasInfo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubMasInfo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnSubMasInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSubMasInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSubMasInfo.Location = new System.Drawing.Point(874, 8);
            this.btnSubMasInfo.Size = new System.Drawing.Size(205, 40);
            this.btnSubMasInfo.Text = "Más Información";
            this.btnSubMasInfo.Name = "btnSubMasInfo";
            this.btnSubMasInfo.TabIndex = 4;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BorderRadius = 8;
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnGuardar.Location = new System.Drawing.Point(18, 9);
            this.btnGuardar.Size = new System.Drawing.Size(190, 42);
            this.btnGuardar.Text = "💾  Guardar";
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.TabIndex = 0;
            // 
            // btnModificar
            // 
            this.btnModificar.BorderRadius = 8;
            this.btnModificar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnModificar.BorderThickness = 1;
            this.btnModificar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModificar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnModificar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnModificar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnModificar.Location = new System.Drawing.Point(218, 9);
            this.btnModificar.Size = new System.Drawing.Size(190, 42);
            this.btnModificar.Text = "✎  Modificar";
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.TabIndex = 1;
            // 
            // btnNuevo
            // 
            this.btnNuevo.BorderRadius = 8;
            this.btnNuevo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnNuevo.BorderThickness = 1;
            this.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNuevo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNuevo.Location = new System.Drawing.Point(418, 9);
            this.btnNuevo.Size = new System.Drawing.Size(190, 42);
            this.btnNuevo.Text = "+  Nuevo";
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.TabIndex = 2;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BorderRadius = 8;
            this.btnLimpiar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnLimpiar.BorderThickness = 1;
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnLimpiar.Location = new System.Drawing.Point(618, 9);
            this.btnLimpiar.Size = new System.Drawing.Size(190, 42);
            this.btnLimpiar.Text = "⌫  Limpiar";
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.TabIndex = 3;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BorderRadius = 8;
            this.btnCancelar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnCancelar.BorderThickness = 1;
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnCancelar.Location = new System.Drawing.Point(818, 9);
            this.btnCancelar.Size = new System.Drawing.Size(190, 42);
            this.btnCancelar.Text = "✕  Cancelar";
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.TabIndex = 4;
            // 
            // lblTipoDoc
            // 
            this.lblTipoDoc.AutoSize = true;
            this.lblTipoDoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTipoDoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTipoDoc.Location = new System.Drawing.Point(34, 36);
            this.lblTipoDoc.Text = "Tipo de Documento: *";
            this.lblTipoDoc.Name = "lblTipoDoc";
            this.lblTipoDoc.TabIndex = 0;
            // 
            // lblNumDoc
            // 
            this.lblNumDoc.AutoSize = true;
            this.lblNumDoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNumDoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNumDoc.Location = new System.Drawing.Point(34, 92);
            this.lblNumDoc.Text = "Número de Documento: *";
            this.lblNumDoc.Name = "lblNumDoc";
            this.lblNumDoc.TabIndex = 1;
            // 
            // lblNombres
            // 
            this.lblNombres.AutoSize = true;
            this.lblNombres.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNombres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNombres.Location = new System.Drawing.Point(34, 148);
            this.lblNombres.Text = "Nombres: *";
            this.lblNombres.Name = "lblNombres";
            this.lblNombres.TabIndex = 2;
            // 
            // lblApellidos
            // 
            this.lblApellidos.AutoSize = true;
            this.lblApellidos.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblApellidos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblApellidos.Location = new System.Drawing.Point(34, 204);
            this.lblApellidos.Text = "Apellidos: *";
            this.lblApellidos.Name = "lblApellidos";
            this.lblApellidos.TabIndex = 3;
            // 
            // lblNacionalidad
            // 
            this.lblNacionalidad.AutoSize = true;
            this.lblNacionalidad.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNacionalidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNacionalidad.Location = new System.Drawing.Point(34, 260);
            this.lblNacionalidad.Text = "Nacionalidad: *";
            this.lblNacionalidad.Name = "lblNacionalidad";
            this.lblNacionalidad.TabIndex = 4;
            // 
            // lblFechaNac
            // 
            this.lblFechaNac.AutoSize = true;
            this.lblFechaNac.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFechaNac.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblFechaNac.Location = new System.Drawing.Point(34, 316);
            this.lblFechaNac.Text = "Fecha de Nacimiento: *";
            this.lblFechaNac.Name = "lblFechaNac";
            this.lblFechaNac.TabIndex = 5;
            // 
            // lblEstadoCivil
            // 
            this.lblEstadoCivil.AutoSize = true;
            this.lblEstadoCivil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoCivil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblEstadoCivil.Location = new System.Drawing.Point(34, 372);
            this.lblEstadoCivil.Text = "Estado Civil: *";
            this.lblEstadoCivil.Name = "lblEstadoCivil";
            this.lblEstadoCivil.TabIndex = 6;
            // 
            // lblCorreo
            // 
            this.lblCorreo.AutoSize = true;
            this.lblCorreo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCorreo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblCorreo.Location = new System.Drawing.Point(34, 428);
            this.lblCorreo.Text = "Correo Electrónico:";
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.TabIndex = 7;
            // 
            // cmbTipoDocumento
            // 
            this.cmbTipoDocumento.BackColor = System.Drawing.Color.Transparent;
            this.cmbTipoDocumento.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbTipoDocumento.BorderRadius = 6;
            this.cmbTipoDocumento.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbTipoDocumento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoDocumento.FocusedColor = System.Drawing.Color.Empty;
            this.cmbTipoDocumento.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbTipoDocumento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbTipoDocumento.ItemHeight = 30;
            this.cmbTipoDocumento.Location = new System.Drawing.Point(270, 28);
            this.cmbTipoDocumento.Size = new System.Drawing.Size(300, 36);
            this.cmbTipoDocumento.Name = "cmbTipoDocumento";
            this.cmbTipoDocumento.TabIndex = 8;
            // 
            // lblDocOk
            // 
            this.lblDocOk.AutoSize = false;
            this.lblDocOk.Font = new System.Drawing.Font("Segoe UI Symbol", 12F, System.Drawing.FontStyle.Bold);
            this.lblDocOk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblDocOk.Location = new System.Drawing.Point(538, 92);
            this.lblDocOk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblDocOk.Size = new System.Drawing.Size(26, 28);
            this.lblDocOk.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDocOk.Text = "✔";
            this.lblDocOk.Visible = false;
            this.lblDocOk.Name = "lblDocOk";
            this.lblDocOk.TabIndex = 9;
            // 
            // txtNumeroDocumento
            // 
            this.txtNumeroDocumento.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtNumeroDocumento.BorderRadius = 6;
            this.txtNumeroDocumento.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNumeroDocumento.DefaultText = "";
            this.txtNumeroDocumento.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNumeroDocumento.Location = new System.Drawing.Point(270, 84);
            this.txtNumeroDocumento.PlaceholderText = "000-0000000-0";
            this.txtNumeroDocumento.SelectedText = "";
            this.txtNumeroDocumento.Size = new System.Drawing.Size(300, 44);
            this.txtNumeroDocumento.Name = "txtNumeroDocumento";
            this.txtNumeroDocumento.TabIndex = 10;
            // 
            // txtNombres
            // 
            this.txtNombres.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtNombres.BorderRadius = 6;
            this.txtNombres.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNombres.DefaultText = "";
            this.txtNombres.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombres.Location = new System.Drawing.Point(270, 140);
            this.txtNombres.PlaceholderText = "Ingrese los nombres";
            this.txtNombres.SelectedText = "";
            this.txtNombres.Size = new System.Drawing.Size(300, 44);
            this.txtNombres.Name = "txtNombres";
            this.txtNombres.TabIndex = 11;
            // 
            // txtApellidos
            // 
            this.txtApellidos.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtApellidos.BorderRadius = 6;
            this.txtApellidos.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtApellidos.DefaultText = "";
            this.txtApellidos.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtApellidos.Location = new System.Drawing.Point(270, 196);
            this.txtApellidos.PlaceholderText = "Ingrese los apellidos";
            this.txtApellidos.SelectedText = "";
            this.txtApellidos.Size = new System.Drawing.Size(300, 44);
            this.txtApellidos.Name = "txtApellidos";
            this.txtApellidos.TabIndex = 12;
            // 
            // cmbNacionalidad
            // 
            this.cmbNacionalidad.BackColor = System.Drawing.Color.Transparent;
            this.cmbNacionalidad.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbNacionalidad.BorderRadius = 6;
            this.cmbNacionalidad.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbNacionalidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNacionalidad.FocusedColor = System.Drawing.Color.Empty;
            this.cmbNacionalidad.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbNacionalidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbNacionalidad.ItemHeight = 30;
            this.cmbNacionalidad.Location = new System.Drawing.Point(270, 252);
            this.cmbNacionalidad.Size = new System.Drawing.Size(300, 36);
            this.cmbNacionalidad.Name = "cmbNacionalidad";
            this.cmbNacionalidad.TabIndex = 13;
            // 
            // dtpFechaNacimiento
            // 
            this.dtpFechaNacimiento.BorderRadius = 6;
            this.dtpFechaNacimiento.Checked = true;
            this.dtpFechaNacimiento.CustomFormat = "dd/MM/yyyy";
            this.dtpFechaNacimiento.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dtpFechaNacimiento.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFechaNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFechaNacimiento.Location = new System.Drawing.Point(270, 308);
            this.dtpFechaNacimiento.ShowCheckBox = true;
            this.dtpFechaNacimiento.Size = new System.Drawing.Size(300, 40);
            this.dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            this.dtpFechaNacimiento.TabIndex = 14;
            // 
            // cmbEstadoCivil
            // 
            this.cmbEstadoCivil.BackColor = System.Drawing.Color.Transparent;
            this.cmbEstadoCivil.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbEstadoCivil.BorderRadius = 6;
            this.cmbEstadoCivil.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbEstadoCivil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstadoCivil.FocusedColor = System.Drawing.Color.Empty;
            this.cmbEstadoCivil.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbEstadoCivil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbEstadoCivil.ItemHeight = 30;
            this.cmbEstadoCivil.Location = new System.Drawing.Point(270, 364);
            this.cmbEstadoCivil.Size = new System.Drawing.Size(300, 36);
            this.cmbEstadoCivil.Name = "cmbEstadoCivil";
            this.cmbEstadoCivil.TabIndex = 15;
            // 
            // txtCorreo
            // 
            this.txtCorreo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtCorreo.BorderRadius = 6;
            this.txtCorreo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCorreo.DefaultText = "";
            this.txtCorreo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCorreo.Location = new System.Drawing.Point(270, 420);
            this.txtCorreo.PlaceholderText = "correo@ejemplo.com";
            this.txtCorreo.SelectedText = "";
            this.txtCorreo.Size = new System.Drawing.Size(300, 44);
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.TabIndex = 16;
            // 
            // lblGarante
            // 
            this.lblGarante.AutoSize = true;
            this.lblGarante.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblGarante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblGarante.Location = new System.Drawing.Point(640, 28);
            this.lblGarante.Text = "🤝  Garante";
            this.lblGarante.Name = "lblGarante";
            this.lblGarante.TabIndex = 17;
            // 
            // lblDocGaranteDG
            // 
            this.lblDocGaranteDG.AutoSize = true;
            this.lblDocGaranteDG.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDocGaranteDG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDocGaranteDG.Location = new System.Drawing.Point(640, 72);
            this.lblDocGaranteDG.Text = "Documento del Garante:";
            this.lblDocGaranteDG.Name = "lblDocGaranteDG";
            this.lblDocGaranteDG.TabIndex = 18;
            // 
            // txtDocGarante
            // 
            this.txtDocGarante.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtDocGarante.BorderRadius = 6;
            this.txtDocGarante.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDocGarante.DefaultText = "";
            this.txtDocGarante.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDocGarante.Location = new System.Drawing.Point(640, 100);
            this.txtDocGarante.PlaceholderText = "000-0000000-0";
            this.txtDocGarante.SelectedText = "";
            this.txtDocGarante.Size = new System.Drawing.Size(300, 44);
            this.txtDocGarante.Name = "txtDocGarante";
            this.txtDocGarante.TabIndex = 19;
            // 
            // btnBuscarGaranteDG
            // 
            this.btnBuscarGaranteDG.BorderRadius = 8;
            this.btnBuscarGaranteDG.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscarGaranteDG.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnBuscarGaranteDG.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnBuscarGaranteDG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnBuscarGaranteDG.Location = new System.Drawing.Point(950, 100);
            this.btnBuscarGaranteDG.Size = new System.Drawing.Size(60, 44);
            this.btnBuscarGaranteDG.Text = "🔍";
            this.btnBuscarGaranteDG.Name = "btnBuscarGaranteDG";
            this.btnBuscarGaranteDG.TabIndex = 20;
            // 
            // pnlGaranteEncontrado
            // 
            this.pnlGaranteEncontrado.BackColor = System.Drawing.Color.Transparent;
            this.pnlGaranteEncontrado.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(243)))), ((int)(((byte)(208)))));
            this.pnlGaranteEncontrado.BorderThickness = 1;
            this.pnlGaranteEncontrado.BorderRadius = 8;
            this.pnlGaranteEncontrado.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.pnlGaranteEncontrado.Location = new System.Drawing.Point(640, 160);
            this.pnlGaranteEncontrado.Size = new System.Drawing.Size(420, 86);
            this.pnlGaranteEncontrado.Visible = false;
            this.pnlGaranteEncontrado.Name = "pnlGaranteEncontrado";
            this.pnlGaranteEncontrado.TabIndex = 21;
            this.pnlGaranteEncontrado.Controls.Add(this.lblGaranteTitulo);
            this.pnlGaranteEncontrado.Controls.Add(this.lblGaranteNombre);
            this.pnlGaranteEncontrado.Controls.Add(this.btnVerGarante);
            // 
            // lblGaranteTitulo
            // 
            this.lblGaranteTitulo.AutoSize = true;
            this.lblGaranteTitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGaranteTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblGaranteTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblGaranteTitulo.Text = "✔  Garante encontrado";
            this.lblGaranteTitulo.Name = "lblGaranteTitulo";
            this.lblGaranteTitulo.TabIndex = 0;
            // 
            // lblGaranteNombre
            // 
            this.lblGaranteNombre.AutoSize = true;
            this.lblGaranteNombre.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblGaranteNombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblGaranteNombre.Location = new System.Drawing.Point(14, 44);
            this.lblGaranteNombre.Text = "";
            this.lblGaranteNombre.Name = "lblGaranteNombre";
            this.lblGaranteNombre.TabIndex = 1;
            // 
            // btnVerGarante
            // 
            this.btnVerGarante.BorderRadius = 8;
            this.btnVerGarante.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerGarante.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnVerGarante.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnVerGarante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnVerGarante.Location = new System.Drawing.Point(296, 24);
            this.btnVerGarante.Size = new System.Drawing.Size(106, 38);
            this.btnVerGarante.Text = "Ver Datos";
            this.btnVerGarante.Name = "btnVerGarante";
            this.btnVerGarante.TabIndex = 2;
            // 
            // lblEstadoClienteDG
            // 
            this.lblEstadoClienteDG.AutoSize = true;
            this.lblEstadoClienteDG.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoClienteDG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblEstadoClienteDG.Location = new System.Drawing.Point(640, 270);
            this.lblEstadoClienteDG.Text = "Estado del Cliente:";
            this.lblEstadoClienteDG.Name = "lblEstadoClienteDG";
            this.lblEstadoClienteDG.TabIndex = 22;
            // 
            // swEstadoClienteDG
            // 
            this.swEstadoClienteDG.Checked = true;
            this.swEstadoClienteDG.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.swEstadoClienteDG.Location = new System.Drawing.Point(640, 302);
            this.swEstadoClienteDG.Size = new System.Drawing.Size(58, 30);
            this.swEstadoClienteDG.Name = "swEstadoClienteDG";
            this.swEstadoClienteDG.TabIndex = 23;
            // 
            // lblEstadoTextoDG
            // 
            this.lblEstadoTextoDG.AutoSize = true;
            this.lblEstadoTextoDG.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoTextoDG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblEstadoTextoDG.Location = new System.Drawing.Point(712, 304);
            this.lblEstadoTextoDG.Text = "Activo";
            this.lblEstadoTextoDG.Name = "lblEstadoTextoDG";
            this.lblEstadoTextoDG.TabIndex = 24;
            // 
            // lblLimiteCreditoDG
            // 
            this.lblLimiteCreditoDG.AutoSize = true;
            this.lblLimiteCreditoDG.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLimiteCreditoDG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblLimiteCreditoDG.Location = new System.Drawing.Point(640, 352);
            this.lblLimiteCreditoDG.Text = "Límite de Crédito:";
            this.lblLimiteCreditoDG.Name = "lblLimiteCreditoDG";
            this.lblLimiteCreditoDG.TabIndex = 25;
            // 
            // lblPrefijoRDDG
            // 
            this.lblPrefijoRDDG.AutoSize = false;
            this.lblPrefijoRDDG.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPrefijoRDDG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPrefijoRDDG.Location = new System.Drawing.Point(640, 380);
            this.lblPrefijoRDDG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblPrefijoRDDG.Size = new System.Drawing.Size(60, 44);
            this.lblPrefijoRDDG.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPrefijoRDDG.Text = "RD$";
            this.lblPrefijoRDDG.Name = "lblPrefijoRDDG";
            this.lblPrefijoRDDG.TabIndex = 26;
            // 
            // txtLimiteCreditoDG
            // 
            this.txtLimiteCreditoDG.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtLimiteCreditoDG.BorderRadius = 6;
            this.txtLimiteCreditoDG.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLimiteCreditoDG.DefaultText = "";
            this.txtLimiteCreditoDG.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLimiteCreditoDG.Location = new System.Drawing.Point(700, 380);
            this.txtLimiteCreditoDG.PlaceholderText = "0.00";
            this.txtLimiteCreditoDG.SelectedText = "";
            this.txtLimiteCreditoDG.Size = new System.Drawing.Size(300, 44);
            this.txtLimiteCreditoDG.Name = "txtLimiteCreditoDG";
            this.txtLimiteCreditoDG.TabIndex = 27;
            // 
            // lblClasificacionDG
            // 
            this.lblClasificacionDG.AutoSize = true;
            this.lblClasificacionDG.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblClasificacionDG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblClasificacionDG.Location = new System.Drawing.Point(640, 438);
            this.lblClasificacionDG.Text = "Clasificación:";
            this.lblClasificacionDG.Name = "lblClasificacionDG";
            this.lblClasificacionDG.TabIndex = 28;
            // 
            // cmbClasificacionDG
            // 
            this.cmbClasificacionDG.BackColor = System.Drawing.Color.Transparent;
            this.cmbClasificacionDG.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbClasificacionDG.BorderRadius = 6;
            this.cmbClasificacionDG.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbClasificacionDG.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClasificacionDG.FocusedColor = System.Drawing.Color.Empty;
            this.cmbClasificacionDG.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbClasificacionDG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbClasificacionDG.ItemHeight = 30;
            this.cmbClasificacionDG.Location = new System.Drawing.Point(640, 466);
            this.cmbClasificacionDG.Size = new System.Drawing.Size(360, 36);
            this.cmbClasificacionDG.Name = "cmbClasificacionDG";
            this.cmbClasificacionDG.TabIndex = 29;
            // 
            // lblTituloSeccionDir
            // 
            this.lblTituloSeccionDir.AutoSize = true;
            this.lblTituloSeccionDir.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloSeccionDir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTituloSeccionDir.Location = new System.Drawing.Point(18, 12);
            this.lblTituloSeccionDir.Text = "📍  Dirección";
            this.lblTituloSeccionDir.Name = "lblTituloSeccionDir";
            this.lblTituloSeccionDir.TabIndex = 0;
            // 
            // pnlDirInputsCard
            // 
            this.pnlDirInputsCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlDirInputsCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pnlDirInputsCard.BorderThickness = 1;
            this.pnlDirInputsCard.BorderRadius = 10;
            this.pnlDirInputsCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlDirInputsCard.Location = new System.Drawing.Point(18, 55);
            this.pnlDirInputsCard.Size = new System.Drawing.Size(600, 440);
            this.pnlDirInputsCard.Name = "pnlDirInputsCard";
            this.pnlDirInputsCard.TabIndex = 1;
            this.pnlDirInputsCard.Controls.Add(this.lblDirProvincia);
            this.pnlDirInputsCard.Controls.Add(this.cmbProvincia);
            this.pnlDirInputsCard.Controls.Add(this.lblDirMunicipio);
            this.pnlDirInputsCard.Controls.Add(this.cmbMunicipio);
            this.pnlDirInputsCard.Controls.Add(this.lblDirSector);
            this.pnlDirInputsCard.Controls.Add(this.txtSector);
            this.pnlDirInputsCard.Controls.Add(this.lblDireccion);
            this.pnlDirInputsCard.Controls.Add(this.txtDireccion);
            this.pnlDirInputsCard.Controls.Add(this.lblReferenciaDir);
            this.pnlDirInputsCard.Controls.Add(this.txtReferenciaDireccion);
            // 
            // lblDirProvincia
            // 
            this.lblDirProvincia.AutoSize = true;
            this.lblDirProvincia.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDirProvincia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDirProvincia.Location = new System.Drawing.Point(18, 14);
            this.lblDirProvincia.Text = "Provincia";
            this.lblDirProvincia.Name = "lblDirProvincia";
            this.lblDirProvincia.TabIndex = 0;
            // 
            // cmbProvincia
            // 
            this.cmbProvincia.BackColor = System.Drawing.Color.Transparent;
            this.cmbProvincia.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbProvincia.BorderRadius = 6;
            this.cmbProvincia.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbProvincia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProvincia.FocusedColor = System.Drawing.Color.Empty;
            this.cmbProvincia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbProvincia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbProvincia.ItemHeight = 30;
            this.cmbProvincia.Location = new System.Drawing.Point(18, 42);
            this.cmbProvincia.Size = new System.Drawing.Size(564, 36);
            this.cmbProvincia.Name = "cmbProvincia";
            this.cmbProvincia.TabIndex = 1;
            // 
            // lblDirMunicipio
            // 
            this.lblDirMunicipio.AutoSize = true;
            this.lblDirMunicipio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDirMunicipio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDirMunicipio.Location = new System.Drawing.Point(18, 86);
            this.lblDirMunicipio.Text = "Municipio";
            this.lblDirMunicipio.Name = "lblDirMunicipio";
            this.lblDirMunicipio.TabIndex = 2;
            // 
            // cmbMunicipio
            // 
            this.cmbMunicipio.BackColor = System.Drawing.Color.Transparent;
            this.cmbMunicipio.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbMunicipio.BorderRadius = 6;
            this.cmbMunicipio.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbMunicipio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMunicipio.FocusedColor = System.Drawing.Color.Empty;
            this.cmbMunicipio.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMunicipio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbMunicipio.ItemHeight = 30;
            this.cmbMunicipio.Location = new System.Drawing.Point(18, 114);
            this.cmbMunicipio.Size = new System.Drawing.Size(564, 36);
            this.cmbMunicipio.Name = "cmbMunicipio";
            this.cmbMunicipio.TabIndex = 3;
            // 
            // lblDirSector
            // 
            this.lblDirSector.AutoSize = true;
            this.lblDirSector.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDirSector.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDirSector.Location = new System.Drawing.Point(18, 158);
            this.lblDirSector.Text = "Sector o barrio";
            this.lblDirSector.Name = "lblDirSector";
            this.lblDirSector.TabIndex = 4;
            // 
            // txtSector
            // 
            this.txtSector.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtSector.BorderRadius = 6;
            this.txtSector.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSector.DefaultText = "";
            this.txtSector.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSector.Location = new System.Drawing.Point(18, 186);
            this.txtSector.PlaceholderText = "Ej. Los Jardines";
            this.txtSector.SelectedText = "";
            this.txtSector.Size = new System.Drawing.Size(564, 44);
            this.txtSector.Name = "txtSector";
            this.txtSector.TabIndex = 5;
            // 
            // lblDireccion
            // 
            this.lblDireccion.AutoSize = true;
            this.lblDireccion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDireccion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDireccion.Location = new System.Drawing.Point(18, 240);
            this.lblDireccion.Text = "Calle y número";
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.TabIndex = 6;
            // 
            // txtDireccion
            // 
            this.txtDireccion.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtDireccion.BorderRadius = 6;
            this.txtDireccion.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDireccion.DefaultText = "";
            this.txtDireccion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDireccion.Location = new System.Drawing.Point(18, 268);
            this.txtDireccion.PlaceholderText = "Ej. Calle 5, Casa 12";
            this.txtDireccion.SelectedText = "";
            this.txtDireccion.Size = new System.Drawing.Size(564, 44);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.TabIndex = 7;
            // 
            // lblReferenciaDir
            // 
            this.lblReferenciaDir.AutoSize = true;
            this.lblReferenciaDir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblReferenciaDir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblReferenciaDir.Location = new System.Drawing.Point(18, 322);
            this.lblReferenciaDir.Text = "Referencia de ubicación";
            this.lblReferenciaDir.Name = "lblReferenciaDir";
            this.lblReferenciaDir.TabIndex = 8;
            // 
            // txtReferenciaDireccion
            // 
            this.txtReferenciaDireccion.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtReferenciaDireccion.BorderRadius = 6;
            this.txtReferenciaDireccion.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtReferenciaDireccion.DefaultText = "";
            this.txtReferenciaDireccion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtReferenciaDireccion.Location = new System.Drawing.Point(18, 350);
            this.txtReferenciaDireccion.Multiline = true;
            this.txtReferenciaDireccion.PlaceholderText = "Ej. Frente al supermercado";
            this.txtReferenciaDireccion.SelectedText = "";
            this.txtReferenciaDireccion.Size = new System.Drawing.Size(564, 80);
            this.txtReferenciaDireccion.Name = "txtReferenciaDireccion";
            this.txtReferenciaDireccion.TabIndex = 9;
            // 
            // pnlDirResumenCard
            // 
            this.pnlDirResumenCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlDirResumenCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.pnlDirResumenCard.BorderThickness = 1;
            this.pnlDirResumenCard.BorderRadius = 10;
            this.pnlDirResumenCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.pnlDirResumenCard.Location = new System.Drawing.Point(634, 55);
            this.pnlDirResumenCard.Size = new System.Drawing.Size(434, 270);
            this.pnlDirResumenCard.Name = "pnlDirResumenCard";
            this.pnlDirResumenCard.TabIndex = 2;
            this.pnlDirResumenCard.Controls.Add(this.lblTituloDirRegistrada);
            this.pnlDirResumenCard.Controls.Add(this.lblResDirProvincia);
            this.pnlDirResumenCard.Controls.Add(this.lblResDirMunicipio);
            this.pnlDirResumenCard.Controls.Add(this.lblResDirSector);
            this.pnlDirResumenCard.Controls.Add(this.lblResDirCalle);
            this.pnlDirResumenCard.Controls.Add(this.lblResDirReferencia);
            // 
            // lblTituloDirRegistrada
            // 
            this.lblTituloDirRegistrada.AutoSize = true;
            this.lblTituloDirRegistrada.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTituloDirRegistrada.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblTituloDirRegistrada.Location = new System.Drawing.Point(20, 18);
            this.lblTituloDirRegistrada.Text = "📍  Dirección registrada";
            this.lblTituloDirRegistrada.Name = "lblTituloDirRegistrada";
            this.lblTituloDirRegistrada.TabIndex = 0;
            // 
            // lblResDirProvincia
            // 
            this.lblResDirProvincia.AutoSize = true;
            this.lblResDirProvincia.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblResDirProvincia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblResDirProvincia.Location = new System.Drawing.Point(20, 64);
            this.lblResDirProvincia.Text = "Provincia:";
            this.lblResDirProvincia.Name = "lblResDirProvincia";
            this.lblResDirProvincia.TabIndex = 1;
            // 
            // lblResDirMunicipio
            // 
            this.lblResDirMunicipio.AutoSize = true;
            this.lblResDirMunicipio.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblResDirMunicipio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblResDirMunicipio.Location = new System.Drawing.Point(20, 104);
            this.lblResDirMunicipio.Text = "Municipio:";
            this.lblResDirMunicipio.Name = "lblResDirMunicipio";
            this.lblResDirMunicipio.TabIndex = 2;
            // 
            // lblResDirSector
            // 
            this.lblResDirSector.AutoSize = true;
            this.lblResDirSector.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblResDirSector.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblResDirSector.Location = new System.Drawing.Point(20, 144);
            this.lblResDirSector.Text = "Sector:";
            this.lblResDirSector.Name = "lblResDirSector";
            this.lblResDirSector.TabIndex = 3;
            // 
            // lblResDirCalle
            // 
            this.lblResDirCalle.AutoSize = true;
            this.lblResDirCalle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblResDirCalle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblResDirCalle.Location = new System.Drawing.Point(20, 184);
            this.lblResDirCalle.Text = "Calle:";
            this.lblResDirCalle.Name = "lblResDirCalle";
            this.lblResDirCalle.TabIndex = 4;
            // 
            // lblResDirReferencia
            // 
            this.lblResDirReferencia.AutoSize = true;
            this.lblResDirReferencia.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblResDirReferencia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblResDirReferencia.Location = new System.Drawing.Point(20, 224);
            this.lblResDirReferencia.Text = "Referencia:";
            this.lblResDirReferencia.Name = "lblResDirReferencia";
            this.lblResDirReferencia.TabIndex = 5;
            // 
            // btnDirGuardar
            // 
            this.btnDirGuardar.BorderRadius = 8;
            this.btnDirGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDirGuardar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnDirGuardar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDirGuardar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDirGuardar.Location = new System.Drawing.Point(640, 500);
            this.btnDirGuardar.Size = new System.Drawing.Size(200, 46);
            this.btnDirGuardar.Text = "💾  Guardar";
            this.btnDirGuardar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDirGuardar.Name = "btnDirGuardar";
            this.btnDirGuardar.TabIndex = 3;
            // 
            // btnDirLimpiar
            // 
            this.btnDirLimpiar.BorderRadius = 8;
            this.btnDirLimpiar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnDirLimpiar.BorderThickness = 1;
            this.btnDirLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDirLimpiar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnDirLimpiar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDirLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnDirLimpiar.Location = new System.Drawing.Point(856, 500);
            this.btnDirLimpiar.Size = new System.Drawing.Size(200, 46);
            this.btnDirLimpiar.Text = "⟳  Limpiar";
            this.btnDirLimpiar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDirLimpiar.Name = "btnDirLimpiar";
            this.btnDirLimpiar.TabIndex = 4;
            // 
            // lblTituloSeccionTel
            // 
            this.lblTituloSeccionTel.AutoSize = true;
            this.lblTituloSeccionTel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloSeccionTel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTituloSeccionTel.Location = new System.Drawing.Point(18, 12);
            this.lblTituloSeccionTel.Text = "📞  Teléfonos";
            this.lblTituloSeccionTel.Name = "lblTituloSeccionTel";
            this.lblTituloSeccionTel.TabIndex = 0;
            // 
            // pnlTelFormCard
            // 
            this.pnlTelFormCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlTelFormCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pnlTelFormCard.BorderThickness = 1;
            this.pnlTelFormCard.BorderRadius = 10;
            this.pnlTelFormCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTelFormCard.Location = new System.Drawing.Point(18, 55);
            this.pnlTelFormCard.Size = new System.Drawing.Size(776, 150);
            this.pnlTelFormCard.Name = "pnlTelFormCard";
            this.pnlTelFormCard.TabIndex = 1;
            this.pnlTelFormCard.Controls.Add(this.lblTipoTel);
            this.pnlTelFormCard.Controls.Add(this.cmbTipoTelefono);
            this.pnlTelFormCard.Controls.Add(this.lblNumTel);
            this.pnlTelFormCard.Controls.Add(this.txtNumeroTelefono);
            this.pnlTelFormCard.Controls.Add(this.chkTelefonoPrincipal);
            // 
            // lblTipoTel
            // 
            this.lblTipoTel.AutoSize = true;
            this.lblTipoTel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipoTel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTipoTel.Location = new System.Drawing.Point(18, 16);
            this.lblTipoTel.Text = "Tipo de teléfono";
            this.lblTipoTel.Name = "lblTipoTel";
            this.lblTipoTel.TabIndex = 0;
            // 
            // cmbTipoTelefono
            // 
            this.cmbTipoTelefono.BackColor = System.Drawing.Color.Transparent;
            this.cmbTipoTelefono.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbTipoTelefono.BorderRadius = 6;
            this.cmbTipoTelefono.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbTipoTelefono.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoTelefono.FocusedColor = System.Drawing.Color.Empty;
            this.cmbTipoTelefono.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbTipoTelefono.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbTipoTelefono.ItemHeight = 30;
            this.cmbTipoTelefono.Location = new System.Drawing.Point(18, 44);
            this.cmbTipoTelefono.Size = new System.Drawing.Size(303, 36);
            this.cmbTipoTelefono.Name = "cmbTipoTelefono";
            this.cmbTipoTelefono.TabIndex = 1;
            // 
            // lblNumTel
            // 
            this.lblNumTel.AutoSize = true;
            this.lblNumTel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNumTel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNumTel.Location = new System.Drawing.Point(340, 16);
            this.lblNumTel.Text = "Número";
            this.lblNumTel.Name = "lblNumTel";
            this.lblNumTel.TabIndex = 2;
            // 
            // txtNumeroTelefono
            // 
            this.txtNumeroTelefono.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtNumeroTelefono.BorderRadius = 6;
            this.txtNumeroTelefono.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNumeroTelefono.DefaultText = "";
            this.txtNumeroTelefono.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNumeroTelefono.Location = new System.Drawing.Point(340, 44);
            this.txtNumeroTelefono.PlaceholderText = "809-555-1234";
            this.txtNumeroTelefono.SelectedText = "";
            this.txtNumeroTelefono.Size = new System.Drawing.Size(414, 44);
            this.txtNumeroTelefono.Name = "txtNumeroTelefono";
            this.txtNumeroTelefono.TabIndex = 3;
            // 
            // chkTelefonoPrincipal
            // 
            this.chkTelefonoPrincipal.AutoSize = true;
            this.chkTelefonoPrincipal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkTelefonoPrincipal.Location = new System.Drawing.Point(18, 104);
            this.chkTelefonoPrincipal.Text = "Teléfono principal";
            this.chkTelefonoPrincipal.Name = "chkTelefonoPrincipal";
            this.chkTelefonoPrincipal.TabIndex = 4;
            // 
            // btnAgregarTelefono
            // 
            this.btnAgregarTelefono.BorderRadius = 8;
            this.btnAgregarTelefono.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarTelefono.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnAgregarTelefono.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAgregarTelefono.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAgregarTelefono.Location = new System.Drawing.Point(810, 55);
            this.btnAgregarTelefono.Size = new System.Drawing.Size(256, 44);
            this.btnAgregarTelefono.Text = "+  Agregar";
            this.btnAgregarTelefono.Name = "btnAgregarTelefono";
            this.btnAgregarTelefono.TabIndex = 2;
            // 
            // btnModificarTelefono
            // 
            this.btnModificarTelefono.BorderRadius = 8;
            this.btnModificarTelefono.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnModificarTelefono.BorderThickness = 1;
            this.btnModificarTelefono.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModificarTelefono.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnModificarTelefono.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnModificarTelefono.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnModificarTelefono.Location = new System.Drawing.Point(810, 106);
            this.btnModificarTelefono.Size = new System.Drawing.Size(256, 44);
            this.btnModificarTelefono.Text = "✎  Modificar";
            this.btnModificarTelefono.Name = "btnModificarTelefono";
            this.btnModificarTelefono.TabIndex = 3;
            // 
            // btnQuitarTelefono
            // 
            this.btnQuitarTelefono.BorderRadius = 8;
            this.btnQuitarTelefono.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(202)))), ((int)(((byte)(202)))));
            this.btnQuitarTelefono.BorderThickness = 1;
            this.btnQuitarTelefono.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuitarTelefono.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnQuitarTelefono.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQuitarTelefono.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnQuitarTelefono.Location = new System.Drawing.Point(810, 157);
            this.btnQuitarTelefono.Size = new System.Drawing.Size(256, 44);
            this.btnQuitarTelefono.Text = "🗑  Eliminar";
            this.btnQuitarTelefono.Name = "btnQuitarTelefono";
            this.btnQuitarTelefono.TabIndex = 4;
            // 
            // lblListaTelefonos
            // 
            this.lblListaTelefonos.AutoSize = true;
            this.lblListaTelefonos.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblListaTelefonos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblListaTelefonos.Location = new System.Drawing.Point(18, 225);
            this.lblListaTelefonos.Text = "Lista de teléfonos";
            this.lblListaTelefonos.Name = "lblListaTelefonos";
            this.lblListaTelefonos.TabIndex = 5;
            // 
            // dgvTelefonos
            // 
            this.dgvTelefonos.AllowUserToAddRows = false;
            this.dgvTelefonos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTelefonos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvTelefonos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTelefonos.ColumnHeadersHeight = 36;
            this.dgvTelefonos.Location = new System.Drawing.Point(18, 262);
            this.dgvTelefonos.MultiSelect = false;
            this.dgvTelefonos.ReadOnly = true;
            this.dgvTelefonos.RowHeadersVisible = false;
            this.dgvTelefonos.RowHeadersWidth = 62;
            this.dgvTelefonos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTelefonos.Size = new System.Drawing.Size(1048, 290);
            this.dgvTelefonos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom)));
            this.dgvTelefonos.Name = "dgvTelefonos";
            this.dgvTelefonos.TabIndex = 6;
            // 
            // lblTituloSeccionCred
            // 
            this.lblTituloSeccionCred.AutoSize = true;
            this.lblTituloSeccionCred.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloSeccionCred.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTituloSeccionCred.Location = new System.Drawing.Point(18, 12);
            this.lblTituloSeccionCred.Text = "🗄  Datos crediticios";
            this.lblTituloSeccionCred.Name = "lblTituloSeccionCred";
            this.lblTituloSeccionCred.TabIndex = 0;
            // 
            // pnlCredFormCard
            // 
            this.pnlCredFormCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlCredFormCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pnlCredFormCard.BorderThickness = 1;
            this.pnlCredFormCard.BorderRadius = 10;
            this.pnlCredFormCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCredFormCard.Location = new System.Drawing.Point(18, 55);
            this.pnlCredFormCard.Size = new System.Drawing.Size(546, 300);
            this.pnlCredFormCard.Name = "pnlCredFormCard";
            this.pnlCredFormCard.TabIndex = 1;
            this.pnlCredFormCard.Controls.Add(this.lblLimiteCredito);
            this.pnlCredFormCard.Controls.Add(this.lblPrefijoRD);
            this.pnlCredFormCard.Controls.Add(this.txtLimiteCredito);
            this.pnlCredFormCard.Controls.Add(this.lblClasificacion);
            this.pnlCredFormCard.Controls.Add(this.cmbClasificacion);
            this.pnlCredFormCard.Controls.Add(this.lblEstadoCliente);
            this.pnlCredFormCard.Controls.Add(this.swEstadoCliente);
            this.pnlCredFormCard.Controls.Add(this.lblEstadoTexto);
            // 
            // lblLimiteCredito
            // 
            this.lblLimiteCredito.AutoSize = true;
            this.lblLimiteCredito.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLimiteCredito.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblLimiteCredito.Location = new System.Drawing.Point(20, 16);
            this.lblLimiteCredito.Text = "Límite de crédito";
            this.lblLimiteCredito.Name = "lblLimiteCredito";
            this.lblLimiteCredito.TabIndex = 0;
            // 
            // lblPrefijoRD
            // 
            this.lblPrefijoRD.AutoSize = false;
            this.lblPrefijoRD.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPrefijoRD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPrefijoRD.Location = new System.Drawing.Point(20, 46);
            this.lblPrefijoRD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblPrefijoRD.Size = new System.Drawing.Size(60, 44);
            this.lblPrefijoRD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPrefijoRD.Text = "RD$";
            this.lblPrefijoRD.Name = "lblPrefijoRD";
            this.lblPrefijoRD.TabIndex = 1;
            // 
            // txtLimiteCredito
            // 
            this.txtLimiteCredito.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtLimiteCredito.BorderRadius = 6;
            this.txtLimiteCredito.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLimiteCredito.DefaultText = "";
            this.txtLimiteCredito.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLimiteCredito.Location = new System.Drawing.Point(83, 46);
            this.txtLimiteCredito.PlaceholderText = "50,000.00";
            this.txtLimiteCredito.SelectedText = "";
            this.txtLimiteCredito.Size = new System.Drawing.Size(441, 44);
            this.txtLimiteCredito.Name = "txtLimiteCredito";
            this.txtLimiteCredito.TabIndex = 2;
            // 
            // lblClasificacion
            // 
            this.lblClasificacion.AutoSize = true;
            this.lblClasificacion.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblClasificacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblClasificacion.Location = new System.Drawing.Point(20, 106);
            this.lblClasificacion.Text = "Clasificación crediticia";
            this.lblClasificacion.Name = "lblClasificacion";
            this.lblClasificacion.TabIndex = 3;
            // 
            // cmbClasificacion
            // 
            this.cmbClasificacion.BackColor = System.Drawing.Color.Transparent;
            this.cmbClasificacion.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbClasificacion.BorderRadius = 6;
            this.cmbClasificacion.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbClasificacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClasificacion.FocusedColor = System.Drawing.Color.Empty;
            this.cmbClasificacion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbClasificacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbClasificacion.ItemHeight = 30;
            this.cmbClasificacion.Location = new System.Drawing.Point(20, 134);
            this.cmbClasificacion.Size = new System.Drawing.Size(504, 36);
            this.cmbClasificacion.Name = "cmbClasificacion";
            this.cmbClasificacion.TabIndex = 4;
            // 
            // lblEstadoCliente
            // 
            this.lblEstadoCliente.AutoSize = true;
            this.lblEstadoCliente.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblEstadoCliente.Location = new System.Drawing.Point(20, 194);
            this.lblEstadoCliente.Text = "Estado del cliente";
            this.lblEstadoCliente.Name = "lblEstadoCliente";
            this.lblEstadoCliente.TabIndex = 5;
            // 
            // swEstadoCliente
            // 
            this.swEstadoCliente.Checked = true;
            this.swEstadoCliente.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.swEstadoCliente.Location = new System.Drawing.Point(20, 226);
            this.swEstadoCliente.Size = new System.Drawing.Size(58, 30);
            this.swEstadoCliente.Name = "swEstadoCliente";
            this.swEstadoCliente.TabIndex = 6;
            // 
            // lblEstadoTexto
            // 
            this.lblEstadoTexto.AutoSize = true;
            this.lblEstadoTexto.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoTexto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblEstadoTexto.Location = new System.Drawing.Point(90, 228);
            this.lblEstadoTexto.Text = "Activo";
            this.lblEstadoTexto.Name = "lblEstadoTexto";
            this.lblEstadoTexto.TabIndex = 7;
            // 
            // pnlCredInfoCard
            // 
            this.pnlCredInfoCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlCredInfoCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.pnlCredInfoCard.BorderThickness = 1;
            this.pnlCredInfoCard.BorderRadius = 10;
            this.pnlCredInfoCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.pnlCredInfoCard.Location = new System.Drawing.Point(580, 55);
            this.pnlCredInfoCard.Size = new System.Drawing.Size(486, 300);
            this.pnlCredInfoCard.Name = "pnlCredInfoCard";
            this.pnlCredInfoCard.TabIndex = 2;
            this.pnlCredInfoCard.Controls.Add(this.lblTituloInfoCliente);
            this.pnlCredInfoCard.Controls.Add(this.lblInfoLimite);
            this.pnlCredInfoCard.Controls.Add(this.lblInfoClasificacion);
            this.pnlCredInfoCard.Controls.Add(this.lblInfoEstado);
            this.pnlCredInfoCard.Controls.Add(this.lblInfoFechaCreacion);
            this.pnlCredInfoCard.Controls.Add(this.lblInfoUltimaMod);
            // 
            // lblTituloInfoCliente
            // 
            this.lblTituloInfoCliente.AutoSize = true;
            this.lblTituloInfoCliente.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTituloInfoCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblTituloInfoCliente.Location = new System.Drawing.Point(20, 18);
            this.lblTituloInfoCliente.Text = "💳  Información del cliente";
            this.lblTituloInfoCliente.Name = "lblTituloInfoCliente";
            this.lblTituloInfoCliente.TabIndex = 0;
            // 
            // lblInfoLimite
            // 
            this.lblInfoLimite.AutoSize = true;
            this.lblInfoLimite.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfoLimite.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblInfoLimite.Location = new System.Drawing.Point(20, 70);
            this.lblInfoLimite.Text = "Límite de crédito:";
            this.lblInfoLimite.Name = "lblInfoLimite";
            this.lblInfoLimite.TabIndex = 1;
            // 
            // lblInfoClasificacion
            // 
            this.lblInfoClasificacion.AutoSize = true;
            this.lblInfoClasificacion.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfoClasificacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblInfoClasificacion.Location = new System.Drawing.Point(20, 115);
            this.lblInfoClasificacion.Text = "Clasificación:";
            this.lblInfoClasificacion.Name = "lblInfoClasificacion";
            this.lblInfoClasificacion.TabIndex = 2;
            // 
            // lblInfoEstado
            // 
            this.lblInfoEstado.AutoSize = true;
            this.lblInfoEstado.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfoEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblInfoEstado.Location = new System.Drawing.Point(20, 160);
            this.lblInfoEstado.Text = "Estado:";
            this.lblInfoEstado.Name = "lblInfoEstado";
            this.lblInfoEstado.TabIndex = 3;
            // 
            // lblInfoFechaCreacion
            // 
            this.lblInfoFechaCreacion.AutoSize = true;
            this.lblInfoFechaCreacion.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfoFechaCreacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblInfoFechaCreacion.Location = new System.Drawing.Point(20, 205);
            this.lblInfoFechaCreacion.Text = "Fecha de creación:";
            this.lblInfoFechaCreacion.Name = "lblInfoFechaCreacion";
            this.lblInfoFechaCreacion.TabIndex = 4;
            // 
            // lblInfoUltimaMod
            // 
            this.lblInfoUltimaMod.AutoSize = true;
            this.lblInfoUltimaMod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfoUltimaMod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblInfoUltimaMod.Location = new System.Drawing.Point(20, 250);
            this.lblInfoUltimaMod.Text = "Última modificación:";
            this.lblInfoUltimaMod.Name = "lblInfoUltimaMod";
            this.lblInfoUltimaMod.TabIndex = 5;
            // 
            // pnlCredNota
            // 
            this.pnlCredNota.BackColor = System.Drawing.Color.Transparent;
            this.pnlCredNota.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.pnlCredNota.BorderThickness = 1;
            this.pnlCredNota.BorderRadius = 8;
            this.pnlCredNota.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.pnlCredNota.Location = new System.Drawing.Point(18, 375);
            this.pnlCredNota.Size = new System.Drawing.Size(1048, 72);
            this.pnlCredNota.Name = "pnlCredNota";
            this.pnlCredNota.TabIndex = 3;
            this.pnlCredNota.Controls.Add(this.lblCredNotaIcono);
            this.pnlCredNota.Controls.Add(this.lblCredNota);
            // 
            // lblCredNotaIcono
            // 
            this.lblCredNotaIcono.AutoSize = true;
            this.lblCredNotaIcono.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblCredNotaIcono.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblCredNotaIcono.Location = new System.Drawing.Point(18, 20);
            this.lblCredNotaIcono.Text = "ⓘ";
            this.lblCredNotaIcono.Name = "lblCredNotaIcono";
            this.lblCredNotaIcono.TabIndex = 0;
            // 
            // lblCredNota
            // 
            this.lblCredNota.AutoSize = true;
            this.lblCredNota.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCredNota.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.lblCredNota.Location = new System.Drawing.Point(58, 14);
            this.lblCredNota.Text = "El límite de crédito es el monto máximo autorizado para el cliente.\r\nEl monto de cada préstamo se registra en el módulo de Préstamos.";
            this.lblCredNota.Name = "lblCredNota";
            this.lblCredNota.TabIndex = 1;
            // 
            // btnCredGuardar
            // 
            this.btnCredGuardar.BorderRadius = 8;
            this.btnCredGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCredGuardar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnCredGuardar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCredGuardar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCredGuardar.Location = new System.Drawing.Point(640, 500);
            this.btnCredGuardar.Size = new System.Drawing.Size(200, 46);
            this.btnCredGuardar.Text = "💾  Guardar";
            this.btnCredGuardar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCredGuardar.Name = "btnCredGuardar";
            this.btnCredGuardar.TabIndex = 4;
            // 
            // btnCredLimpiar
            // 
            this.btnCredLimpiar.BorderRadius = 8;
            this.btnCredLimpiar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCredLimpiar.BorderThickness = 1;
            this.btnCredLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCredLimpiar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnCredLimpiar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCredLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnCredLimpiar.Location = new System.Drawing.Point(856, 500);
            this.btnCredLimpiar.Size = new System.Drawing.Size(200, 46);
            this.btnCredLimpiar.Text = "⟳  Limpiar";
            this.btnCredLimpiar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCredLimpiar.Name = "btnCredLimpiar";
            this.btnCredLimpiar.TabIndex = 5;
            // 
            // pnlSubGarante
            // 
            this.pnlSubGarante.Location = new System.Drawing.Point(0, 52);
            this.pnlSubGarante.Size = new System.Drawing.Size(1097, 525);
            this.pnlSubGarante.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSubGarante.Name = "pnlSubGarante";
            this.pnlSubGarante.TabIndex = 0;
            this.pnlSubGarante.Controls.Add(this.lblTituloDatosGarante);
            this.pnlSubGarante.Controls.Add(this.lblTipoDocGarante);
            this.pnlSubGarante.Controls.Add(this.cmbTipoDocGarante);
            this.pnlSubGarante.Controls.Add(this.lblDocGarante);
            this.pnlSubGarante.Controls.Add(this.txtDocumentoGarante);
            this.pnlSubGarante.Controls.Add(this.btnBuscarGarante);
            this.pnlSubGarante.Controls.Add(this.lblNombreGaranteCampo);
            this.pnlSubGarante.Controls.Add(this.txtNombreGarante);
            this.pnlSubGarante.Controls.Add(this.lblTelefonoGaranteCampo);
            this.pnlSubGarante.Controls.Add(this.txtTelefonoGarante);
            this.pnlSubGarante.Controls.Add(this.btnSeleccionarGarante);
            this.pnlSubGarante.Controls.Add(this.btnRegistrarNuevaPersona);
            this.pnlSubGarante.Controls.Add(this.lblGaranteAsignadoTitulo);
            this.pnlSubGarante.Controls.Add(this.dgvGaranteAsignado);
            // 
            // pnlSubFamiliares
            // 
            this.pnlSubFamiliares.Location = new System.Drawing.Point(0, 52);
            this.pnlSubFamiliares.Size = new System.Drawing.Size(1097, 525);
            this.pnlSubFamiliares.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSubFamiliares.Visible = false;
            this.pnlSubFamiliares.Name = "pnlSubFamiliares";
            this.pnlSubFamiliares.TabIndex = 1;
            this.pnlSubFamiliares.Controls.Add(this.btnAgregarFamiliar);
            this.pnlSubFamiliares.Controls.Add(this.btnQuitarFamiliar);
            this.pnlSubFamiliares.Controls.Add(this.dgvFamiliares);
            // 
            // pnlSubLaboral
            // 
            this.pnlSubLaboral.Location = new System.Drawing.Point(0, 52);
            this.pnlSubLaboral.Size = new System.Drawing.Size(1097, 525);
            this.pnlSubLaboral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSubLaboral.Visible = false;
            this.pnlSubLaboral.Name = "pnlSubLaboral";
            this.pnlSubLaboral.TabIndex = 2;
            this.pnlSubLaboral.Controls.Add(this.lblEmpresa);
            this.pnlSubLaboral.Controls.Add(this.txtEmpresa);
            this.pnlSubLaboral.Controls.Add(this.lblCargoOcupacion);
            this.pnlSubLaboral.Controls.Add(this.txtCargoOcupacion);
            this.pnlSubLaboral.Controls.Add(this.lblTiempoLaborando);
            this.pnlSubLaboral.Controls.Add(this.txtTiempoLaborando);
            this.pnlSubLaboral.Controls.Add(this.lblSueldo);
            this.pnlSubLaboral.Controls.Add(this.txtSueldo);
            this.pnlSubLaboral.Controls.Add(this.lblTelefonoEmpresa);
            this.pnlSubLaboral.Controls.Add(this.txtTelefonoEmpresa);
            this.pnlSubLaboral.Controls.Add(this.lblDireccionEmpresa);
            this.pnlSubLaboral.Controls.Add(this.txtDireccionEmpresa);
            // 
            // pnlMasInfoSubTabs
            // 
            this.pnlMasInfoSubTabs.Location = new System.Drawing.Point(0, 0);
            this.pnlMasInfoSubTabs.Size = new System.Drawing.Size(1097, 52);
            this.pnlMasInfoSubTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMasInfoSubTabs.Name = "pnlMasInfoSubTabs";
            this.pnlMasInfoSubTabs.TabIndex = 3;
            this.pnlMasInfoSubTabs.Controls.Add(this.btnSubTabGarante);
            this.pnlMasInfoSubTabs.Controls.Add(this.btnSubTabFamiliares);
            this.pnlMasInfoSubTabs.Controls.Add(this.btnSubTabLaboral);
            // 
            // btnSubTabGarante
            // 
            this.btnSubTabGarante.BorderRadius = 6;
            this.btnSubTabGarante.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubTabGarante.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnSubTabGarante.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSubTabGarante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSubTabGarante.Location = new System.Drawing.Point(18, 8);
            this.btnSubTabGarante.Size = new System.Drawing.Size(169, 40);
            this.btnSubTabGarante.Text = "Garante";
            this.btnSubTabGarante.Name = "btnSubTabGarante";
            this.btnSubTabGarante.TabIndex = 0;
            // 
            // btnSubTabFamiliares
            // 
            this.btnSubTabFamiliares.BorderRadius = 6;
            this.btnSubTabFamiliares.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubTabFamiliares.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnSubTabFamiliares.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSubTabFamiliares.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSubTabFamiliares.Location = new System.Drawing.Point(196, 8);
            this.btnSubTabFamiliares.Size = new System.Drawing.Size(169, 40);
            this.btnSubTabFamiliares.Text = "Familiares";
            this.btnSubTabFamiliares.Name = "btnSubTabFamiliares";
            this.btnSubTabFamiliares.TabIndex = 1;
            // 
            // btnSubTabLaboral
            // 
            this.btnSubTabLaboral.BorderRadius = 6;
            this.btnSubTabLaboral.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubTabLaboral.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnSubTabLaboral.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSubTabLaboral.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSubTabLaboral.Location = new System.Drawing.Point(374, 8);
            this.btnSubTabLaboral.Size = new System.Drawing.Size(191, 40);
            this.btnSubTabLaboral.Text = "Información laboral";
            this.btnSubTabLaboral.Name = "btnSubTabLaboral";
            this.btnSubTabLaboral.TabIndex = 2;
            // 
            // lblTituloDatosGarante
            // 
            this.lblTituloDatosGarante.AutoSize = true;
            this.lblTituloDatosGarante.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTituloDatosGarante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTituloDatosGarante.Location = new System.Drawing.Point(18, 10);
            this.lblTituloDatosGarante.Text = "👥  Datos del garante";
            this.lblTituloDatosGarante.Name = "lblTituloDatosGarante";
            this.lblTituloDatosGarante.TabIndex = 0;
            // 
            // lblTipoDocGarante
            // 
            this.lblTipoDocGarante.AutoSize = true;
            this.lblTipoDocGarante.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipoDocGarante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTipoDocGarante.Location = new System.Drawing.Point(18, 52);
            this.lblTipoDocGarante.Text = "Documento del garante";
            this.lblTipoDocGarante.Name = "lblTipoDocGarante";
            this.lblTipoDocGarante.TabIndex = 1;
            // 
            // cmbTipoDocGarante
            // 
            this.cmbTipoDocGarante.BackColor = System.Drawing.Color.Transparent;
            this.cmbTipoDocGarante.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbTipoDocGarante.BorderRadius = 6;
            this.cmbTipoDocGarante.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbTipoDocGarante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoDocGarante.FocusedColor = System.Drawing.Color.Empty;
            this.cmbTipoDocGarante.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbTipoDocGarante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbTipoDocGarante.ItemHeight = 30;
            this.cmbTipoDocGarante.Location = new System.Drawing.Point(18, 80);
            this.cmbTipoDocGarante.Size = new System.Drawing.Size(292, 36);
            this.cmbTipoDocGarante.Name = "cmbTipoDocGarante";
            this.cmbTipoDocGarante.TabIndex = 2;
            // 
            // lblDocGarante
            // 
            this.lblDocGarante.AutoSize = true;
            this.lblDocGarante.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDocGarante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDocGarante.Location = new System.Drawing.Point(326, 52);
            this.lblDocGarante.Text = "Número de documento";
            this.lblDocGarante.Name = "lblDocGarante";
            this.lblDocGarante.TabIndex = 3;
            // 
            // txtDocumentoGarante
            // 
            this.txtDocumentoGarante.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtDocumentoGarante.BorderRadius = 6;
            this.txtDocumentoGarante.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDocumentoGarante.DefaultText = "";
            this.txtDocumentoGarante.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDocumentoGarante.Location = new System.Drawing.Point(326, 80);
            this.txtDocumentoGarante.PlaceholderText = "001-1234567-8";
            this.txtDocumentoGarante.SelectedText = "";
            this.txtDocumentoGarante.Size = new System.Drawing.Size(382, 44);
            this.txtDocumentoGarante.Name = "txtDocumentoGarante";
            this.txtDocumentoGarante.TabIndex = 4;
            // 
            // btnBuscarGarante
            // 
            this.btnBuscarGarante.BorderRadius = 8;
            this.btnBuscarGarante.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscarGarante.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnBuscarGarante.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBuscarGarante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnBuscarGarante.Location = new System.Drawing.Point(722, 80);
            this.btnBuscarGarante.Size = new System.Drawing.Size(146, 44);
            this.btnBuscarGarante.Text = "🔍  Buscar";
            this.btnBuscarGarante.Name = "btnBuscarGarante";
            this.btnBuscarGarante.TabIndex = 5;
            // 
            // lblNombreGaranteCampo
            // 
            this.lblNombreGaranteCampo.AutoSize = true;
            this.lblNombreGaranteCampo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNombreGaranteCampo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNombreGaranteCampo.Location = new System.Drawing.Point(18, 140);
            this.lblNombreGaranteCampo.Text = "Nombre completo";
            this.lblNombreGaranteCampo.Name = "lblNombreGaranteCampo";
            this.lblNombreGaranteCampo.TabIndex = 6;
            // 
            // txtNombreGarante
            // 
            this.txtNombreGarante.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtNombreGarante.BorderRadius = 6;
            this.txtNombreGarante.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNombreGarante.DefaultText = "";
            this.txtNombreGarante.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombreGarante.Location = new System.Drawing.Point(18, 168);
            this.txtNombreGarante.PlaceholderText = "Nombre del garante";
            this.txtNombreGarante.SelectedText = "";
            this.txtNombreGarante.Size = new System.Drawing.Size(495, 44);
            this.txtNombreGarante.Name = "txtNombreGarante";
            this.txtNombreGarante.TabIndex = 7;
            // 
            // lblTelefonoGaranteCampo
            // 
            this.lblTelefonoGaranteCampo.AutoSize = true;
            this.lblTelefonoGaranteCampo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTelefonoGaranteCampo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTelefonoGaranteCampo.Location = new System.Drawing.Point(529, 140);
            this.lblTelefonoGaranteCampo.Text = "Teléfono";
            this.lblTelefonoGaranteCampo.Name = "lblTelefonoGaranteCampo";
            this.lblTelefonoGaranteCampo.TabIndex = 8;
            // 
            // txtTelefonoGarante
            // 
            this.txtTelefonoGarante.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtTelefonoGarante.BorderRadius = 6;
            this.txtTelefonoGarante.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTelefonoGarante.DefaultText = "";
            this.txtTelefonoGarante.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTelefonoGarante.Location = new System.Drawing.Point(529, 168);
            this.txtTelefonoGarante.PlaceholderText = "829-555-1111";
            this.txtTelefonoGarante.SelectedText = "";
            this.txtTelefonoGarante.Size = new System.Drawing.Size(340, 44);
            this.txtTelefonoGarante.Name = "txtTelefonoGarante";
            this.txtTelefonoGarante.TabIndex = 9;
            // 
            // btnSeleccionarGarante
            // 
            this.btnSeleccionarGarante.BorderRadius = 8;
            this.btnSeleccionarGarante.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSeleccionarGarante.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnSeleccionarGarante.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeleccionarGarante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSeleccionarGarante.Location = new System.Drawing.Point(18, 226);
            this.btnSeleccionarGarante.Size = new System.Drawing.Size(220, 42);
            this.btnSeleccionarGarante.Text = "✔  Seleccionar garante";
            this.btnSeleccionarGarante.Name = "btnSeleccionarGarante";
            this.btnSeleccionarGarante.TabIndex = 10;
            // 
            // btnRegistrarNuevaPersona
            // 
            this.btnRegistrarNuevaPersona.BorderRadius = 8;
            this.btnRegistrarNuevaPersona.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnRegistrarNuevaPersona.BorderThickness = 1;
            this.btnRegistrarNuevaPersona.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrarNuevaPersona.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnRegistrarNuevaPersona.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRegistrarNuevaPersona.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnRegistrarNuevaPersona.Location = new System.Drawing.Point(250, 226);
            this.btnRegistrarNuevaPersona.Size = new System.Drawing.Size(250, 42);
            this.btnRegistrarNuevaPersona.Text = "👤  Registrar nueva persona";
            this.btnRegistrarNuevaPersona.Name = "btnRegistrarNuevaPersona";
            this.btnRegistrarNuevaPersona.TabIndex = 11;
            // 
            // lblGaranteAsignadoTitulo
            // 
            this.lblGaranteAsignadoTitulo.AutoSize = true;
            this.lblGaranteAsignadoTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGaranteAsignadoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblGaranteAsignadoTitulo.Location = new System.Drawing.Point(18, 290);
            this.lblGaranteAsignadoTitulo.Text = "Garante asignado";
            this.lblGaranteAsignadoTitulo.Name = "lblGaranteAsignadoTitulo";
            this.lblGaranteAsignadoTitulo.TabIndex = 12;
            // 
            // dgvGaranteAsignado
            // 
            this.dgvGaranteAsignado.AllowUserToAddRows = false;
            this.dgvGaranteAsignado.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGaranteAsignado.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvGaranteAsignado.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvGaranteAsignado.ColumnHeadersHeight = 36;
            this.dgvGaranteAsignado.Location = new System.Drawing.Point(18, 322);
            this.dgvGaranteAsignado.MultiSelect = false;
            this.dgvGaranteAsignado.ReadOnly = true;
            this.dgvGaranteAsignado.RowHeadersVisible = false;
            this.dgvGaranteAsignado.RowHeadersWidth = 62;
            this.dgvGaranteAsignado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGaranteAsignado.Size = new System.Drawing.Size(1048, 170);
            this.dgvGaranteAsignado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom)));
            this.dgvGaranteAsignado.Name = "dgvGaranteAsignado";
            this.dgvGaranteAsignado.TabIndex = 13;
            // 
            // btnAgregarFamiliar
            // 
            this.btnAgregarFamiliar.BorderRadius = 8;
            this.btnAgregarFamiliar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarFamiliar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnAgregarFamiliar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAgregarFamiliar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAgregarFamiliar.Location = new System.Drawing.Point(18, 15);
            this.btnAgregarFamiliar.Size = new System.Drawing.Size(190, 40);
            this.btnAgregarFamiliar.Text = "+ Agregar Familiar";
            this.btnAgregarFamiliar.Name = "btnAgregarFamiliar";
            this.btnAgregarFamiliar.TabIndex = 0;
            // 
            // btnQuitarFamiliar
            // 
            this.btnQuitarFamiliar.BorderRadius = 8;
            this.btnQuitarFamiliar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(202)))), ((int)(((byte)(202)))));
            this.btnQuitarFamiliar.BorderThickness = 1;
            this.btnQuitarFamiliar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuitarFamiliar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnQuitarFamiliar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnQuitarFamiliar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnQuitarFamiliar.Location = new System.Drawing.Point(218, 15);
            this.btnQuitarFamiliar.Size = new System.Drawing.Size(135, 40);
            this.btnQuitarFamiliar.Text = "Quitar";
            this.btnQuitarFamiliar.Name = "btnQuitarFamiliar";
            this.btnQuitarFamiliar.TabIndex = 1;
            // 
            // dgvFamiliares
            // 
            this.dgvFamiliares.AllowUserToAddRows = false;
            this.dgvFamiliares.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFamiliares.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvFamiliares.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFamiliares.ColumnHeadersHeight = 36;
            this.dgvFamiliares.Location = new System.Drawing.Point(18, 68);
            this.dgvFamiliares.MultiSelect = false;
            this.dgvFamiliares.ReadOnly = false;
            this.dgvFamiliares.RowHeadersVisible = false;
            this.dgvFamiliares.RowHeadersWidth = 62;
            this.dgvFamiliares.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFamiliares.Size = new System.Drawing.Size(1048, 440);
            this.dgvFamiliares.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom)));
            this.dgvFamiliares.Name = "dgvFamiliares";
            this.dgvFamiliares.TabIndex = 2;
            // 
            // lblEmpresa
            // 
            this.lblEmpresa.AutoSize = true;
            this.lblEmpresa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmpresa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblEmpresa.Location = new System.Drawing.Point(18, 10);
            this.lblEmpresa.Text = "Empresa";
            this.lblEmpresa.Name = "lblEmpresa";
            this.lblEmpresa.TabIndex = 0;
            // 
            // txtEmpresa
            // 
            this.txtEmpresa.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtEmpresa.BorderRadius = 6;
            this.txtEmpresa.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmpresa.DefaultText = "";
            this.txtEmpresa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmpresa.Location = new System.Drawing.Point(18, 36);
            this.txtEmpresa.PlaceholderText = "Nombre de la empresa";
            this.txtEmpresa.SelectedText = "";
            this.txtEmpresa.Size = new System.Drawing.Size(512, 44);
            this.txtEmpresa.Name = "txtEmpresa";
            this.txtEmpresa.TabIndex = 1;
            // 
            // lblCargoOcupacion
            // 
            this.lblCargoOcupacion.AutoSize = true;
            this.lblCargoOcupacion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCargoOcupacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblCargoOcupacion.Location = new System.Drawing.Point(546, 10);
            this.lblCargoOcupacion.Text = "Cargo u ocupación";
            this.lblCargoOcupacion.Name = "lblCargoOcupacion";
            this.lblCargoOcupacion.TabIndex = 2;
            // 
            // txtCargoOcupacion
            // 
            this.txtCargoOcupacion.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtCargoOcupacion.BorderRadius = 6;
            this.txtCargoOcupacion.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCargoOcupacion.DefaultText = "";
            this.txtCargoOcupacion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCargoOcupacion.Location = new System.Drawing.Point(546, 36);
            this.txtCargoOcupacion.PlaceholderText = "Cargo u ocupación";
            this.txtCargoOcupacion.SelectedText = "";
            this.txtCargoOcupacion.Size = new System.Drawing.Size(512, 44);
            this.txtCargoOcupacion.Name = "txtCargoOcupacion";
            this.txtCargoOcupacion.TabIndex = 3;
            // 
            // lblTiempoLaborando
            // 
            this.lblTiempoLaborando.AutoSize = true;
            this.lblTiempoLaborando.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTiempoLaborando.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTiempoLaborando.Location = new System.Drawing.Point(18, 100);
            this.lblTiempoLaborando.Text = "Tiempo laborando";
            this.lblTiempoLaborando.Name = "lblTiempoLaborando";
            this.lblTiempoLaborando.TabIndex = 4;
            // 
            // txtTiempoLaborando
            // 
            this.txtTiempoLaborando.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtTiempoLaborando.BorderRadius = 6;
            this.txtTiempoLaborando.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTiempoLaborando.DefaultText = "";
            this.txtTiempoLaborando.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTiempoLaborando.Location = new System.Drawing.Point(18, 126);
            this.txtTiempoLaborando.PlaceholderText = "Ej. 2 años";
            this.txtTiempoLaborando.SelectedText = "";
            this.txtTiempoLaborando.Size = new System.Drawing.Size(512, 44);
            this.txtTiempoLaborando.Name = "txtTiempoLaborando";
            this.txtTiempoLaborando.TabIndex = 5;
            // 
            // lblSueldo
            // 
            this.lblSueldo.AutoSize = true;
            this.lblSueldo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSueldo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSueldo.Location = new System.Drawing.Point(546, 100);
            this.lblSueldo.Text = "Sueldo (RD$)";
            this.lblSueldo.Name = "lblSueldo";
            this.lblSueldo.TabIndex = 6;
            // 
            // txtSueldo
            // 
            this.txtSueldo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtSueldo.BorderRadius = 6;
            this.txtSueldo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSueldo.DefaultText = "";
            this.txtSueldo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSueldo.Location = new System.Drawing.Point(546, 126);
            this.txtSueldo.PlaceholderText = "0.00";
            this.txtSueldo.SelectedText = "";
            this.txtSueldo.Size = new System.Drawing.Size(512, 44);
            this.txtSueldo.Name = "txtSueldo";
            this.txtSueldo.TabIndex = 7;
            // 
            // lblTelefonoEmpresa
            // 
            this.lblTelefonoEmpresa.AutoSize = true;
            this.lblTelefonoEmpresa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTelefonoEmpresa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTelefonoEmpresa.Location = new System.Drawing.Point(18, 190);
            this.lblTelefonoEmpresa.Text = "Teléfono de la empresa";
            this.lblTelefonoEmpresa.Name = "lblTelefonoEmpresa";
            this.lblTelefonoEmpresa.TabIndex = 8;
            // 
            // txtTelefonoEmpresa
            // 
            this.txtTelefonoEmpresa.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtTelefonoEmpresa.BorderRadius = 6;
            this.txtTelefonoEmpresa.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTelefonoEmpresa.DefaultText = "";
            this.txtTelefonoEmpresa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTelefonoEmpresa.Location = new System.Drawing.Point(18, 216);
            this.txtTelefonoEmpresa.PlaceholderText = "809-555-0000";
            this.txtTelefonoEmpresa.SelectedText = "";
            this.txtTelefonoEmpresa.Size = new System.Drawing.Size(512, 44);
            this.txtTelefonoEmpresa.Name = "txtTelefonoEmpresa";
            this.txtTelefonoEmpresa.TabIndex = 9;
            // 
            // lblDireccionEmpresa
            // 
            this.lblDireccionEmpresa.AutoSize = true;
            this.lblDireccionEmpresa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDireccionEmpresa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDireccionEmpresa.Location = new System.Drawing.Point(546, 190);
            this.lblDireccionEmpresa.Text = "Dirección de la empresa";
            this.lblDireccionEmpresa.Name = "lblDireccionEmpresa";
            this.lblDireccionEmpresa.TabIndex = 10;
            // 
            // txtDireccionEmpresa
            // 
            this.txtDireccionEmpresa.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtDireccionEmpresa.BorderRadius = 6;
            this.txtDireccionEmpresa.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDireccionEmpresa.DefaultText = "";
            this.txtDireccionEmpresa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDireccionEmpresa.Location = new System.Drawing.Point(546, 216);
            this.txtDireccionEmpresa.PlaceholderText = "Dirección de la empresa";
            this.txtDireccionEmpresa.SelectedText = "";
            this.txtDireccionEmpresa.Size = new System.Drawing.Size(512, 44);
            this.txtDireccionEmpresa.Name = "txtDireccionEmpresa";
            this.txtDireccionEmpresa.TabIndex = 11;
            // 
            // FrmClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1665, 1050);
            this.Controls.Add(this.pnlWorkspace);
            this.Controls.Add(this.pnlNavSidebar);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimumSize = new System.Drawing.Size(1280, 800);
            this.Name = "FrmClientes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mantenimiento de Clientes";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlMasInfoSubTabs.ResumeLayout(false);
            this.pnlMasInfoSubTabs.PerformLayout();
            this.pnlSubLaboral.ResumeLayout(false);
            this.pnlSubLaboral.PerformLayout();
            this.pnlSubFamiliares.ResumeLayout(false);
            this.pnlSubFamiliares.PerformLayout();
            this.pnlSubGarante.ResumeLayout(false);
            this.pnlSubGarante.PerformLayout();
            this.pnlCredNota.ResumeLayout(false);
            this.pnlCredNota.PerformLayout();
            this.pnlCredInfoCard.ResumeLayout(false);
            this.pnlCredInfoCard.PerformLayout();
            this.pnlCredFormCard.ResumeLayout(false);
            this.pnlCredFormCard.PerformLayout();
            this.pnlTelFormCard.ResumeLayout(false);
            this.pnlTelFormCard.PerformLayout();
            this.pnlDirResumenCard.ResumeLayout(false);
            this.pnlDirResumenCard.PerformLayout();
            this.pnlDirInputsCard.ResumeLayout(false);
            this.pnlDirInputsCard.PerformLayout();
            this.pnlGaranteEncontrado.ResumeLayout(false);
            this.pnlGaranteEncontrado.PerformLayout();
            this.pnlSubTabs.ResumeLayout(false);
            this.pnlSubTabs.PerformLayout();
            this.pnlAccionesCrud.ResumeLayout(false);
            this.pnlAccionesCrud.PerformLayout();
            this.pnlSeccionMasInfo.ResumeLayout(false);
            this.pnlSeccionMasInfo.PerformLayout();
            this.pnlSeccionCrediticios.ResumeLayout(false);
            this.pnlSeccionCrediticios.PerformLayout();
            this.pnlSeccionTelefonos.ResumeLayout(false);
            this.pnlSeccionTelefonos.PerformLayout();
            this.pnlSeccionDireccion.ResumeLayout(false);
            this.pnlSeccionDireccion.PerformLayout();
            this.pnlSeccionDatosGenerales.ResumeLayout(false);
            this.pnlSeccionDatosGenerales.PerformLayout();
            this.pnlHeaderLista.ResumeLayout(false);
            this.pnlHeaderLista.PerformLayout();
            this.pnlBottomDetalle.ResumeLayout(false);
            this.pnlBottomDetalle.PerformLayout();
            this.pnlLeftLista.ResumeLayout(false);
            this.pnlLeftLista.PerformLayout();
            this.pnlCenterForm.ResumeLayout(false);
            this.pnlCenterForm.PerformLayout();
            this.pnlTopHeader.ResumeLayout(false);
            this.pnlTopHeader.PerformLayout();
            this.pnlMainBody.ResumeLayout(false);
            this.pnlMainBody.PerformLayout();
            this.pnlNavSidebar.ResumeLayout(false);
            this.pnlNavSidebar.PerformLayout();
            this.pnlWorkspace.ResumeLayout(false);
            this.pnlWorkspace.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleSecundario)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTelefonos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGaranteAsignado)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFamiliares)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlWorkspace;
        private Guna.UI2.WinForms.Guna2Panel pnlNavSidebar;
        private System.Windows.Forms.Label lblNavTitulo;
        private Guna.UI2.WinForms.Guna2Button btnNavMantenimientos;
        private Guna.UI2.WinForms.Guna2Button btnNavClientes;
        private Guna.UI2.WinForms.Guna2Button btnNavTiposDoc;
        private Guna.UI2.WinForms.Guna2Button btnNavNacionalidades;
        private Guna.UI2.WinForms.Guna2Button btnNavTiposPlazo;
        private Guna.UI2.WinForms.Guna2Button btnNavTiposPrestamo;
        private Guna.UI2.WinForms.Guna2Button btnNavTiposAmort;
        private Guna.UI2.WinForms.Guna2Button btnNavUsuarios;
        private Guna.UI2.WinForms.Guna2Button btnNavOperaciones;
        private Guna.UI2.WinForms.Guna2Button btnNavApertura;
        private Guna.UI2.WinForms.Guna2Button btnNavRecibos;
        private Guna.UI2.WinForms.Guna2Button btnNavRenovacion;
        private Guna.UI2.WinForms.Guna2Button btnNavConsultas;
        private Guna.UI2.WinForms.Guna2Button btnNavReportes;
        private System.Windows.Forms.Label lblUsuarioNombre;
        private System.Windows.Forms.Label lblUsuarioRol;
        private Guna.UI2.WinForms.Guna2Button btnCerrarSesion;
        private System.Windows.Forms.Panel pnlMainBody;
        private Guna.UI2.WinForms.Guna2Panel pnlTopHeader;
        private System.Windows.Forms.Label lblTituloHeader;
        private System.Windows.Forms.Label lblSubtituloHeader;
        private Guna.UI2.WinForms.Guna2TextBox txtBuscarGlobal;
        private Guna.UI2.WinForms.Guna2Button btnActualizar;
        private Guna.UI2.WinForms.Guna2Panel pnlCenterForm;
        private Guna.UI2.WinForms.Guna2Panel pnlLeftLista;
        private Guna.UI2.WinForms.Guna2Panel pnlBottomDetalle;
        private System.Windows.Forms.DataGridView dgvClientes;
        private System.Windows.Forms.Label lblResumenLista;
        private Guna.UI2.WinForms.Guna2TextBox txtBuscarLista;
        private Guna.UI2.WinForms.Guna2Panel pnlHeaderLista;
        private System.Windows.Forms.Label lblTituloLista;
        private Guna.UI2.WinForms.Guna2Button btnTabFamiliares;
        private Guna.UI2.WinForms.Guna2Button btnTabLaboral;
        private Guna.UI2.WinForms.Guna2Button btnTabReferencias;
        private Guna.UI2.WinForms.Guna2Button btnAgregarDetalle;
        private Guna.UI2.WinForms.Guna2Button btnQuitarDetalle;
        private System.Windows.Forms.DataGridView dgvDetalleSecundario;
        private System.Windows.Forms.Panel pnlSeccionDatosGenerales;
        private System.Windows.Forms.Panel pnlSeccionDireccion;
        private System.Windows.Forms.Panel pnlSeccionTelefonos;
        private System.Windows.Forms.Panel pnlSeccionCrediticios;
        private System.Windows.Forms.Panel pnlSeccionMasInfo;
        private System.Windows.Forms.Panel pnlAccionesCrud;
        private System.Windows.Forms.Panel pnlSubTabs;
        private Guna.UI2.WinForms.Guna2Button btnSubDatosGenerales;
        private Guna.UI2.WinForms.Guna2Button btnSubDireccion;
        private Guna.UI2.WinForms.Guna2Button btnSubTelefonos;
        private Guna.UI2.WinForms.Guna2Button btnSubCrediticios;
        private Guna.UI2.WinForms.Guna2Button btnSubMasInfo;
        private Guna.UI2.WinForms.Guna2Button btnGuardar;
        private Guna.UI2.WinForms.Guna2Button btnModificar;
        private Guna.UI2.WinForms.Guna2Button btnNuevo;
        private Guna.UI2.WinForms.Guna2Button btnLimpiar;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private System.Windows.Forms.Label lblTipoDoc;
        private System.Windows.Forms.Label lblNumDoc;
        private System.Windows.Forms.Label lblNombres;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.Label lblNacionalidad;
        private System.Windows.Forms.Label lblFechaNac;
        private System.Windows.Forms.Label lblEstadoCivil;
        private System.Windows.Forms.Label lblCorreo;
        private Guna.UI2.WinForms.Guna2ComboBox cmbTipoDocumento;
        private System.Windows.Forms.Label lblDocOk;
        private Guna.UI2.WinForms.Guna2TextBox txtNumeroDocumento;
        private Guna.UI2.WinForms.Guna2TextBox txtNombres;
        private Guna.UI2.WinForms.Guna2TextBox txtApellidos;
        private Guna.UI2.WinForms.Guna2ComboBox cmbNacionalidad;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpFechaNacimiento;
        private Guna.UI2.WinForms.Guna2ComboBox cmbEstadoCivil;
        private Guna.UI2.WinForms.Guna2TextBox txtCorreo;
        private System.Windows.Forms.Label lblGarante;
        private System.Windows.Forms.Label lblDocGaranteDG;
        private Guna.UI2.WinForms.Guna2TextBox txtDocGarante;
        private Guna.UI2.WinForms.Guna2Button btnBuscarGaranteDG;
        private Guna.UI2.WinForms.Guna2Panel pnlGaranteEncontrado;
        private System.Windows.Forms.Label lblGaranteTitulo;
        private System.Windows.Forms.Label lblGaranteNombre;
        private Guna.UI2.WinForms.Guna2Button btnVerGarante;
        private System.Windows.Forms.Label lblEstadoClienteDG;
        private Guna.UI2.WinForms.Guna2ToggleSwitch swEstadoClienteDG;
        private System.Windows.Forms.Label lblEstadoTextoDG;
        private System.Windows.Forms.Label lblLimiteCreditoDG;
        private System.Windows.Forms.Label lblPrefijoRDDG;
        private Guna.UI2.WinForms.Guna2TextBox txtLimiteCreditoDG;
        private System.Windows.Forms.Label lblClasificacionDG;
        private Guna.UI2.WinForms.Guna2ComboBox cmbClasificacionDG;
        private System.Windows.Forms.Label lblTituloSeccionDir;
        private Guna.UI2.WinForms.Guna2Panel pnlDirInputsCard;
        private System.Windows.Forms.Label lblDirProvincia;
        private Guna.UI2.WinForms.Guna2ComboBox cmbProvincia;
        private System.Windows.Forms.Label lblDirMunicipio;
        private Guna.UI2.WinForms.Guna2ComboBox cmbMunicipio;
        private System.Windows.Forms.Label lblDirSector;
        private Guna.UI2.WinForms.Guna2TextBox txtSector;
        private System.Windows.Forms.Label lblDireccion;
        private Guna.UI2.WinForms.Guna2TextBox txtDireccion;
        private System.Windows.Forms.Label lblReferenciaDir;
        private Guna.UI2.WinForms.Guna2TextBox txtReferenciaDireccion;
        private Guna.UI2.WinForms.Guna2Panel pnlDirResumenCard;
        private System.Windows.Forms.Label lblTituloDirRegistrada;
        private System.Windows.Forms.Label lblResDirProvincia;
        private System.Windows.Forms.Label lblResDirMunicipio;
        private System.Windows.Forms.Label lblResDirSector;
        private System.Windows.Forms.Label lblResDirCalle;
        private System.Windows.Forms.Label lblResDirReferencia;
        private Guna.UI2.WinForms.Guna2Button btnDirGuardar;
        private Guna.UI2.WinForms.Guna2Button btnDirLimpiar;
        private System.Windows.Forms.Label lblTituloSeccionTel;
        private Guna.UI2.WinForms.Guna2Panel pnlTelFormCard;
        private System.Windows.Forms.Label lblTipoTel;
        private Guna.UI2.WinForms.Guna2ComboBox cmbTipoTelefono;
        private System.Windows.Forms.Label lblNumTel;
        private Guna.UI2.WinForms.Guna2TextBox txtNumeroTelefono;
        private System.Windows.Forms.CheckBox chkTelefonoPrincipal;
        private Guna.UI2.WinForms.Guna2Button btnAgregarTelefono;
        private Guna.UI2.WinForms.Guna2Button btnModificarTelefono;
        private Guna.UI2.WinForms.Guna2Button btnQuitarTelefono;
        private System.Windows.Forms.Label lblListaTelefonos;
        private System.Windows.Forms.DataGridView dgvTelefonos;
        private System.Windows.Forms.Label lblTituloSeccionCred;
        private Guna.UI2.WinForms.Guna2Panel pnlCredFormCard;
        private System.Windows.Forms.Label lblLimiteCredito;
        private System.Windows.Forms.Label lblPrefijoRD;
        private Guna.UI2.WinForms.Guna2TextBox txtLimiteCredito;
        private System.Windows.Forms.Label lblClasificacion;
        private Guna.UI2.WinForms.Guna2ComboBox cmbClasificacion;
        private System.Windows.Forms.Label lblEstadoCliente;
        private Guna.UI2.WinForms.Guna2ToggleSwitch swEstadoCliente;
        private System.Windows.Forms.Label lblEstadoTexto;
        private Guna.UI2.WinForms.Guna2Panel pnlCredInfoCard;
        private System.Windows.Forms.Label lblTituloInfoCliente;
        private System.Windows.Forms.Label lblInfoLimite;
        private System.Windows.Forms.Label lblInfoClasificacion;
        private System.Windows.Forms.Label lblInfoEstado;
        private System.Windows.Forms.Label lblInfoFechaCreacion;
        private System.Windows.Forms.Label lblInfoUltimaMod;
        private Guna.UI2.WinForms.Guna2Panel pnlCredNota;
        private System.Windows.Forms.Label lblCredNotaIcono;
        private System.Windows.Forms.Label lblCredNota;
        private Guna.UI2.WinForms.Guna2Button btnCredGuardar;
        private Guna.UI2.WinForms.Guna2Button btnCredLimpiar;
        private System.Windows.Forms.Panel pnlSubGarante;
        private System.Windows.Forms.Panel pnlSubFamiliares;
        private System.Windows.Forms.Panel pnlSubLaboral;
        private System.Windows.Forms.Panel pnlMasInfoSubTabs;
        private Guna.UI2.WinForms.Guna2Button btnSubTabGarante;
        private Guna.UI2.WinForms.Guna2Button btnSubTabFamiliares;
        private Guna.UI2.WinForms.Guna2Button btnSubTabLaboral;
        private System.Windows.Forms.Label lblTituloDatosGarante;
        private System.Windows.Forms.Label lblTipoDocGarante;
        private Guna.UI2.WinForms.Guna2ComboBox cmbTipoDocGarante;
        private System.Windows.Forms.Label lblDocGarante;
        private Guna.UI2.WinForms.Guna2TextBox txtDocumentoGarante;
        private Guna.UI2.WinForms.Guna2Button btnBuscarGarante;
        private System.Windows.Forms.Label lblNombreGaranteCampo;
        private Guna.UI2.WinForms.Guna2TextBox txtNombreGarante;
        private System.Windows.Forms.Label lblTelefonoGaranteCampo;
        private Guna.UI2.WinForms.Guna2TextBox txtTelefonoGarante;
        private Guna.UI2.WinForms.Guna2Button btnSeleccionarGarante;
        private Guna.UI2.WinForms.Guna2Button btnRegistrarNuevaPersona;
        private System.Windows.Forms.Label lblGaranteAsignadoTitulo;
        private System.Windows.Forms.DataGridView dgvGaranteAsignado;
        private Guna.UI2.WinForms.Guna2Button btnAgregarFamiliar;
        private Guna.UI2.WinForms.Guna2Button btnQuitarFamiliar;
        private System.Windows.Forms.DataGridView dgvFamiliares;
        private System.Windows.Forms.Label lblEmpresa;
        private Guna.UI2.WinForms.Guna2TextBox txtEmpresa;
        private System.Windows.Forms.Label lblCargoOcupacion;
        private Guna.UI2.WinForms.Guna2TextBox txtCargoOcupacion;
        private System.Windows.Forms.Label lblTiempoLaborando;
        private Guna.UI2.WinForms.Guna2TextBox txtTiempoLaborando;
        private System.Windows.Forms.Label lblSueldo;
        private Guna.UI2.WinForms.Guna2TextBox txtSueldo;
        private System.Windows.Forms.Label lblTelefonoEmpresa;
        private Guna.UI2.WinForms.Guna2TextBox txtTelefonoEmpresa;
        private System.Windows.Forms.Label lblDireccionEmpresa;
        private Guna.UI2.WinForms.Guna2TextBox txtDireccionEmpresa;
    }
}