using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    public partial class FormBuscarPrestamoSimple : Form
    {
        private readonly string _cs =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;TrustServerCertificate=True;";

        public int IdPrestamo { get; private set; }
        public string NumeroPrestamo { get; private set; }
        public string ClienteNombre { get; private set; }
        public decimal CapitalPendiente { get; private set; }

        public FormBuscarPrestamoSimple()
        {
            InitializeComponent();
            this.Load += (s, e) => Buscar();
            btnBuscar.Click += (s, e) => Buscar();
            btnSeleccionar.Click += (s, e) => Seleccionar();
            dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Seleccionar(); };
            dgv.DataBindingComplete += (s, e) => ConfigurarColumnas();
        }

        private void ConfigurarColumnas()
        {
            var titulos = new System.Collections.Generic.Dictionary<string, string>
            {
                { "idPrestamo", "ID" },
                { "numeroPrestamo", "Préstamo" },
                { "Cliente", "Cliente" },
                { "CapitalPendiente", "Capital pendiente" }
            };

            foreach (DataGridViewColumn columna in dgv.Columns)
            {
                string titulo;
                if (titulos.TryGetValue(columna.Name, out titulo))
                    columna.HeaderText = titulo;
            }
        }

        private void Buscar()
        {
            try
            {
                using (var cn = new SqlConnection(_cs))
                using (var cmd = new SqlCommand(@"
SELECT TOP 200 p.idPrestamo, p.numeroPrestamo, (c.nombre + ' ' + c.apellido) AS Cliente, ISNULL(p.capitalPendiente,0) AS CapitalPendiente
FROM Prestamo p
INNER JOIN Clientes c ON c.idCliente = p.idCliente
WHERE (@f = '' OR p.numeroPrestamo LIKE '%' + @f + '%' OR (c.nombre + ' ' + c.apellido) LIKE '%' + @f + '%')
ORDER BY p.fechaApertura DESC", cn))
                {
                    cmd.Parameters.AddWithValue("@f", (txtFiltro.Text ?? "").Trim());
                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    dgv.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Seleccionar()
        {
            if (dgv.CurrentRow == null) return;
            IdPrestamo = Convert.ToInt32(dgv.CurrentRow.Cells["idPrestamo"].Value);
            NumeroPrestamo = Convert.ToString(dgv.CurrentRow.Cells["numeroPrestamo"].Value);
            ClienteNombre = Convert.ToString(dgv.CurrentRow.Cells["Cliente"].Value);
            CapitalPendiente = Convert.ToDecimal(dgv.CurrentRow.Cells["CapitalPendiente"].Value);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
