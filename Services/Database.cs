using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HRMS_Main.Services
{
    internal static class Database
    {
        public static string ConnectionString
        {
            get
            {
                string localConnection = ConfigurationManager.AppSettings["HrmsConnectionString"];
                if (!string.IsNullOrWhiteSpace(localConnection)) return localConnection;
                return ConfigurationManager.ConnectionStrings["Hrms"]?.ConnectionString
                    ?? throw new ConfigurationErrorsException("Configure the Hrms connection string.");
            }
        }

        public static SqlConnection Open()
        {
            var connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        public static SqlCommand Procedure(string name, SqlConnection connection, SqlTransaction transaction = null)
        {
            return new SqlCommand(name, connection, transaction) { CommandType = CommandType.StoredProcedure };
        }
    }
}
