using System;
using System.Web.UI.WebControls;
using HRMS_Main.Services;

namespace HRMS_Main.Controllers
{
    public abstract class EmployeeAdministrationPage : DashboardPage
    {
        protected override string RequiredRole => "Admin";
        internal readonly EmployeeAdministrationService Administration = new EmployeeAdministrationService();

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

    public class AddRolePage : EmployeeAdministrationPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindRoles();
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            if (EnteredName.Length == 0 || EnteredName.Length > 150)
            {
                ShowResult("Enter a role name of up to 150 characters.", false);
                return;
            }

            bool saved = Administration.AddRole(EnteredName, SignedInProfile.Email);
            ShowResult(saved ? "Role added successfully." : "That role already exists.", saved);
            BindRoles();
        }

        private void BindRoles()
        {
            Rows.DataSource = Administration.Roles();
            Rows.DataBind();
        }
    }

    public class AddDesignationPage : EmployeeAdministrationPage
    {
        protected DropDownList Department;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            Department.DataSource = Administration.Departments();
            Department.DataBind();
            Department.Items.Insert(0, new ListItem("Select department", ""));
            BindDesignations();
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(Department.SelectedValue, out int departmentId) ||
                EnteredName.Length == 0 || EnteredName.Length > 150)
            {
                ShowResult("Select a department and enter a designation name of up to 150 characters.", false);
                return;
            }

            bool saved = Administration.AddDesignation(departmentId, EnteredName, SignedInProfile.Email);
            ShowResult(saved ? "Designation added successfully." :
                "The designation already exists in this department, or the department is inactive.", saved);
            BindDesignations();
        }

        private void BindDesignations()
        {
            Rows.DataSource = Administration.Designations();
            Rows.DataBind();
        }
    }

    public class EmployeeDetailsPage : DashboardPage
    {
        protected override string RequiredRole => "Admin";
        private readonly EmployeeAdministrationService administration = new EmployeeAdministrationService();
        protected DropDownList Employee;
        protected Repeater Details;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            Employee.DataSource = administration.Employees();
            Employee.DataBind();
            Employee.Items.Insert(0, new ListItem("Select employee", ""));
        }

        protected void Employee_Changed(object sender, EventArgs e)
        {
            Details.DataSource = int.TryParse(Employee.SelectedValue, out int id) ? administration.Employee(id) : null;
            Details.DataBind();
        }
    }
}
