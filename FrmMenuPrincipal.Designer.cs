namespace GestionPrestamos
{
    partial class FrmMenuPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        private Guna.UI2.WinForms.Guna2Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblSubLogo;
        private System.Windows.Forms.FlowLayoutPanel flpMenu;
        private System.Windows.Forms.Panel pnlPieUsuario;
        private System.Windows.Forms.Label lblUsuarioIcono;
        private System.Windows.Forms.Label lblUsuarioActual;
        private System.Windows.Forms.Label lblRolActual;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblModuloTitulo;
        private System.Windows.Forms.Label lblSistemaHeader;
        private System.Windows.Forms.Label lblFechaHeader;
        private System.Windows.Forms.Panel pnlContenido;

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
            this.flpMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblSubLogo = new System.Windows.Forms.Label();
            this.pnlPieUsuario = new System.Windows.Forms.Panel();
            this.lblUsuarioIcono = new System.Windows.Forms.Label();
            this.lblUsuarioActual = new System.Windows.Forms.Label();
            this.lblRolActual = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblModuloTitulo = new System.Windows.Forms.Label();
            this.lblSistemaHeader = new System.Windows.Forms.Label();
            this.lblFechaHeader = new System.Windows.Forms.Label();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlPieUsuario.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlSidebar
            //
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.pnlSidebar.Controls.Add(this.flpMenu);
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.pnlSidebar.Controls.Add(this.pnlPieUsuario);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(320, 900);
            this.pnlSidebar.TabIndex = 0;
            //
            // flpMenu
            //
            this.flpMenu.AutoScroll = false;
            this.flpMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.flpMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMenu.Location = new System.Drawing.Point(0, 140);
            this.flpMenu.Name = "flpMenu";
            this.flpMenu.Padding = new System.Windows.Forms.Padding(16, 10, 12, 10);
            this.flpMenu.Size = new System.Drawing.Size(320, 648);
            this.flpMenu.TabIndex = 0;
            this.flpMenu.WrapContents = false;
            //
            // pnlLogo
            //
            this.pnlLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.pnlLogo.Controls.Add(this.lblLogo);
            this.pnlLogo.Controls.Add(this.lblSubLogo);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(320, 128);
            this.pnlLogo.TabIndex = 1;
            //
            // lblLogo
            //
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(22, 18);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(276, 72);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "GESTIÓN DE\r\nPRÉSTAMOS";
            //
            // lblSubLogo
            //
            this.lblSubLogo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.lblSubLogo.Location = new System.Drawing.Point(24, 92);
            this.lblSubLogo.Name = "lblSubLogo";
            this.lblSubLogo.Size = new System.Drawing.Size(272, 26);
            this.lblSubLogo.TabIndex = 1;
            this.lblSubLogo.Text = "Sistema financiero";
            //
            // pnlPieUsuario
            //
            this.pnlPieUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(92)))), ((int)(((byte)(66)))));
            this.pnlPieUsuario.Controls.Add(this.lblUsuarioIcono);
            this.pnlPieUsuario.Controls.Add(this.lblUsuarioActual);
            this.pnlPieUsuario.Controls.Add(this.lblRolActual);
            this.pnlPieUsuario.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPieUsuario.Location = new System.Drawing.Point(0, 788);
            this.pnlPieUsuario.Name = "pnlPieUsuario";
            this.pnlPieUsuario.Size = new System.Drawing.Size(320, 112);
            this.pnlPieUsuario.TabIndex = 2;
            //
            // lblUsuarioIcono
            //
            this.lblUsuarioIcono.Font = new System.Drawing.Font("Segoe UI Emoji", 16F);
            this.lblUsuarioIcono.ForeColor = System.Drawing.Color.White;
            this.lblUsuarioIcono.Location = new System.Drawing.Point(18, 24);
            this.lblUsuarioIcono.Name = "lblUsuarioIcono";
            this.lblUsuarioIcono.Size = new System.Drawing.Size(42, 46);
            this.lblUsuarioIcono.TabIndex = 0;
            this.lblUsuarioIcono.Text = "👤";
            //
            // lblUsuarioActual
            //
            this.lblUsuarioActual.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsuarioActual.ForeColor = System.Drawing.Color.White;
            this.lblUsuarioActual.Location = new System.Drawing.Point(66, 24);
            this.lblUsuarioActual.Name = "lblUsuarioActual";
            this.lblUsuarioActual.Size = new System.Drawing.Size(236, 26);
            this.lblUsuarioActual.TabIndex = 1;
            this.lblUsuarioActual.Text = "Usuario conectado";
            //
            // lblRolActual
            //
            this.lblRolActual.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRolActual.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.lblRolActual.Location = new System.Drawing.Point(66, 52);
            this.lblRolActual.Name = "lblRolActual";
            this.lblRolActual.Size = new System.Drawing.Size(236, 24);
            this.lblRolActual.TabIndex = 2;
            this.lblRolActual.Text = "Administrador";
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblModuloTitulo);
            this.pnlHeader.Controls.Add(this.lblSistemaHeader);
            this.pnlHeader.Controls.Add(this.lblFechaHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(320, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1180, 76);
            this.pnlHeader.TabIndex = 1;
            //
            // lblModuloTitulo
            //
            this.lblModuloTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblModuloTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblModuloTitulo.Location = new System.Drawing.Point(26, 10);
            this.lblModuloTitulo.Name = "lblModuloTitulo";
            this.lblModuloTitulo.Size = new System.Drawing.Size(760, 34);
            this.lblModuloTitulo.TabIndex = 0;
            this.lblModuloTitulo.Text = "Panel principal";
            //
            // lblSistemaHeader
            //
            this.lblSistemaHeader.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSistemaHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSistemaHeader.Location = new System.Drawing.Point(28, 46);
            this.lblSistemaHeader.Name = "lblSistemaHeader";
            this.lblSistemaHeader.Size = new System.Drawing.Size(760, 24);
            this.lblSistemaHeader.TabIndex = 1;
            this.lblSistemaHeader.Text = "Gestión de Préstamos";
            //
            // lblFechaHeader
            //
            this.lblFechaHeader.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblFechaHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFechaHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblFechaHeader.Location = new System.Drawing.Point(880, 0);
            this.lblFechaHeader.Name = "lblFechaHeader";
            this.lblFechaHeader.Padding = new System.Windows.Forms.Padding(0, 0, 24, 0);
            this.lblFechaHeader.Size = new System.Drawing.Size(300, 76);
            this.lblFechaHeader.TabIndex = 2;
            this.lblFechaHeader.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pnlContenido
            //
            this.pnlContenido.AutoScroll = true;
            this.pnlContenido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(320, 76);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(24);
            this.pnlContenido.Size = new System.Drawing.Size(1180, 824);
            this.pnlContenido.TabIndex = 2;
            //
            // FrmMenuPrincipal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1500, 900);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize = new System.Drawing.Size(1200, 760);
            this.Name = "FrmMenuPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de Préstamos";
            this.Load += new System.EventHandler(this.FrmMenuPrincipal_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlPieUsuario.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
    }
}
