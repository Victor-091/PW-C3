using BusControlSystem.Entities;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

public List<Driver> ObtenerChoferesDisponibles()
{
    List<Driver> listaChoferes = new List<Driver>();

    
    try
    {
        
        using (MySqlConnection conn = MySqlConnectionFactory.GetConnection())
        {
         
            MySqlCommand cmd = new MySqlCommand(
                "SELECT Id, Nombre, Apellido FROM Drivers WHERE Disponible = @isAvailable",
                conn);

            cmd.Parameters.AddWithValue("@isAvailable", 1);

            conn.Open();

            using (MySqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    listaChoferes.Add(new Driver
                    {
                        
                        Id = dr.GetInt32("Id"),
                       
                        Nombre = dr.GetString("Nombre"),
                        Apellido = dr.GetString("Apellido")
                    });
                }
            }
        }
    }
    catch (MySqlException ex)
    {
        
        Console.WriteLine($"Error de Base de Datos al obtener choferes: {ex.Message}");
      
        return new List<Driver>();
    }

    return listaChoferes;
}