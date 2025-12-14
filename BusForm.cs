using BusControlSystem.Data;
using BusControlSystem.Entities;
using MySql.Data.MySqlClient; // Asumiendo que esta es la librería correcta para MySql
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
// La siguiente línea se ELIMINA: // using System.Data.SqlClient; 
using MySqlConnectionFactory = BusControlSystem.Data;

public class BusForm
{
    public List<Bus> ObtenerBusesDisponibles()
    {
        List<Bus> lista = new List<Bus>();

        // El 'using' asegura que la conexión se cierra automáticamente
        using (MySqlConnection conn = (MySqlConnection)DbConnection.GetConnection())
        {
            // Comando SQL para obtener buses disponibles
            MySqlCommand cmd = new MySqlCommand("SELECT Id, Placa FROM Buses WHERE Disponible = 1", conn);

            try
            {
                conn.Open();

                // El 'using' asegura que el DataReader se cierra automáticamente
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        // Mapeo de los datos del resultado al objeto Bus
                        lista.Add(new Bus
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Placa = dr["Placa"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                // **RECOMENDACIÓN:** Implementar un registro de errores (logging) aquí.
                Console.WriteLine($"Error al obtener buses: {ex.Message}");
                // Se podría re-lanzar la excepción o retornar una lista vacía.
            }
        }

        return lista;
    }
}