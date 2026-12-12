using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.Model;
using HRMS_Main.Service;
using HRMS_Main.IService;

namespace HRMS_Main.Controller
{
    public partial class ViewLeaveRequests : System.Web.UI.Page
    {
        IManagerLeaveService leaveService = new ManagerLeaveService();

        private string ManagerName
        {
            get
            {
                if (Session["ManagerName"] == null)
                {
                    Session["ManagerName"] = "Krish";
                }

                return Session["ManagerName"].ToString().Trim();
            }
        }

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
            if (string.IsNullOrWhiteSpace(ManagerName))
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
                    ManagerName,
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
                if (string.IsNullOrWhiteSpace(ManagerName))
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
                        leaveRequestId, ManagerName);
                }
                else
                {
                    message = leaveService.RejectLeaveRequest(
                        leaveRequestId, ManagerName);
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

                if (status == "approved")
                {
                    lblStatus.CssClass = "leave-status approved";
                    btnApprove.Visible = true;
                    btnReject.Visible = true;
                }
                else if (status == "rejected")
                {
                    lblStatus.CssClass = "leave-status rejected";
                    btnApprove.Visible = true;
                    btnReject.Visible = true;
                }
                else
                {
                    lblStatus.CssClass = "leave-status pending";
                    btnApprove.Visible = true;
                    btnReject.Visible = true;
                }
            }
        }
    }
}