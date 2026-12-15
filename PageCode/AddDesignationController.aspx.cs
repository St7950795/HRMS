using System;
using System.Web.UI.WebControls;
using HRMS_Main.Services;
using HRMS_Main.Interfaces;
using HRMS_Main.Models;

namespace HRMS_Main.Controllers
{
    public partial class AddDesignationController : EmployeeAdministrationPage
    {
        private readonly IAddDesignationService service = new AddDesignationService();
        protected DropDownList Department;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            Department.DataSource = service.FetchActiveDepartments();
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

            var designation = new AddDesignationModel
            {
                DepartmentId = departmentId,
                Name = EnteredName,
                CreatedBy = SignedInProfile.Email
            };
            bool saved = service.AddDesignation(designation);
            ShowResult(saved ? "Designation added successfully." :
                "The designation already exists in this department, or the department is inactive.", saved);
            BindDesignations();
        }

        private void BindDesignations()
        {
            Rows.DataSource = service.FetchDesignations();
            Rows.DataBind();
        }
    }
}
