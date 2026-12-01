using Microsoft.Data.SqlClient;
using System;
using System.Configuration;

namespace GestionPrestamos
{
    public class Conexion
    {
        private static readonly string cadena = ObtenerCadenaConexion();

        private static string ObtenerCadenaConexion()
        {
            ConnectionStringSettings configuracion =
                ConfigurationManager.ConnectionStrings["GestionPrestamos"];

            if (configuracion == null || string.IsNullOrWhiteSpace(configuracion.ConnectionString))
            {
                throw new ConfigurationErrorsException(
                    "No se encontró la cadena de conexión 'GestionPrestamos' en App.config.");
            }

            return configuracion.ConnectionString;
        }

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }

        public static bool ProbarConexion()
        {
            try
            {
                using (SqlConnection conexion = ObtenerConexion())
                {
                    conexion.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
