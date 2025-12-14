using BusControlSystem.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BusControlSystem.Data
{
    public class BusRepository
    {
        public void InsertBus(Bus bus)
        {
            using (SqlConnection conn = SqlConnectionFactory.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertBus", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Marca", bus.Marca);
                cmd.Parameters.AddWithValue("@Modelo", bus.Modelo);
                cmd.Parameters.AddWithValue("@Placa", bus.Placa);
                cmd.Parameters.AddWithValue("@Color", bus.Color);
                cmd.Parameters.AddWithValue("@Anio", bus.Anio);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Bus> GetAvailableBuses()
        {
            List<Bus> buses = new List<Bus>();

            using (SqlConnection conn = SqlConnectionFactory.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetAvailableBuses", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    buses.Add(new Bus
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        Marca = dr["Marca"].ToString(),
                        Modelo = dr["Modelo"].ToString(),
                        Placa = dr["Placa"].ToString(),
                        Color = dr["Color"].ToString(),
                        Anio = Convert.ToInt32(dr["Anio"])
                    });
                }
            }

            return buses;
        }
    }
}

