namespace GestionPrestamos
{
    partial class FrmLogin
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
            this.pnlTarjetaLogin = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlAcceso = new Guna.UI2.WinForms.Guna2Panel();
            this.lblEstadoLogin = new System.Windows.Forms.Label();
            this.btnSalir = new Guna.UI2.WinForms.Guna2Button();
            this.btnIniciarSesion = new Guna.UI2.WinForms.Guna2Button();
            this.chkMostrarContrasena = new Guna.UI2.WinForms.Guna2CheckBox();
            this.txtContrasena = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblContrasena = new System.Windows.Forms.Label();
            this.txtUsuario = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblSubtituloLogin = new System.Windows.Forms.Label();
            this.lblTituloLogin = new System.Windows.Forms.Label();
            this.pnlMarca = new Guna.UI2.WinForms.Guna2Panel();
            this.lblPieMarca = new System.Windows.Forms.Label();
            this.sepMarca = new Guna.UI2.WinForms.Guna2Separator();
            this.lblDescripcionMarca = new System.Windows.Forms.Label();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.lblSistema = new System.Windows.Forms.Label();
            this.guna2AnimateWindow1 = new Guna.UI2.WinForms.Guna2AnimateWindow(this.components);
            this.pnlTarjetaLogin.SuspendLayout();
            this.pnlAcceso.SuspendLayout();
            this.pnlMarca.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTarjetaLogin
            // 
            this.pnlTarjetaLogin.BackColor = System.Drawing.Color.Transparent;
            this.pnlTarjetaLogin.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pnlTarjetaLogin.BorderRadius = 14;
            this.pnlTarjetaLogin.BorderThickness = 1;
            this.pnlTarjetaLogin.Controls.Add(this.pnlAcceso);
            this.pnlTarjetaLogin.Controls.Add(this.pnlMarca);
            this.pnlTarjetaLogin.FillColor = System.Drawing.Color.White;
            this.pnlTarjetaLogin.Location = new System.Drawing.Point(80, 50);
            this.pnlTarjetaLogin.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlTarjetaLogin.Name = "pnlTarjetaLogin";
            this.pnlTarjetaLogin.Size = new System.Drawing.Size(940, 600);
            this.pnlTarjetaLogin.TabIndex = 0;
            // 
            // pnlAcceso
            // 
            this.pnlAcceso.BackColor = System.Drawing.Color.Transparent;
            this.pnlAcceso.Controls.Add(this.lblEstadoLogin);
            this.pnlAcceso.Controls.Add(this.btnSalir);
            this.pnlAcceso.Controls.Add(this.btnIniciarSesion);
            this.pnlAcceso.Controls.Add(this.chkMostrarContrasena);
            this.pnlAcceso.Controls.Add(this.txtContrasena);
            this.pnlAcceso.Controls.Add(this.lblContrasena);
            this.pnlAcceso.Controls.Add(this.txtUsuario);
            this.pnlAcceso.Controls.Add(this.lblUsuario);
            this.pnlAcceso.Controls.Add(this.lblSubtituloLogin);
            this.pnlAcceso.Controls.Add(this.lblTituloLogin);
            this.pnlAcceso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAcceso.FillColor = System.Drawing.Color.White;
            this.pnlAcceso.Location = new System.Drawing.Point(360, 0);
            this.pnlAcceso.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlAcceso.Name = "pnlAcceso";
            this.pnlAcceso.Padding = new System.Windows.Forms.Padding(70, 46, 70, 46);
            this.pnlAcceso.Size = new System.Drawing.Size(580, 600);
            this.pnlAcceso.TabIndex = 1;
            // 
            // lblEstadoLogin
            // 
            this.lblEstadoLogin.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblEstadoLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblEstadoLogin.Location = new System.Drawing.Point(70, 456);
            this.lblEstadoLogin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEstadoLogin.Name = "lblEstadoLogin";
            this.lblEstadoLogin.Size = new System.Drawing.Size(440, 40);
            this.lblEstadoLogin.TabIndex = 9;
            // 
            // btnSalir
            // 
            this.btnSalir.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnSalir.BorderRadius = 8;
            this.btnSalir.BorderThickness = 1;
            this.btnSalir.FillColor = System.Drawing.Color.White;
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSalir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSalir.Location = new System.Drawing.Point(70, 404);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(440, 40);
            this.btnSalir.TabIndex = 8;
            this.btnSalir.Text = "Salir";
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnIniciarSesion
            // 
            this.btnIniciarSesion.BorderRadius = 8;
            this.btnIniciarSesion.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnIniciarSesion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnIniciarSesion.ForeColor = System.Drawing.Color.White;
            this.btnIniciarSesion.Location = new System.Drawing.Point(70, 348);
            this.btnIniciarSesion.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnIniciarSesion.Name = "btnIniciarSesion";
            this.btnIniciarSesion.Size = new System.Drawing.Size(440, 44);
            this.btnIniciarSesion.TabIndex = 7;
            this.btnIniciarSesion.Text = "Iniciar Sesión";
            this.btnIniciarSesion.Click += new System.EventHandler(this.btnIniciarSesion_Click);
            // 
            // chkMostrarContrasena
            // 
            this.chkMostrarContrasena.AutoSize = true;
            this.chkMostrarContrasena.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.chkMostrarContrasena.CheckedState.BorderRadius = 0;
            this.chkMostrarContrasena.CheckedState.BorderThickness = 0;
            this.chkMostrarContrasena.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.chkMostrarContrasena.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkMostrarContrasena.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.chkMostrarContrasena.Location = new System.Drawing.Point(70, 312);
            this.chkMostrarContrasena.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chkMostrarContrasena.Name = "chkMostrarContrasena";
            this.chkMostrarContrasena.Size = new System.Drawing.Size(191, 26);
            this.chkMostrarContrasena.TabIndex = 6;
            this.chkMostrarContrasena.Text = "Mostrar contraseña";
            this.chkMostrarContrasena.UncheckedState.BorderRadius = 0;
            this.chkMostrarContrasena.UncheckedState.BorderThickness = 0;
            this.chkMostrarContrasena.CheckedChanged += new System.EventHandler(this.chkMostrarContrasena_CheckedChanged);
            // 
            // txtContrasena
            // 
            this.txtContrasena.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtContrasena.BorderRadius = 8;
            this.txtContrasena.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtContrasena.DefaultText = "";
            this.txtContrasena.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtContrasena.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtContrasena.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtContrasena.Location = new System.Drawing.Point(70, 256);
            this.txtContrasena.Margin = new System.Windows.Forms.Padding(6, 9, 6, 9);
            this.txtContrasena.Name = "txtContrasena";
            this.txtContrasena.PasswordChar = '●';
            this.txtContrasena.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtContrasena.PlaceholderText = "Escribe tu contraseña";
            this.txtContrasena.SelectedText = "";
            this.txtContrasena.Size = new System.Drawing.Size(440, 44);
            this.txtContrasena.TabIndex = 5;
            // 
            // lblContrasena
            // 
            this.lblContrasena.AutoSize = true;
            this.lblContrasena.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblContrasena.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblContrasena.Location = new System.Drawing.Point(70, 232);
            this.lblContrasena.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblContrasena.Name = "lblContrasena";
            this.lblContrasena.Size = new System.Drawing.Size(108, 20);
            this.lblContrasena.TabIndex = 4;
            this.lblContrasena.Text = "Contraseña";
            // 
            // txtUsuario
            // 
            this.txtUsuario.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtUsuario.BorderRadius = 8;
            this.txtUsuario.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUsuario.DefaultText = "";
            this.txtUsuario.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtUsuario.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUsuario.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.txtUsuario.Location = new System.Drawing.Point(70, 170);
            this.txtUsuario.Margin = new System.Windows.Forms.Padding(6, 9, 6, 9);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtUsuario.PlaceholderText = "Escribe tu nombre de usuario";
            this.txtUsuario.SelectedText = "";
            this.txtUsuario.Size = new System.Drawing.Size(440, 44);
            this.txtUsuario.TabIndex = 3;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblUsuario.Location = new System.Drawing.Point(70, 146);
            this.lblUsuario.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(77, 20);
            this.lblUsuario.TabIndex = 2;
            this.lblUsuario.Text = "Usuario";
            // 
            // lblSubtituloLogin
            // 
            this.lblSubtituloLogin.AutoSize = true;
            this.lblSubtituloLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtituloLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtituloLogin.Location = new System.Drawing.Point(70, 98);
            this.lblSubtituloLogin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtituloLogin.Name = "lblSubtituloLogin";
            this.lblSubtituloLogin.Size = new System.Drawing.Size(499, 22);
            this.lblSubtituloLogin.TabIndex = 1;
            this.lblSubtituloLogin.Text = "Ingresa tus credenciales para continuar al menú principal.";
            // 
            // lblTituloLogin
            // 
            this.lblTituloLogin.AutoSize = true;
            this.lblTituloLogin.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTituloLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTituloLogin.Location = new System.Drawing.Point(70, 48);
            this.lblTituloLogin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTituloLogin.Name = "lblTituloLogin";
            this.lblTituloLogin.Size = new System.Drawing.Size(242, 40);
            this.lblTituloLogin.TabIndex = 0;
            this.lblTituloLogin.Text = "Iniciar Sesión";
            // 
            // pnlMarca
            // 
            this.pnlMarca.BackColor = System.Drawing.Color.Transparent;
            this.pnlMarca.Controls.Add(this.lblPieMarca);
            this.pnlMarca.Controls.Add(this.sepMarca);
            this.pnlMarca.Controls.Add(this.lblDescripcionMarca);
            this.pnlMarca.Controls.Add(this.lblBienvenida);
            this.pnlMarca.Controls.Add(this.lblSistema);
            this.pnlMarca.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMarca.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.pnlMarca.Location = new System.Drawing.Point(0, 0);
            this.pnlMarca.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlMarca.Name = "pnlMarca";
            this.pnlMarca.Padding = new System.Windows.Forms.Padding(40, 50, 40, 50);
            this.pnlMarca.Size = new System.Drawing.Size(360, 600);
            this.pnlMarca.TabIndex = 0;
            // 
            // lblPieMarca
            // 
            this.lblPieMarca.AutoSize = true;
            this.lblPieMarca.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPieMarca.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(243)))), ((int)(((byte)(208)))));
            this.lblPieMarca.AutoSize = false;
            this.lblPieMarca.Location = new System.Drawing.Point(40, 516);
            this.lblPieMarca.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPieMarca.Name = "lblPieMarca";
            this.lblPieMarca.Size = new System.Drawing.Size(280, 44);
            this.lblPieMarca.TabIndex = 4;
            this.lblPieMarca.Text = "Acceso autorizado para personal del sistema";
            this.lblPieMarca.Click += new System.EventHandler(this.lblPieMarca_Click);
            // 
            // sepMarca
            // 
            this.sepMarca.BackColor = System.Drawing.Color.Transparent;
            this.sepMarca.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(211)))), ((int)(((byte)(153)))));
            this.sepMarca.Location = new System.Drawing.Point(40, 490);
            this.sepMarca.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.sepMarca.Name = "sepMarca";
            this.sepMarca.Size = new System.Drawing.Size(280, 2);
            this.sepMarca.TabIndex = 3;
            // 
            // lblDescripcionMarca
            // 
            this.lblDescripcionMarca.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblDescripcionMarca.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.lblDescripcionMarca.Location = new System.Drawing.Point(40, 258);
            this.lblDescripcionMarca.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDescripcionMarca.Name = "lblDescripcionMarca";
            this.lblDescripcionMarca.Size = new System.Drawing.Size(280, 150);
            this.lblDescripcionMarca.TabIndex = 2;
            this.lblDescripcionMarca.Text = "Administra clientes, planes de préstamo, cajas y operaciones diarias de forma seg" +
    "ura y ordenada.";
            // 
            // lblBienvenida
            // 
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBienvenida.ForeColor = System.Drawing.Color.White;
            this.lblBienvenida.Location = new System.Drawing.Point(40, 112);
            this.lblBienvenida.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(280, 120);
            this.lblBienvenida.TabIndex = 1;
            this.lblBienvenida.Text = "Control de Préstamos y Cobros";
            // 
            // lblSistema
            // 
            this.lblSistema.AutoSize = true;
            this.lblSistema.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSistema.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(243)))), ((int)(((byte)(208)))));
            this.lblSistema.Location = new System.Drawing.Point(40, 52);
            this.lblSistema.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSistema.Name = "lblSistema";
            this.lblSistema.Size = new System.Drawing.Size(214, 28);
            this.lblSistema.TabIndex = 0;
            this.lblSistema.Text = "GESTIONPRESTAMOS";
            // 
            // FrmLogin
            // 
            this.AcceptButton = this.btnIniciarSesion;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1800, 1050);
            this.Controls.Add(this.pnlTarjetaLogin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "FrmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inicio de Sesión - GestionPrestamos";
            this.Load += new System.EventHandler(this.FrmLogin_Load);
            this.pnlTarjetaLogin.ResumeLayout(false);
            this.pnlAcceso.ResumeLayout(false);
            this.pnlAcceso.PerformLayout();
            this.pnlMarca.ResumeLayout(false);
            this.pnlMarca.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlTarjetaLogin;
        private Guna.UI2.WinForms.Guna2Panel pnlMarca;
        private System.Windows.Forms.Label lblSistema;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblDescripcionMarca;
        private Guna.UI2.WinForms.Guna2Separator sepMarca;
        private System.Windows.Forms.Label lblPieMarca;
        private Guna.UI2.WinForms.Guna2Panel pnlAcceso;
        private System.Windows.Forms.Label lblTituloLogin;
        private System.Windows.Forms.Label lblSubtituloLogin;
        private System.Windows.Forms.Label lblUsuario;
        private Guna.UI2.WinForms.Guna2TextBox txtUsuario;
        private System.Windows.Forms.Label lblContrasena;
        private Guna.UI2.WinForms.Guna2TextBox txtContrasena;
        private Guna.UI2.WinForms.Guna2CheckBox chkMostrarContrasena;
        private Guna.UI2.WinForms.Guna2Button btnIniciarSesion;
        private Guna.UI2.WinForms.Guna2Button btnSalir;
        private System.Windows.Forms.Label lblEstadoLogin;
        private Guna.UI2.WinForms.Guna2AnimateWindow guna2AnimateWindow1;
    }
}