using System;
using HRMS_Main.Interfaces;
using HRMS_Main.Models;
using HRMS_Main.Services;

namespace HRMS_Main.Controllers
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
