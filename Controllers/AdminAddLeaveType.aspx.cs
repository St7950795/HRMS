using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Service;

namespace HRMS_Main.Controller
{
    public partial class AdminAddLeaveType : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        IAdminLeaveTypeService leaveTypeService = new AdminLeaveTypeService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                BindLeaveTypes();
            }
        }

        private void ShowMessage(string message)
        {
            lblMessage.Text = message;
            pnlMessage.Visible = !string.IsNullOrWhiteSpace(message);
        }

        private void BindLeaveTypes()
        {
            List<AdminLeaveTypeModel> list = leaveTypeService.GetLeaveTypes();
            rptLeaveTypes.DataSource = list;
            rptLeaveTypes.DataBind();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string leaveTypeName = txtLeaveType.Text.Trim();

            if (string.IsNullOrWhiteSpace(leaveTypeName))
            {
                ShowMessage("Please enter Leave Type.");
                return;
            }

            string msg = leaveTypeService.AddLeaveType(leaveTypeName, "Active");
            txtLeaveType.Text = string.Empty;

            BindLeaveTypes();
            ShowMessage(msg);
        }

        protected void rptLeaveTypes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteLeaveType")
            {
                int leaveTypeId = Convert.ToInt32(e.CommandArgument);
                string msg = leaveTypeService.DeleteLeaveType(leaveTypeId);

                BindLeaveTypes();
                ShowMessage(msg);
            }
        }
    }
}