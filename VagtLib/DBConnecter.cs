using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.UserSecrets;
using System;
using MySqlConnector;
using System.Collections.Generic;
using System.Data.Common;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;


namespace VagtLib
{
  
        public class DBConnecter
        {
            private readonly String _connectionString;
            private SqlConnection _conn;

            // konstruktør

            public DbConnection GetConnection()
            {
                var config = new ConfigurationBuilder()
                .AddUserSecrets(Assembly.GetExecutingAssembly())
                .Build();

                String ConnectionString = config["DefaultConnection"];
                // "DatabaseType" = "MySql" i user secrets bruger MySQL. Mangler den, bruges SQL Server som hidtil.
                if (string.Equals(config["DatabaseType"], "MySql", StringComparison.OrdinalIgnoreCase))
                {
                    return new MySqlConnection(ConnectionString);
                }

                return new SqlConnection(ConnectionString);
            }

            private void ConnectToDB()
            {
                _conn = new SqlConnection(_connectionString);
                _conn.Open();
            }

            private void DisconnectFromDB()
            { _conn.Close(); }
        }
    }

