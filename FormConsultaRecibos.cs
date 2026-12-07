using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    public partial class FormConsultaRecibos : Form
    {
        private readonly string _cs =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;TrustServerCertificate=True;";

        public FormConsultaRecibos()
        {
            InitializeComponent();
            this.Load += (s, e) => Cargar();
            btnBuscar.Click += (s, e) => Cargar();
        }

        private void Cargar()
        {
            try
            {
                using (var cn = new SqlConnection(_cs))
                using (var cmd = new SqlCommand(@"
SELECT TOP 500
    ri.idRecibo,
    ri.numeroRecibo AS NumeroRecibo,
    ri.fecha,
    p.numeroPrestamo AS Prestamo,
    (c.nombre + ' ' + c.apellido) AS Cliente,
    ri.tipoPago,
    ri.montoRecibido,
    ri.totalMora,
    ri.totalInteres,
    ri.totalSeguro,
    ri.totalCapital,
    ri.balancePosterior,
    ri.estado
FROM RecibosIngreso ri
INNER JOIN Prestamo p ON p.idPrestamo = ri.idPrestamo
INNER JOIN Clientes c ON c.idCliente = p.idCliente
WHERE (@f = ''
   OR ri.numeroRecibo LIKE '%' + @f + '%'
   OR p.numeroPrestamo LIKE '%' + @f + '%'
   OR (c.nombre + ' ' + c.apellido) LIKE '%' + @f + '%')
ORDER BY ri.fecha DESC", cn))
                {
                    cmd.Parameters.AddWithValue("@f", (txtFiltro.Text ?? "").Trim());
                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    dgv.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar recibos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
