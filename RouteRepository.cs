using BusControlSystem.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BusControlSystem.Data
{
    public class RouteRepository
    {
        // ✔ Insertar Ruta
        public void InsertRoute(Route route)
        {
            using (SqlConnection conn = SqlConnectionFactory.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("sp_InsertRoute", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NombreRuta", route.NombreRuta);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ✔ Obtener Rutas Disponibles
        public List<Route> GetAvailableRoutes()
        {
            List<Route> routes = new List<Route>();

            using (SqlConnection conn = SqlConnectionFactory.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetAvailableRoutes", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        routes.Add(new Route
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            NombreRuta = dr["NombreRuta"].ToString()
                        });
                    }
                }
            }

            return routes;
        }
    }
}
