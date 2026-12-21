using System.Collections.Generic;
using System.Data;
using HRMS_Main.Models;
using Database = HRMS_Main.Services.Database;

namespace HRMS_Main.PageHandlers
{
    public sealed class DepartmentService : IDepartmentService
    {
        internal static bool Change(int id, string name, int departmentId)
        {
            const string delete = @"DELETE FROM dbo.Departments WHERE DepartmentId = @id
                AND NOT EXISTS (SELECT 1 FROM dbo.[User] WHERE DepartmentId = @id)
                AND NOT EXISTS (SELECT 1 FROM dbo.Designations WHERE DepartmentId = @id)";
            const string update = @"UPDATE dbo.Departments SET Name = @name
                WHERE DepartmentId = @id
                AND NOT EXISTS (SELECT 1 FROM dbo.Departments WITH (UPDLOCK, HOLDLOCK)
                    WHERE DepartmentId <> @id AND Name = @name)";
            return EmployeeData.Change(name == null ? delete : update, id, name, departmentId);
        }

        public List<DepartmentModel> FetchDepartments(Account account)
        {
            var departments = new List<DepartmentModel>();
            if (account.Role != "Admin") return departments;

            using (var connection = Database.Open())
            using (var command = new System.Data.SqlClient.SqlCommand("SELECT Name, Status, DepartmentId FROM dbo.Departments ORDER BY Name", connection))
            using (var row = command.ExecuteReader())
                while (row.Read())
                    departments.Add(new DepartmentModel { DepartmentId = row.GetInt32(2), Name = row.GetString(0), Status = row.GetString(1) });
            return departments;
        }

        public string AddDepartment(Account account, DepartmentModel department, out bool saved)
        {
            saved = false;
            if (account.Role != "Admin") return "Only admins can add departments.";
            string name = department.Name;
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 150)
                return "Enter a department name of up to 150 characters.";

            using (var connection = Database.Open())
            using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            using (var command = Database.Procedure("dbo.Hrms_AddDepartment", connection, transaction))
            {
                command.Parameters.Add("@name", SqlDbType.NVarChar, 150).Value = name.Trim();
                command.Parameters.Add("@createdBy", SqlDbType.NVarChar, 256).Value = account.Name;
                saved = (int)command.ExecuteScalar() == 1;
                transaction.Commit();
                return saved ? "Department added." : "A department with that name already exists.";
            }
        }
    }
}
