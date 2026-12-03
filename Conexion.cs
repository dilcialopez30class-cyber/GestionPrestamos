using Microsoft.Data.SqlClient;
using System;
using System.Configuration;

namespace GestionPrestamos
{
    public class Conexion
    {
        private static string ObtenerCadenaConexion()
        {
            ConnectionStringSettings configuracion =
                ConfigurationManager.ConnectionStrings["GestionPrestamos"];

            if (configuracion == null || string.IsNullOrWhiteSpace(configuracion.ConnectionString))
            {
                throw new ConfigurationErrorsException(
                    "No se encontró la cadena de conexión 'GestionPrestamos' en App.config.");
            }

            return configuracion.ConnectionString.Trim();
        }

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(ObtenerCadenaConexion());
        }

        public static bool ProbarConexion()
        {
            return ProbarConexion(out _);
        }

        public static bool ProbarConexion(out string mensajeError)
        {
            mensajeError = string.Empty;

            try
            {
                using (SqlConnection conexion = ObtenerConexion())
                {
                    conexion.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                mensajeError = ex.Message;
                return false;
            }
        }
    }
}