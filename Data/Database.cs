using System;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace Canteen_PosIventory_system.Data
{
    /// <summary>
    /// Creates connections using the "CanteenDb" connection string in App.config.
    /// </summary>
    public static class Database
    {
        public static MySqlConnection CreateConnection()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["CanteenDb"];

            if (settings == null)
            {
                throw new InvalidOperationException(
                    "Connection string 'CanteenDb' was not found in App.config.");
            }

            return new MySqlConnection(settings.ConnectionString);
        }
    }
}