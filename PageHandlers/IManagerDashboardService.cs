using HRMS_Main.Models;

namespace HRMS_Main.PageHandlers
{
    public interface IManagerDashboardService : IDashboardService
    {
        ManagerDashboardModel FetchDashboard(Account account, int year);
    }
}
