using BusControlSystem.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BusControlSystem.Data
{
    public class DriverRepository
    {
        public void InsertDriver(Driver driver)
        {
            using (SqlConnection conn = SqlConnectionFactory.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertDriver", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", driver.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", driver.Apellido);
                cmd.Parameters.AddWithValue("@FechaNacimiento", driver.FechaNacimiento);
                cmd.Parameters.AddWithValue("@Cedula", driver.Cedula);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Driver> GetDrivers()
        {
            List<Driver> drivers = new List<Driver>();

            using (SqlConnection conn = SqlConnectionFactory.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetDrivers", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    drivers.Add(new Driver
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        Nombre = dr["Nombre"].ToString(),
                        Apellido = dr["Apellido"].ToString(),
                        FechaNacimiento = Convert.ToDateTime(dr["FechaNacimiento"]),
                        Cedula = dr["Cedula"].ToString()
                    });
                }
            }

            return drivers;
        }
    }
}
