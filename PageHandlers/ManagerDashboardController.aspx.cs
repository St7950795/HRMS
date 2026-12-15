using System;

namespace HRMS_Main.PageHandlers
{
    public partial class ManagerDashboardController : DashboardPage
    {
        private readonly IManagerDashboardService service = new ManagerDashboardService();
        protected new ManagerDashboardModel Dashboard => (ManagerDashboardModel)base.Dashboard;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            LoadDashboard(service, service.FetchDashboard);
        }
    }
}
