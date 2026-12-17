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
            dgv.DataBindingComplete += (s, e) => ConfigurarColumnas();
            btnImprimir80.Click += (s, e) => Imprimir(false);
            btnImprimirA4.Click += (s, e) => Imprimir(true);
            btnPdf.Click += (s, e) => GuardarPdf();
            btnCorreo.Click += (s, e) => EnviarCorreo();
            btnCompartir.Click += (s, e) => Compartir();
        }

        private int ObtenerIdSeleccionado()
        {
            if (dgv.CurrentRow == null || dgv.CurrentRow.Cells["idRecibo"].Value == null)
                return 0;
            return Convert.ToInt32(dgv.CurrentRow.Cells["idRecibo"].Value);
        }

        private bool ValidarSeleccion(out int idRecibo)
        {
            idRecibo = ObtenerIdSeleccionado();
            if (idRecibo <= 0)
            {
                MessageBox.Show("Seleccione un recibo de la lista.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void Imprimir(bool a4)
        {
            int id;
            if (!ValidarSeleccion(out id)) return;
            try
            {
                ReciboDocumento.VistaPrevia(id, a4, this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo preparar la impresión: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GuardarPdf()
        {
            int id;
            if (!ValidarSeleccion(out id)) return;
            try
            {
                var data = ReciboDocumento.Cargar(id);
                using (var dlg = new SaveFileDialog
                {
                    Filter = "Documento PDF (*.pdf)|*.pdf",
                    FileName = "Recibo_" + data.NumeroRecibo.Replace('/', '_') + ".pdf",
                    Title = "Guardar recibo en PDF"
                })
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;
                    ReciboDocumento.GenerarPdf(data, dlg.FileName, true);
                    MessageBox.Show("PDF guardado en:\n" + dlg.FileName, "OK",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo generar el PDF: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnviarCorreo()
        {
            int id;
            if (!ValidarSeleccion(out id)) return;
            try
            {
                var data = ReciboDocumento.Cargar(id);
                string destino = Microsoft.VisualBasic.Interaction.InputBox(
                    "Correo electrónico del cliente:", "Enviar recibo por correo",
                    data.Correo ?? string.Empty);
                if (string.IsNullOrWhiteSpace(destino)) return;

                ReciboDocumento.EnviarPorCorreo(id, destino.Trim());
                MessageBox.Show("Recibo enviado a " + destino.Trim(), "OK",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo enviar el correo: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Compartir()
        {
            int id;
            if (!ValidarSeleccion(out id)) return;
            try
            {
                ReciboDocumento.Compartir(id, this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo compartir el recibo: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnas()
        {
            var titulos = new System.Collections.Generic.Dictionary<string, string>
            {
                { "idRecibo", "ID" },
                { "NumeroRecibo", "N° recibo" },
                { "fecha", "Fecha" },
                { "Prestamo", "Préstamo" },
                { "tipoPago", "Tipo pago" },
                { "montoRecibido", "Recibido" },
                { "totalMora", "Mora" },
                { "totalInteres", "Interés" },
                { "totalSeguro", "Seguro" },
                { "totalCapital", "Capital" },
                { "balancePosterior", "Balance" },
                { "estado", "Estado" }
            };

            // Reparto del ancho disponible: el número de recibo, la fecha y el
            // cliente necesitan más espacio que las columnas de importes.
            var anchos = new System.Collections.Generic.Dictionary<string, int>
            {
                { "idRecibo", 40 },
                { "NumeroRecibo", 120 },
                { "fecha", 120 },
                { "Prestamo", 120 },
                { "Cliente", 170 },
                { "tipoPago", 85 },
                { "montoRecibido", 85 },
                { "totalMora", 65 },
                { "totalInteres", 70 },
                { "totalSeguro", 65 },
                { "totalCapital", 75 },
                { "balancePosterior", 85 },
                { "estado", 80 }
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
