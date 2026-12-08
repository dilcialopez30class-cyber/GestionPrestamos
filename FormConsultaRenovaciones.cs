using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    public partial class FormConsultaRenovaciones : Form
    {
        private readonly string _cs =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;TrustServerCertificate=True;";

        public FormConsultaRenovaciones()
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
                { "idRenovacion", "ID" },
                { "fecha", "Fecha" },
                { "PrestamoNuevo", "Préstamo nuevo" },
                { "totalSaldoCancelado", "Saldo cancelado" },
                { "desembolsoFinal", "Desembolso" },
                { "fechaCreacion", "Fecha creación" }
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
    r.idRenovacion,
    r.fecha,
    (c.nombre + ' ' + c.apellido) AS Cliente,
    pn.numeroPrestamo AS PrestamoNuevo,
    r.totalSaldoCancelado,
    r.desembolsoFinal,
    r.fechaCreacion
FROM Renovaciones r
INNER JOIN Clientes c ON c.idCliente = r.idCliente
INNER JOIN Prestamo pn ON pn.idPrestamo = r.idPrestamoNuevo
WHERE (@f = ''
   OR pn.numeroPrestamo LIKE '%' + @f + '%'
   OR (c.nombre + ' ' + c.apellido) LIKE '%' + @f + '%')
ORDER BY r.fecha DESC", cn))
                {
                    cmd.Parameters.AddWithValue("@f", (txtFiltro.Text ?? "").Trim());
                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    dgv.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar renovaciones: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
