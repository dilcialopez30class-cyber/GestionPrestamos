namespace GestionPrestamos
{
    partial class FormRecibosIngreso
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

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grpPrestamo = new System.Windows.Forms.GroupBox();
            this.lblPrestamo = new System.Windows.Forms.Label();
            this.txtPrestamo = new System.Windows.Forms.TextBox();
            this.btnBuscarPrestamo = new System.Windows.Forms.Button();
            this.lblClienteInfo = new System.Windows.Forms.Label();
            this.grpPago = new System.Windows.Forms.GroupBox();
            this.lblTipoPago = new System.Windows.Forms.Label();
            this.cboTipoPago = new System.Windows.Forms.ComboBox();
            this.lblModoAbono = new System.Windows.Forms.Label();
            this.cboModoAbono = new System.Windows.Forms.ComboBox();
            this.lblMonto = new System.Windows.Forms.Label();
            this.txtMonto = new System.Windows.Forms.TextBox();
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.btnAplicar = new System.Windows.Forms.Button();
            this.dgvCuotas = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            this.grpPrestamo.SuspendLayout();
            this.grpPago.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuotas)).BeginInit();
            this.SuspendLayout();
            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(14, 120, 85);
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(984, 60);
            this.pnlTop.TabIndex = 0;
            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(12, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(210, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Recibos de Ingresos";
            // grpPrestamo
            this.grpPrestamo.Controls.Add(this.lblPrestamo);
            this.grpPrestamo.Controls.Add(this.txtPrestamo);
            this.grpPrestamo.Controls.Add(this.btnBuscarPrestamo);
            this.grpPrestamo.Controls.Add(this.lblClienteInfo);
            this.grpPrestamo.Location = new System.Drawing.Point(12, 70);
            this.grpPrestamo.Name = "grpPrestamo";
            this.grpPrestamo.Size = new System.Drawing.Size(960, 80);
            this.grpPrestamo.TabIndex = 1;
            this.grpPrestamo.TabStop = false;
            this.grpPrestamo.Text = "Préstamo";
            // lblPrestamo
            this.lblPrestamo.AutoSize = true;
            this.lblPrestamo.Location = new System.Drawing.Point(10, 30);
            this.lblPrestamo.Name = "lblPrestamo";
            this.lblPrestamo.Size = new System.Drawing.Size(84, 15);
            this.lblPrestamo.TabIndex = 0;
            this.lblPrestamo.Text = "N° Préstamo:";
            // txtPrestamo
            this.txtPrestamo.Location = new System.Drawing.Point(100, 27);
            this.txtPrestamo.Name = "txtPrestamo";
            this.txtPrestamo.ReadOnly = true;
            this.txtPrestamo.Size = new System.Drawing.Size(220, 23);
            this.txtPrestamo.TabIndex = 1;
            // btnBuscarPrestamo
            this.btnBuscarPrestamo.Location = new System.Drawing.Point(330, 26);
            this.btnBuscarPrestamo.Name = "btnBuscarPrestamo";
            this.btnBuscarPrestamo.Size = new System.Drawing.Size(120, 26);
            this.btnBuscarPrestamo.TabIndex = 2;
            this.btnBuscarPrestamo.Text = "Buscar...";
            this.btnBuscarPrestamo.UseVisualStyleBackColor = true;
            // lblClienteInfo
            this.lblClienteInfo.AutoSize = true;
            this.lblClienteInfo.Location = new System.Drawing.Point(470, 30);
            this.lblClienteInfo.Name = "lblClienteInfo";
            this.lblClienteInfo.Size = new System.Drawing.Size(0, 15);
            this.lblClienteInfo.TabIndex = 3;
            // grpPago
            this.grpPago.Controls.Add(this.lblTipoPago);
            this.grpPago.Controls.Add(this.cboTipoPago);
            this.grpPago.Controls.Add(this.lblModoAbono);
            this.grpPago.Controls.Add(this.cboModoAbono);
            this.grpPago.Controls.Add(this.lblMonto);
            this.grpPago.Controls.Add(this.txtMonto);
            this.grpPago.Controls.Add(this.lblFecha);
            this.grpPago.Controls.Add(this.dtpFecha);
            this.grpPago.Controls.Add(this.btnAplicar);
            this.grpPago.Location = new System.Drawing.Point(12, 160);
            this.grpPago.Name = "grpPago";
            this.grpPago.Size = new System.Drawing.Size(960, 90);
            this.grpPago.TabIndex = 2;
            this.grpPago.TabStop = false;
            this.grpPago.Text = "Pago";
            // lblTipoPago
            this.lblTipoPago.AutoSize = true;
            this.lblTipoPago.Location = new System.Drawing.Point(10, 35);
            this.lblTipoPago.Name = "lblTipoPago";
            this.lblTipoPago.Size = new System.Drawing.Size(33, 15);
            this.lblTipoPago.TabIndex = 0;
            this.lblTipoPago.Text = "Tipo:";
            // cboTipoPago
            this.cboTipoPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoPago.FormattingEnabled = true;
            this.cboTipoPago.Items.AddRange(new object[] {
            "Pago normal",
            "Solo mora",
            "Abono a capital"});
            this.cboTipoPago.Location = new System.Drawing.Point(60, 32);
            this.cboTipoPago.Name = "cboTipoPago";
            this.cboTipoPago.Size = new System.Drawing.Size(170, 23);
            this.cboTipoPago.TabIndex = 1;
            // lblModoAbono
            this.lblModoAbono.AutoSize = true;
            this.lblModoAbono.Location = new System.Drawing.Point(240, 35);
            this.lblModoAbono.Name = "lblModoAbono";
            this.lblModoAbono.Size = new System.Drawing.Size(80, 15);
            this.lblModoAbono.TabIndex = 2;
            this.lblModoAbono.Text = "Modo abono:";
            // cboModoAbono
            this.cboModoAbono.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboModoAbono.FormattingEnabled = true;
            this.cboModoAbono.Items.AddRange(new object[] {
            "Reducir cuota",
            "Reducir plazo"});
            this.cboModoAbono.Location = new System.Drawing.Point(320, 32);
            this.cboModoAbono.Name = "cboModoAbono";
            this.cboModoAbono.Size = new System.Drawing.Size(170, 23);
            this.cboModoAbono.TabIndex = 3;
            // lblMonto
            this.lblMonto.AutoSize = true;
            this.lblMonto.Location = new System.Drawing.Point(500, 35);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new System.Drawing.Size(46, 15);
            this.lblMonto.TabIndex = 4;
            this.lblMonto.Text = "Monto:";
            // txtMonto
            this.txtMonto.Location = new System.Drawing.Point(550, 32);
            this.txtMonto.Name = "txtMonto";
            this.txtMonto.Size = new System.Drawing.Size(120, 23);
            this.txtMonto.TabIndex = 5;
            // lblFecha
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(680, 35);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(41, 15);
            this.lblFecha.TabIndex = 6;
            this.lblFecha.Text = "Fecha:";
            // dtpFecha
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(730, 32);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(110, 23);
            this.dtpFecha.TabIndex = 7;
            // btnAplicar
            this.btnAplicar.BackColor = System.Drawing.Color.FromArgb(14, 120, 85);
            this.btnAplicar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAplicar.ForeColor = System.Drawing.Color.White;
            this.btnAplicar.Location = new System.Drawing.Point(850, 30);
            this.btnAplicar.Name = "btnAplicar";
            this.btnAplicar.Size = new System.Drawing.Size(100, 30);
            this.btnAplicar.TabIndex = 8;
            this.btnAplicar.Text = "Aplicar";
            this.btnAplicar.UseVisualStyleBackColor = false;
            // dgvCuotas
            this.dgvCuotas.AllowUserToAddRows = false;
            this.dgvCuotas.AllowUserToDeleteRows = false;
            this.dgvCuotas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCuotas.BackgroundColor = System.Drawing.Color.White;
            this.dgvCuotas.Location = new System.Drawing.Point(12, 260);
            this.dgvCuotas.Name = "dgvCuotas";
            this.dgvCuotas.ReadOnly = true;
            this.dgvCuotas.RowHeadersVisible = false;
            this.dgvCuotas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCuotas.Size = new System.Drawing.Size(960, 290);
            this.dgvCuotas.TabIndex = 3;
            this.dgvCuotas.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            // FormRecibosIngreso
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.grpPrestamo);
            this.Controls.Add(this.grpPago);
            this.Controls.Add(this.dgvCuotas);
            this.Name = "FormRecibosIngreso";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Recibos de Ingresos";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.grpPrestamo.ResumeLayout(false);
            this.grpPrestamo.PerformLayout();
            this.grpPago.ResumeLayout(false);
            this.grpPago.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuotas)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpPrestamo;
        private System.Windows.Forms.Label lblPrestamo;
        private System.Windows.Forms.TextBox txtPrestamo;
        private System.Windows.Forms.Button btnBuscarPrestamo;
        private System.Windows.Forms.Label lblClienteInfo;
        private System.Windows.Forms.GroupBox grpPago;
        private System.Windows.Forms.Label lblTipoPago;
        private System.Windows.Forms.ComboBox cboTipoPago;
        private System.Windows.Forms.Label lblModoAbono;
        private System.Windows.Forms.ComboBox cboModoAbono;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.TextBox txtMonto;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Button btnAplicar;
        private System.Windows.Forms.DataGridView dgvCuotas;
    }
}
