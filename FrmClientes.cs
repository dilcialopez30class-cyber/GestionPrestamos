using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GestionPrestamos
{
    public partial class FrmClientes : Form
    {
        private DataTable tablaClientes = new DataTable();
        private int? _idClienteSeleccionado = null;
        private string _estadoSeleccionado = "Activo";

        public FrmClientes()
        {
            InitializeComponent();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            ConfigurarCombos();
            ConectarEventosCrudSiExisten();
            CargarClientesDesdeBD();
            LimpiarCampos();
            ActualizarEstadoVisual();
            ActualizarPieDePagina();
        }

        private Guna2DataGridView ObtenerGrilla()
        {
            return this.Controls.Find("dgvClientes", true).FirstOrDefault() as Guna2DataGridView
                ?? this.Controls.Find("guna2DataGridView1", true).FirstOrDefault() as Guna2DataGridView;
        }

        private Guna2ToggleSwitch ObtenerToggleEstado()
        {
            return this.Controls.Find("tglEstado", true).FirstOrDefault() as Guna2ToggleSwitch
                ?? this.Controls.Find("guna2ToggleSwitch1", true).FirstOrDefault() as Guna2ToggleSwitch;
        }

        private string ObtenerTextoControl(params string[] nombres)
        {
            foreach (string nombre in nombres)
            {
                Control ctrl = this.Controls.Find(nombre, true).FirstOrDefault();
                if (ctrl != null)
                    return ctrl.Text.Trim();
            }
            return string.Empty;
        }

        private void EstablecerTextoControl(string valor, params string[] nombres)
        {
            foreach (string nombre in nombres)
            {
                Control ctrl = this.Controls.Find(nombre, true).FirstOrDefault();
                if (ctrl != null)
                {
                    ctrl.Text = valor;
                    return;
                }
            }
        }

        private void ConectarEventosCrudSiExisten()
        {
            Guna2DataGridView dgv = ObtenerGrilla();
            if (dgv != null)
            {
                dgv.CellClick -= DgvClientes_CellClick;
                dgv.CellClick += DgvClientes_CellClick;
            }

            EnlazarClick("btnNuevo", BtnNuevo_Click);
            EnlazarClick("btnGuardar", BtnGuardar_Click);
            EnlazarClick("btnModificar", BtnModificar_Click);
            EnlazarClick("btnDesactivar", BtnDesactivar_Click);
            EnlazarClick("btnLimpiar", BtnLimpiar_Click);
            EnlazarClick("btnSalir", BtnSalir_Click);
            EnlazarClick("btnCerrar", BtnSalir_Click);
            EnlazarClick("btnVolver", BtnSalir_Click);

            if (this.Controls.Find("txtBuscar", true).FirstOrDefault() is Control txtBuscarCtrl)
            {
                txtBuscarCtrl.TextChanged -= txtBuscar_TextChanged;
                txtBuscarCtrl.TextChanged += txtBuscar_TextChanged;
            }
        }

        private void EnlazarClick(string nombreBoton, EventHandler manejador)
        {
            if (this.Controls.Find(nombreBoton, true).FirstOrDefault() is Control btn)
            {
                btn.Click -= manejador;
                btn.Click += manejador;
            }
        }

        private void ConfigurarCombos()
        {
            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                {
                    conexion.Open();

                    Guna2ComboBox cmbTipo = this.Controls.Find("cmbTipoDocumento", true).FirstOrDefault() as Guna2ComboBox;
                    if (cmbTipo != null)
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(
                            "SELECT idTipoDocumento, nombre FROM TiposDocumento WHERE estado = 1 ORDER BY nombre", conexion))
                        {
                            DataTable dtTipo = new DataTable();
                            da.Fill(dtTipo);

                            DataRow filaInicial = dtTipo.NewRow();
                            filaInicial["idTipoDocumento"] = 0;
                            filaInicial["nombre"] = "Seleccione...";
                            dtTipo.Rows.InsertAt(filaInicial, 0);

                            cmbTipo.DisplayMember = "nombre";
                            cmbTipo.ValueMember = "idTipoDocumento";
                            cmbTipo.DataSource = dtTipo;
                            cmbTipo.SelectedIndex = 0;
                        }
                    }

                    Guna2ComboBox cmbNac = this.Controls.Find("cmbNacionalidad", true).FirstOrDefault() as Guna2ComboBox;
                    if (cmbNac != null)
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(
                            "SELECT idNacionalidad, nombre FROM Nacionalidades WHERE estado = 1 ORDER BY nombre", conexion))
                        {
                            DataTable dtNac = new DataTable();
                            da.Fill(dtNac);

                            DataRow filaInicial = dtNac.NewRow();
                            filaInicial["idNacionalidad"] = 0;
                            filaInicial["nombre"] = "Seleccione...";
                            dtNac.Rows.InsertAt(filaInicial, 0);

                            cmbNac.DisplayMember = "nombre";
                            cmbNac.ValueMember = "idNacionalidad";
                            cmbNac.DataSource = dtNac;
                            cmbNac.SelectedIndex = 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar catálogos de clientes: " + ex.Message,
                    "Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarClientesDesdeBD()
        {
            Guna2DataGridView dgv = ObtenerGrilla();
            if (dgv == null) return;

            tablaClientes = new DataTable();
            tablaClientes.Columns.Add("idCliente", typeof(int));
            tablaClientes.Columns.Add("#", typeof(int));
            tablaClientes.Columns.Add("idTipoDocumento", typeof(int));
            tablaClientes.Columns.Add("idNacionalidad", typeof(int));
            tablaClientes.Columns.Add("Documento", typeof(string));
            tablaClientes.Columns.Add("Nombres", typeof(string));
            tablaClientes.Columns.Add("Apellidos", typeof(string));
            tablaClientes.Columns.Add("Teléfono", typeof(string));
            tablaClientes.Columns.Add("Correo", typeof(string));
            tablaClientes.Columns.Add("Dirección", typeof(string));
            tablaClientes.Columns.Add("Referencia", typeof(string));
            tablaClientes.Columns.Add("Límite Crédito", typeof(decimal));
            tablaClientes.Columns.Add("Estado", typeof(string));

            string sql = @"
                SELECT
                    c.idCliente,
                    c.idTipoDocumento,
                    c.idNacionalidad,
                    ISNULL(c.numeroDocumento, '') AS numeroDocumento,
                    ISNULL(c.nombre, '') AS nombre,
                    ISNULL(c.apellido, '') AS apellido,
                    ISNULL(tel.numero, '') AS telefono,
                    ISNULL(c.correo, '') AS correo,
                    ISNULL(c.direccion, '') AS direccion,
                    ISNULL(c.referenciaDireccion, '') AS referenciaDireccion,
                    ISNULL(c.limiteCredito, 0) AS limiteCredito,
                    ISNULL(c.estado, 'Activo') AS estado
                FROM Clientes c
                OUTER APPLY (
                    SELECT TOP 1 numero
                    FROM ClienteTelefono
                    WHERE idCliente = c.idCliente
                    ORDER BY CASE WHEN principal = 1 THEN 0 ELSE 1 END, idTelefono
                ) tel
                ORDER BY c.nombre, c.apellido, c.idCliente DESC;";

            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand(sql, conexion))
                {
                    conexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        int contador = 1;
                        while (dr.Read())
                        {
                            int idCliente = dr.IsDBNull(0) ? 0 : dr.GetInt32(0);
                            int idTipoDoc = dr.IsDBNull(1) ? 0 : dr.GetInt32(1);
                            int idNac = dr.IsDBNull(2) ? 0 : dr.GetInt32(2);
                            string documento = dr.IsDBNull(3) ? string.Empty : dr.GetString(3);
                            string nombre = dr.IsDBNull(4) ? string.Empty : dr.GetString(4).Trim();
                            string apellido = dr.IsDBNull(5) ? string.Empty : dr.GetString(5).Trim();
                            string telefono = dr.IsDBNull(6) ? string.Empty : dr.GetString(6);
                            string correo = dr.IsDBNull(7) ? string.Empty : dr.GetString(7);
                            string direccion = dr.IsDBNull(8) ? string.Empty : dr.GetString(8);
                            string referencia = dr.IsDBNull(9) ? string.Empty : dr.GetString(9);
                            decimal limiteCredito = dr.IsDBNull(10) ? 0m : dr.GetDecimal(10);
                            string estado = dr.IsDBNull(11) ? "Activo" : dr.GetString(11).Trim();

                            tablaClientes.Rows.Add(
                                idCliente,
                                contador++,
                                idTipoDoc,
                                idNac,
                                documento,
                                nombre,
                                apellido,
                                telefono,
                                correo,
                                direccion,
                                referencia,
                                limiteCredito,
                                estado
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes desde SQL Server: " + ex.Message,
                    "Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            dgv.AutoGenerateColumns = false;
            if (dgv.Columns.Count >= 6)
            {
                dgv.Columns[0].DataPropertyName = "#";
                dgv.Columns[1].DataPropertyName = "Documento";
                dgv.Columns[2].DataPropertyName = "Nombres";
                dgv.Columns[3].DataPropertyName = "Apellidos";
                dgv.Columns[4].DataPropertyName = "Teléfono";
                dgv.Columns[5].DataPropertyName = "Estado";
            }

            dgv.DataSource = tablaClientes;
            ActualizarPieDePagina();
        }

        private void SepararNombreYApellido(string nombreCompleto, out string nombres, out string apellidos)
        {
            if (string.IsNullOrWhiteSpace(nombreCompleto))
            {
                nombres = string.Empty;
                apellidos = string.Empty;
                return;
            }

            string[] partes = nombreCompleto.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length == 1)
            {
                nombres = partes[0];
                apellidos = string.Empty;
            }
            else if (partes.Length == 2)
            {
                nombres = partes[0];
                apellidos = partes[1];
            }
            else
            {
                nombres = string.Join(" ", partes.Take(partes.Length - 2));
                apellidos = string.Join(" ", partes.Skip(partes.Length - 2));
            }
        }

        private void EstablecerModoEdicion(bool habilitado)
        {
            string[] campos = {
                "txtDocumento", "txtCedula", "txtNombres", "txtApellidos",
                "txtNombreCompleto", "txtTelefono", "txtCorreo", "txtDireccion",
                "txtReferencia", "txtLimiteCredito", "txtObservaciones"
            };
            foreach (string campo in campos)
            {
                if (this.Controls.Find(campo, true).FirstOrDefault() is Control ctrl)
                    ctrl.Enabled = habilitado;
            }

            if (this.Controls.Find("cmbTipoDocumento", true).FirstOrDefault() is Control cmbTipo)
                cmbTipo.Enabled = habilitado;

            if (this.Controls.Find("cmbNacionalidad", true).FirstOrDefault() is Control cmbNac)
                cmbNac.Enabled = habilitado;

            Guna2ToggleSwitch toggle = ObtenerToggleEstado();
            if (toggle != null)
                toggle.Enabled = habilitado;

            if (this.Controls.Find("btnGuardar", true).FirstOrDefault() is Control btnGuardar)
                btnGuardar.Enabled = habilitado;

            if (this.Controls.Find("btnLimpiar", true).FirstOrDefault() is Control btnLimpiar)
                btnLimpiar.Enabled = habilitado;

            if (this.Controls.Find("btnModificar", true).FirstOrDefault() is Control btnModificar)
                btnModificar.Enabled = !habilitado && _idClienteSeleccionado.HasValue;

            if (this.Controls.Find("btnDesactivar", true).FirstOrDefault() is Control btnDesactivar)
                btnDesactivar.Enabled = !habilitado && _idClienteSeleccionado.HasValue;
        }

        private void LimpiarCampos()
        {
            _idClienteSeleccionado = null;
            _estadoSeleccionado = "Activo";

            EstablecerTextoControl(string.Empty, "txtDocumento", "txtCedula");
            EstablecerTextoControl(string.Empty, "txtNombres");
            EstablecerTextoControl(string.Empty, "txtApellidos");
            EstablecerTextoControl(string.Empty, "txtNombreCompleto");
            EstablecerTextoControl(string.Empty, "txtTelefono");
            EstablecerTextoControl(string.Empty, "txtCorreo");
            EstablecerTextoControl(string.Empty, "txtDireccion");
            EstablecerTextoControl(string.Empty, "txtReferencia");
            EstablecerTextoControl("0.00", "txtLimiteCredito");
            EstablecerTextoControl(string.Empty, "txtObservaciones");

            if (this.Controls.Find("cmbTipoDocumento", true).FirstOrDefault() is Guna2ComboBox cmbTipo && cmbTipo.Items.Count > 0)
                cmbTipo.SelectedIndex = 0;

            if (this.Controls.Find("cmbNacionalidad", true).FirstOrDefault() is Guna2ComboBox cmbNac && cmbNac.Items.Count > 0)
                cmbNac.SelectedIndex = 0;

            Guna2ToggleSwitch toggle = ObtenerToggleEstado();
            if (toggle != null)
                toggle.Checked = true;

            ActualizarEstadoVisual();
            EstablecerModoEdicion(false);
        }

        private void ObtenerNombreYApellido(out string nombres, out string apellidos)
        {
            nombres = ObtenerTextoControl("txtNombres");
            apellidos = ObtenerTextoControl("txtApellidos");

            if (string.IsNullOrWhiteSpace(nombres) && string.IsNullOrWhiteSpace(apellidos))
            {
                string nombreCompleto = ObtenerTextoControl("txtNombreCompleto");
                SepararNombreYApellido(nombreCompleto, out nombres, out apellidos);
            }
        }

        private int ObtenerIdCombo(string nombreCombo, int valorPorDefecto = 0)
        {
            if (this.Controls.Find(nombreCombo, true).FirstOrDefault() is Guna2ComboBox cmb && cmb.SelectedValue != null)
            {
                if (cmb.SelectedValue is DataRowView drv && drv.Row.Table.Columns.Count > 0)
                {
                    return Convert.ToInt32(drv[0]);
                }
                if (int.TryParse(cmb.SelectedValue.ToString(), out int id))
                {
                    return id;
                }
            }
            return valorPorDefecto;
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            EstablecerModoEdicion(true);
            Control foco = this.Controls.Find("txtDocumento", true).FirstOrDefault()
                ?? this.Controls.Find("txtCedula", true).FirstOrDefault()
                ?? this.Controls.Find("txtNombres", true).FirstOrDefault();
            foco?.Focus();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            string documento = ObtenerTextoControl("txtDocumento", "txtCedula");
            ObtenerNombreYApellido(out string nombres, out string apellidos);
            string telefono = ObtenerTextoControl("txtTelefono");
            string correo = ObtenerTextoControl("txtCorreo");
            string direccion = ObtenerTextoControl("txtDireccion");
            string referencia = ObtenerTextoControl("txtReferencia", "txtObservaciones");

            decimal limiteCredito = 0m;
            string textoLimite = ObtenerTextoControl("txtLimiteCredito");
            if (!string.IsNullOrWhiteSpace(textoLimite) && !decimal.TryParse(textoLimite, out limiteCredito))
            {
                MessageBox.Show("Ingresa un límite de crédito numérico válido.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idTipoDocumento = ObtenerIdCombo("cmbTipoDocumento", 0);
            int idNacionalidad = ObtenerIdCombo("cmbNacionalidad", 0);

            if (idTipoDocumento <= 0)
            {
                MessageBox.Show("Selecciona un tipo de documento.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (idNacionalidad <= 0)
            {
                MessageBox.Show("Selecciona una nacionalidad.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Guna2ToggleSwitch toggle = ObtenerToggleEstado();
            bool activo = toggle != null ? toggle.Checked : string.Equals(_estadoSeleccionado, "Activo", StringComparison.OrdinalIgnoreCase);
            string estadoTexto = activo ? "Activo" : "Inactivo";

            if (string.IsNullOrWhiteSpace(documento) || string.IsNullOrWhiteSpace(nombres))
            {
                MessageBox.Show("Completa al menos el número de documento y el nombre del cliente.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                {
                    conexion.Open();
                    using (SqlTransaction tx = conexion.BeginTransaction())
                    {
                        int idClienteActual;

                        if (!_idClienteSeleccionado.HasValue)
                        {
                            string insertSql = @"
                                INSERT INTO Clientes
                                    (idTipoDocumento, numeroDocumento, nombre, apellido, idNacionalidad,
                                     correo, direccion, referenciaDireccion, limiteCredito, estado, fechaCreacion)
                                OUTPUT INSERTED.idCliente
                                VALUES
                                    (@idTipoDocumento, @numeroDocumento, @nombre, @apellido, @idNacionalidad,
                                     @correo, @direccion, @referenciaDireccion, @limiteCredito, @estado, SYSDATETIME());";

                            using (SqlCommand cmd = new SqlCommand(insertSql, conexion, tx))
                            {
                                AgregarParametrosCliente(cmd, idTipoDocumento, documento, nombres, apellidos,
                                    idNacionalidad, correo, direccion, referencia, limiteCredito, estadoTexto);
                                idClienteActual = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                        }
                        else
                        {
                            idClienteActual = _idClienteSeleccionado.Value;
                            string updateSql = @"
                                UPDATE Clientes SET
                                    idTipoDocumento = @idTipoDocumento,
                                    numeroDocumento = @numeroDocumento,
                                    nombre = @nombre,
                                    apellido = @apellido,
                                    idNacionalidad = @idNacionalidad,
                                    correo = @correo,
                                    direccion = @direccion,
                                    referenciaDireccion = @referenciaDireccion,
                                    limiteCredito = @limiteCredito,
                                    estado = @estado,
                                    fechaModificacion = SYSDATETIME()
                                WHERE idCliente = @idCliente;";

                            using (SqlCommand cmd = new SqlCommand(updateSql, conexion, tx))
                            {
                                cmd.Parameters.AddWithValue("@idCliente", idClienteActual);
                                AgregarParametrosCliente(cmd, idTipoDocumento, documento, nombres, apellidos,
                                    idNacionalidad, correo, direccion, referencia, limiteCredito, estadoTexto);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        GuardarTelefonoPrincipal(conexion, tx, idClienteActual, telefono);
                        tx.Commit();
                    }
                }

                CargarClientesDesdeBD();
                FiltrarClientes(ObtenerTextoControl("txtBuscar"));
                LimpiarCampos();
                MessageBox.Show("Cliente guardado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar cliente en SQL Server: " + ex.Message,
                    "Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GuardarTelefonoPrincipal(SqlConnection conexion, SqlTransaction tx, int idCliente, string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                return;

            string updateTel = @"
                UPDATE ClienteTelefono
                SET numero = @numero, principal = 1
                WHERE idCliente = @idCliente
                  AND idTelefono = (
                      SELECT TOP 1 idTelefono
                      FROM ClienteTelefono
                      WHERE idCliente = @idCliente
                      ORDER BY CASE WHEN principal = 1 THEN 0 ELSE 1 END, idTelefono
                  );";

            using (SqlCommand cmdUpd = new SqlCommand(updateTel, conexion, tx))
            {
                cmdUpd.Parameters.AddWithValue("@idCliente", idCliente);
                cmdUpd.Parameters.AddWithValue("@numero", telefono);
                int filas = cmdUpd.ExecuteNonQuery();

                if (filas == 0)
                {
                    string insertTel = @"
                        INSERT INTO ClienteTelefono (idCliente, tipo, numero, principal)
                        VALUES (@idCliente, @tipo, @numero, 1);";

                    using (SqlCommand cmdIns = new SqlCommand(insertTel, conexion, tx))
                    {
                        cmdIns.Parameters.AddWithValue("@idCliente", idCliente);
                        cmdIns.Parameters.AddWithValue("@tipo", "Móvil");
                        cmdIns.Parameters.AddWithValue("@numero", telefono);
                        cmdIns.ExecuteNonQuery();
                    }
                }
            }
        }

        private void AgregarParametrosCliente(SqlCommand cmd, int idTipoDocumento, string documento,
            string nombres, string apellidos, int idNacionalidad, string correo, string direccion,
            string referencia, decimal limiteCredito, string estadoTexto)
        {
            cmd.Parameters.AddWithValue("@idTipoDocumento", idTipoDocumento);
            cmd.Parameters.AddWithValue("@numeroDocumento", documento);
            cmd.Parameters.AddWithValue("@nombre", nombres);
            cmd.Parameters.AddWithValue("@apellido", string.IsNullOrWhiteSpace(apellidos) ? (object)DBNull.Value : apellidos);
            cmd.Parameters.AddWithValue("@idNacionalidad", idNacionalidad);
            cmd.Parameters.AddWithValue("@correo", string.IsNullOrWhiteSpace(correo) ? (object)DBNull.Value : correo);
            cmd.Parameters.AddWithValue("@direccion", string.IsNullOrWhiteSpace(direccion) ? (object)DBNull.Value : direccion);
            cmd.Parameters.AddWithValue("@referenciaDireccion", string.IsNullOrWhiteSpace(referencia) ? (object)DBNull.Value : referencia);
            cmd.Parameters.AddWithValue("@limiteCredito", limiteCredito);
            cmd.Parameters.AddWithValue("@estado", estadoTexto);
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (!_idClienteSeleccionado.HasValue) return;
            EstablecerModoEdicion(true);
            (this.Controls.Find("txtNombres", true).FirstOrDefault()
                ?? this.Controls.Find("txtNombreCompleto", true).FirstOrDefault())?.Focus();
        }

        private void BtnDesactivar_Click(object sender, EventArgs e)
        {
            if (!_idClienteSeleccionado.HasValue) return;

            bool estaActivo = string.Equals(_estadoSeleccionado, "Activo", StringComparison.OrdinalIgnoreCase);
            string nuevoEstado = estaActivo ? "Inactivo" : "Activo";
            string sql = @"
                UPDATE Clientes
                SET estado = @estado, fechaModificacion = SYSDATETIME()
                WHERE idCliente = @idCliente;";

            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand(sql, conexion))
                {
                    conexion.Open();
                    cmd.Parameters.AddWithValue("@estado", nuevoEstado);
                    cmd.Parameters.AddWithValue("@idCliente", _idClienteSeleccionado.Value);
                    cmd.ExecuteNonQuery();
                }

                CargarClientesDesdeBD();
                FiltrarClientes(ObtenerTextoControl("txtBuscar"));
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cambiar el estado del cliente: " + ex.Message,
                    "Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Guna2DataGridView dgv = ObtenerGrilla();
            if (dgv == null || e.RowIndex >= dgv.Rows.Count) return;

            if (dgv.Rows[e.RowIndex].DataBoundItem is DataRowView fila)
            {
                _idClienteSeleccionado = fila["idCliente"] != DBNull.Value ? Convert.ToInt32(fila["idCliente"]) : (int?)null;
                int idTipoDoc = fila["idTipoDocumento"] != DBNull.Value ? Convert.ToInt32(fila["idTipoDocumento"]) : 0;
                int idNac = fila["idNacionalidad"] != DBNull.Value ? Convert.ToInt32(fila["idNacionalidad"]) : 0;
                string documento = fila["Documento"]?.ToString() ?? string.Empty;
                string nombres = fila["Nombres"]?.ToString() ?? string.Empty;
                string apellidos = fila["Apellidos"]?.ToString() ?? string.Empty;
                string telefono = fila["Teléfono"]?.ToString() ?? string.Empty;
                string correo = fila["Correo"]?.ToString() ?? string.Empty;
                string direccion = fila["Dirección"]?.ToString() ?? string.Empty;
                string referencia = fila["Referencia"]?.ToString() ?? string.Empty;
                string limite = fila["Límite Crédito"] != DBNull.Value ? Convert.ToDecimal(fila["Límite Crédito"]).ToString("0.00") : "0.00";
                _estadoSeleccionado = fila["Estado"]?.ToString() ?? "Activo";

                EstablecerTextoControl(documento, "txtDocumento", "txtCedula");
                EstablecerTextoControl(nombres, "txtNombres");
                EstablecerTextoControl(apellidos, "txtApellidos");
                EstablecerTextoControl($"{nombres} {apellidos}".Trim(), "txtNombreCompleto");
                EstablecerTextoControl(telefono, "txtTelefono");
                EstablecerTextoControl(correo, "txtCorreo");
                EstablecerTextoControl(direccion, "txtDireccion");
                EstablecerTextoControl(referencia, "txtReferencia", "txtObservaciones");
                EstablecerTextoControl(limite, "txtLimiteCredito");

                if (this.Controls.Find("cmbTipoDocumento", true).FirstOrDefault() is Guna2ComboBox cmbTipo && cmbTipo.Items.Count > 0)
                    cmbTipo.SelectedValue = idTipoDoc;

                if (this.Controls.Find("cmbNacionalidad", true).FirstOrDefault() is Guna2ComboBox cmbNac && cmbNac.Items.Count > 0)
                    cmbNac.SelectedValue = idNac;

                Guna2ToggleSwitch toggle = ObtenerToggleEstado();
                if (toggle != null)
                    toggle.Checked = string.Equals(_estadoSeleccionado, "Activo", StringComparison.OrdinalIgnoreCase);

                ActualizarEstadoVisual();
                EstablecerModoEdicion(false);
            }
        }

        private void ActualizarEstadoVisual()
        {
            Guna2ToggleSwitch toggle = ObtenerToggleEstado();
            Label lblEst = this.Controls.Find("lblEstado", true).FirstOrDefault() as Label;

            if (toggle != null && lblEst != null)
            {
                bool activo = toggle.Checked;
                lblEst.Text = activo ? "Activo" : "Inactivo";
                lblEst.ForeColor = activo ? Color.FromArgb(15, 118, 82) : Color.FromArgb(100, 116, 139);
            }
        }

        private void ActualizarPieDePagina()
        {
            Label lblTotal = this.Controls.Find("lblTotalClientes", true).FirstOrDefault() as Label;
            if (lblTotal != null)
                lblTotal.Text = $"Total de clientes: {tablaClientes.Rows.Count}";

            Label lblFecha = this.Controls.Find("lblFechaHora", true).FirstOrDefault() as Label;
            if (lblFecha != null)
                lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt");
        }

        private void FiltrarClientes(string texto)
        {
            if (tablaClientes.Columns.Count == 0) return;

            string filtro = texto.Trim().Replace("'", "''");
            DataView dv = tablaClientes.DefaultView;

            if (string.IsNullOrWhiteSpace(filtro))
                dv.RowFilter = string.Empty;
            else
                dv.RowFilter = $"Documento LIKE '%{filtro}%' OR Nombres LIKE '%{filtro}%' OR Apellidos LIKE '%{filtro}%' OR Teléfono LIKE '%{filtro}%'";
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void tglEstado_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarEstadoVisual();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string texto = (sender as Control)?.Text ?? ObtenerTextoControl("txtBuscar");
            FiltrarClientes(texto);
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}