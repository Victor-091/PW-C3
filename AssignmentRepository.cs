using BusControlSystem.Entities;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using MySqlConnectionFactory = BusControlSystem.Data.DbConnection;

namespace BusControlSystem.Data
{
    public class AssignmentRepository
    {
        public void InsertAssignment(Assignment a)
        {
            using (MySqlConnection conn = MySqlConnectionFactory.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand("sp_InsertAssignment", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdDriver", a.IdDriver);
                cmd.Parameters.AddWithValue("@IdBus", a.IdBus);
                cmd.Parameters.AddWithValue("@IdRoute", a.IdRoute);
                cmd.Parameters.AddWithValue("@FechaAsignacion", a.FechaAsignacion);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool IsDriverAvailable(int idDriver)
        {
            using (MySqlConnection conn = MySqlConnectionFactory.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand("sp_IsDriverAvailable", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdDriver", idDriver);

                conn.Open();
                return Convert.ToBoolean(cmd.ExecuteScalar());
            }
        }

        public bool IsBusAvailable(int idBus)
        {
            using (MySqlConnection conn = MySqlConnectionFactory.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand("sp_IsBusAvailable", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdBus", idBus);

                conn.Open();
                return Convert.ToBoolean(cmd.ExecuteScalar());
            }
        }

        public bool IsRouteAvailable(int idRoute)
        {
            using (MySqlConnection conn = MySqlConnectionFactory.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand("sp_IsRouteAvailable", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdRoute", idRoute);

                conn.Open();
                return Convert.ToBoolean(cmd.ExecuteScalar());
            }
        }
            public void ReleaseAssignment(int assignmentId)
        {
            using (MySqlConnection conn = MySqlConnectionFactory.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand("sp_ReleaseAssignment", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@pIdAssignment", assignmentId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


    }
}

