
using MySql.Data.MySqlClient;
using System.Data.SqlClient;


namespace BusControlSystem.Data
{
    public class DbConnection
    {
       
        private static MySqlConnection _connection;


       
        public static MySqlConnection GetConnection()
        {
            if (_connection == null)
            {
                
                _connection = new MySqlConnection(
                 
                    "Server=localhost; Database=BusControlDB; Uid=root; Pwd=090909;"
                );
            }

            return _connection;
        }
    }
}