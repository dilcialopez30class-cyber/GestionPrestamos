namespace GestionPrestamos
{
    partial class FrmClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.guna2AnimateWindow1 = new Guna.UI2.WinForms.Guna2AnimateWindow(this.components);
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGunaNuevo = new Guna.UI2.WinForms.Guna2Button();
            this.btnGunaGuardar = new Guna.UI2.WinForms.Guna2Button();
            this.btnGunaModificar = new Guna.UI2.WinForms.Guna2Button();
            this.btnGunaDesactivar = new Guna.UI2.WinForms.Guna2Button();
            this.btnGunaLimpiar = new Guna.UI2.WinForms.Guna2Button();
            this.btnGunaBuscar = new Guna.UI2.WinForms.Guna2Button();
            this.btnGunaImprimir = new Guna.UI2.WinForms.Guna2Button();
            this.btnGunaCerrar = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            this.guna2Separator2 = new Guna.UI2.WinForms.Guna2Separator();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.pnlEncabezado.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.guna2Panel2.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(120)))), ((int)(((byte)(85)))));
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(1284, 105);
            this.pnlEncabezado.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSubtitulo.Location = new System.Drawing.Point(80, 54);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(651, 30);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "Registrar, consulta y administra la información de nuestros clientes";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTitulo.Location = new System.Drawing.Point(76, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(497, 54);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Mantemiento de Clientes";
            this.lblTitulo.Click += new System.EventHandler(this.label1_Click);
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.White;
            this.guna2Panel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(224)))), ((int)(((byte)(216)))));
            this.guna2Panel1.BorderRadius = 6;
            this.guna2Panel1.BorderThickness = 1;
            this.guna2Panel1.Controls.Add(this.flowLayoutPanel1);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel1.FillColor = System.Drawing.Color.White;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 105);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Padding = new System.Windows.Forms.Padding(14, 9, 14, 9);
            this.guna2Panel1.Size = new System.Drawing.Size(1284, 69);
            this.guna2Panel1.TabIndex = 2;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Controls.Add(this.btnGunaNuevo);
            this.flowLayoutPanel1.Controls.Add(this.btnGunaGuardar);
            this.flowLayoutPanel1.Controls.Add(this.btnGunaModificar);
            this.flowLayoutPanel1.Controls.Add(this.btnGunaDesactivar);
            this.flowLayoutPanel1.Controls.Add(this.btnGunaLimpiar);
            this.flowLayoutPanel1.Controls.Add(this.guna2Separator1);
            this.flowLayoutPanel1.Controls.Add(this.btnGunaBuscar);
            this.flowLayoutPanel1.Controls.Add(this.btnGunaImprimir);
            this.flowLayoutPanel1.Controls.Add(this.guna2Separator2);
            this.flowLayoutPanel1.Controls.Add(this.btnGunaCerrar);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(14, 9);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1256, 51);
            this.flowLayoutPanel1.TabIndex = 3;
            this.flowLayoutPanel1.WrapContents = false;
            // 
            // btnGunaNuevo
            // 
            this.btnGunaNuevo.BorderRadius = 6;
            this.btnGunaNuevo.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGunaNuevo.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGunaNuevo.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGunaNuevo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGunaNuevo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnGunaNuevo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGunaNuevo.ForeColor = System.Drawing.Color.White;
            this.btnGunaNuevo.Location = new System.Drawing.Point(3, 3);
            this.btnGunaNuevo.Name = "btnGunaNuevo";
            this.btnGunaNuevo.Size = new System.Drawing.Size(135, 45);
            this.btnGunaNuevo.TabIndex = 3;
            this.btnGunaNuevo.Text = "Nuevo";
            // 
            // btnGunaGuardar
            // 
            this.btnGunaGuardar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnGunaGuardar.BorderRadius = 6;
            this.btnGunaGuardar.BorderThickness = 1;
            this.btnGunaGuardar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGunaGuardar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGunaGuardar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGunaGuardar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGunaGuardar.FillColor = System.Drawing.Color.White;
            this.btnGunaGuardar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGunaGuardar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnGunaGuardar.Location = new System.Drawing.Point(144, 3);
            this.btnGunaGuardar.Name = "btnGunaGuardar";
            this.btnGunaGuardar.Size = new System.Drawing.Size(135, 45);
            this.btnGunaGuardar.TabIndex = 4;
            this.btnGunaGuardar.Text = "Guardar";
            // 
            // btnGunaModificar
            // 
            this.btnGunaModificar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnGunaModificar.BorderRadius = 6;
            this.btnGunaModificar.BorderThickness = 1;
            this.btnGunaModificar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGunaModificar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGunaModificar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGunaModificar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGunaModificar.FillColor = System.Drawing.Color.White;
            this.btnGunaModificar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGunaModificar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnGunaModificar.Location = new System.Drawing.Point(285, 3);
            this.btnGunaModificar.Name = "btnGunaModificar";
            this.btnGunaModificar.Size = new System.Drawing.Size(135, 45);
            this.btnGunaModificar.TabIndex = 5;
            this.btnGunaModificar.Text = "Modificar";
            // 
            // btnGunaDesactivar
            // 
            this.btnGunaDesactivar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnGunaDesactivar.BorderRadius = 6;
            this.btnGunaDesactivar.BorderThickness = 1;
            this.btnGunaDesactivar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGunaDesactivar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGunaDesactivar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGunaDesactivar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGunaDesactivar.FillColor = System.Drawing.Color.White;
            this.btnGunaDesactivar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGunaDesactivar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnGunaDesactivar.Location = new System.Drawing.Point(426, 3);
            this.btnGunaDesactivar.Name = "btnGunaDesactivar";
            this.btnGunaDesactivar.Size = new System.Drawing.Size(135, 45);
            this.btnGunaDesactivar.TabIndex = 5;
            this.btnGunaDesactivar.Text = "Desactivar";
            // 
            // btnGunaLimpiar
            // 
            this.btnGunaLimpiar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnGunaLimpiar.BorderRadius = 6;
            this.btnGunaLimpiar.BorderThickness = 1;
            this.btnGunaLimpiar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGunaLimpiar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGunaLimpiar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGunaLimpiar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGunaLimpiar.FillColor = System.Drawing.Color.White;
            this.btnGunaLimpiar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGunaLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnGunaLimpiar.Location = new System.Drawing.Point(567, 3);
            this.btnGunaLimpiar.Name = "btnGunaLimpiar";
            this.btnGunaLimpiar.Size = new System.Drawing.Size(135, 45);
            this.btnGunaLimpiar.TabIndex = 5;
            this.btnGunaLimpiar.Text = "Limpiar";
            // 
            // btnGunaBuscar
            // 
            this.btnGunaBuscar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnGunaBuscar.BorderRadius = 6;
            this.btnGunaBuscar.BorderThickness = 1;
            this.btnGunaBuscar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGunaBuscar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGunaBuscar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGunaBuscar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGunaBuscar.FillColor = System.Drawing.Color.White;
            this.btnGunaBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGunaBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnGunaBuscar.Location = new System.Drawing.Point(716, 3);
            this.btnGunaBuscar.Name = "btnGunaBuscar";
            this.btnGunaBuscar.Size = new System.Drawing.Size(135, 45);
            this.btnGunaBuscar.TabIndex = 5;
            this.btnGunaBuscar.Text = "Buscar";
            // 
            // btnGunaImprimir
            // 
            this.btnGunaImprimir.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnGunaImprimir.BorderRadius = 6;
            this.btnGunaImprimir.BorderThickness = 1;
            this.btnGunaImprimir.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGunaImprimir.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGunaImprimir.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGunaImprimir.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGunaImprimir.FillColor = System.Drawing.Color.White;
            this.btnGunaImprimir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGunaImprimir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnGunaImprimir.Location = new System.Drawing.Point(857, 3);
            this.btnGunaImprimir.Name = "btnGunaImprimir";
            this.btnGunaImprimir.Size = new System.Drawing.Size(135, 45);
            this.btnGunaImprimir.TabIndex = 5;
            this.btnGunaImprimir.Text = "Imprimir";
            // 
            // btnGunaCerrar
            // 
            this.btnGunaCerrar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnGunaCerrar.BorderRadius = 6;
            this.btnGunaCerrar.BorderThickness = 1;
            this.btnGunaCerrar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGunaCerrar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGunaCerrar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGunaCerrar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGunaCerrar.FillColor = System.Drawing.Color.White;
            this.btnGunaCerrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGunaCerrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnGunaCerrar.Location = new System.Drawing.Point(1085, 3);
            this.btnGunaCerrar.Name = "btnGunaCerrar";
            this.btnGunaCerrar.Size = new System.Drawing.Size(135, 45);
            this.btnGunaCerrar.TabIndex = 5;
            this.btnGunaCerrar.Text = "Cerrar";
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(224)))), ((int)(((byte)(216)))));
            this.guna2Separator1.Location = new System.Drawing.Point(708, 3);
            this.guna2Separator1.Name = "guna2Separator1";
            this.guna2Separator1.Size = new System.Drawing.Size(2, 50);
            this.guna2Separator1.TabIndex = 3;
            // 
            // guna2Separator2
            // 
            this.guna2Separator2.FillColor = System.Drawing.Color.White;
            this.guna2Separator2.Location = new System.Drawing.Point(998, 3);
            this.guna2Separator2.Name = "guna2Separator2";
            this.guna2Separator2.Size = new System.Drawing.Size(81, 45);
            this.guna2Separator2.TabIndex = 3;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.tableLayoutPanel1.Controls.Add(this.guna2Panel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.guna2Panel3, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 174);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(12);
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1284, 520);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(224)))), ((int)(((byte)(216)))));
            this.guna2Panel2.BorderRadius = 12;
            this.guna2Panel2.BorderThickness = 1;
            this.guna2Panel2.Controls.Add(this.tableLayoutPanel2);
            this.guna2Panel2.Controls.Add(this.label1);
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel2.FillColor = System.Drawing.Color.White;
            this.guna2Panel2.Location = new System.Drawing.Point(12, 12);
            this.guna2Panel2.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(548, 496);
            this.guna2Panel2.TabIndex = 0;
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(224)))), ((int)(((byte)(216)))));
            this.guna2Panel3.BorderRadius = 12;
            this.guna2Panel3.BorderThickness = 1;
            this.guna2Panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel3.FillColor = System.Drawing.Color.White;
            this.guna2Panel3.Location = new System.Drawing.Point(572, 12);
            this.guna2Panel3.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(700, 496);
            this.guna2Panel3.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(106)))), ((int)(((byte)(71)))));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(548, 45);
            this.label1.TabIndex = 0;
            this.label1.Text = "Información del Cliente";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.label3, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.label4, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.label5, 1, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 45);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(548, 330);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "label2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(277, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 20);
            this.label3.TabIndex = 1;
            this.label3.Text = "label3";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 145);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 20);
            this.label4.TabIndex = 2;
            this.label4.Text = "label4";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(277, 145);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(51, 20);
            this.label5.TabIndex = 3;
            this.label5.Text = "label5";
            // 
            // FrmClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1284, 694);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.pnlEncabezado);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmClientes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mantenimiento de Clientes";
            this.Load += new System.EventHandler(this.FrmClientes_Load);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.guna2Panel1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.guna2Panel2.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private Guna.UI2.WinForms.Guna2AnimateWindow guna2AnimateWindow1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private Guna.UI2.WinForms.Guna2Button btnGunaNuevo;
        private Guna.UI2.WinForms.Guna2Button btnGunaGuardar;
        private Guna.UI2.WinForms.Guna2Button btnGunaModificar;
        private Guna.UI2.WinForms.Guna2Button btnGunaDesactivar;
        private Guna.UI2.WinForms.Guna2Button btnGunaLimpiar;
        private Guna.UI2.WinForms.Guna2Button btnGunaBuscar;
        private Guna.UI2.WinForms.Guna2Button btnGunaImprimir;
        private Guna.UI2.WinForms.Guna2Button btnGunaCerrar;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}