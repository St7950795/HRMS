using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;

namespace HRMS_Main.Services
{
    internal static class Database
    {
        private static volatile string localDbPipe;

        public static string ConnectionString
        {
            get
            {
                string localConnection = ConfigurationManager.AppSettings["HrmsConnectionString"];
                if (string.IsNullOrWhiteSpace(localConnection))
                    localConnection = ConfigurationManager.ConnectionStrings["Hrms"]?.ConnectionString
                        ?? throw new ConfigurationErrorsException("Configure the Hrms connection string.");
                return ResolveLocalDb(localConnection);
            }
        }

        // IIS Express and Visual Studio can see different LocalDB startup state
        // for the same user. Only reuse a live endpoint from this instance's log.
        private static string ResolveLocalDb(string connectionString)
        {
            var settings = new SqlConnectionStringBuilder(connectionString);
            if (!settings.IntegratedSecurity ||
                !string.Equals(settings.DataSource, @"(localdb)\MSSQLLocalDB", StringComparison.OrdinalIgnoreCase))
                return connectionString;

            string pipe = localDbPipe;
            if (!File.Exists(pipe))
            {
                pipe = FindLocalDbPipe();
                localDbPipe = pipe;
            }

            // With no active pipe, leave the instance name intact for SqlClient auto-start.
            if (pipe == null) return connectionString;
            settings.DataSource = "np:" + pipe;
            return settings.ConnectionString;
        }

        private static string FindLocalDbPipe()
        {
            string log = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Microsoft\Microsoft SQL Server Local DB\Instances\MSSQLLocalDB\error.log");
            try
            {
                using (var file = File.Open(log, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (var reader = new StreamReader(file, System.Text.Encoding.Unicode, true))
                {
                    for (int i = 0; i < 250; i++)
                    {
                        string line = reader.ReadLine();
                        if (line == null) break;
                        var match = Regex.Match(line, @"\\\\\.\\pipe\\LOCALDB#[0-9A-Fa-f]{8}\\tsql\\query");
                        if (!match.Success) continue;
                        return File.Exists(match.Value) ? match.Value : null;
                    }
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }

            return null;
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
