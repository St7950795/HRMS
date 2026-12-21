using System;

namespace HRMS_Main.PageHandlers
{
    public partial class AddRoleController : EmployeeAdministrationPage
    {
        private readonly IAddRoleService service = new AddRoleService();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindRows();
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            if (EnteredName.Length == 0 || EnteredName.Length > 150)
            {
                ShowResult("Enter a role name of up to 150 characters.", false);
                return;
            }

            if (SaveEdit()) return;

            var role = new AddRoleModel
            {
                RoleName = EnteredName,
                CreatedBy = SignedInProfile.Email
            };
            bool saved = service.AddRole(role);
            ShowResult(saved ? "Role added successfully." : "That role already exists.", saved);
            BindRows();
        }

        protected override string EntityName => "Role";
        protected override bool Change(int id, string name, int departmentId) =>
            AddRoleService.Change(id, name, departmentId);

        protected override bool LoadEntry(int id)
        {
            var row = service.FetchRoles().Find(item => item.RoleId == id);
            if (row == null) return false;
            NameInput.Text = row.RoleName;
            return true;
        }

        protected override void BindRows()
        {
            Rows.DataSource = service.FetchRoles();
            Rows.DataBind();
        }
    }
}
