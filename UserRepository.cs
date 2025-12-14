using BusControlSystem.Entities;
using MySql.Data.MySqlClient;
using MySqlConnectionFactory = BusControlSystem.Data.DbConnection;

namespace BusControlSystem.Data
{
    public class UserRepository
    {
        public User Login(string usuario, string clave)
        {
            using (MySqlConnection conn =
                (MySqlConnection)MySqlConnectionFactory.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand("SP_Login", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_Usuario", usuario);
                cmd.Parameters.AddWithValue("@p_Clave", clave);

                conn.Open();
                var dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    return new User
                    {
                        IdUsuario = dr.GetInt32("IdUsuario"),
                        Usuario = dr.GetString("Usuario"),
                        Rol = dr.GetString("Rol")
                    };
                }
            }
            return null;
        }
    }
}
