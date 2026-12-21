using System;
using System.Web.UI.WebControls;

namespace HRMS_Main.PageHandlers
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
            BindRows();
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(Department.SelectedValue, out int departmentId) ||
                EnteredName.Length == 0 || EnteredName.Length > 150)
            {
                ShowResult("Select a department and enter a designation name of up to 150 characters.", false);
                return;
            }

            if (SaveEdit(departmentId)) return;

            var designation = new AddDesignationModel
            {
                DepartmentId = departmentId,
                Name = EnteredName,
                CreatedBy = SignedInProfile.Email
            };
            bool saved = service.AddDesignation(designation);
            ShowResult(saved ? "Designation added successfully." :
                "The designation already exists in this department, or the department is inactive.", saved);
            BindRows();
        }

        protected override string EntityName => "Designation";
        protected override bool Change(int id, string name, int departmentId) =>
            AddDesignationService.Change(id, name, departmentId);

        protected override bool LoadEntry(int id)
        {
            var row = service.FetchDesignations().Find(item => item.DesignationId == id);
            if (row == null) return false;
            Department.SelectedIndex = Department.Items.IndexOf(Department.Items.FindByValue(row.DepartmentId.ToString()));
            NameInput.Text = row.Name;
            return true;
        }

        protected override void BindRows()
        {
            Rows.DataSource = service.FetchDesignations();
            Rows.DataBind();
        }
    }
}
