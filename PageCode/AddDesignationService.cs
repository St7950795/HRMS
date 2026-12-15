using System;
using System.Collections.Generic;
using HRMS_Main.Interfaces;
using HRMS_Main.Models;

namespace HRMS_Main.Services
{
    public sealed class AddDesignationService : IAddDesignationService
    {
        public List<DepartmentModel> FetchActiveDepartments() => EmployeeData.Query(
            "SELECT DepartmentId, Name FROM dbo.Departments WHERE Status = 'Active' ORDER BY Name", row => new DepartmentModel
            {
                DepartmentId = row.GetInt32(0),
                Name = Convert.ToString(row[1])
            });

        public List<AddDesignationModel> FetchDesignations() => EmployeeData.Query(@"
            SELECT j.Name, d.Name AS Department, j.Status
            FROM dbo.Designations j JOIN dbo.Departments d ON d.DepartmentId = j.DepartmentId
            ORDER BY d.Name, j.Name", row => new AddDesignationModel
            {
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
