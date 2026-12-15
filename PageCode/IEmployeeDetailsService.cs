using System.Collections.Generic;
using HRMS_Main.Models;

namespace HRMS_Main.Interfaces
{
    public interface IEmployeeDetailsService
    {
        List<EmployeeDetailsModel> FetchEmployees();
        List<EmployeeDetailsModel> FetchEmployeeDetails(int id);
    }
}
