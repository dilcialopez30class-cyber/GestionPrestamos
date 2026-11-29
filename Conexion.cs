using Microsoft.Data.SqlClient;
using System;

namespace GestionPrestamos
{
    public class Conexion
    {
        private static string cadena =
            @"Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;TrustServerCertificate=True;";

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








