using HRMS_Main.Models;
using Database = HRMS_Main.Services.Database;

namespace HRMS_Main.PageHandlers
{
    public sealed class ManagerDashboardService : DashboardService, IManagerDashboardService
    {
        public ManagerDashboardModel FetchDashboard(Account account, int year)
        {
            using (var connection = Database.Open())
            {
                var dashboard = new ManagerDashboardModel { Account = account, Year = year };
                dashboard.Team = LoadDashboard(connection, dashboard);
                return dashboard;
            }
        }
    }
}
