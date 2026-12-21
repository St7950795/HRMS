using System;
using System.Collections.Generic;

namespace HRMS_Main.PageHandlers
{
    public sealed class AddDesignationService : IAddDesignationService
    {
        internal static bool Change(int id, string name, int departmentId)
        {
            const string delete = @"DELETE FROM dbo.Designations WHERE DesignationId = @id
                AND NOT EXISTS (SELECT 1 FROM dbo.[User] WHERE DesignationtId = @id)";
            const string update = @"UPDATE dbo.Designations SET Name = @name, DepartmentId = @department
                WHERE DesignationId = @id
                AND EXISTS (SELECT 1 FROM dbo.Departments WHERE DepartmentId = @department AND Status = 'Active')
                AND (DepartmentId = @department OR NOT EXISTS (SELECT 1 FROM dbo.[User] WHERE DesignationtId = @id))
                AND NOT EXISTS (SELECT 1 FROM dbo.Designations WITH (UPDLOCK, HOLDLOCK)
                    WHERE DesignationId <> @id AND Name = @name AND DepartmentId = @department)";
            return EmployeeData.Change(name == null ? delete : update, id, name, departmentId);
        }

        public List<DepartmentModel> FetchActiveDepartments() => EmployeeData.Query(
            "SELECT DepartmentId, Name FROM dbo.Departments WHERE Status = 'Active' ORDER BY Name", row => new DepartmentModel
            {
                DepartmentId = row.GetInt32(0),
                Name = Convert.ToString(row[1])
            });

        public List<AddDesignationModel> FetchDesignations() => EmployeeData.Query(@"
            SELECT j.Name, d.Name AS Department, j.Status, j.DesignationId, j.DepartmentId
            FROM dbo.Designations j JOIN dbo.Departments d ON d.DepartmentId = j.DepartmentId
            ORDER BY d.Name, j.Name", row => new AddDesignationModel
            {
                DesignationId = row.GetInt32(3),
                DepartmentId = row.GetInt32(4),
                Name = Convert.ToString(row[0]),
                Department = Convert.ToString(row[1]),
                Status = Convert.ToString(row[2])
            });

        public bool AddDesignation(AddDesignationModel designation) => EmployeeData.Insert(@"
            INSERT dbo.Designations (DepartmentId, Name, NoOfEmployee, Status, CreatedAt, CreatedBy)
            SELECT @id, @name, 0, 'Active', SYSDATETIME(), @createdBy
            WHERE EXISTS (SELECT 1 FROM dbo.Departments WHERE DepartmentId = @id AND Status = 'Active')
              AND NOT EXISTS (SELECT 1 FROM dbo.Designations WITH (UPDLOCK, HOLDLOCK)
                              WHERE DepartmentId = @id AND Name = @name)", designation.Name, designation.CreatedBy, designation.DepartmentId);
    }
}
