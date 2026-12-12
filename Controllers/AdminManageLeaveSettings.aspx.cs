using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Service;

namespace HRMS_Main.Controller
{
    public partial class AdminManageLeaveSettings : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        IAdminLeaveSettingService leaveSettingService = new AdminLeaveSettingService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                BindLeaveSettings();
                BindDepartments();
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

        private void BindLeaveSettings()
        {
            List<AdminLeaveSettingModel> list = leaveSettingService.GetLeaveSettings();
            rptLeaveSettings.DataSource = list;
            rptLeaveSettings.DataBind();
        }

        private void BindDepartments()
        {
            ddlPolicyDepartment.DataSource = leaveSettingService.GetDepartments();
            ddlPolicyDepartment.DataTextField = "Name";
            ddlPolicyDepartment.DataValueField = "DepartmentId";
            ddlPolicyDepartment.DataBind();

            ddlPolicyDepartment.Items.Insert(0, new ListItem("Select Department", ""));
        }

        // Toggle Switch ON / OFF
        protected void rptLeaveSettings_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ToggleStatus")
            {
                HideMessages();

                int leaveTypeId = Convert.ToInt32(e.CommandArgument);
                string msg = leaveSettingService.ToggleLeaveTypeStatus(leaveTypeId);

                BindLeaveSettings();
                ShowSuccess(msg);
            }
        }

        // Save Settings Modal (Rename / Status)
        protected void btnSaveSettings_Click(object sender, EventArgs e)
        {
            HideMessages();

            int leaveTypeId;
            if (!int.TryParse(hfEditLeaveTypeId.Value, out leaveTypeId) || leaveTypeId <= 0)
            {
                ShowError("Invalid Leave Type selected.");
                return;
            }

            string leaveTypeName = txtEditLeaveType.Text.Trim();
            if (string.IsNullOrWhiteSpace(leaveTypeName))
            {
                ShowError("Please enter Leave Type name.");
                return;
            }

            string status = ddlEditStatus.SelectedValue;
            string msg = leaveSettingService.UpdateLeaveType(leaveTypeId, leaveTypeName, status);

            BindLeaveSettings();

            if (msg.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                ShowSuccess(msg);
            }
            else
            {
                ShowError(msg);
            }
        }

        // Save Custom Policy Modal (Department-wise Leave Allocation)
        protected void btnSaveCustomPolicy_Click(object sender, EventArgs e)
        {
            HideMessages();

            int leaveTypeId;
            if (!int.TryParse(hfPolicyLeaveTypeId.Value, out leaveTypeId) || leaveTypeId <= 0)
            {
                ShowError("Invalid Leave Type selected.");
                return;
            }

            if (string.IsNullOrWhiteSpace(ddlPolicyDepartment.SelectedValue))
            {
                ShowError("Please select a Department.");
                return;
            }

            int leavesCount;
            if (!int.TryParse(txtPolicyLeavesCount.Text.Trim(), out leavesCount) || leavesCount <= 0)
            {
                ShowError("Please enter Number of Days greater than zero.");
                return;
            }

            int departmentId = Convert.ToInt32(ddlPolicyDepartment.SelectedValue);
            string msg = leaveSettingService.SaveCustomPolicy(departmentId, leaveTypeId, leavesCount);

            BindLeaveSettings();

            if (msg.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                ShowSuccess(msg);
                ddlPolicyDepartment.SelectedIndex = 0;
                txtPolicyLeavesCount.Text = string.Empty;
            }
            else
            {
                ShowError(msg);
            }
        }
    }
}