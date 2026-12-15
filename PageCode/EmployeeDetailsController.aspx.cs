using System;
using System.Web.UI.WebControls;
using HRMS_Main.Services;
using HRMS_Main.Interfaces;

namespace HRMS_Main.Controllers
{
    public partial class EmployeeDetailsController : DashboardPage
    {
        private readonly IEmployeeDetailsService service = new EmployeeDetailsService();
        protected override string RequiredRole => "Admin";
        protected DropDownList Employee;
        protected Repeater Details;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            Employee.DataSource = service.FetchEmployees();
            Employee.DataBind();
            Employee.Items.Insert(0, new ListItem("Select employee", ""));
        }

        protected void Employee_Changed(object sender, EventArgs e)
        {
            Details.DataSource = int.TryParse(Employee.SelectedValue, out int id) ? service.FetchEmployeeDetails(id) : null;
            Details.DataBind();
        }
    }
}
