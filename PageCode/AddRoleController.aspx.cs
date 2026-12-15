using System;
using HRMS_Main.Services;
using HRMS_Main.Interfaces;
using HRMS_Main.Models;

namespace HRMS_Main.Controllers
{
    public partial class AddRoleController : EmployeeAdministrationPage
    {
        private readonly IAddRoleService service = new AddRoleService();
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

            var role = new AddRoleModel
            {
                RoleName = EnteredName,
                CreatedBy = SignedInProfile.Email
            };
            bool saved = service.AddRole(role);
            ShowResult(saved ? "Role added successfully." : "That role already exists.", saved);
            BindRoles();
        }

        private void BindRoles()
        {
            Rows.DataSource = service.FetchRoles();
            Rows.DataBind();
        }
    }
}
