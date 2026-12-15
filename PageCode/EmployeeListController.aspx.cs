using System;
using System.Web.UI.WebControls;
using HRMS_Main.Services;
using HRMS_Main.Interfaces;

namespace HRMS_Main.Controllers
{
    public partial class EmployeeListController : DashboardPage
    {
        private readonly IEmployeeListService service = new EmployeeListService();
        protected override string RequiredRole => "Admin";
        protected Repeater People;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            People.DataSource = service.FetchEmployeeList(ContentAccount);
            People.DataBind();
        }
    }
}
