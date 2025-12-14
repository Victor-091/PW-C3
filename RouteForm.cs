using BusControlSystem.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

internal class MySqlConnection : IDisposable
{
    public void Open() { /* Implementation here */ }
    public void Dispose() { /* Implementation here */ }
}

internal static class MySqlConnectionFactory
{
    public static MySqlConnection GetConnection()
    {
        // Return a new MySqlConnection instance (add connection string logic as needed)
        return new MySqlConnection();
    }
}