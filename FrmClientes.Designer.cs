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
            this.pnlMainBody = new System.Windows.Forms.Panel();
            this.pnlSeparadorLista = new System.Windows.Forms.Panel();
            this.pnlCenterForm = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlSeccionDatosGenerales = new System.Windows.Forms.Panel();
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
            this.pnlSeccionDireccion = new System.Windows.Forms.Panel();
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
            this.pnlSeccionTelefonos = new System.Windows.Forms.Panel();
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
            this.pnlSeccionCrediticios = new System.Windows.Forms.Panel();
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
            this.pnlSeccionMasInfo = new System.Windows.Forms.Panel();
            this.pnlSubGarante = new System.Windows.Forms.Panel();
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
            this.pnlSubFamiliares = new System.Windows.Forms.Panel();
            this.btnAgregarFamiliar = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuitarFamiliar = new Guna.UI2.WinForms.Guna2Button();
            this.dgvFamiliares = new System.Windows.Forms.DataGridView();
            this.pnlSubLaboral = new System.Windows.Forms.Panel();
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
            this.pnlMasInfoSubTabs = new System.Windows.Forms.Panel();
            this.btnSubTabGarante = new Guna.UI2.WinForms.Guna2Button();
            this.btnSubTabFamiliares = new Guna.UI2.WinForms.Guna2Button();
            this.btnSubTabLaboral = new Guna.UI2.WinForms.Guna2Button();
            this.pnlAccionesCrud = new System.Windows.Forms.Panel();
            this.btnGuardar = new Guna.UI2.WinForms.Guna2Button();
            this.btnModificar = new Guna.UI2.WinForms.Guna2Button();
            this.btnNuevo = new Guna.UI2.WinForms.Guna2Button();
            this.btnLimpiar = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancelar = new Guna.UI2.WinForms.Guna2Button();
            this.pnlSubTabs = new System.Windows.Forms.Panel();
            this.btnSubDatosGenerales = new Guna.UI2.WinForms.Guna2Button();
            this.btnSubDireccion = new Guna.UI2.WinForms.Guna2Button();
            this.btnSubTelefonos = new Guna.UI2.WinForms.Guna2Button();
            this.btnSubCrediticios = new Guna.UI2.WinForms.Guna2Button();
            this.btnSubMasInfo = new Guna.UI2.WinForms.Guna2Button();
            this.pnlLeftLista = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvClientes = new System.Windows.Forms.DataGridView();
            this.lblResumenLista = new System.Windows.Forms.Label();
            this.txtBuscarLista = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlHeaderLista = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTituloLista = new System.Windows.Forms.Label();
            this.pnlBottomDetalle = new Guna.UI2.WinForms.Guna2Panel();
            this.btnTabFamiliares = new Guna.UI2.WinForms.Guna2Button();
            this.btnTabLaboral = new Guna.UI2.WinForms.Guna2Button();
            this.btnTabReferencias = new Guna.UI2.WinForms.Guna2Button();
            this.btnAgregarDetalle = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuitarDetalle = new Guna.UI2.WinForms.Guna2Button();
            this.dgvDetalleSecundario = new System.Windows.Forms.DataGridView();
            this.pnlTopHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTituloHeader = new System.Windows.Forms.Label();
            this.lblSubtituloHeader = new System.Windows.Forms.Label();
            this.txtBuscarGlobal = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnActualizar = new Guna.UI2.WinForms.Guna2Button();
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
            this.pnlWorkspace.SuspendLayout();
            this.pnlMainBody.SuspendLayout();
            this.pnlCenterForm.SuspendLayout();
            this.pnlSeccionDatosGenerales.SuspendLayout();
            this.pnlGaranteEncontrado.SuspendLayout();
            this.pnlSeccionDireccion.SuspendLayout();
            this.pnlDirInputsCard.SuspendLayout();
            this.pnlDirResumenCard.SuspendLayout();
            this.pnlSeccionTelefonos.SuspendLayout();
            this.pnlTelFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTelefonos)).BeginInit();
            this.pnlSeccionCrediticios.SuspendLayout();
            this.pnlCredFormCard.SuspendLayout();
            this.pnlCredInfoCard.SuspendLayout();
            this.pnlCredNota.SuspendLayout();
            this.pnlSeccionMasInfo.SuspendLayout();
            this.pnlSubGarante.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGaranteAsignado)).BeginInit();
            this.pnlSubFamiliares.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFamiliares)).BeginInit();
            this.pnlSubLaboral.SuspendLayout();
            this.pnlMasInfoSubTabs.SuspendLayout();
            this.pnlAccionesCrud.SuspendLayout();
            this.pnlSubTabs.SuspendLayout();
            this.pnlLeftLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).BeginInit();
            this.pnlHeaderLista.SuspendLayout();
            this.pnlBottomDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleSecundario)).BeginInit();
            this.pnlTopHeader.SuspendLayout();
            this.pnlNavSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlWorkspace
            // 
            this.pnlWorkspace.AutoScroll = false;
            this.pnlWorkspace.Controls.Add(this.pnlMainBody);
            this.pnlWorkspace.Controls.Add(this.pnlTopHeader);
            this.pnlWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlWorkspace.Location = new System.Drawing.Point(242, 0);
            this.pnlWorkspace.Name = "pnlWorkspace";
            this.pnlWorkspace.Size = new System.Drawing.Size(1423, 1050);
            this.pnlWorkspace.TabIndex = 0;
            // 
            // pnlMainBody
            // 
            this.pnlMainBody.AutoScroll = true;
            this.pnlMainBody.BackColor = System.Drawing.Color.White;
            this.pnlMainBody.Controls.Add(this.pnlLeftLista);
            this.pnlMainBody.Controls.Add(this.pnlSeparadorLista);
            this.pnlMainBody.Controls.Add(this.pnlCenterForm);
            this.pnlMainBody.Controls.Add(this.pnlBottomDetalle);
            this.pnlMainBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainBody.Location = new System.Drawing.Point(0, 92);
            this.pnlMainBody.Name = "pnlMainBody";
            this.pnlMainBody.Size = new System.Drawing.Size(1423, 958);
            this.pnlMainBody.TabIndex = 0;
            // 
            // pnlCenterForm
            // 
            this.pnlCenterForm.BackColor = System.Drawing.Color.Transparent;
            this.pnlCenterForm.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(226)))), ((int)(((byte)(236)))));
            this.pnlCenterForm.BorderRadius = 12;
            this.pnlCenterForm.BorderThickness = 1;
            this.pnlCenterForm.Controls.Add(this.pnlSeccionDatosGenerales);
            this.pnlCenterForm.Controls.Add(this.pnlSeccionDireccion);
            this.pnlCenterForm.Controls.Add(this.pnlSeccionTelefonos);
            this.pnlCenterForm.Controls.Add(this.pnlSeccionCrediticios);
            this.pnlCenterForm.Controls.Add(this.pnlSeccionMasInfo);
            this.pnlCenterForm.Controls.Add(this.pnlAccionesCrud);
            this.pnlCenterForm.Controls.Add(this.pnlSubTabs);
            this.pnlCenterForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCenterForm.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCenterForm.Location = new System.Drawing.Point(0, 0);
            this.pnlCenterForm.Name = "pnlCenterForm";
            this.pnlCenterForm.Size = new System.Drawing.Size(1423, 716);
            this.pnlCenterForm.TabIndex = 0;
            // 
            // pnlSeccionDatosGenerales
            // 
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
            this.pnlSeccionDatosGenerales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSeccionDatosGenerales.Location = new System.Drawing.Point(0, 55);
            this.pnlSeccionDatosGenerales.Name = "pnlSeccionDatosGenerales";
            this.pnlSeccionDatosGenerales.Size = new System.Drawing.Size(1119, 601);
            this.pnlSeccionDatosGenerales.TabIndex = 0;
            // 
            // lblTipoDoc
            // 
            this.lblTipoDoc.AutoSize = true;
            this.lblTipoDoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTipoDoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTipoDoc.Location = new System.Drawing.Point(34, 36);
            this.lblTipoDoc.Name = "lblTipoDoc";
            this.lblTipoDoc.Size = new System.Drawing.Size(208, 25);
            this.lblTipoDoc.TabIndex = 0;
            this.lblTipoDoc.Text = "Tipo de Documento: *";
            // 
            // lblNumDoc
            // 
            this.lblNumDoc.AutoSize = true;
            this.lblNumDoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNumDoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNumDoc.Location = new System.Drawing.Point(34, 92);
            this.lblNumDoc.Name = "lblNumDoc";
            this.lblNumDoc.Size = new System.Drawing.Size(242, 25);
            this.lblNumDoc.TabIndex = 1;
            this.lblNumDoc.Text = "Número de Documento: *";
            // 
            // lblNombres
            // 
            this.lblNombres.AutoSize = true;
            this.lblNombres.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNombres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNombres.Location = new System.Drawing.Point(34, 148);
            this.lblNombres.Name = "lblNombres";
            this.lblNombres.Size = new System.Drawing.Size(113, 25);
            this.lblNombres.TabIndex = 2;
            this.lblNombres.Text = "Nombres: *";
            // 
            // lblApellidos
            // 
            this.lblApellidos.AutoSize = true;
            this.lblApellidos.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblApellidos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblApellidos.Location = new System.Drawing.Point(34, 204);
            this.lblApellidos.Name = "lblApellidos";
            this.lblApellidos.Size = new System.Drawing.Size(113, 25);
            this.lblApellidos.TabIndex = 3;
            this.lblApellidos.Text = "Apellidos: *";
            // 
            // lblNacionalidad
            // 
            this.lblNacionalidad.AutoSize = true;
            this.lblNacionalidad.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNacionalidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNacionalidad.Location = new System.Drawing.Point(34, 260);
            this.lblNacionalidad.Name = "lblNacionalidad";
            this.lblNacionalidad.Size = new System.Drawing.Size(148, 25);
            this.lblNacionalidad.TabIndex = 4;
            this.lblNacionalidad.Text = "Nacionalidad: *";
            // 
            // lblFechaNac
            // 
            this.lblFechaNac.AutoSize = true;
            this.lblFechaNac.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFechaNac.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblFechaNac.Location = new System.Drawing.Point(34, 316);
            this.lblFechaNac.Name = "lblFechaNac";
            this.lblFechaNac.Size = new System.Drawing.Size(215, 25);
            this.lblFechaNac.TabIndex = 5;
            this.lblFechaNac.Text = "Fecha de Nacimiento: *";
            // 
            // lblEstadoCivil
            // 
            this.lblEstadoCivil.AutoSize = true;
            this.lblEstadoCivil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoCivil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblEstadoCivil.Location = new System.Drawing.Point(34, 372);
            this.lblEstadoCivil.Name = "lblEstadoCivil";
            this.lblEstadoCivil.Size = new System.Drawing.Size(132, 25);
            this.lblEstadoCivil.TabIndex = 6;
            this.lblEstadoCivil.Text = "Estado Civil: *";
            // 
            // lblCorreo
            // 
            this.lblCorreo.AutoSize = true;
            this.lblCorreo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCorreo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblCorreo.Location = new System.Drawing.Point(34, 428);
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Size = new System.Drawing.Size(183, 25);
            this.lblCorreo.TabIndex = 7;
            this.lblCorreo.Text = "Correo Electrónico:";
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
            this.cmbTipoDocumento.Name = "cmbTipoDocumento";
            this.cmbTipoDocumento.Size = new System.Drawing.Size(300, 36);
            this.cmbTipoDocumento.TabIndex = 8;
            // 
            // lblDocOk
            // 
            this.lblDocOk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblDocOk.Font = new System.Drawing.Font("Segoe UI Symbol", 12F, System.Drawing.FontStyle.Bold);
            this.lblDocOk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblDocOk.Location = new System.Drawing.Point(538, 92);
            this.lblDocOk.Name = "lblDocOk";
            this.lblDocOk.Size = new System.Drawing.Size(26, 28);
            this.lblDocOk.TabIndex = 9;
            this.lblDocOk.Text = "✔";
            this.lblDocOk.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDocOk.Visible = false;
            // 
            // txtNumeroDocumento
            // 
            this.txtNumeroDocumento.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtNumeroDocumento.BorderRadius = 6;
            this.txtNumeroDocumento.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNumeroDocumento.DefaultText = "";
            this.txtNumeroDocumento.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNumeroDocumento.Location = new System.Drawing.Point(270, 84);
            this.txtNumeroDocumento.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtNumeroDocumento.Name = "txtNumeroDocumento";
            this.txtNumeroDocumento.PlaceholderText = "000-0000000-0";
            this.txtNumeroDocumento.SelectedText = "";
            this.txtNumeroDocumento.Size = new System.Drawing.Size(300, 44);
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
            this.txtNombres.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtNombres.Name = "txtNombres";
            this.txtNombres.PlaceholderText = "Ingrese los nombres";
            this.txtNombres.SelectedText = "";
            this.txtNombres.Size = new System.Drawing.Size(300, 44);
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
            this.txtApellidos.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtApellidos.Name = "txtApellidos";
            this.txtApellidos.PlaceholderText = "Ingrese los apellidos";
            this.txtApellidos.SelectedText = "";
            this.txtApellidos.Size = new System.Drawing.Size(300, 44);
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
            this.cmbNacionalidad.Name = "cmbNacionalidad";
            this.cmbNacionalidad.Size = new System.Drawing.Size(300, 36);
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
            this.dtpFechaNacimiento.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpFechaNacimiento.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            this.dtpFechaNacimiento.ShowCheckBox = true;
            this.dtpFechaNacimiento.Size = new System.Drawing.Size(300, 40);
            this.dtpFechaNacimiento.TabIndex = 14;
            this.dtpFechaNacimiento.Value = new System.DateTime(2026, 12, 6, 23, 0, 47, 731);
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
            this.cmbEstadoCivil.Name = "cmbEstadoCivil";
            this.cmbEstadoCivil.Size = new System.Drawing.Size(300, 36);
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
            this.txtCorreo.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.PlaceholderText = "correo@ejemplo.com";
            this.txtCorreo.SelectedText = "";
            this.txtCorreo.Size = new System.Drawing.Size(300, 44);
            this.txtCorreo.TabIndex = 16;
            // 
            // lblGarante
            // 
            this.lblGarante.AutoSize = true;
            this.lblGarante.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblGarante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblGarante.Location = new System.Drawing.Point(640, 28);
            this.lblGarante.Name = "lblGarante";
            this.lblGarante.Size = new System.Drawing.Size(139, 30);
            this.lblGarante.TabIndex = 17;
            this.lblGarante.Text = "🤝  Garante";
            // 
            // lblDocGaranteDG
            // 
            this.lblDocGaranteDG.AutoSize = true;
            this.lblDocGaranteDG.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDocGaranteDG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDocGaranteDG.Location = new System.Drawing.Point(640, 72);
            this.lblDocGaranteDG.Name = "lblDocGaranteDG";
            this.lblDocGaranteDG.Size = new System.Drawing.Size(230, 25);
            this.lblDocGaranteDG.TabIndex = 18;
            this.lblDocGaranteDG.Text = "Documento del Garante:";
            // 
            // txtDocGarante
            // 
            this.txtDocGarante.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtDocGarante.BorderRadius = 6;
            this.txtDocGarante.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDocGarante.DefaultText = "";
            this.txtDocGarante.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDocGarante.Location = new System.Drawing.Point(640, 100);
            this.txtDocGarante.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtDocGarante.Name = "txtDocGarante";
            this.txtDocGarante.PlaceholderText = "000-0000000-0";
            this.txtDocGarante.SelectedText = "";
            this.txtDocGarante.Size = new System.Drawing.Size(300, 44);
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
            this.btnBuscarGaranteDG.Name = "btnBuscarGaranteDG";
            this.btnBuscarGaranteDG.Size = new System.Drawing.Size(60, 44);
            this.btnBuscarGaranteDG.TabIndex = 20;
            this.btnBuscarGaranteDG.Text = "🔍";
            // 
            // pnlGaranteEncontrado
            // 
            this.pnlGaranteEncontrado.BackColor = System.Drawing.Color.Transparent;
            this.pnlGaranteEncontrado.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(243)))), ((int)(((byte)(208)))));
            this.pnlGaranteEncontrado.BorderRadius = 8;
            this.pnlGaranteEncontrado.BorderThickness = 1;
            this.pnlGaranteEncontrado.Controls.Add(this.lblGaranteTitulo);
            this.pnlGaranteEncontrado.Controls.Add(this.lblGaranteNombre);
            this.pnlGaranteEncontrado.Controls.Add(this.btnVerGarante);
            this.pnlGaranteEncontrado.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.pnlGaranteEncontrado.Location = new System.Drawing.Point(640, 160);
            this.pnlGaranteEncontrado.Name = "pnlGaranteEncontrado";
            this.pnlGaranteEncontrado.Size = new System.Drawing.Size(420, 86);
            this.pnlGaranteEncontrado.TabIndex = 21;
            this.pnlGaranteEncontrado.Visible = false;
            // 
            // lblGaranteTitulo
            // 
            this.lblGaranteTitulo.AutoSize = true;
            this.lblGaranteTitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGaranteTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblGaranteTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblGaranteTitulo.Name = "lblGaranteTitulo";
            this.lblGaranteTitulo.Size = new System.Drawing.Size(224, 25);
            this.lblGaranteTitulo.TabIndex = 0;
            this.lblGaranteTitulo.Text = "✔  Garante encontrado";
            // 
            // lblGaranteNombre
            // 
            this.lblGaranteNombre.AutoSize = true;
            this.lblGaranteNombre.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblGaranteNombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblGaranteNombre.Location = new System.Drawing.Point(14, 44);
            this.lblGaranteNombre.Name = "lblGaranteNombre";
            this.lblGaranteNombre.Size = new System.Drawing.Size(0, 30);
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
            this.btnVerGarante.Name = "btnVerGarante";
            this.btnVerGarante.Size = new System.Drawing.Size(106, 38);
            this.btnVerGarante.TabIndex = 2;
            this.btnVerGarante.Text = "Ver Datos";
            // 
            // lblEstadoClienteDG
            // 
            this.lblEstadoClienteDG.AutoSize = true;
            this.lblEstadoClienteDG.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoClienteDG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblEstadoClienteDG.Location = new System.Drawing.Point(640, 270);
            this.lblEstadoClienteDG.Name = "lblEstadoClienteDG";
            this.lblEstadoClienteDG.Size = new System.Drawing.Size(174, 25);
            this.lblEstadoClienteDG.TabIndex = 22;
            this.lblEstadoClienteDG.Text = "Estado del Cliente:";
            // 
            // swEstadoClienteDG
            // 
            this.swEstadoClienteDG.Checked = true;
            this.swEstadoClienteDG.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.swEstadoClienteDG.Location = new System.Drawing.Point(640, 302);
            this.swEstadoClienteDG.Name = "swEstadoClienteDG";
            this.swEstadoClienteDG.Size = new System.Drawing.Size(58, 30);
            this.swEstadoClienteDG.TabIndex = 23;
            // 
            // lblEstadoTextoDG
            // 
            this.lblEstadoTextoDG.AutoSize = true;
            this.lblEstadoTextoDG.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoTextoDG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblEstadoTextoDG.Location = new System.Drawing.Point(712, 304);
            this.lblEstadoTextoDG.Name = "lblEstadoTextoDG";
            this.lblEstadoTextoDG.Size = new System.Drawing.Size(68, 25);
            this.lblEstadoTextoDG.TabIndex = 24;
            this.lblEstadoTextoDG.Text = "Activo";
            // 
            // lblLimiteCreditoDG
            // 
            this.lblLimiteCreditoDG.AutoSize = true;
            this.lblLimiteCreditoDG.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLimiteCreditoDG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblLimiteCreditoDG.Location = new System.Drawing.Point(640, 352);
            this.lblLimiteCreditoDG.Name = "lblLimiteCreditoDG";
            this.lblLimiteCreditoDG.Size = new System.Drawing.Size(169, 25);
            this.lblLimiteCreditoDG.TabIndex = 25;
            this.lblLimiteCreditoDG.Text = "Límite de Crédito:";
            // 
            // lblPrefijoRDDG
            // 
            this.lblPrefijoRDDG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblPrefijoRDDG.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPrefijoRDDG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPrefijoRDDG.Location = new System.Drawing.Point(640, 380);
            this.lblPrefijoRDDG.Name = "lblPrefijoRDDG";
            this.lblPrefijoRDDG.Size = new System.Drawing.Size(60, 44);
            this.lblPrefijoRDDG.TabIndex = 26;
            this.lblPrefijoRDDG.Text = "RD$";
            this.lblPrefijoRDDG.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtLimiteCreditoDG
            // 
            this.txtLimiteCreditoDG.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtLimiteCreditoDG.BorderRadius = 6;
            this.txtLimiteCreditoDG.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLimiteCreditoDG.DefaultText = "";
            this.txtLimiteCreditoDG.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLimiteCreditoDG.Location = new System.Drawing.Point(700, 380);
            this.txtLimiteCreditoDG.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtLimiteCreditoDG.Name = "txtLimiteCreditoDG";
            this.txtLimiteCreditoDG.PlaceholderText = "0.00";
            this.txtLimiteCreditoDG.SelectedText = "";
            this.txtLimiteCreditoDG.Size = new System.Drawing.Size(300, 44);
            this.txtLimiteCreditoDG.TabIndex = 27;
            // 
            // lblClasificacionDG
            // 
            this.lblClasificacionDG.AutoSize = true;
            this.lblClasificacionDG.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblClasificacionDG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblClasificacionDG.Location = new System.Drawing.Point(640, 438);
            this.lblClasificacionDG.Name = "lblClasificacionDG";
            this.lblClasificacionDG.Size = new System.Drawing.Size(126, 25);
            this.lblClasificacionDG.TabIndex = 28;
            this.lblClasificacionDG.Text = "Clasificación:";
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
            this.cmbClasificacionDG.Name = "cmbClasificacionDG";
            this.cmbClasificacionDG.Size = new System.Drawing.Size(360, 36);
            this.cmbClasificacionDG.TabIndex = 29;
            // 
            // pnlSeccionDireccion
            // 
            this.pnlSeccionDireccion.Controls.Add(this.lblTituloSeccionDir);
            this.pnlSeccionDireccion.Controls.Add(this.pnlDirInputsCard);
            this.pnlSeccionDireccion.Controls.Add(this.pnlDirResumenCard);
            this.pnlSeccionDireccion.Controls.Add(this.btnDirGuardar);
            this.pnlSeccionDireccion.Controls.Add(this.btnDirLimpiar);
            this.pnlSeccionDireccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSeccionDireccion.Location = new System.Drawing.Point(0, 55);
            this.pnlSeccionDireccion.Name = "pnlSeccionDireccion";
            this.pnlSeccionDireccion.Size = new System.Drawing.Size(1119, 601);
            this.pnlSeccionDireccion.TabIndex = 1;
            this.pnlSeccionDireccion.Visible = false;
            // 
            // lblTituloSeccionDir
            // 
            this.lblTituloSeccionDir.AutoSize = true;
            this.lblTituloSeccionDir.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloSeccionDir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTituloSeccionDir.Location = new System.Drawing.Point(18, 12);
            this.lblTituloSeccionDir.Name = "lblTituloSeccionDir";
            this.lblTituloSeccionDir.Size = new System.Drawing.Size(171, 32);
            this.lblTituloSeccionDir.TabIndex = 0;
            this.lblTituloSeccionDir.Text = "📍  Dirección";
            // 
            // pnlDirInputsCard
            // 
            this.pnlDirInputsCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlDirInputsCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pnlDirInputsCard.BorderRadius = 10;
            this.pnlDirInputsCard.BorderThickness = 1;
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
            this.pnlDirInputsCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlDirInputsCard.Location = new System.Drawing.Point(18, 55);
            this.pnlDirInputsCard.Name = "pnlDirInputsCard";
            this.pnlDirInputsCard.Size = new System.Drawing.Size(600, 460);
            this.pnlDirInputsCard.TabIndex = 1;
            // 
            // lblDirProvincia
            // 
            this.lblDirProvincia.AutoSize = true;
            this.lblDirProvincia.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDirProvincia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDirProvincia.Location = new System.Drawing.Point(18, 14);
            this.lblDirProvincia.Name = "lblDirProvincia";
            this.lblDirProvincia.Size = new System.Drawing.Size(91, 25);
            this.lblDirProvincia.TabIndex = 0;
            this.lblDirProvincia.Text = "Provincia";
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
            this.cmbProvincia.Location = new System.Drawing.Point(18, 44);
            this.cmbProvincia.Name = "cmbProvincia";
            this.cmbProvincia.Size = new System.Drawing.Size(564, 36);
            this.cmbProvincia.TabIndex = 1;
            // 
            // lblDirMunicipio
            // 
            this.lblDirMunicipio.AutoSize = true;
            this.lblDirMunicipio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDirMunicipio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDirMunicipio.Location = new System.Drawing.Point(18, 96);
            this.lblDirMunicipio.Name = "lblDirMunicipio";
            this.lblDirMunicipio.Size = new System.Drawing.Size(97, 25);
            this.lblDirMunicipio.TabIndex = 2;
            this.lblDirMunicipio.Text = "Municipio";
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
            this.cmbMunicipio.Location = new System.Drawing.Point(18, 126);
            this.cmbMunicipio.Name = "cmbMunicipio";
            this.cmbMunicipio.Size = new System.Drawing.Size(564, 36);
            this.cmbMunicipio.TabIndex = 3;
            // 
            // lblDirSector
            // 
            this.lblDirSector.AutoSize = true;
            this.lblDirSector.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDirSector.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDirSector.Location = new System.Drawing.Point(18, 178);
            this.lblDirSector.Name = "lblDirSector";
            this.lblDirSector.Size = new System.Drawing.Size(138, 25);
            this.lblDirSector.TabIndex = 4;
            this.lblDirSector.Text = "Sector o barrio";
            // 
            // txtSector
            // 
            this.txtSector.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtSector.BorderRadius = 6;
            this.txtSector.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSector.DefaultText = "";
            this.txtSector.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSector.Location = new System.Drawing.Point(18, 208);
            this.txtSector.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtSector.Name = "txtSector";
            this.txtSector.PlaceholderText = "Ej. Los Jardines";
            this.txtSector.SelectedText = "";
            this.txtSector.Size = new System.Drawing.Size(564, 44);
            this.txtSector.TabIndex = 5;
            // 
            // lblDireccion
            // 
            this.lblDireccion.AutoSize = true;
            this.lblDireccion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDireccion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDireccion.Location = new System.Drawing.Point(18, 268);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Size = new System.Drawing.Size(139, 25);
            this.lblDireccion.TabIndex = 6;
            this.lblDireccion.Text = "Calle y número";
            // 
            // txtDireccion
            // 
            this.txtDireccion.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtDireccion.BorderRadius = 6;
            this.txtDireccion.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDireccion.DefaultText = "";
            this.txtDireccion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDireccion.Location = new System.Drawing.Point(18, 298);
            this.txtDireccion.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.PlaceholderText = "Ej. Calle 5, Casa 12";
            this.txtDireccion.SelectedText = "";
            this.txtDireccion.Size = new System.Drawing.Size(564, 44);
            this.txtDireccion.TabIndex = 7;
            // 
            // lblReferenciaDir
            // 
            this.lblReferenciaDir.AutoSize = true;
            this.lblReferenciaDir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblReferenciaDir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblReferenciaDir.Location = new System.Drawing.Point(18, 358);
            this.lblReferenciaDir.Name = "lblReferenciaDir";
            this.lblReferenciaDir.Size = new System.Drawing.Size(216, 25);
            this.lblReferenciaDir.TabIndex = 8;
            this.lblReferenciaDir.Text = "Referencia de ubicación";
            // 
            // txtReferenciaDireccion
            // 
            this.txtReferenciaDireccion.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtReferenciaDireccion.BorderRadius = 6;
            this.txtReferenciaDireccion.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtReferenciaDireccion.DefaultText = "";
            this.txtReferenciaDireccion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtReferenciaDireccion.Location = new System.Drawing.Point(18, 388);
            this.txtReferenciaDireccion.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtReferenciaDireccion.Multiline = true;
            this.txtReferenciaDireccion.Name = "txtReferenciaDireccion";
            this.txtReferenciaDireccion.PlaceholderText = "Ej. Frente al supermercado";
            this.txtReferenciaDireccion.SelectedText = "";
            this.txtReferenciaDireccion.Size = new System.Drawing.Size(564, 64);
            this.txtReferenciaDireccion.TabIndex = 9;
            // 
            // pnlDirResumenCard
            // 
            this.pnlDirResumenCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlDirResumenCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.pnlDirResumenCard.BorderRadius = 10;
            this.pnlDirResumenCard.BorderThickness = 1;
            this.pnlDirResumenCard.Controls.Add(this.lblTituloDirRegistrada);
            this.pnlDirResumenCard.Controls.Add(this.lblResDirProvincia);
            this.pnlDirResumenCard.Controls.Add(this.lblResDirMunicipio);
            this.pnlDirResumenCard.Controls.Add(this.lblResDirSector);
            this.pnlDirResumenCard.Controls.Add(this.lblResDirCalle);
            this.pnlDirResumenCard.Controls.Add(this.lblResDirReferencia);
            this.pnlDirResumenCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.pnlDirResumenCard.Location = new System.Drawing.Point(634, 55);
            this.pnlDirResumenCard.Name = "pnlDirResumenCard";
            this.pnlDirResumenCard.Size = new System.Drawing.Size(434, 270);
            this.pnlDirResumenCard.TabIndex = 2;
            // 
            // lblTituloDirRegistrada
            // 
            this.lblTituloDirRegistrada.AutoSize = true;
            this.lblTituloDirRegistrada.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTituloDirRegistrada.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblTituloDirRegistrada.Location = new System.Drawing.Point(20, 18);
            this.lblTituloDirRegistrada.Name = "lblTituloDirRegistrada";
            this.lblTituloDirRegistrada.Size = new System.Drawing.Size(251, 30);
            this.lblTituloDirRegistrada.TabIndex = 0;
            this.lblTituloDirRegistrada.Text = "📍  Dirección registrada";
            // 
            // lblResDirProvincia
            // 
            this.lblResDirProvincia.AutoSize = true;
            this.lblResDirProvincia.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblResDirProvincia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblResDirProvincia.Location = new System.Drawing.Point(20, 64);
            this.lblResDirProvincia.Name = "lblResDirProvincia";
            this.lblResDirProvincia.Size = new System.Drawing.Size(94, 25);
            this.lblResDirProvincia.TabIndex = 1;
            this.lblResDirProvincia.Text = "Provincia:";
            // 
            // lblResDirMunicipio
            // 
            this.lblResDirMunicipio.AutoSize = true;
            this.lblResDirMunicipio.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblResDirMunicipio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblResDirMunicipio.Location = new System.Drawing.Point(20, 104);
            this.lblResDirMunicipio.Name = "lblResDirMunicipio";
            this.lblResDirMunicipio.Size = new System.Drawing.Size(101, 25);
            this.lblResDirMunicipio.TabIndex = 2;
            this.lblResDirMunicipio.Text = "Municipio:";
            // 
            // lblResDirSector
            // 
            this.lblResDirSector.AutoSize = true;
            this.lblResDirSector.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblResDirSector.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblResDirSector.Location = new System.Drawing.Point(20, 144);
            this.lblResDirSector.Name = "lblResDirSector";
            this.lblResDirSector.Size = new System.Drawing.Size(69, 25);
            this.lblResDirSector.TabIndex = 3;
            this.lblResDirSector.Text = "Sector:";
            // 
            // lblResDirCalle
            // 
            this.lblResDirCalle.AutoSize = true;
            this.lblResDirCalle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblResDirCalle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblResDirCalle.Location = new System.Drawing.Point(20, 184);
            this.lblResDirCalle.Name = "lblResDirCalle";
            this.lblResDirCalle.Size = new System.Drawing.Size(58, 25);
            this.lblResDirCalle.TabIndex = 4;
            this.lblResDirCalle.Text = "Calle:";
            // 
            // lblResDirReferencia
            // 
            this.lblResDirReferencia.AutoSize = true;
            this.lblResDirReferencia.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblResDirReferencia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblResDirReferencia.Location = new System.Drawing.Point(20, 224);
            this.lblResDirReferencia.Name = "lblResDirReferencia";
            this.lblResDirReferencia.Size = new System.Drawing.Size(104, 25);
            this.lblResDirReferencia.TabIndex = 5;
            this.lblResDirReferencia.Text = "Referencia:";
            // 
            // btnDirGuardar
            // 
            this.btnDirGuardar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDirGuardar.BorderRadius = 8;
            this.btnDirGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDirGuardar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnDirGuardar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDirGuardar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDirGuardar.Location = new System.Drawing.Point(662, 524);
            this.btnDirGuardar.Name = "btnDirGuardar";
            this.btnDirGuardar.Size = new System.Drawing.Size(200, 46);
            this.btnDirGuardar.TabIndex = 3;
            this.btnDirGuardar.Text = "💾  Guardar";
            // 
            // btnDirLimpiar
            // 
            this.btnDirLimpiar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDirLimpiar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnDirLimpiar.BorderRadius = 8;
            this.btnDirLimpiar.BorderThickness = 1;
            this.btnDirLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDirLimpiar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnDirLimpiar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDirLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnDirLimpiar.Location = new System.Drawing.Point(878, 524);
            this.btnDirLimpiar.Name = "btnDirLimpiar";
            this.btnDirLimpiar.Size = new System.Drawing.Size(200, 46);
            this.btnDirLimpiar.TabIndex = 4;
            this.btnDirLimpiar.Text = "⟳  Limpiar";
            // 
            // pnlSeccionTelefonos
            // 
            this.pnlSeccionTelefonos.Controls.Add(this.lblTituloSeccionTel);
            this.pnlSeccionTelefonos.Controls.Add(this.pnlTelFormCard);
            this.pnlSeccionTelefonos.Controls.Add(this.btnAgregarTelefono);
            this.pnlSeccionTelefonos.Controls.Add(this.btnModificarTelefono);
            this.pnlSeccionTelefonos.Controls.Add(this.btnQuitarTelefono);
            this.pnlSeccionTelefonos.Controls.Add(this.lblListaTelefonos);
            this.pnlSeccionTelefonos.Controls.Add(this.dgvTelefonos);
            this.pnlSeccionTelefonos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSeccionTelefonos.Location = new System.Drawing.Point(0, 55);
            this.pnlSeccionTelefonos.Name = "pnlSeccionTelefonos";
            this.pnlSeccionTelefonos.Size = new System.Drawing.Size(1119, 601);
            this.pnlSeccionTelefonos.TabIndex = 2;
            this.pnlSeccionTelefonos.Visible = false;
            // 
            // lblTituloSeccionTel
            // 
            this.lblTituloSeccionTel.AutoSize = true;
            this.lblTituloSeccionTel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloSeccionTel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTituloSeccionTel.Location = new System.Drawing.Point(18, 12);
            this.lblTituloSeccionTel.Name = "lblTituloSeccionTel";
            this.lblTituloSeccionTel.Size = new System.Drawing.Size(172, 32);
            this.lblTituloSeccionTel.TabIndex = 0;
            this.lblTituloSeccionTel.Text = "📞  Teléfonos";
            // 
            // pnlTelFormCard
            // 
            this.pnlTelFormCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlTelFormCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pnlTelFormCard.BorderRadius = 10;
            this.pnlTelFormCard.BorderThickness = 1;
            this.pnlTelFormCard.Controls.Add(this.lblTipoTel);
            this.pnlTelFormCard.Controls.Add(this.cmbTipoTelefono);
            this.pnlTelFormCard.Controls.Add(this.lblNumTel);
            this.pnlTelFormCard.Controls.Add(this.txtNumeroTelefono);
            this.pnlTelFormCard.Controls.Add(this.chkTelefonoPrincipal);
            this.pnlTelFormCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTelFormCard.Location = new System.Drawing.Point(18, 55);
            this.pnlTelFormCard.Name = "pnlTelFormCard";
            this.pnlTelFormCard.Size = new System.Drawing.Size(776, 150);
            this.pnlTelFormCard.TabIndex = 1;
            // 
            // lblTipoTel
            // 
            this.lblTipoTel.AutoSize = true;
            this.lblTipoTel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipoTel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTipoTel.Location = new System.Drawing.Point(18, 16);
            this.lblTipoTel.Name = "lblTipoTel";
            this.lblTipoTel.Size = new System.Drawing.Size(153, 25);
            this.lblTipoTel.TabIndex = 0;
            this.lblTipoTel.Text = "Tipo de teléfono";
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
            this.cmbTipoTelefono.Name = "cmbTipoTelefono";
            this.cmbTipoTelefono.Size = new System.Drawing.Size(303, 36);
            this.cmbTipoTelefono.TabIndex = 1;
            // 
            // lblNumTel
            // 
            this.lblNumTel.AutoSize = true;
            this.lblNumTel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNumTel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNumTel.Location = new System.Drawing.Point(340, 16);
            this.lblNumTel.Name = "lblNumTel";
            this.lblNumTel.Size = new System.Drawing.Size(81, 25);
            this.lblNumTel.TabIndex = 2;
            this.lblNumTel.Text = "Número";
            // 
            // txtNumeroTelefono
            // 
            this.txtNumeroTelefono.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtNumeroTelefono.BorderRadius = 6;
            this.txtNumeroTelefono.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNumeroTelefono.DefaultText = "";
            this.txtNumeroTelefono.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNumeroTelefono.Location = new System.Drawing.Point(340, 44);
            this.txtNumeroTelefono.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtNumeroTelefono.Name = "txtNumeroTelefono";
            this.txtNumeroTelefono.PlaceholderText = "809-555-1234";
            this.txtNumeroTelefono.SelectedText = "";
            this.txtNumeroTelefono.Size = new System.Drawing.Size(414, 44);
            this.txtNumeroTelefono.TabIndex = 3;
            // 
            // chkTelefonoPrincipal
            // 
            this.chkTelefonoPrincipal.AutoSize = true;
            this.chkTelefonoPrincipal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkTelefonoPrincipal.Location = new System.Drawing.Point(18, 104);
            this.chkTelefonoPrincipal.Name = "chkTelefonoPrincipal";
            this.chkTelefonoPrincipal.Size = new System.Drawing.Size(189, 29);
            this.chkTelefonoPrincipal.TabIndex = 4;
            this.chkTelefonoPrincipal.Text = "Teléfono principal";
            // 
            // btnAgregarTelefono
            // 
            this.btnAgregarTelefono.BorderRadius = 8;
            this.btnAgregarTelefono.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarTelefono.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnAgregarTelefono.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAgregarTelefono.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAgregarTelefono.Location = new System.Drawing.Point(810, 55);
            this.btnAgregarTelefono.Name = "btnAgregarTelefono";
            this.btnAgregarTelefono.Size = new System.Drawing.Size(256, 44);
            this.btnAgregarTelefono.TabIndex = 2;
            this.btnAgregarTelefono.Text = "+  Agregar";
            // 
            // btnModificarTelefono
            // 
            this.btnModificarTelefono.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnModificarTelefono.BorderRadius = 8;
            this.btnModificarTelefono.BorderThickness = 1;
            this.btnModificarTelefono.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModificarTelefono.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnModificarTelefono.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnModificarTelefono.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnModificarTelefono.Location = new System.Drawing.Point(810, 106);
            this.btnModificarTelefono.Name = "btnModificarTelefono";
            this.btnModificarTelefono.Size = new System.Drawing.Size(256, 44);
            this.btnModificarTelefono.TabIndex = 3;
            this.btnModificarTelefono.Text = "✎  Modificar";
            // 
            // btnQuitarTelefono
            // 
            this.btnQuitarTelefono.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(202)))), ((int)(((byte)(202)))));
            this.btnQuitarTelefono.BorderRadius = 8;
            this.btnQuitarTelefono.BorderThickness = 1;
            this.btnQuitarTelefono.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuitarTelefono.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnQuitarTelefono.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQuitarTelefono.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnQuitarTelefono.Location = new System.Drawing.Point(810, 157);
            this.btnQuitarTelefono.Name = "btnQuitarTelefono";
            this.btnQuitarTelefono.Size = new System.Drawing.Size(256, 44);
            this.btnQuitarTelefono.TabIndex = 4;
            this.btnQuitarTelefono.Text = "🗑  Eliminar";
            // 
            // lblListaTelefonos
            // 
            this.lblListaTelefonos.AutoSize = true;
            this.lblListaTelefonos.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblListaTelefonos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblListaTelefonos.Location = new System.Drawing.Point(18, 225);
            this.lblListaTelefonos.Name = "lblListaTelefonos";
            this.lblListaTelefonos.Size = new System.Drawing.Size(186, 30);
            this.lblListaTelefonos.TabIndex = 5;
            this.lblListaTelefonos.Text = "Lista de teléfonos";
            // 
            // dgvTelefonos
            // 
            this.dgvTelefonos.AllowUserToAddRows = false;
            this.dgvTelefonos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTelefonos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTelefonos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvTelefonos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTelefonos.ColumnHeadersHeight = 36;
            this.dgvTelefonos.Location = new System.Drawing.Point(18, 262);
            this.dgvTelefonos.MultiSelect = false;
            this.dgvTelefonos.Name = "dgvTelefonos";
            this.dgvTelefonos.ReadOnly = true;
            this.dgvTelefonos.RowHeadersVisible = false;
            this.dgvTelefonos.RowHeadersWidth = 62;
            this.dgvTelefonos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTelefonos.Size = new System.Drawing.Size(1070, 314);
            this.dgvTelefonos.TabIndex = 6;
            // 
            // pnlSeccionCrediticios
            // 
            this.pnlSeccionCrediticios.Controls.Add(this.lblTituloSeccionCred);
            this.pnlSeccionCrediticios.Controls.Add(this.pnlCredFormCard);
            this.pnlSeccionCrediticios.Controls.Add(this.pnlCredInfoCard);
            this.pnlSeccionCrediticios.Controls.Add(this.pnlCredNota);
            this.pnlSeccionCrediticios.Controls.Add(this.btnCredGuardar);
            this.pnlSeccionCrediticios.Controls.Add(this.btnCredLimpiar);
            this.pnlSeccionCrediticios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSeccionCrediticios.Location = new System.Drawing.Point(0, 55);
            this.pnlSeccionCrediticios.Name = "pnlSeccionCrediticios";
            this.pnlSeccionCrediticios.Size = new System.Drawing.Size(1119, 601);
            this.pnlSeccionCrediticios.TabIndex = 3;
            this.pnlSeccionCrediticios.Visible = false;
            // 
            // lblTituloSeccionCred
            // 
            this.lblTituloSeccionCred.AutoSize = true;
            this.lblTituloSeccionCred.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloSeccionCred.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTituloSeccionCred.Location = new System.Drawing.Point(18, 12);
            this.lblTituloSeccionCred.Name = "lblTituloSeccionCred";
            this.lblTituloSeccionCred.Size = new System.Drawing.Size(253, 32);
            this.lblTituloSeccionCred.TabIndex = 0;
            this.lblTituloSeccionCred.Text = "🗄  Datos crediticios";
            // 
            // pnlCredFormCard
            // 
            this.pnlCredFormCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlCredFormCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pnlCredFormCard.BorderRadius = 10;
            this.pnlCredFormCard.BorderThickness = 1;
            this.pnlCredFormCard.Controls.Add(this.lblLimiteCredito);
            this.pnlCredFormCard.Controls.Add(this.lblPrefijoRD);
            this.pnlCredFormCard.Controls.Add(this.txtLimiteCredito);
            this.pnlCredFormCard.Controls.Add(this.lblClasificacion);
            this.pnlCredFormCard.Controls.Add(this.cmbClasificacion);
            this.pnlCredFormCard.Controls.Add(this.lblEstadoCliente);
            this.pnlCredFormCard.Controls.Add(this.swEstadoCliente);
            this.pnlCredFormCard.Controls.Add(this.lblEstadoTexto);
            this.pnlCredFormCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCredFormCard.Location = new System.Drawing.Point(18, 55);
            this.pnlCredFormCard.Name = "pnlCredFormCard";
            this.pnlCredFormCard.Size = new System.Drawing.Size(546, 300);
            this.pnlCredFormCard.TabIndex = 1;
            // 
            // lblLimiteCredito
            // 
            this.lblLimiteCredito.AutoSize = true;
            this.lblLimiteCredito.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLimiteCredito.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblLimiteCredito.Location = new System.Drawing.Point(20, 16);
            this.lblLimiteCredito.Name = "lblLimiteCredito";
            this.lblLimiteCredito.Size = new System.Drawing.Size(161, 25);
            this.lblLimiteCredito.TabIndex = 0;
            this.lblLimiteCredito.Text = "Límite de crédito";
            // 
            // lblPrefijoRD
            // 
            this.lblPrefijoRD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblPrefijoRD.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPrefijoRD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPrefijoRD.Location = new System.Drawing.Point(20, 46);
            this.lblPrefijoRD.Name = "lblPrefijoRD";
            this.lblPrefijoRD.Size = new System.Drawing.Size(60, 44);
            this.lblPrefijoRD.TabIndex = 1;
            this.lblPrefijoRD.Text = "RD$";
            this.lblPrefijoRD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtLimiteCredito
            // 
            this.txtLimiteCredito.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtLimiteCredito.BorderRadius = 6;
            this.txtLimiteCredito.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLimiteCredito.DefaultText = "";
            this.txtLimiteCredito.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLimiteCredito.Location = new System.Drawing.Point(83, 46);
            this.txtLimiteCredito.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtLimiteCredito.Name = "txtLimiteCredito";
            this.txtLimiteCredito.PlaceholderText = "50,000.00";
            this.txtLimiteCredito.SelectedText = "";
            this.txtLimiteCredito.Size = new System.Drawing.Size(441, 44);
            this.txtLimiteCredito.TabIndex = 2;
            // 
            // lblClasificacion
            // 
            this.lblClasificacion.AutoSize = true;
            this.lblClasificacion.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblClasificacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblClasificacion.Location = new System.Drawing.Point(20, 106);
            this.lblClasificacion.Name = "lblClasificacion";
            this.lblClasificacion.Size = new System.Drawing.Size(206, 25);
            this.lblClasificacion.TabIndex = 3;
            this.lblClasificacion.Text = "Clasificación crediticia";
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
            this.cmbClasificacion.Name = "cmbClasificacion";
            this.cmbClasificacion.Size = new System.Drawing.Size(504, 36);
            this.cmbClasificacion.TabIndex = 4;
            // 
            // lblEstadoCliente
            // 
            this.lblEstadoCliente.AutoSize = true;
            this.lblEstadoCliente.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblEstadoCliente.Location = new System.Drawing.Point(20, 194);
            this.lblEstadoCliente.Name = "lblEstadoCliente";
            this.lblEstadoCliente.Size = new System.Drawing.Size(166, 25);
            this.lblEstadoCliente.TabIndex = 5;
            this.lblEstadoCliente.Text = "Estado del cliente";
            // 
            // swEstadoCliente
            // 
            this.swEstadoCliente.Checked = true;
            this.swEstadoCliente.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.swEstadoCliente.Location = new System.Drawing.Point(20, 226);
            this.swEstadoCliente.Name = "swEstadoCliente";
            this.swEstadoCliente.Size = new System.Drawing.Size(58, 30);
            this.swEstadoCliente.TabIndex = 6;
            // 
            // lblEstadoTexto
            // 
            this.lblEstadoTexto.AutoSize = true;
            this.lblEstadoTexto.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoTexto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblEstadoTexto.Location = new System.Drawing.Point(90, 228);
            this.lblEstadoTexto.Name = "lblEstadoTexto";
            this.lblEstadoTexto.Size = new System.Drawing.Size(68, 25);
            this.lblEstadoTexto.TabIndex = 7;
            this.lblEstadoTexto.Text = "Activo";
            // 
            // pnlCredInfoCard
            // 
            this.pnlCredInfoCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlCredInfoCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.pnlCredInfoCard.BorderRadius = 10;
            this.pnlCredInfoCard.BorderThickness = 1;
            this.pnlCredInfoCard.Controls.Add(this.lblTituloInfoCliente);
            this.pnlCredInfoCard.Controls.Add(this.lblInfoLimite);
            this.pnlCredInfoCard.Controls.Add(this.lblInfoClasificacion);
            this.pnlCredInfoCard.Controls.Add(this.lblInfoEstado);
            this.pnlCredInfoCard.Controls.Add(this.lblInfoFechaCreacion);
            this.pnlCredInfoCard.Controls.Add(this.lblInfoUltimaMod);
            this.pnlCredInfoCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.pnlCredInfoCard.Location = new System.Drawing.Point(580, 55);
            this.pnlCredInfoCard.Name = "pnlCredInfoCard";
            this.pnlCredInfoCard.Size = new System.Drawing.Size(486, 300);
            this.pnlCredInfoCard.TabIndex = 2;
            // 
            // lblTituloInfoCliente
            // 
            this.lblTituloInfoCliente.AutoSize = true;
            this.lblTituloInfoCliente.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTituloInfoCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblTituloInfoCliente.Location = new System.Drawing.Point(20, 18);
            this.lblTituloInfoCliente.Name = "lblTituloInfoCliente";
            this.lblTituloInfoCliente.Size = new System.Drawing.Size(283, 30);
            this.lblTituloInfoCliente.TabIndex = 0;
            this.lblTituloInfoCliente.Text = "💳  Información del cliente";
            // 
            // lblInfoLimite
            // 
            this.lblInfoLimite.AutoSize = true;
            this.lblInfoLimite.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfoLimite.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblInfoLimite.Location = new System.Drawing.Point(20, 70);
            this.lblInfoLimite.Name = "lblInfoLimite";
            this.lblInfoLimite.Size = new System.Drawing.Size(157, 25);
            this.lblInfoLimite.TabIndex = 1;
            this.lblInfoLimite.Text = "Límite de crédito:";
            // 
            // lblInfoClasificacion
            // 
            this.lblInfoClasificacion.AutoSize = true;
            this.lblInfoClasificacion.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfoClasificacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblInfoClasificacion.Location = new System.Drawing.Point(20, 115);
            this.lblInfoClasificacion.Name = "lblInfoClasificacion";
            this.lblInfoClasificacion.Size = new System.Drawing.Size(122, 25);
            this.lblInfoClasificacion.TabIndex = 2;
            this.lblInfoClasificacion.Text = "Clasificación:";
            // 
            // lblInfoEstado
            // 
            this.lblInfoEstado.AutoSize = true;
            this.lblInfoEstado.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfoEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblInfoEstado.Location = new System.Drawing.Point(20, 160);
            this.lblInfoEstado.Name = "lblInfoEstado";
            this.lblInfoEstado.Size = new System.Drawing.Size(72, 25);
            this.lblInfoEstado.TabIndex = 3;
            this.lblInfoEstado.Text = "Estado:";
            // 
            // lblInfoFechaCreacion
            // 
            this.lblInfoFechaCreacion.AutoSize = true;
            this.lblInfoFechaCreacion.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfoFechaCreacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblInfoFechaCreacion.Location = new System.Drawing.Point(20, 205);
            this.lblInfoFechaCreacion.Name = "lblInfoFechaCreacion";
            this.lblInfoFechaCreacion.Size = new System.Drawing.Size(168, 25);
            this.lblInfoFechaCreacion.TabIndex = 4;
            this.lblInfoFechaCreacion.Text = "Fecha de creación:";
            // 
            // lblInfoUltimaMod
            // 
            this.lblInfoUltimaMod.AutoSize = true;
            this.lblInfoUltimaMod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfoUltimaMod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblInfoUltimaMod.Location = new System.Drawing.Point(20, 250);
            this.lblInfoUltimaMod.Name = "lblInfoUltimaMod";
            this.lblInfoUltimaMod.Size = new System.Drawing.Size(185, 25);
            this.lblInfoUltimaMod.TabIndex = 5;
            this.lblInfoUltimaMod.Text = "Última modificación:";
            // 
            // pnlCredNota
            // 
            this.pnlCredNota.BackColor = System.Drawing.Color.Transparent;
            this.pnlCredNota.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.pnlCredNota.BorderRadius = 8;
            this.pnlCredNota.BorderThickness = 1;
            this.pnlCredNota.Controls.Add(this.lblCredNotaIcono);
            this.pnlCredNota.Controls.Add(this.lblCredNota);
            this.pnlCredNota.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.pnlCredNota.Location = new System.Drawing.Point(18, 375);
            this.pnlCredNota.Name = "pnlCredNota";
            this.pnlCredNota.Size = new System.Drawing.Size(1048, 72);
            this.pnlCredNota.TabIndex = 3;
            // 
            // lblCredNotaIcono
            // 
            this.lblCredNotaIcono.AutoSize = true;
            this.lblCredNotaIcono.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblCredNotaIcono.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblCredNotaIcono.Location = new System.Drawing.Point(18, 20);
            this.lblCredNotaIcono.Name = "lblCredNotaIcono";
            this.lblCredNotaIcono.Size = new System.Drawing.Size(42, 38);
            this.lblCredNotaIcono.TabIndex = 0;
            this.lblCredNotaIcono.Text = "ⓘ";
            // 
            // lblCredNota
            // 
            this.lblCredNota.AutoSize = true;
            this.lblCredNota.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCredNota.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.lblCredNota.Location = new System.Drawing.Point(58, 14);
            this.lblCredNota.Name = "lblCredNota";
            this.lblCredNota.Size = new System.Drawing.Size(545, 50);
            this.lblCredNota.TabIndex = 1;
            this.lblCredNota.Text = "El límite de crédito es el monto máximo autorizado para el cliente.\r\nEl monto de " +
    "cada préstamo se registra en el módulo de Préstamos.";
            // 
            // btnCredGuardar
            // 
            this.btnCredGuardar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCredGuardar.BorderRadius = 8;
            this.btnCredGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCredGuardar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnCredGuardar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCredGuardar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCredGuardar.Location = new System.Drawing.Point(662, 524);
            this.btnCredGuardar.Name = "btnCredGuardar";
            this.btnCredGuardar.Size = new System.Drawing.Size(200, 46);
            this.btnCredGuardar.TabIndex = 4;
            this.btnCredGuardar.Text = "💾  Guardar";
            // 
            // btnCredLimpiar
            // 
            this.btnCredLimpiar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCredLimpiar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCredLimpiar.BorderRadius = 8;
            this.btnCredLimpiar.BorderThickness = 1;
            this.btnCredLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCredLimpiar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnCredLimpiar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCredLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnCredLimpiar.Location = new System.Drawing.Point(878, 524);
            this.btnCredLimpiar.Name = "btnCredLimpiar";
            this.btnCredLimpiar.Size = new System.Drawing.Size(200, 46);
            this.btnCredLimpiar.TabIndex = 5;
            this.btnCredLimpiar.Text = "⟳  Limpiar";
            // 
            // pnlSeccionMasInfo
            // 
            this.pnlSeccionMasInfo.Controls.Add(this.pnlSubGarante);
            this.pnlSeccionMasInfo.Controls.Add(this.pnlSubFamiliares);
            this.pnlSeccionMasInfo.Controls.Add(this.pnlSubLaboral);
            this.pnlSeccionMasInfo.Controls.Add(this.pnlMasInfoSubTabs);
            this.pnlSeccionMasInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSeccionMasInfo.Location = new System.Drawing.Point(0, 55);
            this.pnlSeccionMasInfo.Name = "pnlSeccionMasInfo";
            this.pnlSeccionMasInfo.Size = new System.Drawing.Size(1119, 601);
            this.pnlSeccionMasInfo.TabIndex = 4;
            this.pnlSeccionMasInfo.Visible = false;
            // 
            // pnlSubGarante
            // 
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
            this.pnlSubGarante.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSubGarante.Location = new System.Drawing.Point(0, 52);
            this.pnlSubGarante.Name = "pnlSubGarante";
            this.pnlSubGarante.Size = new System.Drawing.Size(1119, 549);
            this.pnlSubGarante.TabIndex = 0;
            // 
            // lblTituloDatosGarante
            // 
            this.lblTituloDatosGarante.AutoSize = true;
            this.lblTituloDatosGarante.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTituloDatosGarante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTituloDatosGarante.Location = new System.Drawing.Point(18, 10);
            this.lblTituloDatosGarante.Name = "lblTituloDatosGarante";
            this.lblTituloDatosGarante.Size = new System.Drawing.Size(228, 30);
            this.lblTituloDatosGarante.TabIndex = 0;
            this.lblTituloDatosGarante.Text = "👥  Datos del garante";
            // 
            // lblTipoDocGarante
            // 
            this.lblTipoDocGarante.AutoSize = true;
            this.lblTipoDocGarante.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipoDocGarante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTipoDocGarante.Location = new System.Drawing.Point(18, 52);
            this.lblTipoDocGarante.Name = "lblTipoDocGarante";
            this.lblTipoDocGarante.Size = new System.Drawing.Size(213, 25);
            this.lblTipoDocGarante.TabIndex = 1;
            this.lblTipoDocGarante.Text = "Documento del garante";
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
            this.cmbTipoDocGarante.Name = "cmbTipoDocGarante";
            this.cmbTipoDocGarante.Size = new System.Drawing.Size(292, 36);
            this.cmbTipoDocGarante.TabIndex = 2;
            // 
            // lblDocGarante
            // 
            this.lblDocGarante.AutoSize = true;
            this.lblDocGarante.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDocGarante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDocGarante.Location = new System.Drawing.Point(326, 52);
            this.lblDocGarante.Name = "lblDocGarante";
            this.lblDocGarante.Size = new System.Drawing.Size(209, 25);
            this.lblDocGarante.TabIndex = 3;
            this.lblDocGarante.Text = "Número de documento";
            // 
            // txtDocumentoGarante
            // 
            this.txtDocumentoGarante.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtDocumentoGarante.BorderRadius = 6;
            this.txtDocumentoGarante.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDocumentoGarante.DefaultText = "";
            this.txtDocumentoGarante.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDocumentoGarante.Location = new System.Drawing.Point(326, 80);
            this.txtDocumentoGarante.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtDocumentoGarante.Name = "txtDocumentoGarante";
            this.txtDocumentoGarante.PlaceholderText = "001-1234567-8";
            this.txtDocumentoGarante.SelectedText = "";
            this.txtDocumentoGarante.Size = new System.Drawing.Size(382, 44);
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
            this.btnBuscarGarante.Name = "btnBuscarGarante";
            this.btnBuscarGarante.Size = new System.Drawing.Size(146, 44);
            this.btnBuscarGarante.TabIndex = 5;
            this.btnBuscarGarante.Text = "🔍  Buscar";
            // 
            // lblNombreGaranteCampo
            // 
            this.lblNombreGaranteCampo.AutoSize = true;
            this.lblNombreGaranteCampo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNombreGaranteCampo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNombreGaranteCampo.Location = new System.Drawing.Point(18, 140);
            this.lblNombreGaranteCampo.Name = "lblNombreGaranteCampo";
            this.lblNombreGaranteCampo.Size = new System.Drawing.Size(166, 25);
            this.lblNombreGaranteCampo.TabIndex = 6;
            this.lblNombreGaranteCampo.Text = "Nombre completo";
            // 
            // txtNombreGarante
            // 
            this.txtNombreGarante.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtNombreGarante.BorderRadius = 6;
            this.txtNombreGarante.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNombreGarante.DefaultText = "";
            this.txtNombreGarante.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombreGarante.Location = new System.Drawing.Point(18, 168);
            this.txtNombreGarante.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtNombreGarante.Name = "txtNombreGarante";
            this.txtNombreGarante.PlaceholderText = "Nombre del garante";
            this.txtNombreGarante.SelectedText = "";
            this.txtNombreGarante.Size = new System.Drawing.Size(495, 44);
            this.txtNombreGarante.TabIndex = 7;
            // 
            // lblTelefonoGaranteCampo
            // 
            this.lblTelefonoGaranteCampo.AutoSize = true;
            this.lblTelefonoGaranteCampo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTelefonoGaranteCampo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTelefonoGaranteCampo.Location = new System.Drawing.Point(529, 140);
            this.lblTelefonoGaranteCampo.Name = "lblTelefonoGaranteCampo";
            this.lblTelefonoGaranteCampo.Size = new System.Drawing.Size(86, 25);
            this.lblTelefonoGaranteCampo.TabIndex = 8;
            this.lblTelefonoGaranteCampo.Text = "Teléfono";
            // 
            // txtTelefonoGarante
            // 
            this.txtTelefonoGarante.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtTelefonoGarante.BorderRadius = 6;
            this.txtTelefonoGarante.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTelefonoGarante.DefaultText = "";
            this.txtTelefonoGarante.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTelefonoGarante.Location = new System.Drawing.Point(529, 168);
            this.txtTelefonoGarante.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtTelefonoGarante.Name = "txtTelefonoGarante";
            this.txtTelefonoGarante.PlaceholderText = "829-555-1111";
            this.txtTelefonoGarante.SelectedText = "";
            this.txtTelefonoGarante.Size = new System.Drawing.Size(340, 44);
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
            this.btnSeleccionarGarante.Name = "btnSeleccionarGarante";
            this.btnSeleccionarGarante.Size = new System.Drawing.Size(220, 42);
            this.btnSeleccionarGarante.TabIndex = 10;
            this.btnSeleccionarGarante.Text = "✔  Seleccionar garante";
            // 
            // btnRegistrarNuevaPersona
            // 
            this.btnRegistrarNuevaPersona.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnRegistrarNuevaPersona.BorderRadius = 8;
            this.btnRegistrarNuevaPersona.BorderThickness = 1;
            this.btnRegistrarNuevaPersona.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrarNuevaPersona.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnRegistrarNuevaPersona.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRegistrarNuevaPersona.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnRegistrarNuevaPersona.Location = new System.Drawing.Point(250, 226);
            this.btnRegistrarNuevaPersona.Name = "btnRegistrarNuevaPersona";
            this.btnRegistrarNuevaPersona.Size = new System.Drawing.Size(250, 42);
            this.btnRegistrarNuevaPersona.TabIndex = 11;
            this.btnRegistrarNuevaPersona.Text = "👤  Registrar nueva persona";
            // 
            // lblGaranteAsignadoTitulo
            // 
            this.lblGaranteAsignadoTitulo.AutoSize = true;
            this.lblGaranteAsignadoTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGaranteAsignadoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblGaranteAsignadoTitulo.Location = new System.Drawing.Point(18, 290);
            this.lblGaranteAsignadoTitulo.Name = "lblGaranteAsignadoTitulo";
            this.lblGaranteAsignadoTitulo.Size = new System.Drawing.Size(178, 28);
            this.lblGaranteAsignadoTitulo.TabIndex = 12;
            this.lblGaranteAsignadoTitulo.Text = "Garante asignado";
            // 
            // dgvGaranteAsignado
            // 
            this.dgvGaranteAsignado.AllowUserToAddRows = false;
            this.dgvGaranteAsignado.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvGaranteAsignado.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGaranteAsignado.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvGaranteAsignado.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvGaranteAsignado.ColumnHeadersHeight = 36;
            this.dgvGaranteAsignado.Location = new System.Drawing.Point(18, 322);
            this.dgvGaranteAsignado.MultiSelect = false;
            this.dgvGaranteAsignado.Name = "dgvGaranteAsignado";
            this.dgvGaranteAsignado.ReadOnly = true;
            this.dgvGaranteAsignado.RowHeadersVisible = false;
            this.dgvGaranteAsignado.RowHeadersWidth = 62;
            this.dgvGaranteAsignado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGaranteAsignado.Size = new System.Drawing.Size(1070, 194);
            this.dgvGaranteAsignado.TabIndex = 13;
            // 
            // pnlSubFamiliares
            // 
            this.pnlSubFamiliares.Controls.Add(this.btnAgregarFamiliar);
            this.pnlSubFamiliares.Controls.Add(this.btnQuitarFamiliar);
            this.pnlSubFamiliares.Controls.Add(this.dgvFamiliares);
            this.pnlSubFamiliares.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSubFamiliares.Location = new System.Drawing.Point(0, 52);
            this.pnlSubFamiliares.Name = "pnlSubFamiliares";
            this.pnlSubFamiliares.Size = new System.Drawing.Size(1119, 549);
            this.pnlSubFamiliares.TabIndex = 1;
            this.pnlSubFamiliares.Visible = false;
            // 
            // btnAgregarFamiliar
            // 
            this.btnAgregarFamiliar.BorderRadius = 8;
            this.btnAgregarFamiliar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarFamiliar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnAgregarFamiliar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAgregarFamiliar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAgregarFamiliar.Location = new System.Drawing.Point(18, 15);
            this.btnAgregarFamiliar.Name = "btnAgregarFamiliar";
            this.btnAgregarFamiliar.Size = new System.Drawing.Size(190, 40);
            this.btnAgregarFamiliar.TabIndex = 0;
            this.btnAgregarFamiliar.Text = "+ Agregar Familiar";
            // 
            // btnQuitarFamiliar
            // 
            this.btnQuitarFamiliar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(202)))), ((int)(((byte)(202)))));
            this.btnQuitarFamiliar.BorderRadius = 8;
            this.btnQuitarFamiliar.BorderThickness = 1;
            this.btnQuitarFamiliar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuitarFamiliar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnQuitarFamiliar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnQuitarFamiliar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnQuitarFamiliar.Location = new System.Drawing.Point(218, 15);
            this.btnQuitarFamiliar.Name = "btnQuitarFamiliar";
            this.btnQuitarFamiliar.Size = new System.Drawing.Size(135, 40);
            this.btnQuitarFamiliar.TabIndex = 1;
            this.btnQuitarFamiliar.Text = "Quitar";
            // 
            // dgvFamiliares
            // 
            this.dgvFamiliares.AllowUserToAddRows = false;
            this.dgvFamiliares.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvFamiliares.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFamiliares.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvFamiliares.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFamiliares.ColumnHeadersHeight = 36;
            this.dgvFamiliares.Location = new System.Drawing.Point(18, 68);
            this.dgvFamiliares.MultiSelect = false;
            this.dgvFamiliares.Name = "dgvFamiliares";
            this.dgvFamiliares.RowHeadersVisible = false;
            this.dgvFamiliares.RowHeadersWidth = 62;
            this.dgvFamiliares.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFamiliares.Size = new System.Drawing.Size(1070, 464);
            this.dgvFamiliares.TabIndex = 2;
            // 
            // pnlSubLaboral
            // 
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
            this.pnlSubLaboral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSubLaboral.Location = new System.Drawing.Point(0, 52);
            this.pnlSubLaboral.Name = "pnlSubLaboral";
            this.pnlSubLaboral.Size = new System.Drawing.Size(1119, 549);
            this.pnlSubLaboral.TabIndex = 2;
            this.pnlSubLaboral.Visible = false;
            // 
            // lblEmpresa
            // 
            this.lblEmpresa.AutoSize = true;
            this.lblEmpresa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmpresa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblEmpresa.Location = new System.Drawing.Point(18, 10);
            this.lblEmpresa.Name = "lblEmpresa";
            this.lblEmpresa.Size = new System.Drawing.Size(84, 25);
            this.lblEmpresa.TabIndex = 0;
            this.lblEmpresa.Text = "Empresa";
            // 
            // txtEmpresa
            // 
            this.txtEmpresa.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtEmpresa.BorderRadius = 6;
            this.txtEmpresa.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmpresa.DefaultText = "";
            this.txtEmpresa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmpresa.Location = new System.Drawing.Point(18, 36);
            this.txtEmpresa.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtEmpresa.Name = "txtEmpresa";
            this.txtEmpresa.PlaceholderText = "Nombre de la empresa";
            this.txtEmpresa.SelectedText = "";
            this.txtEmpresa.Size = new System.Drawing.Size(512, 44);
            this.txtEmpresa.TabIndex = 1;
            // 
            // lblCargoOcupacion
            // 
            this.lblCargoOcupacion.AutoSize = true;
            this.lblCargoOcupacion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCargoOcupacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblCargoOcupacion.Location = new System.Drawing.Point(546, 10);
            this.lblCargoOcupacion.Name = "lblCargoOcupacion";
            this.lblCargoOcupacion.Size = new System.Drawing.Size(171, 25);
            this.lblCargoOcupacion.TabIndex = 2;
            this.lblCargoOcupacion.Text = "Cargo u ocupación";
            // 
            // txtCargoOcupacion
            // 
            this.txtCargoOcupacion.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtCargoOcupacion.BorderRadius = 6;
            this.txtCargoOcupacion.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCargoOcupacion.DefaultText = "";
            this.txtCargoOcupacion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCargoOcupacion.Location = new System.Drawing.Point(546, 36);
            this.txtCargoOcupacion.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtCargoOcupacion.Name = "txtCargoOcupacion";
            this.txtCargoOcupacion.PlaceholderText = "Cargo u ocupación";
            this.txtCargoOcupacion.SelectedText = "";
            this.txtCargoOcupacion.Size = new System.Drawing.Size(512, 44);
            this.txtCargoOcupacion.TabIndex = 3;
            // 
            // lblTiempoLaborando
            // 
            this.lblTiempoLaborando.AutoSize = true;
            this.lblTiempoLaborando.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTiempoLaborando.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTiempoLaborando.Location = new System.Drawing.Point(18, 100);
            this.lblTiempoLaborando.Name = "lblTiempoLaborando";
            this.lblTiempoLaborando.Size = new System.Drawing.Size(168, 25);
            this.lblTiempoLaborando.TabIndex = 4;
            this.lblTiempoLaborando.Text = "Tiempo laborando";
            // 
            // txtTiempoLaborando
            // 
            this.txtTiempoLaborando.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtTiempoLaborando.BorderRadius = 6;
            this.txtTiempoLaborando.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTiempoLaborando.DefaultText = "";
            this.txtTiempoLaborando.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTiempoLaborando.Location = new System.Drawing.Point(18, 126);
            this.txtTiempoLaborando.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtTiempoLaborando.Name = "txtTiempoLaborando";
            this.txtTiempoLaborando.PlaceholderText = "Ej. 2 años";
            this.txtTiempoLaborando.SelectedText = "";
            this.txtTiempoLaborando.Size = new System.Drawing.Size(512, 44);
            this.txtTiempoLaborando.TabIndex = 5;
            // 
            // lblSueldo
            // 
            this.lblSueldo.AutoSize = true;
            this.lblSueldo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSueldo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSueldo.Location = new System.Drawing.Point(546, 100);
            this.lblSueldo.Name = "lblSueldo";
            this.lblSueldo.Size = new System.Drawing.Size(124, 25);
            this.lblSueldo.TabIndex = 6;
            this.lblSueldo.Text = "Sueldo (RD$)";
            // 
            // txtSueldo
            // 
            this.txtSueldo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtSueldo.BorderRadius = 6;
            this.txtSueldo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSueldo.DefaultText = "";
            this.txtSueldo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSueldo.Location = new System.Drawing.Point(546, 126);
            this.txtSueldo.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtSueldo.Name = "txtSueldo";
            this.txtSueldo.PlaceholderText = "0.00";
            this.txtSueldo.SelectedText = "";
            this.txtSueldo.Size = new System.Drawing.Size(512, 44);
            this.txtSueldo.TabIndex = 7;
            // 
            // lblTelefonoEmpresa
            // 
            this.lblTelefonoEmpresa.AutoSize = true;
            this.lblTelefonoEmpresa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTelefonoEmpresa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTelefonoEmpresa.Location = new System.Drawing.Point(18, 190);
            this.lblTelefonoEmpresa.Name = "lblTelefonoEmpresa";
            this.lblTelefonoEmpresa.Size = new System.Drawing.Size(209, 25);
            this.lblTelefonoEmpresa.TabIndex = 8;
            this.lblTelefonoEmpresa.Text = "Teléfono de la empresa";
            // 
            // txtTelefonoEmpresa
            // 
            this.txtTelefonoEmpresa.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtTelefonoEmpresa.BorderRadius = 6;
            this.txtTelefonoEmpresa.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTelefonoEmpresa.DefaultText = "";
            this.txtTelefonoEmpresa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTelefonoEmpresa.Location = new System.Drawing.Point(18, 216);
            this.txtTelefonoEmpresa.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtTelefonoEmpresa.Name = "txtTelefonoEmpresa";
            this.txtTelefonoEmpresa.PlaceholderText = "809-555-0000";
            this.txtTelefonoEmpresa.SelectedText = "";
            this.txtTelefonoEmpresa.Size = new System.Drawing.Size(512, 44);
            this.txtTelefonoEmpresa.TabIndex = 9;
            // 
            // lblDireccionEmpresa
            // 
            this.lblDireccionEmpresa.AutoSize = true;
            this.lblDireccionEmpresa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDireccionEmpresa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDireccionEmpresa.Location = new System.Drawing.Point(546, 190);
            this.lblDireccionEmpresa.Name = "lblDireccionEmpresa";
            this.lblDireccionEmpresa.Size = new System.Drawing.Size(215, 25);
            this.lblDireccionEmpresa.TabIndex = 10;
            this.lblDireccionEmpresa.Text = "Dirección de la empresa";
            // 
            // txtDireccionEmpresa
            // 
            this.txtDireccionEmpresa.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtDireccionEmpresa.BorderRadius = 6;
            this.txtDireccionEmpresa.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDireccionEmpresa.DefaultText = "";
            this.txtDireccionEmpresa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDireccionEmpresa.Location = new System.Drawing.Point(546, 216);
            this.txtDireccionEmpresa.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtDireccionEmpresa.Name = "txtDireccionEmpresa";
            this.txtDireccionEmpresa.PlaceholderText = "Dirección de la empresa";
            this.txtDireccionEmpresa.SelectedText = "";
            this.txtDireccionEmpresa.Size = new System.Drawing.Size(512, 44);
            this.txtDireccionEmpresa.TabIndex = 11;
            // 
            // pnlMasInfoSubTabs
            // 
            this.pnlMasInfoSubTabs.Controls.Add(this.btnSubTabGarante);
            this.pnlMasInfoSubTabs.Controls.Add(this.btnSubTabFamiliares);
            this.pnlMasInfoSubTabs.Controls.Add(this.btnSubTabLaboral);
            this.pnlMasInfoSubTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMasInfoSubTabs.Location = new System.Drawing.Point(0, 0);
            this.pnlMasInfoSubTabs.Name = "pnlMasInfoSubTabs";
            this.pnlMasInfoSubTabs.Size = new System.Drawing.Size(1119, 52);
            this.pnlMasInfoSubTabs.TabIndex = 3;
            // 
            // btnSubTabGarante
            // 
            this.btnSubTabGarante.BorderRadius = 6;
            this.btnSubTabGarante.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubTabGarante.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnSubTabGarante.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSubTabGarante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSubTabGarante.Location = new System.Drawing.Point(18, 8);
            this.btnSubTabGarante.Name = "btnSubTabGarante";
            this.btnSubTabGarante.Size = new System.Drawing.Size(169, 40);
            this.btnSubTabGarante.TabIndex = 0;
            this.btnSubTabGarante.Text = "Garante";
            // 
            // btnSubTabFamiliares
            // 
            this.btnSubTabFamiliares.BorderRadius = 6;
            this.btnSubTabFamiliares.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubTabFamiliares.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnSubTabFamiliares.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSubTabFamiliares.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSubTabFamiliares.Location = new System.Drawing.Point(196, 8);
            this.btnSubTabFamiliares.Name = "btnSubTabFamiliares";
            this.btnSubTabFamiliares.Size = new System.Drawing.Size(169, 40);
            this.btnSubTabFamiliares.TabIndex = 1;
            this.btnSubTabFamiliares.Text = "Familiares";
            // 
            // btnSubTabLaboral
            // 
            this.btnSubTabLaboral.BorderRadius = 6;
            this.btnSubTabLaboral.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubTabLaboral.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnSubTabLaboral.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSubTabLaboral.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSubTabLaboral.Location = new System.Drawing.Point(374, 8);
            this.btnSubTabLaboral.Name = "btnSubTabLaboral";
            this.btnSubTabLaboral.Size = new System.Drawing.Size(191, 40);
            this.btnSubTabLaboral.TabIndex = 2;
            this.btnSubTabLaboral.Text = "Información laboral";
            // 
            // pnlAccionesCrud
            // 
            this.pnlAccionesCrud.Controls.Add(this.btnGuardar);
            this.pnlAccionesCrud.Controls.Add(this.btnModificar);
            this.pnlAccionesCrud.Controls.Add(this.btnNuevo);
            this.pnlAccionesCrud.Controls.Add(this.btnLimpiar);
            this.pnlAccionesCrud.Controls.Add(this.btnCancelar);
            this.pnlAccionesCrud.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAccionesCrud.Location = new System.Drawing.Point(0, 656);
            this.pnlAccionesCrud.Name = "pnlAccionesCrud";
            this.pnlAccionesCrud.Size = new System.Drawing.Size(1119, 60);
            this.pnlAccionesCrud.TabIndex = 5;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BorderRadius = 8;
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnGuardar.Location = new System.Drawing.Point(18, 9);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(190, 42);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Text = "💾  Guardar";
            // 
            // btnModificar
            // 
            this.btnModificar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnModificar.BorderRadius = 8;
            this.btnModificar.BorderThickness = 1;
            this.btnModificar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModificar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnModificar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnModificar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnModificar.Location = new System.Drawing.Point(218, 9);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(190, 42);
            this.btnModificar.TabIndex = 1;
            this.btnModificar.Text = "✎  Modificar";
            // 
            // btnNuevo
            // 
            this.btnNuevo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnNuevo.BorderRadius = 8;
            this.btnNuevo.BorderThickness = 1;
            this.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNuevo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNuevo.Location = new System.Drawing.Point(418, 9);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(190, 42);
            this.btnNuevo.TabIndex = 2;
            this.btnNuevo.Text = "+  Nuevo";
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnLimpiar.BorderRadius = 8;
            this.btnLimpiar.BorderThickness = 1;
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnLimpiar.Location = new System.Drawing.Point(618, 9);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(190, 42);
            this.btnLimpiar.TabIndex = 3;
            this.btnLimpiar.Text = "⌫  Limpiar";
            // 
            // btnCancelar
            // 
            this.btnCancelar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnCancelar.BorderRadius = 8;
            this.btnCancelar.BorderThickness = 1;
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnCancelar.Location = new System.Drawing.Point(818, 9);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(190, 42);
            this.btnCancelar.TabIndex = 4;
            this.btnCancelar.Text = "✕  Cancelar";
            // 
            // pnlSubTabs
            // 
            this.pnlSubTabs.Controls.Add(this.btnSubDatosGenerales);
            this.pnlSubTabs.Controls.Add(this.btnSubDireccion);
            this.pnlSubTabs.Controls.Add(this.btnSubTelefonos);
            this.pnlSubTabs.Controls.Add(this.btnSubCrediticios);
            this.pnlSubTabs.Controls.Add(this.btnSubMasInfo);
            this.pnlSubTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSubTabs.Location = new System.Drawing.Point(0, 0);
            this.pnlSubTabs.Name = "pnlSubTabs";
            this.pnlSubTabs.Size = new System.Drawing.Size(1119, 55);
            this.pnlSubTabs.TabIndex = 6;
            // 
            // btnSubDatosGenerales
            // 
            this.btnSubDatosGenerales.BorderRadius = 6;
            this.btnSubDatosGenerales.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubDatosGenerales.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnSubDatosGenerales.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSubDatosGenerales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSubDatosGenerales.Location = new System.Drawing.Point(14, 8);
            this.btnSubDatosGenerales.Name = "btnSubDatosGenerales";
            this.btnSubDatosGenerales.Size = new System.Drawing.Size(205, 40);
            this.btnSubDatosGenerales.TabIndex = 0;
            this.btnSubDatosGenerales.Text = "Datos Generales";
            // 
            // btnSubDireccion
            // 
            this.btnSubDireccion.BorderRadius = 6;
            this.btnSubDireccion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubDireccion.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnSubDireccion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSubDireccion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSubDireccion.Location = new System.Drawing.Point(229, 8);
            this.btnSubDireccion.Name = "btnSubDireccion";
            this.btnSubDireccion.Size = new System.Drawing.Size(205, 40);
            this.btnSubDireccion.TabIndex = 1;
            this.btnSubDireccion.Text = "Dirección";
            // 
            // btnSubTelefonos
            // 
            this.btnSubTelefonos.BorderRadius = 6;
            this.btnSubTelefonos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubTelefonos.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnSubTelefonos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSubTelefonos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSubTelefonos.Location = new System.Drawing.Point(444, 8);
            this.btnSubTelefonos.Name = "btnSubTelefonos";
            this.btnSubTelefonos.Size = new System.Drawing.Size(205, 40);
            this.btnSubTelefonos.TabIndex = 2;
            this.btnSubTelefonos.Text = "Teléfonos";
            // 
            // btnSubCrediticios
            // 
            this.btnSubCrediticios.BorderRadius = 6;
            this.btnSubCrediticios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubCrediticios.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnSubCrediticios.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSubCrediticios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSubCrediticios.Location = new System.Drawing.Point(659, 8);
            this.btnSubCrediticios.Name = "btnSubCrediticios";
            this.btnSubCrediticios.Size = new System.Drawing.Size(205, 40);
            this.btnSubCrediticios.TabIndex = 3;
            this.btnSubCrediticios.Text = "Datos Crediticios";
            // 
            // btnSubMasInfo
            // 
            this.btnSubMasInfo.BorderRadius = 6;
            this.btnSubMasInfo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubMasInfo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnSubMasInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSubMasInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSubMasInfo.Location = new System.Drawing.Point(874, 8);
            this.btnSubMasInfo.Name = "btnSubMasInfo";
            this.btnSubMasInfo.Size = new System.Drawing.Size(205, 40);
            this.btnSubMasInfo.TabIndex = 4;
            this.btnSubMasInfo.Text = "Más Información";
            // 
            // pnlLeftLista
            // 
            this.pnlLeftLista.BackColor = System.Drawing.Color.Transparent;
            this.pnlLeftLista.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(226)))), ((int)(((byte)(236)))));
            this.pnlLeftLista.BorderRadius = 12;
            this.pnlLeftLista.BorderThickness = 1;
            this.pnlLeftLista.Controls.Add(this.dgvClientes);
            this.pnlLeftLista.Controls.Add(this.lblResumenLista);
            this.pnlLeftLista.Controls.Add(this.pnlHeaderLista);
            this.pnlLeftLista.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLeftLista.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlLeftLista.Location = new System.Drawing.Point(0, 726);
            this.pnlLeftLista.Name = "pnlLeftLista";
            this.pnlLeftLista.Size = new System.Drawing.Size(1423, 320);
            this.pnlLeftLista.TabIndex = 1;
            // 
            // dgvClientes
            // 
            this.dgvClientes.AllowUserToAddRows = false;
            this.dgvClientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClientes.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvClientes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvClientes.ColumnHeadersHeight = 36;
            this.dgvClientes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClientes.Location = new System.Drawing.Point(0, 56);
            this.dgvClientes.MultiSelect = false;
            this.dgvClientes.Name = "dgvClientes";
            this.dgvClientes.ReadOnly = true;
            this.dgvClientes.RowHeadersVisible = false;
            this.dgvClientes.RowHeadersWidth = 62;
            this.dgvClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClientes.Size = new System.Drawing.Size(1423, 234);
            this.dgvClientes.TabIndex = 0;
            this.dgvClientes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClientes_CellContentClick);
            // 
            // lblResumenLista
            // 
            this.lblResumenLista.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblResumenLista.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblResumenLista.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblResumenLista.Location = new System.Drawing.Point(0, 290);
            this.lblResumenLista.Name = "lblResumenLista";
            this.lblResumenLista.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblResumenLista.Size = new System.Drawing.Size(1423, 30);
            this.lblResumenLista.TabIndex = 1;
            this.lblResumenLista.Text = "Mostrando 0 registros";
            this.lblResumenLista.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtBuscarLista
            // 
            this.txtBuscarLista.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBuscarLista.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtBuscarLista.BorderRadius = 8;
            this.txtBuscarLista.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBuscarLista.DefaultText = "";
            this.txtBuscarLista.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBuscarLista.Location = new System.Drawing.Point(1047, 8);
            this.txtBuscarLista.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtBuscarLista.Name = "txtBuscarLista";
            this.txtBuscarLista.PlaceholderText = "Buscar cliente...";
            this.txtBuscarLista.SelectedText = "";
            this.txtBuscarLista.Size = new System.Drawing.Size(360, 40);
            this.txtBuscarLista.TabIndex = 2;
            // 
            // pnlHeaderLista
            // 
            this.pnlHeaderLista.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeaderLista.Controls.Add(this.lblTituloLista);
            this.pnlHeaderLista.Controls.Add(this.txtBuscarLista);
            this.pnlHeaderLista.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderLista.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlHeaderLista.Location = new System.Drawing.Point(0, 0);
            this.pnlHeaderLista.Name = "pnlHeaderLista";
            this.pnlHeaderLista.Size = new System.Drawing.Size(1423, 56);
            this.pnlHeaderLista.TabIndex = 3;
            // 
            // lblTituloLista
            // 
            this.lblTituloLista.AutoSize = true;
            this.lblTituloLista.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTituloLista.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(66)))));
            this.lblTituloLista.Location = new System.Drawing.Point(16, 14);
            this.lblTituloLista.Name = "lblTituloLista";
            this.lblTituloLista.Size = new System.Drawing.Size(195, 28);
            this.lblTituloLista.TabIndex = 0;
            this.lblTituloLista.Text = "👥  Lista de Clientes";
            // 
            // pnlSeparadorLista
            // 
            this.pnlSeparadorLista.BackColor = System.Drawing.Color.White;
            this.pnlSeparadorLista.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSeparadorLista.Location = new System.Drawing.Point(0, 716);
            this.pnlSeparadorLista.Name = "pnlSeparadorLista";
            this.pnlSeparadorLista.Size = new System.Drawing.Size(1423, 10);
            this.pnlSeparadorLista.TabIndex = 2;
            // 
            // pnlBottomDetalle
            // 
            this.pnlBottomDetalle.BackColor = System.Drawing.Color.Transparent;
            this.pnlBottomDetalle.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pnlBottomDetalle.BorderRadius = 10;
            this.pnlBottomDetalle.BorderThickness = 1;
            this.pnlBottomDetalle.Controls.Add(this.btnTabFamiliares);
            this.pnlBottomDetalle.Controls.Add(this.btnTabLaboral);
            this.pnlBottomDetalle.Controls.Add(this.btnTabReferencias);
            this.pnlBottomDetalle.Controls.Add(this.btnAgregarDetalle);
            this.pnlBottomDetalle.Controls.Add(this.btnQuitarDetalle);
            this.pnlBottomDetalle.Controls.Add(this.dgvDetalleSecundario);
            this.pnlBottomDetalle.Dock = System.Windows.Forms.DockStyle.None;
            this.pnlBottomDetalle.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlBottomDetalle.Location = new System.Drawing.Point(0, 0);
            this.pnlBottomDetalle.Name = "pnlBottomDetalle";
            this.pnlBottomDetalle.Size = new System.Drawing.Size(0, 0);
            this.pnlBottomDetalle.TabIndex = 2;
            this.pnlBottomDetalle.Visible = false;
            // 
            // btnTabFamiliares
            // 
            this.btnTabFamiliares.BorderRadius = 6;
            this.btnTabFamiliares.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabFamiliares.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnTabFamiliares.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnTabFamiliares.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnTabFamiliares.Location = new System.Drawing.Point(16, 12);
            this.btnTabFamiliares.Name = "btnTabFamiliares";
            this.btnTabFamiliares.Size = new System.Drawing.Size(150, 40);
            this.btnTabFamiliares.TabIndex = 0;
            this.btnTabFamiliares.Text = "👥  Familiares";
            // 
            // btnTabLaboral
            // 
            this.btnTabLaboral.BorderRadius = 6;
            this.btnTabLaboral.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabLaboral.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnTabLaboral.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnTabLaboral.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnTabLaboral.Location = new System.Drawing.Point(174, 12);
            this.btnTabLaboral.Name = "btnTabLaboral";
            this.btnTabLaboral.Size = new System.Drawing.Size(150, 40);
            this.btnTabLaboral.TabIndex = 1;
            this.btnTabLaboral.Text = "💼  Laboral";
            // 
            // btnTabReferencias
            // 
            this.btnTabReferencias.BorderRadius = 6;
            this.btnTabReferencias.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabReferencias.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnTabReferencias.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnTabReferencias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnTabReferencias.Location = new System.Drawing.Point(332, 12);
            this.btnTabReferencias.Name = "btnTabReferencias";
            this.btnTabReferencias.Size = new System.Drawing.Size(150, 40);
            this.btnTabReferencias.TabIndex = 2;
            this.btnTabReferencias.Text = "★  Referencias";
            // 
            // btnAgregarDetalle
            // 
            this.btnAgregarDetalle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAgregarDetalle.BorderRadius = 8;
            this.btnAgregarDetalle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarDetalle.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnAgregarDetalle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAgregarDetalle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAgregarDetalle.Location = new System.Drawing.Point(1112, 12);
            this.btnAgregarDetalle.Name = "btnAgregarDetalle";
            this.btnAgregarDetalle.Size = new System.Drawing.Size(194, 40);
            this.btnAgregarDetalle.TabIndex = 3;
            this.btnAgregarDetalle.Text = "+ Agregar Familiar";
            // 
            // btnQuitarDetalle
            // 
            this.btnQuitarDetalle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuitarDetalle.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(202)))), ((int)(((byte)(202)))));
            this.btnQuitarDetalle.BorderRadius = 8;
            this.btnQuitarDetalle.BorderThickness = 1;
            this.btnQuitarDetalle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuitarDetalle.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnQuitarDetalle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnQuitarDetalle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnQuitarDetalle.Location = new System.Drawing.Point(1314, 12);
            this.btnQuitarDetalle.Name = "btnQuitarDetalle";
            this.btnQuitarDetalle.Size = new System.Drawing.Size(92, 40);
            this.btnQuitarDetalle.TabIndex = 4;
            this.btnQuitarDetalle.Text = "Quitar";
            // 
            // dgvDetalleSecundario
            // 
            this.dgvDetalleSecundario.AllowUserToAddRows = false;
            this.dgvDetalleSecundario.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDetalleSecundario.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalleSecundario.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvDetalleSecundario.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDetalleSecundario.ColumnHeadersHeight = 36;
            this.dgvDetalleSecundario.Location = new System.Drawing.Point(16, 60);
            this.dgvDetalleSecundario.MultiSelect = false;
            this.dgvDetalleSecundario.Name = "dgvDetalleSecundario";
            this.dgvDetalleSecundario.RowHeadersVisible = false;
            this.dgvDetalleSecundario.RowHeadersWidth = 62;
            this.dgvDetalleSecundario.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalleSecundario.Size = new System.Drawing.Size(1390, 170);
            this.dgvDetalleSecundario.TabIndex = 5;
            // 
            // pnlTopHeader
            // 
            this.pnlTopHeader.BackColor = System.Drawing.Color.Transparent;
            this.pnlTopHeader.Controls.Add(this.lblTituloHeader);
            this.pnlTopHeader.Controls.Add(this.lblSubtituloHeader);
            this.pnlTopHeader.Controls.Add(this.txtBuscarGlobal);
            this.pnlTopHeader.Controls.Add(this.btnActualizar);
            this.pnlTopHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(120)))), ((int)(((byte)(85)))));
            this.pnlTopHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlTopHeader.Name = "pnlTopHeader";
            this.pnlTopHeader.Size = new System.Drawing.Size(1423, 92);
            this.pnlTopHeader.TabIndex = 1;
            // 
            // lblTituloHeader
            // 
            this.lblTituloHeader.AutoSize = true;
            this.lblTituloHeader.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTituloHeader.ForeColor = System.Drawing.Color.White;
            this.lblTituloHeader.Location = new System.Drawing.Point(20, 12);
            this.lblTituloHeader.Name = "lblTituloHeader";
            this.lblTituloHeader.Size = new System.Drawing.Size(399, 41);
            this.lblTituloHeader.TabIndex = 0;
            this.lblTituloHeader.Text = "Mantenimiento de Clientes";
            // 
            // lblSubtituloHeader
            // 
            this.lblSubtituloHeader.AutoSize = true;
            this.lblSubtituloHeader.Font = new System.Drawing.Font("Segoe UI", 8.8F);
            this.lblSubtituloHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(239)))), ((int)(((byte)(232)))));
            this.lblSubtituloHeader.Location = new System.Drawing.Point(22, 52);
            this.lblSubtituloHeader.Name = "lblSubtituloHeader";
            this.lblSubtituloHeader.Size = new System.Drawing.Size(505, 25);
            this.lblSubtituloHeader.TabIndex = 1;
            this.lblSubtituloHeader.Text = "Registre, modifique y administre la información de sus clientes";
            // 
            // txtBuscarGlobal
            // 
            this.txtBuscarGlobal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBuscarGlobal.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtBuscarGlobal.BorderRadius = 6;
            this.txtBuscarGlobal.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBuscarGlobal.DefaultText = "";
            this.txtBuscarGlobal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBuscarGlobal.Location = new System.Drawing.Point(894, 22);
            this.txtBuscarGlobal.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtBuscarGlobal.Name = "txtBuscarGlobal";
            this.txtBuscarGlobal.PlaceholderText = "Buscar por nombre o documento...";
            this.txtBuscarGlobal.SelectedText = "";
            this.txtBuscarGlobal.Size = new System.Drawing.Size(360, 45);
            this.txtBuscarGlobal.TabIndex = 2;
            // 
            // btnActualizar
            // 
            this.btnActualizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActualizar.BorderRadius = 8;
            this.btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActualizar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnActualizar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnActualizar.Location = new System.Drawing.Point(1268, 22);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(130, 45);
            this.btnActualizar.TabIndex = 3;
            this.btnActualizar.Text = "⟳  Actualizar";
            // 
            // pnlNavSidebar
            // 
            this.pnlNavSidebar.BackColor = System.Drawing.Color.Transparent;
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
            this.pnlNavSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlNavSidebar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.pnlNavSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlNavSidebar.Name = "pnlNavSidebar";
            this.pnlNavSidebar.Size = new System.Drawing.Size(242, 1050);
            this.pnlNavSidebar.TabIndex = 1;
            // 
            // lblNavTitulo
            // 
            this.lblNavTitulo.AutoSize = true;
            this.lblNavTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblNavTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblNavTitulo.Location = new System.Drawing.Point(18, 25);
            this.lblNavTitulo.Name = "lblNavTitulo";
            this.lblNavTitulo.Size = new System.Drawing.Size(144, 72);
            this.lblNavTitulo.TabIndex = 0;
            this.lblNavTitulo.Text = "Gestión de\r\nPréstamos";
            // 
            // btnNavMantenimientos
            // 
            this.btnNavMantenimientos.BorderRadius = 6;
            this.btnNavMantenimientos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavMantenimientos.FillColor = System.Drawing.Color.Transparent;
            this.btnNavMantenimientos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNavMantenimientos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.btnNavMantenimientos.Location = new System.Drawing.Point(11, 102);
            this.btnNavMantenimientos.Name = "btnNavMantenimientos";
            this.btnNavMantenimientos.Size = new System.Drawing.Size(219, 38);
            this.btnNavMantenimientos.TabIndex = 1;
            this.btnNavMantenimientos.Text = "⚙ Mantenimientos";
            this.btnNavMantenimientos.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnNavClientes
            // 
            this.btnNavClientes.BorderRadius = 6;
            this.btnNavClientes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavClientes.FillColor = System.Drawing.Color.Transparent;
            this.btnNavClientes.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavClientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavClientes.Location = new System.Drawing.Point(16, 145);
            this.btnNavClientes.Name = "btnNavClientes";
            this.btnNavClientes.Size = new System.Drawing.Size(214, 35);
            this.btnNavClientes.TabIndex = 2;
            this.btnNavClientes.Text = "  Clientes";
            this.btnNavClientes.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnNavTiposDoc
            // 
            this.btnNavTiposDoc.BorderRadius = 6;
            this.btnNavTiposDoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavTiposDoc.FillColor = System.Drawing.Color.Transparent;
            this.btnNavTiposDoc.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavTiposDoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavTiposDoc.Location = new System.Drawing.Point(16, 185);
            this.btnNavTiposDoc.Name = "btnNavTiposDoc";
            this.btnNavTiposDoc.Size = new System.Drawing.Size(214, 35);
            this.btnNavTiposDoc.TabIndex = 3;
            this.btnNavTiposDoc.Text = "  Tipos de Documentos";
            this.btnNavTiposDoc.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnNavNacionalidades
            // 
            this.btnNavNacionalidades.BorderRadius = 6;
            this.btnNavNacionalidades.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavNacionalidades.FillColor = System.Drawing.Color.Transparent;
            this.btnNavNacionalidades.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavNacionalidades.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavNacionalidades.Location = new System.Drawing.Point(16, 222);
            this.btnNavNacionalidades.Name = "btnNavNacionalidades";
            this.btnNavNacionalidades.Size = new System.Drawing.Size(214, 35);
            this.btnNavNacionalidades.TabIndex = 4;
            this.btnNavNacionalidades.Text = "  Nacionalidades";
            this.btnNavNacionalidades.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnNavTiposPlazo
            // 
            this.btnNavTiposPlazo.BorderRadius = 6;
            this.btnNavTiposPlazo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavTiposPlazo.FillColor = System.Drawing.Color.Transparent;
            this.btnNavTiposPlazo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavTiposPlazo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavTiposPlazo.Location = new System.Drawing.Point(16, 260);
            this.btnNavTiposPlazo.Name = "btnNavTiposPlazo";
            this.btnNavTiposPlazo.Size = new System.Drawing.Size(214, 35);
            this.btnNavTiposPlazo.TabIndex = 5;
            this.btnNavTiposPlazo.Text = "  Tipos de Plazo";
            this.btnNavTiposPlazo.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnNavTiposPrestamo
            // 
            this.btnNavTiposPrestamo.BorderRadius = 6;
            this.btnNavTiposPrestamo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavTiposPrestamo.FillColor = System.Drawing.Color.Transparent;
            this.btnNavTiposPrestamo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavTiposPrestamo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavTiposPrestamo.Location = new System.Drawing.Point(16, 298);
            this.btnNavTiposPrestamo.Name = "btnNavTiposPrestamo";
            this.btnNavTiposPrestamo.Size = new System.Drawing.Size(214, 35);
            this.btnNavTiposPrestamo.TabIndex = 6;
            this.btnNavTiposPrestamo.Text = "  Tipos de Préstamo";
            this.btnNavTiposPrestamo.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnNavTiposAmort
            // 
            this.btnNavTiposAmort.BorderRadius = 6;
            this.btnNavTiposAmort.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavTiposAmort.FillColor = System.Drawing.Color.Transparent;
            this.btnNavTiposAmort.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavTiposAmort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavTiposAmort.Location = new System.Drawing.Point(16, 335);
            this.btnNavTiposAmort.Name = "btnNavTiposAmort";
            this.btnNavTiposAmort.Size = new System.Drawing.Size(214, 35);
            this.btnNavTiposAmort.TabIndex = 7;
            this.btnNavTiposAmort.Text = "  Tipos de Amortización";
            this.btnNavTiposAmort.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnNavUsuarios
            // 
            this.btnNavUsuarios.BorderRadius = 6;
            this.btnNavUsuarios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavUsuarios.FillColor = System.Drawing.Color.Transparent;
            this.btnNavUsuarios.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavUsuarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavUsuarios.Location = new System.Drawing.Point(16, 372);
            this.btnNavUsuarios.Name = "btnNavUsuarios";
            this.btnNavUsuarios.Size = new System.Drawing.Size(214, 35);
            this.btnNavUsuarios.TabIndex = 8;
            this.btnNavUsuarios.Text = "  Usuarios";
            this.btnNavUsuarios.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnNavOperaciones
            // 
            this.btnNavOperaciones.BorderRadius = 6;
            this.btnNavOperaciones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavOperaciones.FillColor = System.Drawing.Color.Transparent;
            this.btnNavOperaciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNavOperaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.btnNavOperaciones.Location = new System.Drawing.Point(11, 422);
            this.btnNavOperaciones.Name = "btnNavOperaciones";
            this.btnNavOperaciones.Size = new System.Drawing.Size(219, 38);
            this.btnNavOperaciones.TabIndex = 9;
            this.btnNavOperaciones.Text = "⚙ Operaciones";
            this.btnNavOperaciones.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnNavApertura
            // 
            this.btnNavApertura.BorderRadius = 6;
            this.btnNavApertura.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavApertura.FillColor = System.Drawing.Color.Transparent;
            this.btnNavApertura.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavApertura.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavApertura.Location = new System.Drawing.Point(16, 465);
            this.btnNavApertura.Name = "btnNavApertura";
            this.btnNavApertura.Size = new System.Drawing.Size(214, 35);
            this.btnNavApertura.TabIndex = 10;
            this.btnNavApertura.Text = "  Apertura de Préstamos";
            this.btnNavApertura.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnNavRecibos
            // 
            this.btnNavRecibos.BorderRadius = 6;
            this.btnNavRecibos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavRecibos.FillColor = System.Drawing.Color.Transparent;
            this.btnNavRecibos.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavRecibos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavRecibos.Location = new System.Drawing.Point(16, 502);
            this.btnNavRecibos.Name = "btnNavRecibos";
            this.btnNavRecibos.Size = new System.Drawing.Size(214, 35);
            this.btnNavRecibos.TabIndex = 11;
            this.btnNavRecibos.Text = "  Recibos de Ingresos";
            this.btnNavRecibos.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnNavRenovacion
            // 
            this.btnNavRenovacion.BorderRadius = 6;
            this.btnNavRenovacion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavRenovacion.FillColor = System.Drawing.Color.Transparent;
            this.btnNavRenovacion.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavRenovacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavRenovacion.Location = new System.Drawing.Point(16, 540);
            this.btnNavRenovacion.Name = "btnNavRenovacion";
            this.btnNavRenovacion.Size = new System.Drawing.Size(214, 35);
            this.btnNavRenovacion.TabIndex = 12;
            this.btnNavRenovacion.Text = "  Renovación de Préstamos";
            this.btnNavRenovacion.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnNavConsultas
            // 
            this.btnNavConsultas.BorderRadius = 6;
            this.btnNavConsultas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavConsultas.FillColor = System.Drawing.Color.Transparent;
            this.btnNavConsultas.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavConsultas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavConsultas.Location = new System.Drawing.Point(11, 590);
            this.btnNavConsultas.Name = "btnNavConsultas";
            this.btnNavConsultas.Size = new System.Drawing.Size(219, 38);
            this.btnNavConsultas.TabIndex = 13;
            this.btnNavConsultas.Text = "🔍 Consultas";
            this.btnNavConsultas.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnNavReportes
            // 
            this.btnNavReportes.BorderRadius = 6;
            this.btnNavReportes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavReportes.FillColor = System.Drawing.Color.Transparent;
            this.btnNavReportes.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnNavReportes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavReportes.Location = new System.Drawing.Point(11, 635);
            this.btnNavReportes.Name = "btnNavReportes";
            this.btnNavReportes.Size = new System.Drawing.Size(219, 38);
            this.btnNavReportes.TabIndex = 14;
            this.btnNavReportes.Text = "📊 Reportes";
            this.btnNavReportes.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // lblUsuarioNombre
            // 
            this.lblUsuarioNombre.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblUsuarioNombre.AutoSize = true;
            this.lblUsuarioNombre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsuarioNombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblUsuarioNombre.Location = new System.Drawing.Point(18, 930);
            this.lblUsuarioNombre.Name = "lblUsuarioNombre";
            this.lblUsuarioNombre.Size = new System.Drawing.Size(65, 25);
            this.lblUsuarioNombre.TabIndex = 15;
            this.lblUsuarioNombre.Text = "admin";
            // 
            // lblUsuarioRol
            // 
            this.lblUsuarioRol.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblUsuarioRol.AutoSize = true;
            this.lblUsuarioRol.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblUsuarioRol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.lblUsuarioRol.Location = new System.Drawing.Point(18, 956);
            this.lblUsuarioRol.Name = "lblUsuarioRol";
            this.lblUsuarioRol.Size = new System.Drawing.Size(110, 21);
            this.lblUsuarioRol.TabIndex = 16;
            this.lblUsuarioRol.Text = "Administrador";
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCerrarSesion.BorderRadius = 6;
            this.btnCerrarSesion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrarSesion.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(88)))), ((int)(((byte)(63)))));
            this.btnCerrarSesion.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCerrarSesion.Location = new System.Drawing.Point(14, 988);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(214, 42);
            this.btnCerrarSesion.TabIndex = 17;
            this.btnCerrarSesion.Text = "Cerrar Sesión";
            this.btnCerrarSesion.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // FrmClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1665, 1050);
            this.Controls.Add(this.pnlWorkspace);
            this.Controls.Add(this.pnlNavSidebar);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimumSize = new System.Drawing.Size(1024, 680);
            this.Name = "FrmClientes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mantenimiento de Clientes";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlWorkspace.ResumeLayout(false);
            this.pnlMainBody.ResumeLayout(false);
            this.pnlCenterForm.ResumeLayout(false);
            this.pnlSeccionDatosGenerales.ResumeLayout(false);
            this.pnlSeccionDatosGenerales.PerformLayout();
            this.pnlGaranteEncontrado.ResumeLayout(false);
            this.pnlGaranteEncontrado.PerformLayout();
            this.pnlSeccionDireccion.ResumeLayout(false);
            this.pnlSeccionDireccion.PerformLayout();
            this.pnlDirInputsCard.ResumeLayout(false);
            this.pnlDirInputsCard.PerformLayout();
            this.pnlDirResumenCard.ResumeLayout(false);
            this.pnlDirResumenCard.PerformLayout();
            this.pnlSeccionTelefonos.ResumeLayout(false);
            this.pnlSeccionTelefonos.PerformLayout();
            this.pnlTelFormCard.ResumeLayout(false);
            this.pnlTelFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTelefonos)).EndInit();
            this.pnlSeccionCrediticios.ResumeLayout(false);
            this.pnlSeccionCrediticios.PerformLayout();
            this.pnlCredFormCard.ResumeLayout(false);
            this.pnlCredFormCard.PerformLayout();
            this.pnlCredInfoCard.ResumeLayout(false);
            this.pnlCredInfoCard.PerformLayout();
            this.pnlCredNota.ResumeLayout(false);
            this.pnlCredNota.PerformLayout();
            this.pnlSeccionMasInfo.ResumeLayout(false);
            this.pnlSubGarante.ResumeLayout(false);
            this.pnlSubGarante.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGaranteAsignado)).EndInit();
            this.pnlSubFamiliares.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFamiliares)).EndInit();
            this.pnlSubLaboral.ResumeLayout(false);
            this.pnlSubLaboral.PerformLayout();
            this.pnlMasInfoSubTabs.ResumeLayout(false);
            this.pnlAccionesCrud.ResumeLayout(false);
            this.pnlSubTabs.ResumeLayout(false);
            this.pnlLeftLista.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).EndInit();
            this.pnlHeaderLista.ResumeLayout(false);
            this.pnlHeaderLista.PerformLayout();
            this.pnlBottomDetalle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleSecundario)).EndInit();
            this.pnlTopHeader.ResumeLayout(false);
            this.pnlTopHeader.PerformLayout();
            this.pnlNavSidebar.ResumeLayout(false);
            this.pnlNavSidebar.PerformLayout();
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
        private System.Windows.Forms.Panel pnlSeparadorLista;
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