using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Service;

namespace HRMS_Main.Controller
{
    public partial class LeaveAllocation : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Manager";

        private IManagerLeaveService leaveService =
            new ManagerLeaveService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                BindDepartmentLeaveDetails();
            }
        }

        // SHOW MESSAGE
        private void ShowMessage(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message ?? "");

            pnlMessage.Visible =
                !string.IsNullOrWhiteSpace(message);
        }

        // BIND DEPARTMENT LEAVE DETAILS
        private void BindDepartmentLeaveDetails()
        {
            if (!SignedInDepartmentId.HasValue || SignedInDepartmentId.Value <= 0)
            {
                ShowMessage("Your account is missing a department.");
                return;
            }

            try
            {
                List<ManagerLeaveModel> list =
                    leaveService.GetDepartmentLeaveDetails(
                        SignedInDepartmentId.Value, "");

                rptDepartmentLeave.DataSource = list;
                rptDepartmentLeave.DataBind();

                if (list == null || list.Count == 0)
                {
                    ShowMessage(
                        "No department leave details found.");
                }
                else
                {
                    ShowMessage("");
                }
            }
            catch (Exception ex)
            {
                rptDepartmentLeave.DataSource = null;
                rptDepartmentLeave.DataBind();

                ShowMessage(
                    "Unable to load department leave details: "
                    + ex.Message);
            }
        }

        // UPDATE DEPARTMENT LEAVE
        protected void btnUpdateLeave_Click(object sender, EventArgs e)
        {
            try
            {
                int departmentLeavesId;
                int leavesCount;

                if (!int.TryParse(hfEditDepartmentLeavesId.Value, out departmentLeavesId) || departmentLeavesId <= 0)
                {
                    ShowMessage("Invalid department leave ID.");
                    return;
                }

                if (!int.TryParse(txtEditLeavesCount.Text.Trim(), out leavesCount) || leavesCount < 0)
                {
                    ShowMessage("Please enter a valid number of leaves.");
                    return;
                }

                string status = ddlEditStatus.SelectedValue;

                string message = leaveService.UpdateDepartmentLeave(
                    departmentLeavesId, leavesCount, status);

                BindDepartmentLeaveDetails();
                ShowMessage(message);
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to update department leave: " + ex.Message);
            }
        }

        // DELETE DEPARTMENT LEAVE
        protected void rptDepartmentLeave_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "DeleteDepartmentLeave")
                return;

            try
            {
                int departmentLeavesId;

                if (!int.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out departmentLeavesId))
                {
                    ShowMessage("Invalid department leave ID.");
                    return;
                }

                string message =
                    leaveService.DeleteDepartmentLeave(
                        departmentLeavesId);

                BindDepartmentLeaveDetails();

                ShowMessage(message);
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to delete department leave: "
                    + ex.Message);
            }
        }

        // STATUS BADGE
        protected void rptDepartmentLeave_ItemDataBound(
            object sender,
            RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Label lblStatus =
                    e.Item.FindControl("lblStatus") as Label;

                if (lblStatus == null)
                    return;

                string status =
                    (lblStatus.Text ?? "").Trim().ToLower();

                if (status == "active")
                {
                    lblStatus.CssClass =
                        "leave-status active";
                }
                else
                {
                    lblStatus.CssClass =
                        "leave-status inactive";
                }
            }
        }
    }
}
