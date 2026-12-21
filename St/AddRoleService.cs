using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Database = HRMS_Main.Services.Database;

namespace HRMS_Main.PageHandlers
{
    public sealed class AddRoleService : IAddRoleService
    {
        internal static bool Change(int id, string name, int departmentId)
        {
            const string delete = @"DELETE FROM dbo.[Role] WHERE RoleId = @id AND RoleName NOT IN ('Admin','Manager','Employee','User')
                AND NOT EXISTS (SELECT 1 FROM dbo.[User] WHERE RoleId = @id)";
            const string update = @"UPDATE dbo.[Role] SET RoleName = @name
                WHERE RoleId = @id AND RoleName NOT IN ('Admin','Manager','Employee','User')
                AND NOT EXISTS (SELECT 1 FROM dbo.[Role] WITH (UPDLOCK, HOLDLOCK)
                    WHERE RoleId <> @id AND RoleName = @name)";
            return EmployeeData.Change(name == null ? delete : update, id, name, departmentId);
        }

        public List<AddRoleModel> FetchRoles() => EmployeeData.Query("SELECT RoleName, Status, RoleId FROM dbo.[Role] ORDER BY RoleName", row => new AddRoleModel
            {
                RoleId = row.GetInt32(2),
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

        internal static bool Change(string sql, int id, string name, int departmentId)
        {
            using (var connection = Database.Open())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = sql;
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                if (name != null)
                {
                    command.Parameters.Add("@name", SqlDbType.NVarChar, 150).Value = name;
                    command.Parameters.Add("@department", SqlDbType.Int).Value = departmentId;
                }
                return command.ExecuteNonQuery() == 1;
            }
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
