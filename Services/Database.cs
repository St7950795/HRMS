using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HRMS_Main.Services
{
    internal static class Database
    {
        public static SqlConnection Open(string connectionName = "Hrms")
        {
            var connection = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionName].ConnectionString);
            connection.Open();
            return connection;
        }

        public static SqlCommand Procedure(string name, SqlConnection connection, SqlTransaction transaction = null)
        {
            return new SqlCommand(name, connection, transaction) { CommandType = CommandType.StoredProcedure };
        }
    }
}
