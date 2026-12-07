using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    // Ventana modal para elegir un cliente activo. Se usa en Apertura y Renovaciones.
    public partial class FrmBuscarCliente : Form
    {
        private readonly string _connectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;TrustServerCertificate=True;";

        // Resultado de la selección
        public int IdCliente { get; private set; }
        public string NombreCompleto { get; private set; }
        public string Documento { get; private set; }
        public decimal LimiteCredito { get; private set; }

        private readonly string _filtroInicial;

        public FrmBuscarCliente(string filtroInicial = "")
        {
            InitializeComponent();
            _filtroInicial = filtroInicial ?? string.Empty;
            EstilizarGrid();
            EnlazarEventos();
        }

        private void FrmBuscarCliente_Load(object sender, EventArgs e)
        {
            txtBuscar.Text = _filtroInicial;
            Buscar();
            txtBuscar.Focus();
        }

        private void EnlazarEventos()
        {
            this.Load += FrmBuscarCliente_Load;

            btnBuscar.Click += (s, e) => Buscar();
            btnSeleccionar.Click += (s, e) => Seleccionar();
            btnCancelar.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            txtBuscar.TextChanged += (s, e) => Buscar();
            txtBuscar.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Seleccionar(); }
                else if (e.KeyCode == Keys.Down && dgvClientes.Rows.Count > 0) dgvClientes.Focus();
            };

            dgvClientes.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Seleccionar(); };
            dgvClientes.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Seleccionar(); }
            };
            dgvClientes.DataBindingComplete += (s, e) => ConfigurarColumnas();
            dgvClientes.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvClientes.Columns[e.ColumnIndex].Name == "LimiteCredito" && e.Value != null && e.Value != DBNull.Value)
                {
                    e.Value = "RD$ " + Convert.ToDecimal(e.Value).ToString("N2", System.Globalization.CultureInfo.InvariantCulture);
                    e.FormattingApplied = true;
                }
            };
        }

        private void EstilizarGrid()
        {
            var g = dgvClientes;
            g.EnableHeadersVisualStyles = false;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Color.FromArgb(226, 232, 240);
            g.AllowUserToResizeRows = false;
            g.AllowUserToAddRows = false;
            g.RowTemplate.Height = 34;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 38;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(51, 65, 85);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            g.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(167, 243, 208);
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        }

        private void ConfigurarColumnas()
        {
            foreach (DataGridViewColumn c in dgvClientes.Columns)
            {
                switch (c.Name)
                {
                    case "Id": c.HeaderText = "ID"; c.FillWeight = 25; break;
                    case "Documento": c.HeaderText = "Documento"; c.FillWeight = 55; break;
                    case "NombreCompleto": c.HeaderText = "Nombre completo"; c.FillWeight = 100; break;
                    case "LimiteCredito": c.HeaderText = "Límite de crédito"; c.FillWeight = 55; break;
                }
            }
        }

        private void Buscar()
        {
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(@"
                    SELECT TOP 200
                        idCliente AS Id,
                        numeroDocumento AS Documento,
                        (nombre + ' ' + apellido) AS NombreCompleto,
                        ISNULL(limiteCredito, 0) AS LimiteCredito
                    FROM Clientes
                    WHERE UPPER(LTRIM(RTRIM(CONVERT(nvarchar(30), estado)))) IN ('1', 'ACTIVO', 'ACTIVE')
                      AND (@f = ''
                           OR numeroDocumento LIKE '%' + @f + '%'
                           OR REPLACE(numeroDocumento, '-', '') LIKE '%' + REPLACE(@f, '-', '') + '%'
                           OR (nombre + ' ' + apellido) LIKE '%' + @f + '%')
                    ORDER BY nombre, apellido", cn))
                {
                    cmd.Parameters.AddWithValue("@f", (txtBuscar.Text ?? string.Empty).Trim());
                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    dgvClientes.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error buscando clientes: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Seleccionar()
        {
            DataGridViewRow fila = dgvClientes.CurrentRow;
            if (fila == null)
            {
                MessageBox.Show("Seleccione un cliente de la lista.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            IdCliente = Convert.ToInt32(fila.Cells["Id"].Value);
            Documento = Convert.ToString(fila.Cells["Documento"].Value);
            NombreCompleto = Convert.ToString(fila.Cells["NombreCompleto"].Value);
            LimiteCredito = Convert.ToDecimal(fila.Cells["LimiteCredito"].Value);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
