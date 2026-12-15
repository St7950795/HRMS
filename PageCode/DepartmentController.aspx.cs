using System;
using System.Web.UI.WebControls;
using HRMS_Main.Services;
using HRMS_Main.Interfaces;
using HRMS_Main.Models;

namespace HRMS_Main.Controllers
{
    public abstract class EmployeeAdministrationPage : DashboardPage
    {
        protected override string RequiredRole => "Admin";

        protected Label Result;
        protected TextBox NameInput;
        protected Repeater Rows;

        protected string EnteredName => NameInput.Text.Trim();

        protected void ShowResult(string message, bool saved)
        {
            Result.Text = message;
            Result.CssClass = saved ? "alert alert-success d-block" : "alert alert-warning d-block";
            Result.Visible = true;
            if (saved) NameInput.Text = string.Empty;
        }
    }

    public partial class DepartmentController : EmployeeAdministrationPage
    {
        private readonly IDepartmentService service = new DepartmentService();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindDepartments();
        }

        protected void AddDepartment_Click(object sender, EventArgs e)
        {
            var department = new DepartmentModel
            {
                Name = EnteredName
            };
            string message = service.AddDepartment(ContentAccount, department, out bool saved);
            ShowResult(message, saved);
            BindDepartments();
        }

        private void BindDepartments()
        {
            Rows.DataSource = service.FetchDepartments(ContentAccount);
            Rows.DataBind();
        }
    }
}
