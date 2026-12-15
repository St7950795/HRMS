using HRMS_Main.Models;

namespace HRMS_Main.Interfaces
{
    public interface IEmployeeDashboardService : IDashboardService
    {
        EmployeeDashboardModel FetchDashboard(Account account, int year);
    }
}
