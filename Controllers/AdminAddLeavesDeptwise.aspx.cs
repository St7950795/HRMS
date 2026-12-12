using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Service;

namespace HRMS_Main.Controller
{
    public partial class AdminAddLeavesDeptwise : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        IAdminAllocateLeaveService allocateLeaveService = new AdminAllocateLeaveService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                BindDepartments();
                BindLeaveTypes();
            }
        }

        private void HideMessages()
        {
            lblSuccess.Visible = false;
            lblError.Visible = false;
            lblSuccess.Text = string.Empty;
            lblError.Text = string.Empty;
        }

        private void ShowSuccess(string message)
        {
            lblError.Visible = false;
            lblSuccess.Text = message;
            lblSuccess.Visible = true;
        }

        private void ShowError(string message)
        {
            lblSuccess.Visible = false;
            lblError.Text = message;
            lblError.Visible = true;
        }

        private void BindDepartments()
        {
            DepartmentId.DataSource = allocateLeaveService.GetDepartments();
            DepartmentId.DataTextField = "Name";
            DepartmentId.DataValueField = "DepartmentId";
            DepartmentId.DataBind();

            DepartmentId.Items.Insert(0, new ListItem("Select Department", ""));
        }

        private void BindLeaveTypes()
        {
            LeaveTypeId.DataSource = allocateLeaveService.GetLeaveTypes();
            LeaveTypeId.DataTextField = "LeaveType";
            LeaveTypeId.DataValueField = "LeaveTypeId";
            LeaveTypeId.DataBind();

            LeaveTypeId.Items.Insert(0, new ListItem("Select Leave Type", ""));
        }

        protected void btnAllocateLeave_Click(object sender, EventArgs e)
        {
            HideMessages();

            if (string.IsNullOrWhiteSpace(DepartmentId.SelectedValue))
            {
                ShowError("Please select a Department.");
                return;
            }

            if (string.IsNullOrWhiteSpace(LeaveTypeId.SelectedValue))
            {
                ShowError("Please select a Leave Type.");
                return;
            }

            int count;
            if (!int.TryParse(LeavesCount.Text.Trim(), out count) || count <= 0)
            {
                ShowError("Please enter a valid Number of Leaves greater than zero.");
                return;
            }

            AdminAllocateLeaveModel model = new AdminAllocateLeaveModel();
            model.DepartmentId = Convert.ToInt32(DepartmentId.SelectedValue);
            model.LeaveTypeId = Convert.ToInt32(LeaveTypeId.SelectedValue);
            model.LeavesCount = count;

            string resultMessage = allocateLeaveService.AllocateDepartmentLeave(model);

            if (resultMessage.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                ShowSuccess(resultMessage);
                DepartmentId.SelectedIndex = 0;
                LeaveTypeId.SelectedIndex = 0;
                LeavesCount.Text = string.Empty;
            }
            else
            {
                ShowError(resultMessage);
            }
        }
    }
}