using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Service;

namespace HRMS_Main.Controller
{
    public partial class EmployeeTimeSheet : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Employee";

        private readonly IEmployeeTimesheetService _timesheetService = new EmployeeTimesheetService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                txtWorkDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                BindProjects();
                hfSelectedPeriod.Value = "All";
                BindTimesheets();
            }
        }

        private int GetCurrentUserId()
        {
            return SignedInProfile != null ? SignedInProfile.Id : 0;
        }

        private void BindProjects()
        {
            List<TimesheetProjectModel> projects = _timesheetService.GetProjects();
            ddlProject.DataSource = projects;
            ddlProject.DataTextField = "ProjectName";
            ddlProject.DataValueField = "ProjectId";
            ddlProject.DataBind();
            ddlProject.Items.Insert(0, new ListItem("Select a Project", ""));
        }

        private void BindTimesheets()
        {
            int userId = GetCurrentUserId();
            string period = "All";
            string search = txtSearchProject.Text;
            string sortOrder = ddlSortBy.SelectedValue;

            List<EmployeeTimesheetModel> list = _timesheetService.GetTimesheetList(
                userId, period, search, sortOrder);

            rptTimesheets.DataSource = list;
            rptTimesheets.DataBind();
        }

        protected void FilterOrSortChanged(object sender, EventArgs e)
        {
            BindTimesheets();
        }

        protected void btnSaveTimesheet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ddlProject.SelectedValue) ||
                !int.TryParse(ddlProject.SelectedValue, out int projectId))
            {
                ShowAlert("Please select a project.", "alert-warning");
                BindTimesheets();
                return;
            }

            if (!DateTime.TryParse(txtWorkDate.Text, out DateTime workDate))
            {
                ShowAlert("Please select a valid date.", "alert-warning");
                BindTimesheets();
                return;
            }

            if (!decimal.TryParse(txtWorkHours.Text, out decimal workHours) || workHours <= 0m)
            {
                ShowAlert("Please enter valid worked hours.", "alert-warning");
                BindTimesheets();
                return;
            }

            int userId = GetCurrentUserId();
            string msg = _timesheetService.AddTimesheet(userId, projectId, workDate, workHours);

            txtWorkHours.Text = string.Empty;
            ddlProject.SelectedIndex = 0;

            string alertType = msg.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0
                ? "alert-success"
                : "alert-warning";

            ShowAlert(msg, alertType);
            BindTimesheets();
        }

        protected void lnkSendForApproval_Click(object sender, EventArgs e)
        {
            string ids = hfSelectedIds.Value;
            if (string.IsNullOrWhiteSpace(ids))
            {
                ShowAlert("Please select at least one timesheet.", "alert-warning");
                BindTimesheets();
                return;
            }

            int userId = GetCurrentUserId();
            string msg = _timesheetService.SendForApproval(userId, ids);
            hfSelectedIds.Value = string.Empty;

            ShowAlert(msg, "alert-success");
            BindTimesheets();
        }

        protected void lnkExportCsv_Click(object sender, EventArgs e)
        {
            int userId = GetCurrentUserId();
            string period = string.IsNullOrWhiteSpace(hfSelectedPeriod.Value) ? "All" : hfSelectedPeriod.Value;
            List<EmployeeTimesheetModel> list = _timesheetService.GetTimesheetExport(
                userId, period, txtSearchProject.Text);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Employee,Project,Date,Worked Hours,Status");

            foreach (var row in list)
            {
                sb.AppendLine(string.Format("\"{0}\",\"{1}\",\"{2:dd/MM/yyyy}\",\"{3:0.##}\",\"{4}\"",
                    row.EmployeeName, row.ProjectName, row.CreatedAt, row.WorkHours, row.Status));
            }

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=EmployeeTimesheets.csv");
            Response.Charset = "";
            Response.ContentType = "text/csv";
            Response.Output.Write(sb.ToString());
            Response.Flush();
            Response.End();
        }

        protected void lnkExportExcel_Click(object sender, EventArgs e)
        {
            int userId = GetCurrentUserId();
            string period = string.IsNullOrWhiteSpace(hfSelectedPeriod.Value) ? "All" : hfSelectedPeriod.Value;
            List<EmployeeTimesheetModel> list = _timesheetService.GetTimesheetExport(
                userId, period, txtSearchProject.Text);

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=EmployeeTimesheets.xls");
            Response.ContentType = "application/vnd.ms-excel";

            using (StringWriter sw = new StringWriter())
            {
                sw.Write("<table border='1'><tr><th>Employee</th><th>Project</th><th>Date</th><th>Worked Hours</th><th>Status</th></tr>");
                foreach (var row in list)
                {
                    sw.Write(string.Format("<tr><td>{0}</td><td>{1}</td><td>{2:dd/MM/yyyy}</td><td>{3:0.##}</td><td>{4}</td></tr>",
                        row.EmployeeName, row.ProjectName, row.CreatedAt, row.WorkHours, row.Status));
                }
                sw.Write("</table>");
                Response.Output.Write(sw.ToString());
            }

            Response.Flush();
            Response.End();
        }

        protected string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "EM";
            string[] parts = name.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
                return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
            return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpper();
        }

        protected string GetStatusBadgeClass(string status)
        {
            if (string.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase))
                return "ts-badge ts-status-approved";
            if (string.Equals(status, "Rejected", StringComparison.OrdinalIgnoreCase))
                return "ts-badge ts-status-rejected";
            if (string.Equals(status, "Pending Approval", StringComparison.OrdinalIgnoreCase))
                return "ts-badge ts-status-pending";
            return "ts-badge ts-status-draft";
        }

        private void ShowAlert(string message, string cssClass)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = "alert " + cssClass + " alert-dismissible fade show mb-3";
            lblMessage.Text = message;
        }
    }
}