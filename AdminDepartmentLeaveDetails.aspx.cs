using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Service;

namespace HRMS_Main.Controller
{
    public partial class AdminDepartmentLeaveDetails : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        IAdminDepartmentLeaveService departmentLeaveService = new AdminDepartmentLeaveService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                BindDepartmentLeaveDetails();
            }
        }

        private void ShowMessage(string message)
        {
            lblMessage.Text = message;
            pnlMessage.Visible = !string.IsNullOrWhiteSpace(message);
        }

        private void BindDepartmentLeaveDetails()
        {
            List<AdminDepartmentLeaveModel> list =
                departmentLeaveService.GetAllDepartmentLeaveDetails();

            rptDepartmentLeaves.DataSource = list;
            rptDepartmentLeaves.DataBind();
        }

        protected void rptDepartmentLeaves_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteDepartmentLeave")
            {
                int departmentLeavesId = Convert.ToInt32(e.CommandArgument);
                string msg = departmentLeaveService.DeleteDepartmentLeave(departmentLeavesId);

                BindDepartmentLeaveDetails();
                ShowMessage(msg);
            }
        }

        protected void rptDepartmentLeaves_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Label lblStatus = (Label)e.Item.FindControl("lblStatus");
                string status = lblStatus.Text.Trim().ToLower();

                if (status == "active")
                {
                    lblStatus.CssClass = "dept-leave-status";
                }
                else
                {
                    lblStatus.CssClass = "dept-leave-status inactive";
                }
            }
        }
    }
}