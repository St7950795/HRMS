using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace HRMS_Main.Services
{
    internal static class FmData
    {
        internal static List<T> Read<T>(string procedure, Func<SqlDataReader, T> map, params SqlParameter[] parameters)
        {
            using (var connection = Database.Open())
            using (var command = Database.Procedure("dbo.HrmsFm_" + procedure, connection))
            {
                command.Parameters.AddRange(parameters);
                using (var reader = command.ExecuteReader())
                {
                    var rows = new List<T>();
                    while (reader.Read())
                        rows.Add(map(reader));
                    return rows;
                }
            }
        }

        internal static object Scalar(string procedure, params SqlParameter[] parameters)
        {
            using (var connection = Database.Open())
            using (var command = Database.Procedure("dbo.HrmsFm_" + procedure, connection))
            {
                command.Parameters.AddRange(parameters);
                return command.ExecuteScalar();
            }
        }

        internal static void Execute(string procedure, params SqlParameter[] parameters)
        {
            using (var connection = Database.Open())
            using (var command = Database.Procedure("dbo.HrmsFm_" + procedure, connection))
            {
                command.Parameters.AddRange(parameters);
                command.ExecuteNonQuery();
            }
        }

        internal static SqlParameter Value(string name, object value) =>
            new SqlParameter("@" + name, value ?? DBNull.Value);
    }
}
