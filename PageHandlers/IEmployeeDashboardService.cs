using HRMS_Main.Models;

namespace HRMS_Main.PageHandlers
{
    public interface IEmployeeDashboardService : IDashboardService
    {
        EmployeeDashboardModel FetchDashboard(Account account, int year);
    }
}
