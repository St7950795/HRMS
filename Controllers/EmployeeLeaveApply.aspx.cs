using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

using HRMS_Main.Model;
using HRMS_Main.Service;
using HRMS_Main.IService;

namespace HRMS_Main.Controller
{
    public partial class EmployeeLeaveApply : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Employee";

        private readonly IEmployeeLeaveService leaveService = new EmployeeLeaveService();

        private int EmployeeUserId => SignedInProfile != null ? SignedInProfile.Id : 0;

        // Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                BindLeaveSummary();
                BindLeaveRequests();
                BindLeaveTypes();
            }
        }

        // 1. Bind Top Summary Cards (Paid Leave / Sick Leave)
        private void BindLeaveSummary()
        {
            List<EmployeeLeaveSummaryModel> list = leaveService.GetLeaveSummary(EmployeeUserId);
            rptLeaveSummary.DataSource = list;
            rptLeaveSummary.DataBind();
        }

        // 2. Bind Leave Requests Table Repeater (For DataTable)
        private void BindLeaveRequests()
        {
            List<EmployeeLeaveModel> list = leaveService.GetLeaveRequests(EmployeeUserId);
            rptLeaveRequests.DataSource = list;
            rptLeaveRequests.DataBind();
        }

        // 3. Bind Eligible Leave Types Dropdown Inside Modal
        private void BindLeaveTypes()
        {
            List<EmployeeLeaveTypeModel> list = leaveService.GetLeaveTypes(EmployeeUserId);
            ddlLeaveType.DataSource = list;
            ddlLeaveType.DataTextField = "LeaveType";
            ddlLeaveType.DataValueField = "LeaveTypeId";
            ddlLeaveType.DataBind();

            ddlLeaveType.Items.Insert(0, new ListItem("Select Leave Type", ""));
        }

        // 4. Apply Leave Submit Button Inside Bootstrap Modal
        protected void btnApply_Click(object sender, EventArgs e)
        {
            pnlPageAlert.Visible = false;
            pnlModalAlert.Visible = false;

            try
            {
                // Validate Leave Type
                int leaveTypeId;
                if (!int.TryParse(ddlLeaveType.SelectedValue, out leaveTypeId))
                {
                    ShowModalError("Please Select Leave Type");
                    return;
                }

                // Validate Start Date
                DateTime startDate;
                if (!DateTime.TryParseExact(
                    txtStartDate.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out startDate))
                {
                    ShowModalError("Please Select Start Date");
                    return;
                }

                // Validate End Date
                DateTime endDate;
                if (!DateTime.TryParseExact(
                    txtEndDate.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out endDate))
                {
                    ShowModalError("Please Select End Date");
                    return;
                }

                // Validate Date Range
                if (startDate.Date > endDate.Date)
                {
                    ShowModalError("End Date Cannot Be Before Start Date");
                    return;
                }

                // Validate Reason
                string reason = txtReason.Text.Trim();
                if (string.IsNullOrWhiteSpace(reason))
                {
                    ShowModalError("Please Enter Reason");
                    return;
                }

                // Prepare Model
                EmployeeApplyLeaveModel model = new EmployeeApplyLeaveModel
                {
                    UserId = EmployeeUserId,
                    LeaveTypeId = leaveTypeId,
                    StartDate = startDate.Date,
                    EndDate = endDate.Date,
                    Reason = reason
                };

                // Call Backend Service
                string message = leaveService.ApplyLeave(model);

                if (message == "Leave Applied Successfully")
                {
                    // Reset Modal Inputs
                    ddlLeaveType.SelectedIndex = 0;
                    txtStartDate.Text = string.Empty;
                    txtEndDate.Text = string.Empty;
                    txtReason.Text = string.Empty;

                    // Refresh Summary Cards, DataTable & Dropdown
                    BindLeaveSummary();
                    BindLeaveRequests();
                    BindLeaveTypes();

                    // Show Success Banner on Page
                    pnlPageAlert.Visible = true;
                    lblPageMessage.Text = message;
                }
                else
                {
                    ShowModalError(message);
                }
            }
            catch (Exception ex)
            {
                ShowModalError("Something Went Wrong: " + ex.Message);
            }
        }

        // 5. Show Error Inside Modal and Keep Modal Open
        private void ShowModalError(string message)
        {
            pnlModalAlert.Visible = true;
            lblModalMessage.Text = message;

            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "ReopenApplyLeaveModal",
                "openApplyLeaveModal();",
                true
            );
        }

        // 6. Status Pill Badge CSS Helper for Repeater
        protected string GetStatusClass(object status)
        {
            string value = Convert.ToString(status).Trim().ToLower();

            if (value == "approved")
            {
                return "leave-status-badge status-approved";
            }
            else if (value == "rejected")
            {
                return "leave-status-badge status-rejected";
            }
            else if (value == "pending")
            {
                return "leave-status-badge status-pending";
            }

            return "leave-status-badge status-default";
        }
    }
}