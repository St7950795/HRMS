using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.Interfaces;
using HRMS_Main.Models;

namespace HRMS_Main.Services
{
    public sealed class AddRoleService : IAddRoleService
    {
        public List<AddRoleModel> FetchRoles() => EmployeeData.Query("SELECT RoleName, Status FROM dbo.[Role] ORDER BY RoleName", row => new AddRoleModel
            {
                RoleName = Convert.ToString(row[0]),
                Status = Convert.ToString(row[1])
            });

        public bool AddRole(AddRoleModel role) => EmployeeData.Insert(@"
            INSERT dbo.[Role] (RoleName, Status, CreatedAt, CreatedBy)
            SELECT @name, 'Active', SYSDATETIME(), @createdBy
            WHERE NOT EXISTS (SELECT 1 FROM dbo.[Role] WITH (UPDLOCK, HOLDLOCK) WHERE RoleName = @name)",
            role.RoleName, role.CreatedBy);
    }

    internal static class EmployeeData
    {
        internal static List<T> Query<T>(string sql, Func<SqlDataReader, T> map, int? id = null)
        {
            var rows = new List<T>();
            using (var connection = Database.Open())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = sql;
                if (id.HasValue) command.Parameters.Add("@id", SqlDbType.Int).Value = id.Value;
                using (var reader = command.ExecuteReader())
                    while (reader.Read()) rows.Add(map(reader));
            }

            return rows;
        }

        internal static bool Insert(string sql, string name, string createdBy, int? id = null)
        {
            using (var connection = Database.Open())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = sql;
                command.Parameters.Add("@name", SqlDbType.NVarChar, 150).Value = name;
                command.Parameters.Add("@createdBy", SqlDbType.NVarChar, 255).Value = createdBy;
                if (id.HasValue) command.Parameters.Add("@id", SqlDbType.Int).Value = id.Value;
                return command.ExecuteNonQuery() == 1;
            }
        }
    }
}
