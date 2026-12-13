using System;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    public class ResultadoAutenticacion
    {
        public bool Exito;
        public int IdUsuario;
        public string NombreCompleto;
        public string Rol;
        public string MensajeError;
    }

    /// <summary>
    /// Autenticación de usuarios. Verifica contraseñas PBKDF2 generadas por el
    /// módulo de usuarios y migra las cuentas antiguas en texto plano en el
    /// primer inicio de sesión correcto. Se mantiene separado del formulario
    /// para poder probarlo de forma automatizada.
    /// </summary>
    public static class AutenticacionService
    {
        public static ResultadoAutenticacion Autenticar(string usuario, string contrasena)
        {
            var resultado = new ResultadoAutenticacion
            {
                MensajeError = "Usuario o contraseña incorrectos, o usuario inactivo."
            };

            usuario = (usuario ?? string.Empty).Trim();
            contrasena = contrasena ?? string.Empty;
            if (usuario.Length == 0 || contrasena.Length == 0)
            {
                resultado.MensajeError = "Ingrese usuario y contraseña.";
                return resultado;
            }

            const string sql = @"
SELECT TOP 1 idUsuario,
       LTRIM(RTRIM(ISNULL(nombres,'') + ' ' + ISNULL(apellidos,''))) AS NombreCompleto,
       ISNULL(rol,'') AS RolNombre,
       [contraseñaHash] AS HashAlmacenado
FROM Usuarios
WHERE nombreUsuario = @usuario AND estado = 1";

            int idUsuario = 0;
            string nombre = usuario;
            string rol = string.Empty;
            string hash = null;

            using (var cn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cn.Open();
                cmd.Parameters.AddWithValue("@usuario", usuario);
                using (var rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                    {
                        idUsuario = Convert.ToInt32(rd["idUsuario"]);
                        string n = Convert.ToString(rd["NombreCompleto"]);
                        if (!string.IsNullOrWhiteSpace(n)) nombre = n.Trim();
                        rol = Convert.ToString(rd["RolNombre"]);
                        hash = Convert.ToString(rd["HashAlmacenado"]);
                    }
                }
            }

            if (idUsuario <= 0)
            {
                return resultado;
            }

            bool acceso = FrmUsuarios.VerificarContrasena(contrasena, hash);
            bool migrar = false;

            // Compatibilidad con contraseñas antiguas guardadas en texto plano.
            if (!acceso && !string.IsNullOrEmpty(hash) &&
                !hash.StartsWith("PBKDF2$", StringComparison.Ordinal) &&
                string.Equals(hash, contrasena, StringComparison.Ordinal))
            {
                acceso = true;
                migrar = true;
            }

            if (!acceso)
            {
                return resultado;
            }

            if (migrar)
            {
                using (var cn = Conexion.ObtenerConexion())
                using (var cmd = new SqlCommand(
                    "UPDATE Usuarios SET [contraseñaHash] = @hash WHERE idUsuario = @id", cn))
                {
                    cn.Open();
                    cmd.Parameters.AddWithValue("@hash", FrmUsuarios.HashContrasena(contrasena));
                    cmd.Parameters.AddWithValue("@id", idUsuario);
                    cmd.ExecuteNonQuery();
                }
            }

            resultado.Exito = true;
            resultado.IdUsuario = idUsuario;
            resultado.NombreCompleto = nombre;
            resultado.Rol = rol;
            resultado.MensajeError = null;
            return resultado;
        }
    }
}
