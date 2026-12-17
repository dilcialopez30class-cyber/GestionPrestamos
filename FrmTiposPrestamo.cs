using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GestionPrestamos
{
    public partial class FrmTiposPrestamo : Form
    {
        private readonly string _connectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;";

        private readonly Color _verde = Color.FromArgb(17, 110, 79);
        private readonly Color _rojo = Color.FromArgb(185, 28, 28);

        private int _id = 0;            // 0 = registro nuevo
        private bool _editando = false;

        public FrmTiposPrestamo()
        {
            InitializeComponent();
            EstilizarGrid();
            EnlazarEventos();
        }

        private void FrmTiposPrestamo_Load(object sender, EventArgs e)
        {
            cmbEstado.Items.Clear();
            cmbEstado.Items.AddRange(new object[] { "Activo", "Inactivo" });
            CargarLista();
            Nuevo();
        }

        private void EnlazarEventos()
        {
            this.Load += FrmTiposPrestamo_Load;

            btnNuevo.Click += (s, e) => Nuevo();
            btnGuardar.Click += (s, e) => Guardar();
            btnModificar.Click += (s, e) => Modificar();
            btnEliminar.Click += (s, e) => Inactivar();
            btnLimpiar.Click += (s, e) => Limpiar();
            btnCerrar.Click += (s, e) => this.Close();

            dgvLista.CellClick += DgvLista_CellClick;
            dgvLista.CellFormatting += DgvLista_CellFormatting;
            dgvLista.DataBindingComplete += (s, e) => ConfigurarColumnas();
            cmbEstado.SelectedIndexChanged += (s, e) => ActualizarIconoEstado();

        }

        // ====================== ESTILO ======================
        private void EstilizarGrid()
        {
            var g = dgvLista;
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
            foreach (DataGridViewColumn c in dgvLista.Columns)
            {
                switch (c.Name)
                {
                    case "Id": c.HeaderText = "ID"; c.FillWeight = 25; break;
                    case "nombre": c.HeaderText = "Tipo de Préstamo"; break;
                    case "descripcion": c.HeaderText = "Descripción"; break;
                    case "Estado": c.HeaderText = "Estado"; c.FillWeight = 40; break;
                }
            }
        }

        private void DgvLista_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvLista.Columns[e.ColumnIndex].Name != "Estado") return;
            bool activo = Convert.ToString(e.Value) == "Activo";
            e.CellStyle.ForeColor = activo ? _verde : _rojo;
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void ActualizarIconoEstado()
        {
            bool activo = cmbEstado.SelectedIndex <= 0;
            lblEstadoIcono.Text = activo ? "✔" : "✖";
            lblEstadoIcono.ForeColor = activo ? _verde : _rojo;
        }

        // ====================== DATOS ======================
        private void CargarLista()
        {
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var da = new SqlDataAdapter(@"
                    SELECT idTipoPrestamo AS Id, nombre, descripcion,
                           CASE WHEN estado = 1 THEN 'Activo' ELSE 'Inactivo' END AS Estado
                    FROM TiposPrestamo
                    ORDER BY idTipoPrestamo", cn))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvLista.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando los registros: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvLista_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            CargarDesdeFila(dgvLista.Rows[e.RowIndex]);
            EstadoConsulta();
        }

        private void CargarDesdeFila(DataGridViewRow r)
        {
            _id = Convert.ToInt32(r.Cells["Id"].Value);
            txtCodigo.Text = _id.ToString();
            txtNombre.Text = Convert.ToString(r.Cells["nombre"].Value);
            txtDescripcion.Text = Convert.ToString(r.Cells["descripcion"].Value);
            cmbEstado.SelectedIndex = Convert.ToString(r.Cells["Estado"].Value) == "Activo" ? 0 : 1;
        }

        private void SeleccionarFila(int id)
        {
            foreach (DataGridViewRow r in dgvLista.Rows)
            {
                if (Convert.ToInt32(r.Cells["Id"].Value) != id) continue;
                dgvLista.ClearSelection();
                r.Selected = true;
                dgvLista.CurrentCell = r.Cells[1];
                CargarDesdeFila(r);
                return;
            }
        }

        // ====================== MODOS ======================
        private void Habilitar(bool habilitar)
        {
            _editando = habilitar;
            foreach (Control c in new Control[] { txtNombre, txtDescripcion, cmbEstado })
                c.Enabled = habilitar;
        }

        private void EstadoConsulta()
        {
            Habilitar(false);
            btnGuardar.Enabled = false;
            btnModificar.Enabled = _id > 0;
            btnEliminar.Enabled = _id > 0 && cmbEstado.SelectedIndex == 0;
        }

        private void Nuevo()
        {
            _id = 0;
            txtCodigo.Text = "(automático)";
            txtNombre.Clear();
            txtDescripcion.Clear();
            cmbEstado.SelectedIndex = 0;
            dgvLista.ClearSelection();
            Habilitar(true);
            btnGuardar.Enabled = true;
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            txtNombre.Focus();
        }

        private void Modificar()
        {
            if (_id <= 0)
            {
                MessageBox.Show("Seleccione un registro de la lista para modificar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Habilitar(true);
            btnGuardar.Enabled = true;
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            txtNombre.Focus();
        }

        private void Limpiar()
        {
            if (!_editando) { Nuevo(); return; }
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtNombre.Focus();
        }

        // ====================== GUARDAR / INACTIVAR ======================
        private bool Aviso(string mensaje, Control foco)
        {
            MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (foco != null) foco.Focus();
            return false;
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
                return Aviso("Ingrese el nombre del tipo de préstamo.", txtNombre);
            if (txtNombre.Text.Trim().Length > 40)
                return Aviso("Tipo de préstamo no puede exceder 40 caracteres.", txtNombre);
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                return Aviso("Ingrese la descripción.", txtDescripcion);
            if (txtDescripcion.Text.Trim().Length > 200)
                return Aviso("Descripción no puede exceder 200 caracteres.", txtDescripcion);
            return true;
        }

        private void Guardar()
        {
            if (!_editando || !Validar()) return;

            try
            {
                using (var cn = new SqlConnection(_connectionString))
                {
                    cn.Open();

                    using (var chk = new SqlCommand(
                        "SELECT COUNT(1) FROM TiposPrestamo WHERE nombre = @nombre AND idTipoPrestamo <> @id", cn))
                    {
                        chk.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                        chk.Parameters.AddWithValue("@id", _id);
                        if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Ya existe un registro con ese nombre.", "Duplicado",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtNombre.Focus();
                            return;
                        }
                    }

                    bool esNuevo = _id == 0;
                    string sql = esNuevo
                        ? "INSERT INTO TiposPrestamo (nombre, descripcion, estado) VALUES (@nombre, @descripcion, @estado); SELECT CAST(SCOPE_IDENTITY() AS int);"
                        : "UPDATE TiposPrestamo SET nombre = @nombre, descripcion = @descripcion, estado = @estado WHERE idTipoPrestamo = @id;";

                    using (var cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@descripcion", txtDescripcion.Text.Trim());
                        cmd.Parameters.AddWithValue("@estado", cmbEstado.SelectedIndex == 0);
                        if (esNuevo)
                            _id = Convert.ToInt32(cmd.ExecuteScalar());
                        else
                        {
                            cmd.Parameters.AddWithValue("@id", _id);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show(esNuevo ? "Registro guardado correctamente." : "Registro actualizado correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarLista();
                SeleccionarFila(_id);
                EstadoConsulta();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el registro.\nDetalle: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Los registros no se borran: se marcan como inactivos
        private void Inactivar()
        {
            if (_id <= 0)
            {
                MessageBox.Show("Seleccione un registro de la lista.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("¿Desea inactivar este tipo de préstamo?\nEl registro no se elimina, solo pasa a estado Inactivo.",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("UPDATE TiposPrestamo SET estado = 0 WHERE idTipoPrestamo = @id", cn))
                {
                    cmd.Parameters.AddWithValue("@id", _id);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                CargarLista();
                SeleccionarFila(_id);
                EstadoConsulta();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo inactivar el registro.\nDetalle: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }
    }
}