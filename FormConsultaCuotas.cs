using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    public partial class FormConsultaCuotas : Form
    {
        private readonly string _cs =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;TrustServerCertificate=True;";

        public FormConsultaCuotas()
        {
            InitializeComponent();
            this.Load += (s, e) => CargarCuotas();
            btnBuscar.Click += (s, e) => CargarCuotas();
        }

        private void CargarCuotas()
        {
            try
            {
                using (var cn = new SqlConnection(_cs))
                using (var cmd = new SqlCommand(@"
SELECT TOP 500
    pc.idCuota AS IdCuota,
    p.numeroPrestamo AS Prestamo,
    pc.numeroCuota AS NoCuota,
    pc.fechaPago AS FechaPago,
    pc.capital,
    pc.interes,
    pc.seguro,
    pc.moraAcumulada,
    pc.valorCuota,
    pc.capitalPagado,
    pc.balance,
    pc.estado
FROM PrestamosCuotas pc
INNER JOIN Prestamo p ON p.idPrestamo = pc.idPrestamo
WHERE (@f = '' OR p.numeroPrestamo LIKE '%' + @f + '%')
ORDER BY pc.fechaPago DESC, pc.numeroCuota", cn))
                {
                    cmd.Parameters.AddWithValue("@f", (txtFiltro.Text ?? "").Trim());
                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    dgv.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar cuotas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
