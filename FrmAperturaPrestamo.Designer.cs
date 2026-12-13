namespace GestionPrestamos
{
    partial class FrmAperturaPrestamo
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
            this.txtCliente = new System.Windows.Forms.TextBox();
            this.btnBuscarCliente = new System.Windows.Forms.Button();
            this.lblCliente = new System.Windows.Forms.Label();
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.lblTipoPrestamo = new System.Windows.Forms.Label();
            this.cboTipoPrestamo = new System.Windows.Forms.ComboBox();
            this.lblTipoPlazo = new System.Windows.Forms.Label();
            this.cboTipoPlazo = new System.Windows.Forms.ComboBox();
            this.lblTipoAmort = new System.Windows.Forms.Label();
            this.cboTipoAmort = new System.Windows.Forms.ComboBox();
            this.lblMonto = new System.Windows.Forms.Label();
            this.txtMonto = new System.Windows.Forms.TextBox();
            this.lblPlazo = new System.Windows.Forms.Label();
            this.txtPlazo = new System.Windows.Forms.TextBox();
            this.lblTasa = new System.Windows.Forms.Label();
            this.txtTasa = new System.Windows.Forms.TextBox();
            this.lblFechaApertura = new System.Windows.Forms.Label();
            this.dtpFechaApertura = new System.Windows.Forms.DateTimePicker();
            this.lblFechaPrimerPago = new System.Windows.Forms.Label();
            this.dtpFechaPrimerPago = new System.Windows.Forms.DateTimePicker();
            this.chkSabado = new System.Windows.Forms.CheckBox();
            this.chkDomingo = new System.Windows.Forms.CheckBox();
            this.lblSeguro = new System.Windows.Forms.Label();
            this.txtSeguro = new System.Windows.Forms.TextBox();
            this.lblGastoCierre = new System.Windows.Forms.Label();
            this.txtGastoCierre = new System.Windows.Forms.TextBox();
            this.chkGastoFinanciado = new System.Windows.Forms.CheckBox();
            this.lblTipoMora = new System.Windows.Forms.Label();
            this.cboTipoMora = new System.Windows.Forms.ComboBox();
            this.lblValorMora = new System.Windows.Forms.Label();
            this.txtValorMora = new System.Windows.Forms.TextBox();
            this.lblTipoSeguro = new System.Windows.Forms.Label();
            this.cboTipoSeguro = new System.Windows.Forms.ComboBox();
            this.chkSeguroRepartido = new System.Windows.Forms.CheckBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.dgvCuotas = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            this.grpCliente.SuspendLayout();
            this.grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuotas)).BeginInit();
            this.SuspendLayout();
            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(14, 120, 85);
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 60;
            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(12, 15);
            this.lblTitulo.Text = "Apertura de Préstamo";
            // grpCliente
            this.grpCliente.Controls.Add(this.lblCliente);
            this.grpCliente.Controls.Add(this.txtCliente);
            this.grpCliente.Controls.Add(this.btnBuscarCliente);
            this.grpCliente.Location = new System.Drawing.Point(12, 70);
            this.grpCliente.Size = new System.Drawing.Size(960, 70);
            this.grpCliente.Text = "Cliente";
            // lblCliente
            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(10, 30);
            this.lblCliente.Text = "Cliente:";
            // txtCliente
            this.txtCliente.Location = new System.Drawing.Point(70, 27);
            this.txtCliente.ReadOnly = true;
            this.txtCliente.Size = new System.Drawing.Size(520, 23);
            // btnBuscarCliente
            this.btnBuscarCliente.Location = new System.Drawing.Point(600, 26);
            this.btnBuscarCliente.Size = new System.Drawing.Size(120, 26);
            this.btnBuscarCliente.Text = "Buscar...";
            this.btnBuscarCliente.UseVisualStyleBackColor = true;
            // grpDatos
            this.grpDatos.Controls.Add(this.lblTipoPrestamo);
            this.grpDatos.Controls.Add(this.cboTipoPrestamo);
            this.grpDatos.Controls.Add(this.lblTipoPlazo);
            this.grpDatos.Controls.Add(this.cboTipoPlazo);
            this.grpDatos.Controls.Add(this.lblTipoAmort);
            this.grpDatos.Controls.Add(this.cboTipoAmort);
            this.grpDatos.Controls.Add(this.lblMonto);
            this.grpDatos.Controls.Add(this.txtMonto);
            this.grpDatos.Controls.Add(this.lblPlazo);
            this.grpDatos.Controls.Add(this.txtPlazo);
            this.grpDatos.Controls.Add(this.lblTasa);
            this.grpDatos.Controls.Add(this.txtTasa);
            this.grpDatos.Controls.Add(this.lblFechaApertura);
            this.grpDatos.Controls.Add(this.dtpFechaApertura);
            this.grpDatos.Controls.Add(this.lblFechaPrimerPago);
            this.grpDatos.Controls.Add(this.dtpFechaPrimerPago);
            this.grpDatos.Controls.Add(this.chkSabado);
            this.grpDatos.Controls.Add(this.chkDomingo);
            this.grpDatos.Controls.Add(this.lblSeguro);
            this.grpDatos.Controls.Add(this.txtSeguro);
            this.grpDatos.Controls.Add(this.lblGastoCierre);
            this.grpDatos.Controls.Add(this.txtGastoCierre);
            this.grpDatos.Controls.Add(this.chkGastoFinanciado);
            this.grpDatos.Controls.Add(this.lblTipoMora);
            this.grpDatos.Controls.Add(this.cboTipoMora);
            this.grpDatos.Controls.Add(this.lblValorMora);
            this.grpDatos.Controls.Add(this.txtValorMora);
            this.grpDatos.Controls.Add(this.lblTipoSeguro);
            this.grpDatos.Controls.Add(this.cboTipoSeguro);
            this.grpDatos.Controls.Add(this.chkSeguroRepartido);
            this.grpDatos.Location = new System.Drawing.Point(12, 150);
            this.grpDatos.Size = new System.Drawing.Size(960, 200);
            this.grpDatos.Text = "Datos del préstamo";
            // lblTipoPrestamo
            this.lblTipoPrestamo.AutoSize = true;
            this.lblTipoPrestamo.Location = new System.Drawing.Point(10, 30);
            this.lblTipoPrestamo.Text = "Tipo préstamo:";
            // cboTipoPrestamo
            this.cboTipoPrestamo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoPrestamo.Location = new System.Drawing.Point(120, 27);
            this.cboTipoPrestamo.Size = new System.Drawing.Size(220, 23);
            // lblTipoPlazo
            this.lblTipoPlazo.AutoSize = true;
            this.lblTipoPlazo.Location = new System.Drawing.Point(360, 30);
            this.lblTipoPlazo.Text = "Tipo plazo:";
            // cboTipoPlazo
            this.cboTipoPlazo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoPlazo.Location = new System.Drawing.Point(440, 27);
            this.cboTipoPlazo.Size = new System.Drawing.Size(200, 23);
            // lblTipoAmort
            this.lblTipoAmort.AutoSize = true;
            this.lblTipoAmort.Location = new System.Drawing.Point(660, 30);
            this.lblTipoAmort.Text = "Amortización:";
            // cboTipoAmort
            this.cboTipoAmort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoAmort.Location = new System.Drawing.Point(750, 27);
            this.cboTipoAmort.Size = new System.Drawing.Size(190, 23);
            // lblMonto
            this.lblMonto.AutoSize = true;
            this.lblMonto.Location = new System.Drawing.Point(10, 65);
            this.lblMonto.Text = "Monto:";
            // txtMonto
            this.txtMonto.Location = new System.Drawing.Point(120, 62);
            this.txtMonto.Size = new System.Drawing.Size(120, 23);
            // lblPlazo
            this.lblPlazo.AutoSize = true;
            this.lblPlazo.Location = new System.Drawing.Point(260, 65);
            this.lblPlazo.Text = "Plazo:";
            // txtPlazo
            this.txtPlazo.Location = new System.Drawing.Point(310, 62);
            this.txtPlazo.Size = new System.Drawing.Size(80, 23);
            // lblTasa
            this.lblTasa.AutoSize = true;
            this.lblTasa.Location = new System.Drawing.Point(410, 65);
            this.lblTasa.Text = "Tasa % (mensual):";
            // txtTasa
            this.txtTasa.Location = new System.Drawing.Point(520, 62);
            this.txtTasa.Size = new System.Drawing.Size(90, 23);
            // lblFechaApertura
            this.lblFechaApertura.AutoSize = true;
            this.lblFechaApertura.Location = new System.Drawing.Point(10, 100);
            this.lblFechaApertura.Text = "Fecha apertura:";
            // dtpFechaApertura
            this.dtpFechaApertura.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaApertura.Location = new System.Drawing.Point(120, 96);
            this.dtpFechaApertura.Size = new System.Drawing.Size(140, 23);
            // lblFechaPrimerPago
            this.lblFechaPrimerPago.AutoSize = true;
            this.lblFechaPrimerPago.Location = new System.Drawing.Point(280, 100);
            this.lblFechaPrimerPago.Text = "Primer pago:";
            // dtpFechaPrimerPago
            this.dtpFechaPrimerPago.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaPrimerPago.Location = new System.Drawing.Point(370, 96);
            this.dtpFechaPrimerPago.Size = new System.Drawing.Size(140, 23);
            // chkSabado
            this.chkSabado.AutoSize = true;
            this.chkSabado.Location = new System.Drawing.Point(540, 98);
            this.chkSabado.Text = "Incluye sábado";
            // chkDomingo
            this.chkDomingo.AutoSize = true;
            this.chkDomingo.Location = new System.Drawing.Point(660, 98);
            this.chkDomingo.Text = "Incluye domingo";
            // lblSeguro
            this.lblSeguro.AutoSize = true;
            this.lblSeguro.Location = new System.Drawing.Point(10, 135);
            this.lblSeguro.Text = "Seguro (monto):";
            // txtSeguro
            this.txtSeguro.Location = new System.Drawing.Point(120, 132);
            this.txtSeguro.Size = new System.Drawing.Size(120, 23);
            this.txtSeguro.Text = "0";
            // lblGastoCierre
            this.lblGastoCierre.AutoSize = true;
            this.lblGastoCierre.Location = new System.Drawing.Point(260, 135);
            this.lblGastoCierre.Text = "Gasto cierre:";
            // txtGastoCierre
            this.txtGastoCierre.Location = new System.Drawing.Point(350, 132);
            this.txtGastoCierre.Size = new System.Drawing.Size(120, 23);
            this.txtGastoCierre.Text = "0";
            // chkGastoFinanciado
            this.chkGastoFinanciado.AutoSize = true;
            this.chkGastoFinanciado.Location = new System.Drawing.Point(490, 134);
            this.chkGastoFinanciado.Text = "Gasto cierre financiado";
            // lblTipoMora
            this.lblTipoMora.AutoSize = true;
            this.lblTipoMora.Location = new System.Drawing.Point(10, 170);
            this.lblTipoMora.Text = "Tipo mora:";
            // cboTipoMora
            this.cboTipoMora.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoMora.Location = new System.Drawing.Point(120, 167);
            this.cboTipoMora.Size = new System.Drawing.Size(120, 23);
            this.cboTipoMora.Items.AddRange(new object[] { "Fijo", "Porcentaje" });
            // lblValorMora
            this.lblValorMora.AutoSize = true;
            this.lblValorMora.Location = new System.Drawing.Point(260, 170);
            this.lblValorMora.Text = "Valor mora:";
            // txtValorMora
            this.txtValorMora.Location = new System.Drawing.Point(350, 167);
            this.txtValorMora.Size = new System.Drawing.Size(120, 23);
            this.txtValorMora.Text = "0";
            // lblTipoSeguro
            this.lblTipoSeguro.AutoSize = true;
            this.lblTipoSeguro.Location = new System.Drawing.Point(490, 170);
            this.lblTipoSeguro.Text = "Tipo seguro:";
            // cboTipoSeguro
            this.cboTipoSeguro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoSeguro.Location = new System.Drawing.Point(590, 167);
            this.cboTipoSeguro.Size = new System.Drawing.Size(140, 23);
            this.cboTipoSeguro.Items.AddRange(new object[] { "Ninguno", "Monto fijo", "Porcentaje" });
            // chkSeguroRepartido
            this.chkSeguroRepartido.AutoSize = true;
            this.chkSeguroRepartido.Location = new System.Drawing.Point(750, 170);
            this.chkSeguroRepartido.Text = "Seguro repartido";
            // btnCalcular
            this.btnCalcular.BackColor = System.Drawing.Color.FromArgb(14, 120, 85);
            this.btnCalcular.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalcular.ForeColor = System.Drawing.Color.White;
            this.btnCalcular.Location = new System.Drawing.Point(690, 128);
            this.btnCalcular.Size = new System.Drawing.Size(120, 30);
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = false;
            // btnGuardar
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(14, 120, 85);
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(820, 128);
            this.btnGuardar.Size = new System.Drawing.Size(120, 30);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            // dgvCuotas
            this.dgvCuotas.AllowUserToAddRows = false;
            this.dgvCuotas.AllowUserToDeleteRows = false;
            this.dgvCuotas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCuotas.BackgroundColor = System.Drawing.Color.White;
            this.dgvCuotas.Location = new System.Drawing.Point(12, 360);
            this.dgvCuotas.ReadOnly = true;
            this.dgvCuotas.RowHeadersVisible = false;
            this.dgvCuotas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCuotas.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCuotas.Size = new System.Drawing.Size(960, 260);
            // FrmAperturaPrestamo
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 641);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.grpCliente);
            this.Controls.Add(this.grpDatos);
            this.Controls.Add(this.dgvCuotas);
            this.Name = "FrmAperturaPrestamo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Apertura de Préstamo";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.grpCliente.ResumeLayout(false);
            this.grpCliente.PerformLayout();
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuotas)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.Button btnBuscarCliente;
        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblTipoPrestamo;
        private System.Windows.Forms.ComboBox cboTipoPrestamo;
        private System.Windows.Forms.Label lblTipoPlazo;
        private System.Windows.Forms.ComboBox cboTipoPlazo;
        private System.Windows.Forms.Label lblTipoAmort;
        private System.Windows.Forms.ComboBox cboTipoAmort;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.TextBox txtMonto;
        private System.Windows.Forms.Label lblPlazo;
        private System.Windows.Forms.TextBox txtPlazo;
        private System.Windows.Forms.Label lblTasa;
        private System.Windows.Forms.TextBox txtTasa;
        private System.Windows.Forms.Label lblFechaApertura;
        private System.Windows.Forms.DateTimePicker dtpFechaApertura;
        private System.Windows.Forms.Label lblFechaPrimerPago;
        private System.Windows.Forms.DateTimePicker dtpFechaPrimerPago;
        private System.Windows.Forms.CheckBox chkSabado;
        private System.Windows.Forms.CheckBox chkDomingo;
        private System.Windows.Forms.Label lblSeguro;
        private System.Windows.Forms.TextBox txtSeguro;
        private System.Windows.Forms.Label lblGastoCierre;
        private System.Windows.Forms.TextBox txtGastoCierre;
        private System.Windows.Forms.CheckBox chkGastoFinanciado;
        private System.Windows.Forms.Label lblTipoMora;
        private System.Windows.Forms.ComboBox cboTipoMora;
        private System.Windows.Forms.Label lblValorMora;
        private System.Windows.Forms.TextBox txtValorMora;
        private System.Windows.Forms.Label lblTipoSeguro;
        private System.Windows.Forms.ComboBox cboTipoSeguro;
        private System.Windows.Forms.CheckBox chkSeguroRepartido;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.DataGridView dgvCuotas;
    }
}
