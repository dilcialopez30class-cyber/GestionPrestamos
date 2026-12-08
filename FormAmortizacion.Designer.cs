namespace GestionPrestamos
{
    partial class FormAmortizacion
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlParametros;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.NumericUpDown numMonto;
        private System.Windows.Forms.Label lblTasa;
        private System.Windows.Forms.NumericUpDown numTasa;
        private System.Windows.Forms.Label lblPlazo;
        private System.Windows.Forms.NumericUpDown numPlazo;
        private System.Windows.Forms.Label lblTipoPlazo;
        private System.Windows.Forms.ComboBox cboTipoPlazo;
        private System.Windows.Forms.Label lblTipoAmortizacion;
        private System.Windows.Forms.ComboBox cboTipoAmortizacion;
        private System.Windows.Forms.Label lblApertura;
        private System.Windows.Forms.DateTimePicker dtpApertura;
        private System.Windows.Forms.Label lblSeguro;
        private System.Windows.Forms.NumericUpDown numSeguro;
        private System.Windows.Forms.Label lblGastoCierre;
        private System.Windows.Forms.NumericUpDown numGastoCierre;
        private System.Windows.Forms.CheckBox chkSabado;
        private System.Windows.Forms.CheckBox chkDomingo;
        private System.Windows.Forms.CheckBox chkSeguroRepartido;
        private System.Windows.Forms.CheckBox chkGastoFinanciado;
        private Guna.UI2.WinForms.Guna2Button btnCalcular;
        private Guna.UI2.WinForms.Guna2Button btnLimpiar;
        private System.Windows.Forms.DataGridView dgvCuotas;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Label lblResumen;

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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlParametros = new System.Windows.Forms.Panel();
            this.lblMonto = new System.Windows.Forms.Label();
            this.numMonto = new System.Windows.Forms.NumericUpDown();
            this.lblTasa = new System.Windows.Forms.Label();
            this.numTasa = new System.Windows.Forms.NumericUpDown();
            this.lblPlazo = new System.Windows.Forms.Label();
            this.numPlazo = new System.Windows.Forms.NumericUpDown();
            this.lblTipoPlazo = new System.Windows.Forms.Label();
            this.cboTipoPlazo = new System.Windows.Forms.ComboBox();
            this.lblTipoAmortizacion = new System.Windows.Forms.Label();
            this.cboTipoAmortizacion = new System.Windows.Forms.ComboBox();
            this.lblApertura = new System.Windows.Forms.Label();
            this.dtpApertura = new System.Windows.Forms.DateTimePicker();
            this.lblSeguro = new System.Windows.Forms.Label();
            this.numSeguro = new System.Windows.Forms.NumericUpDown();
            this.lblGastoCierre = new System.Windows.Forms.Label();
            this.numGastoCierre = new System.Windows.Forms.NumericUpDown();
            this.chkSabado = new System.Windows.Forms.CheckBox();
            this.chkDomingo = new System.Windows.Forms.CheckBox();
            this.chkSeguroRepartido = new System.Windows.Forms.CheckBox();
            this.chkGastoFinanciado = new System.Windows.Forms.CheckBox();
            this.btnCalcular = new Guna.UI2.WinForms.Guna2Button();
            this.btnLimpiar = new Guna.UI2.WinForms.Guna2Button();
            this.dgvCuotas = new System.Windows.Forms.DataGridView();
            this.pnlResumen = new System.Windows.Forms.Panel();
            this.lblResumen = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlParametros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMonto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTasa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlazo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSeguro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGastoCierre)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuotas)).BeginInit();
            this.pnlResumen.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1100, 72);
            this.pnlTop.TabIndex = 0;
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(28, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(211, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "AMORTIZACIÓN";
            //
            // pnlParametros
            //
            this.pnlParametros.BackColor = System.Drawing.Color.White;
            this.pnlParametros.Controls.Add(this.lblMonto);
            this.pnlParametros.Controls.Add(this.numMonto);
            this.pnlParametros.Controls.Add(this.lblTasa);
            this.pnlParametros.Controls.Add(this.numTasa);
            this.pnlParametros.Controls.Add(this.lblPlazo);
            this.pnlParametros.Controls.Add(this.numPlazo);
            this.pnlParametros.Controls.Add(this.lblTipoPlazo);
            this.pnlParametros.Controls.Add(this.cboTipoPlazo);
            this.pnlParametros.Controls.Add(this.lblTipoAmortizacion);
            this.pnlParametros.Controls.Add(this.cboTipoAmortizacion);
            this.pnlParametros.Controls.Add(this.lblApertura);
            this.pnlParametros.Controls.Add(this.dtpApertura);
            this.pnlParametros.Controls.Add(this.lblSeguro);
            this.pnlParametros.Controls.Add(this.numSeguro);
            this.pnlParametros.Controls.Add(this.lblGastoCierre);
            this.pnlParametros.Controls.Add(this.numGastoCierre);
            this.pnlParametros.Controls.Add(this.chkSabado);
            this.pnlParametros.Controls.Add(this.chkDomingo);
            this.pnlParametros.Controls.Add(this.chkSeguroRepartido);
            this.pnlParametros.Controls.Add(this.chkGastoFinanciado);
            this.pnlParametros.Controls.Add(this.btnCalcular);
            this.pnlParametros.Controls.Add(this.btnLimpiar);
            this.pnlParametros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlParametros.Location = new System.Drawing.Point(0, 72);
            this.pnlParametros.Name = "pnlParametros";
            this.pnlParametros.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.pnlParametros.Size = new System.Drawing.Size(1100, 224);
            this.pnlParametros.TabIndex = 1;
            //
            // lblMonto
            //
            this.lblMonto.AutoSize = true;
            this.lblMonto.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMonto.Location = new System.Drawing.Point(28, 16);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new System.Drawing.Size(56, 20);
            this.lblMonto.TabIndex = 0;
            this.lblMonto.Text = "Monto";
            //
            // numMonto
            //
            this.numMonto.DecimalPlaces = 2;
            this.numMonto.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numMonto.Location = new System.Drawing.Point(32, 40);
            this.numMonto.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.numMonto.Name = "numMonto";
            this.numMonto.Size = new System.Drawing.Size(160, 30);
            this.numMonto.TabIndex = 1;
            this.numMonto.ThousandsSeparator = true;
            //
            // lblTasa
            //
            this.lblTasa.AutoSize = true;
            this.lblTasa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTasa.Location = new System.Drawing.Point(208, 16);
            this.lblTasa.Name = "lblTasa";
            this.lblTasa.Size = new System.Drawing.Size(137, 20);
            this.lblTasa.TabIndex = 2;
            this.lblTasa.Text = "Tasa mensual (%)";
            //
            // numTasa
            //
            this.numTasa.DecimalPlaces = 2;
            this.numTasa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numTasa.Location = new System.Drawing.Point(212, 40);
            this.numTasa.Name = "numTasa";
            this.numTasa.Size = new System.Drawing.Size(140, 30);
            this.numTasa.TabIndex = 3;
            //
            // lblPlazo
            //
            this.lblPlazo.AutoSize = true;
            this.lblPlazo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPlazo.Location = new System.Drawing.Point(368, 16);
            this.lblPlazo.Name = "lblPlazo";
            this.lblPlazo.Size = new System.Drawing.Size(107, 20);
            this.lblPlazo.TabIndex = 4;
            this.lblPlazo.Text = "Plazo (cuotas)";
            //
            // numPlazo
            //
            this.numPlazo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numPlazo.Location = new System.Drawing.Point(372, 40);
            this.numPlazo.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            this.numPlazo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPlazo.Name = "numPlazo";
            this.numPlazo.Size = new System.Drawing.Size(140, 30);
            this.numPlazo.TabIndex = 5;
            this.numPlazo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblTipoPlazo
            //
            this.lblTipoPlazo.AutoSize = true;
            this.lblTipoPlazo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTipoPlazo.Location = new System.Drawing.Point(528, 16);
            this.lblTipoPlazo.Name = "lblTipoPlazo";
            this.lblTipoPlazo.Size = new System.Drawing.Size(95, 20);
            this.lblTipoPlazo.TabIndex = 6;
            this.lblTipoPlazo.Text = "Tipo de plazo";
            //
            // cboTipoPlazo
            //
            this.cboTipoPlazo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoPlazo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboTipoPlazo.FormattingEnabled = true;
            this.cboTipoPlazo.Location = new System.Drawing.Point(532, 40);
            this.cboTipoPlazo.Name = "cboTipoPlazo";
            this.cboTipoPlazo.Size = new System.Drawing.Size(160, 31);
            this.cboTipoPlazo.TabIndex = 7;
            //
            // lblTipoAmortizacion
            //
            this.lblTipoAmortizacion.AutoSize = true;
            this.lblTipoAmortizacion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTipoAmortizacion.Location = new System.Drawing.Point(708, 16);
            this.lblTipoAmortizacion.Name = "lblTipoAmortizacion";
            this.lblTipoAmortizacion.Size = new System.Drawing.Size(150, 20);
            this.lblTipoAmortizacion.TabIndex = 8;
            this.lblTipoAmortizacion.Text = "Tipo de amortización";
            //
            // cboTipoAmortizacion
            //
            this.cboTipoAmortizacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoAmortizacion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboTipoAmortizacion.FormattingEnabled = true;
            this.cboTipoAmortizacion.Location = new System.Drawing.Point(712, 40);
            this.cboTipoAmortizacion.Name = "cboTipoAmortizacion";
            this.cboTipoAmortizacion.Size = new System.Drawing.Size(180, 31);
            this.cboTipoAmortizacion.TabIndex = 9;
            //
            // lblApertura
            //
            this.lblApertura.AutoSize = true;
            this.lblApertura.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblApertura.Location = new System.Drawing.Point(908, 16);
            this.lblApertura.Name = "lblApertura";
            this.lblApertura.Size = new System.Drawing.Size(124, 20);
            this.lblApertura.TabIndex = 10;
            this.lblApertura.Text = "Fecha de apertura";
            //
            // dtpApertura
            //
            this.dtpApertura.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpApertura.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpApertura.Location = new System.Drawing.Point(912, 40);
            this.dtpApertura.Name = "dtpApertura";
            this.dtpApertura.Size = new System.Drawing.Size(150, 30);
            this.dtpApertura.TabIndex = 11;
            //
            // lblSeguro
            //
            this.lblSeguro.AutoSize = true;
            this.lblSeguro.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSeguro.Location = new System.Drawing.Point(28, 88);
            this.lblSeguro.Name = "lblSeguro";
            this.lblSeguro.Size = new System.Drawing.Size(55, 20);
            this.lblSeguro.TabIndex = 12;
            this.lblSeguro.Text = "Seguro";
            //
            // numSeguro
            //
            this.numSeguro.DecimalPlaces = 2;
            this.numSeguro.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numSeguro.Location = new System.Drawing.Point(32, 112);
            this.numSeguro.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numSeguro.Name = "numSeguro";
            this.numSeguro.Size = new System.Drawing.Size(160, 30);
            this.numSeguro.TabIndex = 13;
            //
            // lblGastoCierre
            //
            this.lblGastoCierre.AutoSize = true;
            this.lblGastoCierre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGastoCierre.Location = new System.Drawing.Point(208, 88);
            this.lblGastoCierre.Name = "lblGastoCierre";
            this.lblGastoCierre.Size = new System.Drawing.Size(106, 20);
            this.lblGastoCierre.TabIndex = 14;
            this.lblGastoCierre.Text = "Gasto de cierre";
            //
            // numGastoCierre
            //
            this.numGastoCierre.DecimalPlaces = 2;
            this.numGastoCierre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numGastoCierre.Location = new System.Drawing.Point(212, 112);
            this.numGastoCierre.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numGastoCierre.Name = "numGastoCierre";
            this.numGastoCierre.Size = new System.Drawing.Size(140, 30);
            this.numGastoCierre.TabIndex = 15;
            //
            // chkSabado
            //
            this.chkSabado.AutoSize = true;
            this.chkSabado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkSabado.Location = new System.Drawing.Point(372, 114);
            this.chkSabado.Name = "chkSabado";
            this.chkSabado.Size = new System.Drawing.Size(129, 24);
            this.chkSabado.TabIndex = 16;
            this.chkSabado.Text = "Incluye sábado";
            this.chkSabado.UseVisualStyleBackColor = true;
            //
            // chkDomingo
            //
            this.chkDomingo.AutoSize = true;
            this.chkDomingo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkDomingo.Location = new System.Drawing.Point(372, 148);
            this.chkDomingo.Name = "chkDomingo";
            this.chkDomingo.Size = new System.Drawing.Size(139, 24);
            this.chkDomingo.TabIndex = 17;
            this.chkDomingo.Text = "Incluye domingo";
            this.chkDomingo.UseVisualStyleBackColor = true;
            //
            // chkSeguroRepartido
            //
            this.chkSeguroRepartido.AutoSize = true;
            this.chkSeguroRepartido.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkSeguroRepartido.Location = new System.Drawing.Point(532, 114);
            this.chkSeguroRepartido.Name = "chkSeguroRepartido";
            this.chkSeguroRepartido.Size = new System.Drawing.Size(177, 24);
            this.chkSeguroRepartido.TabIndex = 18;
            this.chkSeguroRepartido.Text = "Seguro repartido";
            this.chkSeguroRepartido.UseVisualStyleBackColor = true;
            //
            // chkGastoFinanciado
            //
            this.chkGastoFinanciado.AutoSize = true;
            this.chkGastoFinanciado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkGastoFinanciado.Location = new System.Drawing.Point(532, 148);
            this.chkGastoFinanciado.Name = "chkGastoFinanciado";
            this.chkGastoFinanciado.Size = new System.Drawing.Size(191, 24);
            this.chkGastoFinanciado.TabIndex = 19;
            this.chkGastoFinanciado.Text = "Gasto cierre financiado";
            this.chkGastoFinanciado.UseVisualStyleBackColor = true;
            //
            // btnCalcular
            //
            this.btnCalcular.BorderRadius = 8;
            this.btnCalcular.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnCalcular.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCalcular.ForeColor = System.Drawing.Color.White;
            this.btnCalcular.Location = new System.Drawing.Point(752, 108);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(150, 42);
            this.btnCalcular.TabIndex = 20;
            this.btnCalcular.Text = "Calcular";
            //
            // btnLimpiar
            //
            this.btnLimpiar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnLimpiar.BorderRadius = 8;
            this.btnLimpiar.BorderThickness = 1;
            this.btnLimpiar.FillColor = System.Drawing.Color.White;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.btnLimpiar.Location = new System.Drawing.Point(912, 108);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(150, 42);
            this.btnLimpiar.TabIndex = 21;
            this.btnLimpiar.Text = "Limpiar";
            //
            // dgvCuotas
            //
            this.dgvCuotas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCuotas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCuotas.Location = new System.Drawing.Point(0, 296);
            this.dgvCuotas.Name = "dgvCuotas";
            this.dgvCuotas.RowTemplate.Height = 32;
            this.dgvCuotas.Size = new System.Drawing.Size(1100, 360);
            this.dgvCuotas.TabIndex = 2;
            //
            // pnlResumen
            //
            this.pnlResumen.BackColor = System.Drawing.Color.White;
            this.pnlResumen.Controls.Add(this.lblResumen);
            this.pnlResumen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlResumen.Location = new System.Drawing.Point(0, 656);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new System.Drawing.Size(1100, 44);
            this.pnlResumen.TabIndex = 3;
            //
            // lblResumen
            //
            this.lblResumen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblResumen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(110)))), ((int)(((byte)(79)))));
            this.lblResumen.Location = new System.Drawing.Point(0, 0);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.lblResumen.Size = new System.Drawing.Size(1100, 44);
            this.lblResumen.TabIndex = 0;
            this.lblResumen.Text = "Complete los datos y presione Calcular.";
            this.lblResumen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // FormAmortizacion
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.dgvCuotas);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.pnlParametros);
            this.Controls.Add(this.pnlTop);
            this.Name = "FormAmortizacion";
            this.Text = "Amortización";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlParametros.ResumeLayout(false);
            this.pnlParametros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMonto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTasa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlazo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSeguro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGastoCierre)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuotas)).EndInit();
            this.pnlResumen.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
    }
}
