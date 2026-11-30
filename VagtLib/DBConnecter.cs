
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Reflection;

namespace VagtLib.Lib
{
    public class DBConnecter
    {
        // konstruktør
        public SqlConnection GetConnection()
        {
            var config = new ConfigurationBuilder()
            .AddUserSecrets(Assembly.GetExecutingAssembly())
            .Build();

            String ConnectionString = config["DefaultConnection"];
            return new SqlConnection(ConnectionString);
        }
    }
}
