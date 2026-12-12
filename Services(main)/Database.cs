using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HRMS_Main.Services
{
    internal static class Database
    {
        public static SqlConnection Open(string connectionName = "Hrms")
        {
            string localConnection = ConfigurationManager.AppSettings[connectionName + "ConnectionString"];
            string connectionString = string.IsNullOrWhiteSpace(localConnection)
                ? ConfigurationManager.ConnectionStrings[connectionName]?.ConnectionString
                : localConnection;
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ConfigurationErrorsException($"Configure the {connectionName} connection string.");

            var connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        }

        public static SqlCommand Procedure(string name, SqlConnection connection, SqlTransaction transaction = null)
        {
            return new SqlCommand(name, connection, transaction) { CommandType = CommandType.StoredProcedure };
        }
    }
}
