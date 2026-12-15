using HRMS_Main.Models;

namespace HRMS_Main.Interfaces
{
    public interface IManagerDashboardService : IDashboardService
    {
        ManagerDashboardModel FetchDashboard(Account account, int year);
    }
}
