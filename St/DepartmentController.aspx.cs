using System;
using System.Web.UI.WebControls;

namespace HRMS_Main.PageHandlers
{
    public abstract class EmployeeAdministrationPage : DashboardPage
    {
        protected override string RequiredRole => "Admin";

        protected Label Result;
        protected TextBox NameInput;
        protected Repeater Rows;
        protected Button SaveButton, CancelEdit;
        protected abstract string EntityName { get; }
        protected abstract void BindRows();
        protected abstract bool LoadEntry(int id);
        protected abstract bool Change(int id, string name, int departmentId);

        protected void Rows_Command(object sender, RepeaterCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int id)) return;
            if (e.CommandName == "Delete")
            {
                ApplyChange(id, null, 0);
                return;
            }
            if (e.CommandName != "Edit") return;
            if (!LoadEntry(id))
            {
                ShowResult("This record no longer exists.", false);
                BindRows();
                return;
            }
            ViewState["EditingId"] = id;
            Result.Visible = false;
            CancelEdit.Visible = true;
            SaveButton.Text = "Update " + EntityName;
            NameInput.Focus();
        }

        protected void Cancel_Click(object sender, EventArgs e)
        {
            ViewState.Remove("EditingId");
            NameInput.Text = "";
            CancelEdit.Visible = false;
            SaveButton.Text = "Add " + EntityName;
            Result.Visible = false;
        }

        protected bool SaveEdit(int departmentId = 0)
        {
            if (!(ViewState["EditingId"] is int id)) return false;
            if (EnteredName.Length == 0 || EnteredName.Length > 150)
                ShowResult("Enter a name of up to 150 characters.", false);
            else
                ApplyChange(id, EnteredName, departmentId);
            return true;
        }

        private void ApplyChange(int id, string name, int departmentId)
        {
            bool saved;
            try
            {
                saved = Change(id, name, departmentId);
            }
            catch (System.Data.SqlClient.SqlException ex) when (ex.Number == 547 || ex.Number == 2601 || ex.Number == 2627)
            {
                saved = false;
            }
            if (saved) Cancel_Click(this, EventArgs.Empty);
            string message = saved ? EntityName + (name == null ? " deleted." : " updated.") :
                name == null ? "Cannot delete a protected, missing or in-use record." :
                "Cannot update this record. Check for duplicate names, protected roles or department restrictions.";
            ShowResult(message, saved);
            BindRows();
        }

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
            if (!IsPostBack) BindRows();
        }

        protected new void AddDepartment_Click(object sender, EventArgs e)
        {
            if (SaveEdit()) return;

            var department = new DepartmentModel
            {
                Name = EnteredName
            };
            string message = service.AddDepartment(ContentAccount, department, out bool saved);
            ShowResult(message, saved);
            BindRows();
        }

        protected override string EntityName => "Department";
        protected override bool Change(int id, string name, int departmentId) =>
            DepartmentService.Change(id, name, departmentId);

        protected override bool LoadEntry(int id)
        {
            var row = service.FetchDepartments(ContentAccount).Find(item => item.DepartmentId == id);
            if (row == null) return false;
            NameInput.Text = row.Name;
            return true;
        }

        protected override void BindRows()
        {
            Rows.DataSource = service.FetchDepartments(ContentAccount);
            Rows.DataBind();
        }
    }
}
