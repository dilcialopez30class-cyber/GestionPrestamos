using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    public partial class FormConsultaPrestamos : Form
    {
        private readonly string _cs =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;TrustServerCertificate=True;";

        public FormConsultaPrestamos()
        {
            InitializeComponent();
            this.Load += FormConsultaPrestamos_Load;
            button1.Click += (s, e) => CargarPrestamos();
            button2.Click += (s, e) => GuardarCsv();
            dgvPrestamos.DataBindingComplete += (s, e) => ConfigurarColumnas();
        }

        private void FormConsultaPrestamos_Load(object sender, EventArgs e)
        {
            if (cmbEstado.Items.Count > 0)
                cmbEstado.SelectedIndex = 0;
            CargarPrestamos();
        }

        private void CargarPrestamos()
        {
            try
            {
                string estado = cmbEstado.SelectedItem != null
                    ? cmbEstado.SelectedItem.ToString()
                    : "Todos";

                using (var cn = new SqlConnection(_cs))
                using (var cmd = new SqlCommand(@"
SELECT TOP 500
    p.idPrestamo,
    p.numeroPrestamo AS Prestamo,
    (c.nombre + ' ' + c.apellido) AS Cliente,
    tp.nombre AS TipoPrestamo,
    p.monto,
    p.plazo,
    p.tasaInteres,
    p.fechaApertura,
    p.capitalPendiente,
    p.estado
FROM Prestamo p
INNER JOIN Clientes c ON c.idCliente = p.idCliente
LEFT JOIN TiposPrestamo tp ON tp.idTipoPrestamo = p.idTipoPrestamo
WHERE (@cliente = ''
   OR p.numeroPrestamo LIKE '%' + @cliente + '%'
   OR (c.nombre + ' ' + c.apellido) LIKE '%' + @cliente + '%'
   OR c.numeroDocumento LIKE '%' + @cliente + '%')
  AND (@estado = 'Todos' OR p.estado = @estado)
ORDER BY p.fechaCreacion DESC, p.idPrestamo DESC", cn))
                {
                    cmd.Parameters.AddWithValue("@cliente", (txtCliente.Text ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@estado", estado);

                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    dgvPrestamos.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar préstamos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnas()
        {
            var titulos = new Dictionary<string, string>
            {
                { "idPrestamo", "ID" },
                { "Prestamo", "Préstamo" },
                { "TipoPrestamo", "Tipo" },
                { "monto", "Monto" },
                { "plazo", "Plazo" },
                { "tasaInteres", "Tasa %" },
                { "fechaApertura", "Apertura" },
                { "capitalPendiente", "Capital pendiente" },
                { "estado", "Estado" }
            };

            foreach (DataGridViewColumn columna in dgvPrestamos.Columns)
            {
                string titulo;
                if (titulos.TryGetValue(columna.Name, out titulo))
                    columna.HeaderText = titulo;
            }
        }

        // El botón Guardar ya existía en la consulta: se utiliza para exportar
        // el resultado visible sin modificar datos de la base de datos.
        private void GuardarCsv()
        {
            if (dgvPrestamos.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para guardar.", "Guardar consulta",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new SaveFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = "ConsultaPrestamos_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv"
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    var contenido = new StringBuilder();
                    for (int i = 0; i < dgvPrestamos.Columns.Count; i++)
                    {
                        if (i > 0) contenido.Append(';');
                        contenido.Append(EscaparCsv(dgvPrestamos.Columns[i].HeaderText));
                    }
                    contenido.AppendLine();

                    foreach (DataGridViewRow fila in dgvPrestamos.Rows)
                    {
                        if (fila.IsNewRow) continue;
                        for (int i = 0; i < dgvPrestamos.Columns.Count; i++)
                        {
                            if (i > 0) contenido.Append(';');
                            contenido.Append(EscaparCsv(Convert.ToString(fila.Cells[i].FormattedValue)));
                        }
                        contenido.AppendLine();
                    }

                    File.WriteAllText(dialog.FileName, contenido.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Consulta guardada correctamente.", "Guardar consulta",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo guardar la consulta: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string EscaparCsv(string valor)
        {
            return "\"" + (valor ?? string.Empty).Replace("\"", "\"\"") + "\"";
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
