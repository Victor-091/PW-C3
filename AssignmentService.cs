using BusControlSystem.Entities;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Data.SqlClient;
using MySqlConnectionFactory = BusControlSystem.Data.DbConnection;

namespace BusControlSystem.Data
{
    public class AssignmentRepository
    {
        // ---------------------------
        // Insertar asignación
        // ---------------------------
        public void InsertAssignment(Assignment a)
        {
            using (MySqlConnection conn = MySqlConnectionFactory.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand("sp_InsertAssignment", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@pIdDriver", a.IdDriver);
                cmd.Parameters.AddWithValue("@pIdBus", a.IdBus);
                cmd.Parameters.AddWithValue("@pIdRoute", a.IdRoute);
                cmd.Parameters.AddWithValue("@pFechaAsignacion", a.FechaAsignacion);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ---------------------------
        // Validar chofer disponible
        // ---------------------------
        public bool IsDriverAvailable(int idDriver)
        {
            using (MySqlConnection conn = MySqlConnectionFactory.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand("sp_IsDriverAvailable", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@pIdDriver", idDriver);

                conn.Open();
                return Convert.ToBoolean(cmd.ExecuteScalar());
            }
        }

        // ---------------------------
        // Validar autobús disponible
        // ---------------------------
        public bool IsBusAvailable(int idBus)
        {
            using (MySqlConnection conn = MySqlConnectionFactory.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand("sp_IsBusAvailable", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@pIdBus", idBus);

                conn.Open();
                return Convert.ToBoolean(cmd.ExecuteScalar());
            }
        }

        // ---------------------------
        // Validar ruta disponible
        // ---------------------------
        public bool IsRouteAvailable(int idRoute)
        {
            using (MySqlConnection conn = MySqlConnectionFactory.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand("sp_IsRouteAvailable", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@pIdRoute", idRoute);

                conn.Open();
                return Convert.ToBoolean(cmd.ExecuteScalar());
            }
        }

        public void LiberarAsignacion(int assignmentId)
        {
            if (assignmentId <= 0)
                throw new Exception("Asignación inválida.");

           
        }


    }
}
