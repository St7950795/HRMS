using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Service;

namespace HRMS_Main.Controller
{
    public partial class AdminTimesheetManage : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        IAdminTimesheetService timesheetService = new AdminTimesheetService();

        private string AdminName => SignedInProfile?.Name?.Trim() ?? "Admin";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                BindTimesheets();
            }
        }

        private void ShowMessage(string message)
        {
            lblMessage.Text = message;
            pnlMessage.Visible = !string.IsNullOrWhiteSpace(message);
        }

        private void BindProjectsFromTimesheets(List<AdminTimesheetModel> list)
        {
            var distinctProjects = list
                .Where(x => !string.IsNullOrWhiteSpace(x.ProjectName))
                .Select(x => x.ProjectName.Trim())
                .Distinct()
                .ToList();

            ddlProjects.DataSource = distinctProjects;
            ddlProjects.DataBind();

            ddlProjects.Items.Insert(0, new ListItem("Projects", ""));
        }

        private void BindTimesheets()
        {
            List<AdminTimesheetModel> list = timesheetService.GetAdminTimesheetList();

            rptTimesheets.DataSource = list;
            rptTimesheets.DataBind();

            BindProjectsFromTimesheets(list);
        }

        protected void btnApproveSelected_Click(object sender, EventArgs e)
        {
            string selectedIds = hfSelectedTimesheetIds.Value.Trim();

            if (string.IsNullOrWhiteSpace(selectedIds))
            {
                ShowMessage("Please select at least one timesheet.");
                return;
            }

            string msg = timesheetService.ApproveSelectedTimesheets(selectedIds, AdminName);
            hfSelectedTimesheetIds.Value = string.Empty;

            BindTimesheets();
            ShowMessage(msg);
        }

        protected void btnRejectSelected_Click(object sender, EventArgs e)
        {
            string selectedIds = hfSelectedTimesheetIds.Value.Trim();

            if (string.IsNullOrWhiteSpace(selectedIds))
            {
                ShowMessage("Please select at least one timesheet.");
                return;
            }

            string msg = timesheetService.RejectSelectedTimesheets(selectedIds, AdminName);
            hfSelectedTimesheetIds.Value = string.Empty;

            BindTimesheets();
            ShowMessage(msg);
        }

        protected void rptTimesheets_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Label lblStatus = (Label)e.Item.FindControl("lblStatus");
                string status = lblStatus.Text.Trim().ToLower();

                if (status == "approved")
                {
                    lblStatus.CssClass = "ts-status-badge approved";
                }
                else if (status == "rejected")
                {
                    lblStatus.CssClass = "ts-status-badge rejected";
                }
                else
                {
                    lblStatus.CssClass = "ts-status-badge pending";
                }
            }
        }
    }
}