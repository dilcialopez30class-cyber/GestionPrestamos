namespace GestionPrestamos
{
    partial class FormRenovacionPrestamo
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
            this.grpCliente = new System.Windows.Forms.GroupBox();
            this.lblCliente = new System.Windows.Forms.Label();
            this.txtCliente = new System.Windows.Forms.TextBox();
            this.btnBuscarCliente = new System.Windows.Forms.Button();
            this.grpPrevios = new System.Windows.Forms.GroupBox();
            this.dgvPrevios = new System.Windows.Forms.DataGridView();
            this.btnAgregarPrestamo = new System.Windows.Forms.Button();
            this.lblModalidad = new System.Windows.Forms.Label();
            this.cboModalidad = new System.Windows.Forms.ComboBox();
            this.lblFechaCorte = new System.Windows.Forms.Label();
            this.dtpFechaCorte = new System.Windows.Forms.DateTimePicker();
            this.lblTotalSaldos = new System.Windows.Forms.Label();
            this.txtTotalSaldos = new System.Windows.Forms.TextBox();
            this.lblNuevoMonto = new System.Windows.Forms.Label();
            this.txtNuevoMonto = new System.Windows.Forms.TextBox();
            this.lblDesembolsoFinal = new System.Windows.Forms.Label();
            this.txtDesembolsoFinal = new System.Windows.Forms.TextBox();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.txtDescuento = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnGuardarRenovacion = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            this.grpCliente.SuspendLayout();
            this.grpPrevios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrevios)).BeginInit();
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
            this.lblTitulo.Size = new System.Drawing.Size(260, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Renovación de Préstamos";
            // grpCliente
            this.grpCliente.Controls.Add(this.lblCliente);
            this.grpCliente.Controls.Add(this.txtCliente);
            this.grpCliente.Controls.Add(this.btnBuscarCliente);
            this.grpCliente.Location = new System.Drawing.Point(12, 70);
            this.grpCliente.Name = "grpCliente";
            this.grpCliente.Size = new System.Drawing.Size(960, 70);
            this.grpCliente.TabIndex = 1;
            this.grpCliente.TabStop = false;
            this.grpCliente.Text = "Cliente";
            // lblCliente
            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(10, 30);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(50, 15);
            this.lblCliente.TabIndex = 0;
            this.lblCliente.Text = "Cliente:";
            // txtCliente
            this.txtCliente.Location = new System.Drawing.Point(70, 27);
            this.txtCliente.Name = "txtCliente";
            this.txtCliente.ReadOnly = true;
            this.txtCliente.Size = new System.Drawing.Size(520, 23);
            this.txtCliente.TabIndex = 1;
            // btnBuscarCliente
            this.btnBuscarCliente.Location = new System.Drawing.Point(600, 26);
            this.btnBuscarCliente.Name = "btnBuscarCliente";
            this.btnBuscarCliente.Size = new System.Drawing.Size(120, 26);
            this.btnBuscarCliente.TabIndex = 2;
            this.btnBuscarCliente.Text = "Buscar cliente";
            this.btnBuscarCliente.UseVisualStyleBackColor = true;
            // grpPrevios
            this.grpPrevios.Controls.Add(this.dgvPrevios);
            this.grpPrevios.Controls.Add(this.btnAgregarPrestamo);
            this.grpPrevios.Location = new System.Drawing.Point(12, 150);
            this.grpPrevios.Name = "grpPrevios";
            this.grpPrevios.Size = new System.Drawing.Size(960, 220);
            this.grpPrevios.TabIndex = 2;
            this.grpPrevios.TabStop = false;
            this.grpPrevios.Text = "Préstamos anteriores (máx. 3)";
            // dgvPrevios
            this.dgvPrevios.AllowUserToAddRows = false;
            this.dgvPrevios.AllowUserToDeleteRows = false;
            this.dgvPrevios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrevios.BackgroundColor = System.Drawing.Color.White;
            this.dgvPrevios.Location = new System.Drawing.Point(10, 25);
            this.dgvPrevios.Name = "dgvPrevios";
            this.dgvPrevios.ReadOnly = true;
            this.dgvPrevios.RowHeadersVisible = false;
            this.dgvPrevios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrevios.Size = new System.Drawing.Size(800, 180);
            this.dgvPrevios.TabIndex = 0;
            // btnAgregarPrestamo
            this.btnAgregarPrestamo.Location = new System.Drawing.Point(820, 25);
            this.btnAgregarPrestamo.Name = "btnAgregarPrestamo";
            this.btnAgregarPrestamo.Size = new System.Drawing.Size(120, 30);
            this.btnAgregarPrestamo.TabIndex = 1;
            this.btnAgregarPrestamo.Text = "Agregar préstamo";
            this.btnAgregarPrestamo.UseVisualStyleBackColor = true;
            // lblModalidad
            this.lblModalidad.AutoSize = true;
            this.lblModalidad.Location = new System.Drawing.Point(12, 385);
            this.lblModalidad.Name = "lblModalidad";
            this.lblModalidad.Size = new System.Drawing.Size(108, 15);
            this.lblModalidad.TabIndex = 3;
            this.lblModalidad.Text = "Modalidad saldo:";
            // cboModalidad
            this.cboModalidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboModalidad.FormattingEnabled = true;
            this.cboModalidad.Items.AddRange(new object[] {
            "Capital pendiente",
            "Saldo a una fecha",
            "Saldo general"});
            this.cboModalidad.Location = new System.Drawing.Point(130, 382);
            this.cboModalidad.Name = "cboModalidad";
            this.cboModalidad.Size = new System.Drawing.Size(220, 23);
            this.cboModalidad.TabIndex = 4;
            // lblFechaCorte
            this.lblFechaCorte.AutoSize = true;
            this.lblFechaCorte.Location = new System.Drawing.Point(370, 385);
            this.lblFechaCorte.Name = "lblFechaCorte";
            this.lblFechaCorte.Size = new System.Drawing.Size(75, 15);
            this.lblFechaCorte.TabIndex = 5;
            this.lblFechaCorte.Text = "Fecha corte:";
            // dtpFechaCorte
            this.dtpFechaCorte.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaCorte.Location = new System.Drawing.Point(450, 382);
            this.dtpFechaCorte.Name = "dtpFechaCorte";
            this.dtpFechaCorte.Size = new System.Drawing.Size(120, 23);
            this.dtpFechaCorte.TabIndex = 6;
            // lblTotalSaldos
            this.lblTotalSaldos.AutoSize = true;
            this.lblTotalSaldos.Location = new System.Drawing.Point(590, 385);
            this.lblTotalSaldos.Name = "lblTotalSaldos";
            this.lblTotalSaldos.Size = new System.Drawing.Size(77, 15);
            this.lblTotalSaldos.TabIndex = 7;
            this.lblTotalSaldos.Text = "Total saldos:";
            // txtTotalSaldos
            this.txtTotalSaldos.Location = new System.Drawing.Point(670, 382);
            this.txtTotalSaldos.Name = "txtTotalSaldos";
            this.txtTotalSaldos.ReadOnly = true;
            this.txtTotalSaldos.Size = new System.Drawing.Size(140, 23);
            this.txtTotalSaldos.TabIndex = 8;
            // lblNuevoMonto
            this.lblNuevoMonto.AutoSize = true;
            this.lblNuevoMonto.Location = new System.Drawing.Point(12, 420);
            this.lblNuevoMonto.Name = "lblNuevoMonto";
            this.lblNuevoMonto.Size = new System.Drawing.Size(102, 15);
            this.lblNuevoMonto.TabIndex = 9;
            this.lblNuevoMonto.Text = "Monto nuevo:";
            // txtNuevoMonto
            this.txtNuevoMonto.Location = new System.Drawing.Point(120, 417);
            this.txtNuevoMonto.Name = "txtNuevoMonto";
            this.txtNuevoMonto.Size = new System.Drawing.Size(110, 23);
            this.txtNuevoMonto.TabIndex = 10;
            // lblDescuento
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Location = new System.Drawing.Point(245, 420);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Size = new System.Drawing.Size(68, 15);
            this.lblDescuento.TabIndex = 11;
            this.lblDescuento.Text = "Descuento:";
            // txtDescuento
            this.txtDescuento.Location = new System.Drawing.Point(320, 417);
            this.txtDescuento.Name = "txtDescuento";
            this.txtDescuento.Size = new System.Drawing.Size(100, 23);
            this.txtDescuento.TabIndex = 12;
            this.txtDescuento.Text = "0";
            // lblDesembolsoFinal
            this.lblDesembolsoFinal.AutoSize = true;
            this.lblDesembolsoFinal.Location = new System.Drawing.Point(435, 420);
            this.lblDesembolsoFinal.Name = "lblDesembolsoFinal";
            this.lblDesembolsoFinal.Size = new System.Drawing.Size(109, 15);
            this.lblDesembolsoFinal.TabIndex = 13;
            this.lblDesembolsoFinal.Text = "Desembolso final:";
            // txtDesembolsoFinal
            this.txtDesembolsoFinal.Location = new System.Drawing.Point(550, 417);
            this.txtDesembolsoFinal.Name = "txtDesembolsoFinal";
            this.txtDesembolsoFinal.ReadOnly = true;
            this.txtDesembolsoFinal.Size = new System.Drawing.Size(100, 23);
            this.txtDesembolsoFinal.TabIndex = 14;
            // btnCalcular
            this.btnCalcular.Location = new System.Drawing.Point(660, 415);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(110, 30);
            this.btnCalcular.TabIndex = 15;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            // btnGuardarRenovacion
            this.btnGuardarRenovacion.BackColor = System.Drawing.Color.FromArgb(14, 120, 85);
            this.btnGuardarRenovacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarRenovacion.ForeColor = System.Drawing.Color.White;
            this.btnGuardarRenovacion.Location = new System.Drawing.Point(780, 415);
            this.btnGuardarRenovacion.Name = "btnGuardarRenovacion";
            this.btnGuardarRenovacion.Size = new System.Drawing.Size(180, 30);
            this.btnGuardarRenovacion.TabIndex = 16;
            this.btnGuardarRenovacion.Text = "Guardar renovación";
            this.btnGuardarRenovacion.UseVisualStyleBackColor = false;
            // FormRenovacionPrestamo
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 481);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.grpCliente);
            this.Controls.Add(this.grpPrevios);
            this.Controls.Add(this.lblModalidad);
            this.Controls.Add(this.cboModalidad);
            this.Controls.Add(this.lblFechaCorte);
            this.Controls.Add(this.dtpFechaCorte);
            this.Controls.Add(this.lblTotalSaldos);
            this.Controls.Add(this.txtTotalSaldos);
            this.Controls.Add(this.lblNuevoMonto);
            this.Controls.Add(this.txtNuevoMonto);
            this.Controls.Add(this.lblDescuento);
            this.Controls.Add(this.txtDescuento);
            this.Controls.Add(this.lblDesembolsoFinal);
            this.Controls.Add(this.txtDesembolsoFinal);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.btnGuardarRenovacion);
            this.Name = "FormRenovacionPrestamo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Renovación de Préstamos";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.grpCliente.ResumeLayout(false);
            this.grpCliente.PerformLayout();
            this.grpPrevios.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrevios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.Button btnBuscarCliente;
        private System.Windows.Forms.GroupBox grpPrevios;
        private System.Windows.Forms.DataGridView dgvPrevios;
        private System.Windows.Forms.Button btnAgregarPrestamo;
        private System.Windows.Forms.Label lblModalidad;
        private System.Windows.Forms.ComboBox cboModalidad;
        private System.Windows.Forms.Label lblFechaCorte;
        private System.Windows.Forms.DateTimePicker dtpFechaCorte;
        private System.Windows.Forms.Label lblTotalSaldos;
        private System.Windows.Forms.TextBox txtTotalSaldos;
        private System.Windows.Forms.Label lblNuevoMonto;
        private System.Windows.Forms.TextBox txtNuevoMonto;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.TextBox txtDescuento;
        private System.Windows.Forms.Label lblDesembolsoFinal;
        private System.Windows.Forms.TextBox txtDesembolsoFinal;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnGuardarRenovacion;
    }
}
