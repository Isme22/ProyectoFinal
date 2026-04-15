using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Proyectofinal.DA
{
   

    public class Conexion
    {
        private static Conexion instancia;
        private SqlConnection conexion;

        private string cadena = "Server=.;Database=ProyectoFinal;Trusted_Connection=True;";

        private Conexion()
        {
            conexion = new SqlConnection(cadena);
        }

        public static Conexion Instancia()
        {
            if (instancia == null)
                instancia = new Conexion();

            return instancia;
        }

        public SqlConnection AbrirConexion()
        {
            if (conexion.State == System.Data.ConnectionState.Closed)
                conexion.Open();

            return conexion;
        }

        public SqlConnection CerrarConexion()
        {
            if (conexion.State == System.Data.ConnectionState.Open)
                conexion.Close();

            return conexion;
        }
    }
}
