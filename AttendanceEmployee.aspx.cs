using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.UI;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Service;

namespace HRMS_Main.Controller
{
    public partial class AttendanceEmployee : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Employee";

        private readonly IEmployeeAttendanceService _attendanceService = new EmployeeAttendanceService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                lblCurrentDateTime.Text = DateTime.Now.ToString("hh:mm tt, dd MMM yyyy");
                lblModalDate.Text = DateTime.Now.ToString("dd MMM yyyy");
                BindAll();
            }
        }

        private int GetCurrentUserId()
        {
            return SignedInProfile != null ? SignedInProfile.Id : 0;
        }

        private void BindAll()
        {
            int userId = GetCurrentUserId();
            BindSummary(userId);
            BindAttendanceGrid(userId);
        }

        private void BindSummary(int userId)
        {
            EmployeeAttendanceSummaryModel summary = _attendanceService.GetEmployeeSummary(userId);

            lblEmployeeName.Text = summary.EmployeeName;
            lblCardProduction.Text = string.Format("{0:0.00} hrs", summary.TodayProductionHours);

            lblTodayHours.Text = summary.TodayProductionHours.ToString("0.##");
            lblTargetDaily.Text = summary.TargetDailyHours.ToString("0.##");

            lblWeekHours.Text = summary.WeekHours.ToString("0.##");
            lblTargetWeekly.Text = summary.TargetWeeklyHours.ToString("0.##");

            lblMonthHours.Text = summary.MonthHours.ToString("0.##");
            lblTargetMonthly.Text = summary.TargetMonthlyHours.ToString("0.##");

            lblMonthOvertime.Text = summary.MonthOvertimeHours.ToString("0.##");
            lblTargetOvertime.Text = summary.TargetOvertimeHours.ToString("0.##");

            lblWorkingHours.Text = FormatHoursAndMinutes(summary.TotalWorkingHours);
            lblProductiveHours.Text = FormatHoursAndMinutes(summary.TodayProductionHours);
            lblBreakHours.Text = FormatHoursAndMinutes(summary.BreakHours);
            lblOvertimeHours.Text = FormatHoursAndMinutes(summary.OvertimeHours);

            lblModalCheckIn.Text = summary.CheckInTime.HasValue
                ? summary.CheckInTime.Value.ToString("hh:mm tt")
                : "-";
            lblModalCheckOut.Text = summary.CheckOutTime.HasValue
                ? summary.CheckOutTime.Value.ToString("hh:mm tt")
                : "-";
            lblModalStatus.Text = summary.TodayStatus;

            btnPunchAction.Enabled = !summary.CheckOutTime.HasValue;

            if (summary.IsCheckedIn)
            {
                lblPunchStatusText.Text = "Punch In at " + summary.CheckInTime.Value.ToString("hh:mm tt");
                btnPunchAction.Text = summary.LunchOutTime.HasValue ? "Check Out" :
                    summary.IsAtLunch ? "Lunch Out" : "Lunch In";
            }
            else if (summary.CheckInTime.HasValue && summary.CheckOutTime.HasValue)
            {
                lblPunchStatusText.Text = "Punch Out at " + summary.CheckOutTime.Value.ToString("hh:mm tt");
                btnPunchAction.Text = "Checked Out";
            }
            else
            {
                lblPunchStatusText.Text = "Not Checked In";
                btnPunchAction.Text = "Check-In";
            }
        }

        private void BindAttendanceGrid(int userId)
        {
            DateTime? startDate = DateTime.TryParse(txtStartDate.Text, out DateTime s)
                ? s.Date
                : (DateTime?)null;

            DateTime? endDate = DateTime.TryParse(txtEndDate.Text, out DateTime d)
                ? d.Date
                : (DateTime?)null;

            List<EmployeeAttendanceModel> list = _attendanceService.GetAttendanceHistory(
                userId,
                startDate,
                endDate,
                ddlStatusFilter.SelectedValue,
                null,
                ddlSortBy.SelectedValue);

            rptEmployeeAttendance.DataSource = list;
            rptEmployeeAttendance.DataBind();
        }

        protected void btnPunchAction_Click(object sender, EventArgs e)
        {
            int userId = GetCurrentUserId();
            string message;
            switch (btnPunchAction.Text)
            {
                case "Check-In":
                    message = _attendanceService.CheckIn(userId);
                    break;
                case "Lunch In":
                    message = _attendanceService.PunchLunch(userId, false);
                    break;
                case "Lunch Out":
                    message = _attendanceService.PunchLunch(userId, true);
                    break;
                case "Check Out":
                    message = _attendanceService.CheckOut(userId);
                    break;
                default:
                    return;
            }

            ShowAlert(message, "alert-success");
            lblCurrentDateTime.Text = DateTime.Now.ToString("hh:mm tt, dd MMM yyyy");
            BindAll();
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            BindAttendanceGrid(GetCurrentUserId());
        }

        protected void lnkExportCsv_Click(object sender, EventArgs e)
        {
            int userId = GetCurrentUserId();
            DateTime? startDate = DateTime.TryParse(txtStartDate.Text, out DateTime s) ? s.Date : (DateTime?)null;
            DateTime? endDate = DateTime.TryParse(txtEndDate.Text, out DateTime d) ? d.Date : (DateTime?)null;

            List<EmployeeAttendanceModel> list = _attendanceService.GetAttendanceHistory(
                userId, startDate, endDate, ddlStatusFilter.SelectedValue, null, ddlSortBy.SelectedValue);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Date,Check In,Status,Check Out,Break Hours,Late (Min),Production Hours");

            foreach (var row in list)
            {
                string checkIn = row.CheckIn.HasValue ? row.CheckIn.Value.ToString("hh:mm tt") : "-";
                string checkOut = row.CheckOut.HasValue ? row.CheckOut.Value.ToString("hh:mm tt") : "-";
                sb.AppendLine(string.Format("\"{0:yyyy-MM-dd}\",\"{1}\",\"{2}\",\"{3}\",\"{4:0.00}\",\"{5}\",\"{6:0.00}\"",
                    row.Date, checkIn, row.Status, checkOut, row.BreakHours, row.Late, row.ProductionHours));
            }

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=EmployeeAttendance.csv");
            Response.Charset = "";
            Response.ContentType = "text/csv";
            Response.Output.Write(sb.ToString());
            Response.Flush();
            Response.End();
        }

        protected void lnkExportExcel_Click(object sender, EventArgs e)
        {
            int userId = GetCurrentUserId();
            DateTime? startDate = DateTime.TryParse(txtStartDate.Text, out DateTime s) ? s.Date : (DateTime?)null;
            DateTime? endDate = DateTime.TryParse(txtEndDate.Text, out DateTime d) ? d.Date : (DateTime?)null;

            List<EmployeeAttendanceModel> list = _attendanceService.GetAttendanceHistory(
                userId, startDate, endDate, ddlStatusFilter.SelectedValue, null, ddlSortBy.SelectedValue);

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=EmployeeAttendance.xls");
            Response.ContentType = "application/vnd.ms-excel";

            using (StringWriter sw = new StringWriter())
            {
                sw.Write("<table border='1'><tr><th>Date</th><th>Check In</th><th>Status</th><th>Check Out</th><th>Break</th><th>Late</th><th>Production Hours</th></tr>");
                foreach (var row in list)
                {
                    string checkIn = row.CheckIn.HasValue ? row.CheckIn.Value.ToString("hh:mm tt") : "-";
                    string checkOut = row.CheckOut.HasValue ? row.CheckOut.Value.ToString("hh:mm tt") : "-";
                    sw.Write(string.Format("<tr><td>{0:yyyy-MM-dd}</td><td>{1}</td><td>{2}</td><td>{3}</td><td>{4:0.00} hrs</td><td>{5} min</td><td>{6:0.00} Hrs</td></tr>",
                        row.Date, checkIn, row.Status, checkOut, row.BreakHours, row.Late, row.ProductionHours));
                }
                sw.Write("</table>");
                Response.Output.Write(sw.ToString());
            }

            Response.Flush();
            Response.End();
        }

        protected string GetStatusBadgeClass(string status)
        {
            if (string.Equals(status, "Present", StringComparison.OrdinalIgnoreCase))
                return "emp-pill-present";
            if (string.Equals(status, "Half Day", StringComparison.OrdinalIgnoreCase))
                return "emp-pill-half";
            return "emp-pill-absent";
        }

        protected string GetOvertimeText(decimal productionHours)
        {
            decimal ot = productionHours > 8m ? productionHours - 8m : 0m;
            return string.Format("{0:0.00} hrs", ot);
        }

        private string FormatHoursAndMinutes(decimal hours)
        {
            if (hours <= 0m) return "0h 0m";
            int totalMinutes = (int)Math.Round(hours * 60m);
            int h = totalMinutes / 60;
            int m = totalMinutes % 60;
            return string.Format("{0}h {1}m", h, m);
        }

        private void ShowAlert(string message, string cssClass)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = "alert " + cssClass + " alert-dismissible fade show mb-3";
            lblMessage.Text = message;
        }
    }
}