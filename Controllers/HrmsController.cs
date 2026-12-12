using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Web;
using HRMS_Main.Interfaces;
using HRMS_Main.Models;
using HRMS_Main.ViewModels;
using HRMS_Main.Services;

namespace HRMS_Main.Controllers
{
    public class HrmsController : HrmsRequestController
    {
        private readonly IDashboardService dashboards = new DashboardService();
        private Account dashboardAccount;
        private Account contentAccount;
        private string dashboardPage;
        private int dashboardYear;

        internal int? SignedInDepartmentId => (contentAccount ?? dashboardAccount)?.DepartmentId;

        public HrmsController(HttpContext context) : base(context)
        {
        }

        public Dashboard HandleDashboard(string file)
        {
            NoCache();
            var request = context.Request;
            bool post = request.HttpMethod == "POST";
            try
            {
                var account = AuthorizePage(accountRole =>
                    string.Equals(DashboardPage(accountRole), file, StringComparison.OrdinalIgnoreCase) ||
                    (accountRole == "Admin" && file == "departments.aspx"));
                if (account == null) return null;
                if (int.TryParse(request.QueryString["photo"], out int photoId))
                {
                    var profile = dashboards.FindProfile(account, photoId);
                    SendImage(profile != null, profile?.Picture, "Content/uploads", "~/template/assets/img/users/user-01.jpg");
                    return null;
                }
                if (int.TryParse(request.QueryString["projectPhoto"], out int projectId))
                {
                    var project = dashboards.FindProject(account, projectId);
                    SendImage(project != null, project?.Picture, "uploads", "~/template/assets/img/logo-small.svg");
                    return null;
                }

                int year;
                if (!int.TryParse(request.QueryString["year"], out year) || year < 1900 || year > 2100)
                    year = DateTime.Today.Year;
                dashboardAccount = account;
                dashboardPage = file;
                dashboardYear = year;
                if (!post)
                {
                    Message = context.Session["DashboardMessage"] as string;
                    context.Session.Remove("DashboardMessage");
                }
                var dashboard = dashboards.Load(account, year);
                if (request.QueryString["export"] == "attendance") ExportAttendance(dashboard);
                return dashboard;
            }
            catch (SqlException ex)
            {
                Trace.TraceError("Dashboard database request failed ({0}).", ex.Number);
                Message = "The dashboard database is unavailable. Please try again.";
                return null;
            }
        }

        internal Profile HandleContentPage(string requiredRole)
        {
            NoCache();
            try
            {
                var account = AuthorizePage(accountRole => DashboardPage(accountRole) == DashboardPage(requiredRole));
                if (account == null) return null;

                if (int.TryParse(context.Request.QueryString["photo"], out int photoId))
                {
                    var profile = dashboards.FindProfile(account, photoId);
                    SendImage(profile != null, profile?.Picture, "Content/uploads", "~/template/assets/img/users/user-01.jpg");
                    return null;
                }

                contentAccount = account;
                return new Profile { Id = account.Id, Name = account.Name, Email = account.Email };
            }
            catch (SqlException ex)
            {
                Trace.TraceError("Content page database request failed ({0}).", ex.Number);
                throw new HttpException(503, "The database is unavailable. Please try again.");
            }
        }

        private Account AuthorizePage(Func<string, bool> allowsRole)
        {
            var account = CurrentAccount();
            if (account == null)
                Redirect(PageUrl("login.aspx"));
            else if (!allowsRole(account.Role))
                Redirect(PageUrl(DashboardPage(account.Role)));
            else
                return account;

            return null;
        }


        public void FilterDashboard(string token, string selectedYear)
        {
            if (!CanUseDashboard(token)) return;

            if (int.TryParse(selectedYear, out int year) && year >= 1900 && year <= 2100)
                dashboardYear = year;
            ReturnToDashboard();
        }

        public void ExportAdminReport(string token, Dashboard dashboard, bool pdf)
        {
            if (dashboard?.AdminSummary == null || dashboardAccount?.Role != "Admin" || !ValidForm(token))
                return;

            var exporter = new DashboardExportService();
            byte[] content = pdf ? exporter.CreatePdf(dashboard) : exporter.CreateExcel(dashboard);
            string extension = pdf ? "pdf" : "xlsx";
            context.Response.ContentType = pdf ? "application/pdf"
                : "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            context.Response.AddHeader("Content-Disposition", $"attachment; filename=admin-dashboard-{dashboard.Year}.{extension}");
            context.Response.BinaryWrite(content);
            context.Response.End();
        }

        public void ExportDashboard(string token, Dashboard dashboard)
        {
            if (dashboard != null && CanUseDashboard(token)) ExportAttendance(dashboard);
        }

        public System.Collections.Generic.IList<DepartmentRow> ListDepartments()
        {
            return dashboardAccount?.Role == "Admin" ? dashboards.ListDepartments(dashboardAccount) : new DepartmentRow[0];
        }

        public void AddDepartment(string token, string name)
        {
            RunDashboardAction(token, account => dashboards.AddDepartment(account, name));
        }

        public void SignOut(string token)
        {
            if ((dashboardAccount ?? contentAccount) == null || !ValidForm(token)) return;

            AuthenticatedSession.Clear(context);
            context.Session.Abandon();
            Redirect(PageUrl("login.aspx"));
        }

        public void AddProject(string token, string name, string client, string description, string startDate, string endDate)
        {
            RunDashboardAction(token, account =>
            {
                if (!ReadDate(startDate, out DateTime start) || !ReadDate(endDate, out DateTime end))
                    return "Enter a project start date and deadline.";
                return dashboards.AddProject(account, new ProjectForm
                {
                    Name = name, Client = client, Description = description, Start = start, Deadline = end
                });
            });
        }

        public void RequestLeave(string token, string leaveType, string startDate, string endDate, string reason)
        {
            RunDashboardAction(token, account =>
            {
                if (!int.TryParse(leaveType, out int id) || !ReadDate(startDate, out DateTime start) ||
                    !ReadDate(endDate, out DateTime end))
                    return "Select a leave type and enter both dates.";
                return dashboards.RequestLeave(account, new LeaveForm
                {
                    TypeId = id, Start = start, End = end, Reason = reason
                });
            });
        }

        public void RecordAttendance(string token, bool checkOut)
        {
            RunDashboardAction(token, account => dashboards.RecordAttendance(account, DateTime.Now, checkOut));
        }

        public void DecideLeave(string token, string leaveId, bool approve)
        {
            RunDashboardAction(token, account => int.TryParse(leaveId, out int id)
                ? dashboards.DecideLeave(account, id, approve) : "Select a leave request.");
        }

        public void CompleteTask(string token, string taskId)
        {
            RunDashboardAction(token, account => int.TryParse(taskId, out int id)
                ? dashboards.CompleteTask(account, id) : "Select a task.");
        }

        private void RunDashboardAction(string token, Func<Account, string> action)
        {
            if (!CanUseDashboard(token)) return;

            try
            {
                context.Session["DashboardMessage"] = action(dashboardAccount);
                ReturnToDashboard();
            }
            catch (SqlException ex)
            {
                Trace.TraceError("Dashboard write failed ({0}).", ex.Number);
                Message = "The dashboard database could not save the change. Please try again.";
            }
        }

        private bool CanUseDashboard(string token) => dashboardAccount != null && ValidForm(token);

        private void ReturnToDashboard()
        {
            Redirect(PageUrl(dashboardPage) + "?year=" + dashboardYear);
        }

        private static bool ReadDate(string value, out DateTime date)
        {
            return DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
        }

        private void ExportAttendance(Dashboard dashboard)
        {
            var csv = new StringBuilder("Employee,Date,Check in,Check out,Hours,Status\r\n");
            foreach (var row in dashboard.Attendance)
            {
                csv.AppendLine(string.Join(",", Csv(row.Name), row.Date.ToString("yyyy-MM-dd"),
                    row.CheckIn?.ToString("HH:mm"), row.CheckOut?.ToString("HH:mm"),
                    row.Hours.ToString(CultureInfo.InvariantCulture), Csv(row.Status)));
            }
            context.Response.ContentType = "text/csv";
            context.Response.AddHeader("Content-Disposition", "attachment; filename=attendance.csv");
            context.Response.Write(csv.ToString());
            context.Response.End();
        }

        private static string Csv(string value)
        {
            if (value.Length > 0 && "=+-@\t\r\n".IndexOf(value[0]) >= 0) value = "'" + value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
