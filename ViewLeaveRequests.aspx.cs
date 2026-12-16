using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.Model;
using HRMS_Main.Service;
using HRMS_Main.IService;

namespace HRMS_Main.Controller
{
    public partial class ViewLeaveRequests : HRMS_Main.Controllers.DashboardPage
    {
        IManagerLeaveService leaveService = new ManagerLeaveService();

        protected override string RequiredRole => "Manager";

        private int ManagerId => SignedInProfile?.Id ?? 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindLeaveTypes();
                BindLeaveRequests();
            }
        }

        // Show message on page
        private void ShowMessage(string message)
        {
            lblMessage.Text = message;
            pnlMessage.Visible = !string.IsNullOrWhiteSpace(message);
        }

        // Bind Leave Type Dropdown
        private void BindLeaveTypes()
        {
            ddlLeaveType.DataSource = leaveService.GetLeaveTypes();

            ddlLeaveType.DataTextField = "LeaveType";
            ddlLeaveType.DataValueField = "LeaveTypeId";

            ddlLeaveType.DataBind();

            ddlLeaveType.Items.Insert(
                0, new ListItem("All Leave Types", "0"));
        }

        // Fetch Manager Leave Requests
        private void BindLeaveRequests()
        {
            if (ManagerId <= 0)
            {
                rptLeaveRequests.DataSource = null;
                rptLeaveRequests.DataBind();

                ShowMessage("Manager session not found. Please login again.");
                return;
            }

            int? leaveTypeId = null;

            if (ddlLeaveType.SelectedValue != "0")
            {
                leaveTypeId = Convert.ToInt32(
                    ddlLeaveType.SelectedValue);
            }

            List<ManagerLeaveModel> list =
                leaveService.GetManagerLeaveRequests(
                    ManagerId,
                    leaveTypeId,
                    "",
                    "DESC"
                );

            rptLeaveRequests.DataSource = list;
            rptLeaveRequests.DataBind();

            if (list.Count == 0)
            {
                ShowMessage("No leave requests found.");
            }
            else
            {
                ShowMessage("");
            }
        }

        // Leave Type Filter
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            BindLeaveRequests();
        }

        // Search
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindLeaveRequests();
        }

        // Repeater Approve / Reject
        protected void rptLeaveRequests_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ApproveLeave" ||
                e.CommandName == "RejectLeave")
            {
                if (ManagerId <= 0)
                {
                    ShowMessage("Manager session not found. Please login again.");
                    return;
                }

                int leaveRequestId =
                    Convert.ToInt32(e.CommandArgument);

                string message;

                if (e.CommandName == "ApproveLeave")
                {
                    message = leaveService.ApproveLeaveRequest(
                        leaveRequestId, ManagerId);
                }
                else
                {
                    message = leaveService.RejectLeaveRequest(
                        leaveRequestId, ManagerId);
                }

                // Refresh list first, then show action message
                BindLeaveRequests();
                ShowMessage(message);
            }
        }

        // Status Badge
        protected void rptLeaveRequests_ItemDataBound(
            object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Label lblStatus =
                    (Label)e.Item.FindControl("lblStatus");

                LinkButton btnApprove =
                    (LinkButton)e.Item.FindControl("btnApprove");

                LinkButton btnReject =
                    (LinkButton)e.Item.FindControl("btnReject");

                string status = lblStatus.Text.Trim().ToLower();

                lblStatus.CssClass = "leave-status " + (status == "approved" || status == "rejected" ? status : "pending");
                btnApprove.Visible = btnReject.Visible = status == "pending";
            }
        }
    }
}