using System;
using System.Collections.Generic;
using HRMS_Main.Interfaces;
using HRMS_Main.Models;

namespace HRMS_Main.Services
{
    public sealed class EmployeeDetailsService : IEmployeeDetailsService
    {
        public List<EmployeeDetailsModel> FetchEmployees() => EmployeeData.Query(@"
            SELECT UserId, CONCAT(FirstName, ' ', LastName, ' (', Email, ')') AS DisplayName
            FROM dbo.[User] ORDER BY FirstName, LastName, UserId", row => new EmployeeDetailsModel
            {
                UserId = row.GetInt32(0),
                DisplayName = Convert.ToString(row[1])
            });

        public List<EmployeeDetailsModel> FetchEmployeeDetails(int id) => EmployeeData.Query(@"
            SELECT u.UserId, CONCAT(u.FirstName, ' ', u.LastName) AS FullName,
                   u.Email, u.PhoneNumber, u.Status, u.DateOfJoining, u.ReportingManager,
                   r.RoleName, d.Name AS Department, j.Name AS Designation
            FROM dbo.[User] u
            LEFT JOIN dbo.[Role] r ON r.RoleId = u.RoleId
            LEFT JOIN dbo.Departments d ON d.DepartmentId = u.DepartmentId
            LEFT JOIN dbo.Designations j ON j.DesignationId = u.DesignationtId
            WHERE u.UserId = @id", row => new EmployeeDetailsModel
            {
                UserId = row.GetInt32(0),
                FullName = Convert.ToString(row[1]),
                Email = Convert.ToString(row[2]),
                PhoneNumber = Convert.ToString(row[3]),
                Status = Convert.ToString(row[4]),
                DateOfJoining = row.IsDBNull(5) ? (DateTime?)null : row.GetDateTime(5),
                ReportingManager = Convert.ToString(row[6]),
                RoleName = Convert.ToString(row[7]),
                Department = Convert.ToString(row[8]),
                Designation = Convert.ToString(row[9])
            }, id);
    }
}
