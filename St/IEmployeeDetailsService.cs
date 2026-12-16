using System.Collections.Generic;

namespace HRMS_Main.PageHandlers
{
    public interface IEmployeeDetailsService
    {
        List<EmployeeDetailsModel> FetchEmployees();
        List<EmployeeDetailsModel> FetchEmployeeDetails(int id);
    }
}
