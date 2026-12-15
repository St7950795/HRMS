using System;
using HRMS_Main.Interfaces;
using HRMS_Main.Models;
using HRMS_Main.Services;

namespace HRMS_Main.Controllers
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
