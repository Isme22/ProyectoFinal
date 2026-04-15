using Proyectofinal.ENTIT;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyectofinal.DA
{
    public class AutobusDAL
    {
        public void Insertar(Autobus a)
        {
            SqlCommand cmd = new SqlCommand("sp_InsertarAutobus", Conexion.Instancia().AbrirConexion());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Marca", a.Marca);
            cmd.Parameters.AddWithValue("@Modelo", a.Modelo);
            cmd.Parameters.AddWithValue("@Placa", a.Placa);
            cmd.Parameters.AddWithValue("@Color", a.Color);
            cmd.Parameters.AddWithValue("@Anio", a.Anio);

            cmd.ExecuteNonQuery();
            Conexion.Instancia().CerrarConexion();
        }

        public DataTable Disponibles()
        {
            SqlCommand cmd = new SqlCommand("sp_AutobusesDisponibles", Conexion.Instancia().AbrirConexion());
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            Conexion.Instancia().CerrarConexion();
            return dt;
        }
    }
}
