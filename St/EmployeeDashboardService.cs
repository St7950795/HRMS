using HRMS_Main.Models;
using Database = HRMS_Main.Services.Database;

namespace HRMS_Main.PageHandlers
{
    public sealed class EmployeeDashboardService : DashboardService, IEmployeeDashboardService
    {
        public EmployeeDashboardModel FetchDashboard(Account account, int year)
        {
            using (var connection = Database.Open())
            {
                var dashboard = new EmployeeDashboardModel { Account = account, Year = year };
                dashboard.Colleagues = LoadDashboard(connection, dashboard);
                return dashboard;
            }
        }
    }
}
