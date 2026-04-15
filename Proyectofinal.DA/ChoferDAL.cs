using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Proyectofinal.ENTIT;
using System.Data;
using System.Data.SqlClient;

namespace Proyectofinal.DA
{
    public class ChoferDAL
    {
        public void Insertar(Chofer c)
        {
            SqlCommand cmd = new SqlCommand("sp_InsertarChofer", Conexion.Instancia().AbrirConexion());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
            cmd.Parameters.AddWithValue("@Apellido", c.Apellido);
            cmd.Parameters.AddWithValue("@FechaNacimiento", c.FechaNacimiento);
            cmd.Parameters.AddWithValue("@Cedula", c.Cedula);

            cmd.ExecuteNonQuery();
            Conexion.Instancia().CerrarConexion();
        }

        public DataTable Disponibles()
        {
            SqlCommand cmd = new SqlCommand("sp_ChoferesDisponibles", Conexion.Instancia().AbrirConexion());
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            Conexion.Instancia().CerrarConexion();
            return dt;
        }
    }
}
