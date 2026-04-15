using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Proyectofinal.DA
{
    public class UsuarioDAL
    {
        public DataTable Login(string user, string clave)
        {
            SqlCommand cmd = new SqlCommand("sp_Login", Conexion.Instancia().AbrirConexion());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Usuario", user);
            cmd.Parameters.AddWithValue("@Clave", clave);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            Conexion.Instancia().CerrarConexion();

            return dt;
        }
    }
}
