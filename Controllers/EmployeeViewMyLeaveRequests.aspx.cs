using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Service;

namespace HRMS_Main.Controller
{
    public partial class EmployeeViewMyLeaveRequests : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Employee";

        private readonly IEmployeeDepartmentLeaveService deptLeaveService =
            new EmployeeDepartmentLeaveService();

        private int EmployeeUserId => SignedInProfile != null ? SignedInProfile.Id : 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                BindDepartmentLeaves();
            }
        }

        // Fetch Department Leave Details
        private void BindDepartmentLeaves()
        {
            List<EmployeeDepartmentLeaveModel> list =
                deptLeaveService.GetDepartmentLeaveDetails(EmployeeUserId);

            rptDepartmentLeaves.DataSource = list;
            rptDepartmentLeaves.DataBind();

            if (list.Count == 0)
            {
                ShowAlert("No Department Leave Records Found.", false);
            }
            else
            {
                pnlMessage.Visible = false;
            }
        }

        // Set Status Badge CSS
        protected void rptDepartmentLeaves_ItemDataBound(
            object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Label lblStatus =
                    (Label)e.Item.FindControl("lblStatus");

                if (lblStatus != null)
                {
                    string status = lblStatus.Text.Trim().ToLower();

                    if (status == "active")
                    {
                        lblStatus.CssClass =
                            "dept-status-badge status-active";
                    }
                    else
                    {
                        lblStatus.CssClass =
                            "dept-status-badge status-inactive";
                    }
                }
            }
        }

        // Delete Department Leave
        protected void rptDepartmentLeaves_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteLeave")
            {
                int departmentLeavesId =
                    Convert.ToInt32(e.CommandArgument);

                string message =
                    deptLeaveService.DeleteDepartmentLeave(
                        departmentLeavesId);

                bool isSuccess =
                    message.IndexOf(
                        "Successfully",
                        StringComparison.OrdinalIgnoreCase) >= 0;

                BindDepartmentLeaves();

                ShowAlert(message, isSuccess);
            }
        }

        // Export CSV
        protected void lnkExportCsv_Click(object sender, EventArgs e)
        {
            List<EmployeeDepartmentLeaveModel> list =
                deptLeaveService.GetDepartmentLeaveDetails(EmployeeUserId);

            StringBuilder sb = new StringBuilder();

            sb.AppendLine(
                "Department Name,Leave Type,No. of Leaves,Status");

            foreach (var item in list)
            {
                sb.AppendLine(string.Format(
                    "\"{0}\",\"{1}\",{2},\"{3}\"",
                    item.DepartmentName,
                    item.LeaveType,
                    item.LeavesCount,
                    item.Status));
            }

            Response.Clear();
            Response.Buffer = true;

            Response.AddHeader(
                "content-disposition",
                "attachment;filename=DepartmentLeaveDetails.csv");

            Response.Charset = "";
            Response.ContentType = "text/csv";

            Response.Output.Write(sb.ToString());
            Response.Flush();

            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }

        // Export Excel
        protected void lnkExportExcel_Click(object sender, EventArgs e)
        {
            List<EmployeeDepartmentLeaveModel> list =
                deptLeaveService.GetDepartmentLeaveDetails(EmployeeUserId);

            StringBuilder sb = new StringBuilder();

            sb.Append("<table border='1'>");

            sb.Append(
                "<tr><th>Department Name</th>" +
                "<th>Leave Type</th>" +
                "<th>No. of Leaves</th>" +
                "<th>Status</th></tr>");

            foreach (var item in list)
            {
                sb.AppendFormat(
                    "<tr><td>{0}</td><td>{1}</td><td>{2}</td><td>{3}</td></tr>",
                    HttpUtility.HtmlEncode(item.DepartmentName),
                    HttpUtility.HtmlEncode(item.LeaveType),
                    item.LeavesCount,
                    HttpUtility.HtmlEncode(item.Status));
            }

            sb.Append("</table>");

            Response.Clear();
            Response.Buffer = true;

            Response.AddHeader(
                "content-disposition",
                "attachment;filename=DepartmentLeaveDetails.xls");

            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";

            Response.Output.Write(sb.ToString());
            Response.Flush();

            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }

        // Show Success / Error Message
        private void ShowAlert(string message, bool success)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;

            if (success)
            {
                pnlMessage.CssClass =
                    "alert alert-success alert-dismissible fade show mb-3";
            }
            else
            {
                pnlMessage.CssClass =
                    "alert alert-danger alert-dismissible fade show mb-3";
            }
        }
    }
}