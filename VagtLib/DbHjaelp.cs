using Microsoft.Data.SqlClient;
using MySqlConnector;
using System.Data.Common;

namespace VagtLib
{
    // Hjælpemetoder, så de samme repos virker med både SQL Server og MySQL
    public static class DbHjaelp
    {
        public static DbCommand LavKommando(this DbConnection conn, string sql)
        {
            DbCommand cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            return cmd;
        }

        // Samme navn som før, så resten af koden ikke skal ændres
        public static void AddWithValue(this DbParameterCollection parametre, string navn, object? vaerdi)
        {
            if (parametre is MySqlParameterCollection mysql) mysql.AddWithValue(navn, vaerdi);
            else ((SqlParameterCollection)parametre).AddWithValue(navn, vaerdi);
        }

        // SQL der giver id'et på den række, der lige er indsat
        public static string HentNytId(this DbConnection conn)
        {
            return conn is MySqlConnection ? "SELECT LAST_INSERT_ID();" : "SELECT CAST(SCOPE_IDENTITY() AS INT);";
        }
    }
}
