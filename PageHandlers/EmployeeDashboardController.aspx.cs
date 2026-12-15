using System;

namespace HRMS_Main.PageHandlers
{
    public partial class EmployeeDashboardController : DashboardPage
    {
        private readonly IEmployeeDashboardService service = new EmployeeDashboardService();
        protected new EmployeeDashboardModel Dashboard => (EmployeeDashboardModel)base.Dashboard;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            LoadDashboard(service, service.FetchDashboard);
        }
    }
}
