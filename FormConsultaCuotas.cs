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
            dgv.DataBindingComplete += (s, e) => ConfigurarColumnas();
        }

        private void ConfigurarColumnas()
        {
            var titulos = new System.Collections.Generic.Dictionary<string, string>
            {
                { "IdCuota", "ID" },
                { "Prestamo", "Préstamo" },
                { "NoCuota", "Cuota" },
                { "FechaPago", "Fecha" },
                { "capital", "Capital" },
                { "interes", "Interés" },
                { "seguro", "Seguro" },
                { "moraAcumulada", "Mora" },
                { "valorCuota", "Valor cuota" },
                { "capitalPagado", "Pagado" },
                { "balance", "Balance" },
                { "estado", "Estado" }
            };

            // Reparto del ancho disponible: las columnas de texto largo reciben
            // más peso para que los valores no aparezcan recortados.
            var anchos = new System.Collections.Generic.Dictionary<string, int>
            {
                { "IdCuota", 45 },
                { "Prestamo", 145 },
                { "NoCuota", 60 },
                { "FechaPago", 90 },
                { "capital", 90 },
                { "interes", 80 },
                { "seguro", 80 },
                { "moraAcumulada", 70 },
                { "valorCuota", 95 },
                { "capitalPagado", 85 },
                { "balance", 85 },
                { "estado", 90 }
            };

            foreach (DataGridViewColumn columna in dgv.Columns)
            {
                string titulo;
                if (titulos.TryGetValue(columna.Name, out titulo))
                    columna.HeaderText = titulo;

                int peso;
                if (anchos.TryGetValue(columna.Name, out peso))
                    columna.FillWeight = peso;
            }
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
