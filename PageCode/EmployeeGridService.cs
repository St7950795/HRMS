using System;
using System.Collections.Generic;
using HRMS_Main.Interfaces;
using HRMS_Main.Models;

namespace HRMS_Main.Services
{
    public sealed class EmployeeGridService : IEmployeeGridService
    {
        public List<EmployeeGridModel> FetchEmployeeGrid(Account account)
        {
            return DashboardService.FetchDirectory(account, row => new EmployeeGridModel
            {
                Id = row.GetInt32(0),
                Name = Convert.ToString(row[1]),
                Email = Convert.ToString(row[2]),
                Department = Convert.ToString(row[4]),
                Designation = Convert.ToString(row[5])
            });
        }
    }
}
