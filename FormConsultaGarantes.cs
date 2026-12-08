using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    public partial class FormConsultaGarantes : Form
    {
        private readonly string _cs =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;TrustServerCertificate=True;";

        public FormConsultaGarantes()
        {
            InitializeComponent();
            this.Load += (s, e) => Cargar();
            btnBuscar.Click += (s, e) => Cargar();
            dgv.DataBindingComplete += (s, e) => ConfigurarColumnas();
        }

        private void ConfigurarColumnas()
        {
            var titulos = new System.Collections.Generic.Dictionary<string, string>
            {
                { "idClienteGarante", "ID" },
                { "IdCliente", "ID cliente" },
                { "DocCliente", "Doc. cliente" },
                { "IdGarante", "ID garante" },
                { "DocGarante", "Doc. garante" },
                { "fechaAsignacion", "Fecha asignación" }
            };

            foreach (DataGridViewColumn columna in dgv.Columns)
            {
                string titulo;
                if (titulos.TryGetValue(columna.Name, out titulo))
                    columna.HeaderText = titulo;
            }
        }

        private void Cargar()
        {
            try
            {
                using (var cn = new SqlConnection(_cs))
                using (var cmd = new SqlCommand(@"
SELECT TOP 500
    cg.idClienteGarante,
    c.idCliente AS IdCliente,
    (c.nombre + ' ' + c.apellido) AS Cliente,
    c.numeroDocumento AS DocCliente,
    g.idCliente AS IdGarante,
    (g.nombre + ' ' + g.apellido) AS Garante,
    g.numeroDocumento AS DocGarante,
    cg.fechaAsignacion
FROM ClienteGarante cg
INNER JOIN Clientes c ON c.idCliente = cg.idCliente
INNER JOIN Clientes g ON g.idCliente = cg.idGarante
WHERE (@f = ''
   OR (c.nombre + ' ' + c.apellido) LIKE '%' + @f + '%'
   OR (g.nombre + ' ' + g.apellido) LIKE '%' + @f + '%'
   OR c.numeroDocumento LIKE '%' + @f + '%'
   OR g.numeroDocumento LIKE '%' + @f + '%')
ORDER BY c.nombre, c.apellido", cn))
                {
                    cmd.Parameters.AddWithValue("@f", (txtFiltro.Text ?? "").Trim());
                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    dgv.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar garantes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
