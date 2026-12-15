using System;
using System.IO;
using System.Web;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using HRMS_Main.Interfaces;
using HRMS_Main.Services;
using System.Web.UI.WebControls;
using HRMS_Main.Models;

namespace HRMS_Main.Controllers
{
    public partial class AdminDashboardController : DashboardPage
    {
        private readonly IAdminDashboardService service = new AdminDashboardService();
        protected new AdminDashboardModel Dashboard => (AdminDashboardModel)base.Dashboard;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            LoadDashboard(service, service.FetchDashboard);
        }

        protected TextBox ProjectName;
        protected TextBox ProjectClient;
        protected TextBox ProjectStart;
        protected TextBox ProjectEnd;
        protected TextBox ProjectDescription;

        protected void ExportPdf_Click(object sender, EventArgs e) =>
            ExportAdminReport(DashboardToken.Value, Dashboard, true);

        protected void ExportExcel_Click(object sender, EventArgs e) =>
            ExportAdminReport(DashboardToken.Value, Dashboard, false);

        private void ExportAdminReport(string token, AdminDashboardModel dashboard, bool pdf)
        {
            if (dashboard?.AdminSummary == null || dashboard.Account?.Role != "Admin" || !ValidForm(token))
                return;

            byte[] content = pdf ? service.CreatePdf(dashboard) : service.CreateExcel(dashboard);
            string extension = pdf ? "pdf" : "xlsx";
            context.Response.ContentType = pdf ? "application/pdf"
                : "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            context.Response.AddHeader("Content-Disposition", $"attachment; filename=admin-dashboard-{dashboard.Year}.{extension}");
            context.Response.BinaryWrite(content);
            context.Response.End();
        }

        protected void AddProject_Click(object sender, EventArgs e)
        {
            RunDashboardAction(account =>
            {
                if (!ReadDate(ProjectStart.Text, out DateTime start) || !ReadDate(ProjectEnd.Text, out DateTime end))
                    return "Enter a project start date and deadline.";
                var project = new ProjectForm
                {
                    Name = ProjectName.Text,
                    Client = ProjectClient.Text,
                    Description = ProjectDescription.Text,
                    Start = start,
                    Deadline = end
                };
                return service.AddProject(account, project);
            });
        }
    }

    public abstract class DashboardPage : HrmsRequestController
    {
        protected Dashboard Dashboard { get; private set; }
        protected virtual string RequiredRole => null;
        private Profile contentProfile;
        public string LogoutToken => Token;
        public Profile SignedInProfile => Dashboard?.Profile ?? contentProfile;
        public bool IsAdmin => SidebarRole == "Admin";
        public string SidebarRole => Dashboard?.Account.Role ?? (contentProfile != null ? RequiredRole : "Employee");
        public string DashboardUrl => ResolveUrl(Dashboard == null && contentProfile == null
            ? AppRelativeVirtualPath : "~/" + DashboardFile(SidebarRole));
        protected string DashboardMessage => Message;
        protected bool Preview => false;
        protected HiddenField DashboardToken;
        private HiddenField ContentPageToken =>
            Master.FindControl("ContentPlaceHolder1").FindControl("ContentPageToken") as HiddenField;
        protected DropDownList YearFilter;
        protected DropDownList LeaveType;
        protected TextBox LeaveStart;
        protected TextBox LeaveEnd;
        protected TextBox LeaveReason;
        protected Repeater LeaveRows;
        protected Repeater TaskRows;

        protected override void OnInit(EventArgs e)
        {
            ViewStateUserKey = Token;
            if (RequiredRole == null)
            {
                base.OnInit(e);
                return;
            }

            if (RequiredRole != "Admin" && RequiredRole != "Manager" && RequiredRole != "Employee")
                throw new InvalidOperationException("RequiredRole must be Admin, Manager, or Employee.");

            contentProfile = HandleContentPage(RequiredRole);
            if (contentProfile == null)
                Response.End();

            base.OnInit(e);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (IsPostBack || SignedInProfile == null) return;

            if (Dashboard == null)
            {
                var token = ContentPageToken;
                if (token != null) token.Value = Token;
                return;
            }

            DashboardToken.Value = Token;
            for (int year = Math.Max(DateTime.Today.Year + 1, Dashboard.Year);
                year >= Math.Min(DateTime.Today.Year - 5, Dashboard.Year); year--)
            {
                YearFilter.Items.Add(year.ToString());
            }
            YearFilter.SelectedValue = Dashboard.Year.ToString();
            LeaveType.DataSource = Dashboard.LeaveTypes;
            LeaveType.DataBind();
            LeaveRows.DataSource = Dashboard.Leaves;
            LeaveRows.DataBind();
            TaskRows.DataSource = Dashboard.Tasks;
            TaskRows.DataBind();
        }

        protected void Filter_Click(object sender, EventArgs e) =>
            FilterDashboard(DashboardToken.Value, YearFilter.SelectedValue);

        protected void Export_Click(object sender, EventArgs e) =>
            ExportDashboard(DashboardToken.Value, Dashboard);

        protected void SignOut_Click(object sender, EventArgs e) =>
            SignOut(RequiredRole == null ? DashboardToken.Value : ContentPageToken?.Value);

        protected void CheckIn_Click(object sender, EventArgs e) =>
            RunDashboardAction(account => dashboards.RecordAttendance(account, DateTime.Now, false));

        protected void CheckOut_Click(object sender, EventArgs e) =>
            RunDashboardAction(account => dashboards.RecordAttendance(account, DateTime.Now, true));

        protected void LeaveRows_ItemCommand(object sender, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Approve" || e.CommandName == "Reject")
                RunDashboardAction(account => int.TryParse(Convert.ToString(e.CommandArgument), out int id)
                    ? dashboards.DecideLeave(account, id, e.CommandName == "Approve") : "Select a leave request.");
        }

        protected void TaskRows_ItemCommand(object sender, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Complete")
                RunDashboardAction(account => int.TryParse(Convert.ToString(e.CommandArgument), out int id)
                    ? dashboards.CompleteTask(account, id) : "Select a task.");
        }

        protected bool CanReviewLeave(LeaveRow row) =>
            (Dashboard.Account.Role == "Admin" || Dashboard.Account.Role == "Manager") &&
            row.UserId != Dashboard.Account.Id && row.Status == "Pending";

        private IDashboardService dashboards;
        private Account dashboardAccount;
        protected Account ContentAccount { get; private set; }
        private string dashboardPage;
        private int dashboardYear;

        protected int? SignedInDepartmentId => (ContentAccount ?? dashboardAccount)?.DepartmentId;

        protected void LoadDashboard(IDashboardService service, Func<Account, int, Dashboard> fetch)
        {
            dashboards = service;
            Dashboard = HandleDashboard(Path.GetFileName(AppRelativeVirtualPath), fetch);
        }

        private Dashboard HandleDashboard(string file, Func<Account, int, Dashboard> fetch)
        {
            NoCache();
            var request = context.Request;
            bool post = request.HttpMethod == "POST";
            try
            {
                var account = AuthorizePage(accountRole =>
                    string.Equals(DashboardFile(accountRole), file, StringComparison.OrdinalIgnoreCase));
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
                var dashboard = fetch(account, year);
                if (request.QueryString["export"] == "attendance") ExportAttendance(dashboard);
                return dashboard;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Dashboard database request failed ({0}).", ex.Number);
                Message = "The dashboard database is unavailable. Please try again.";
                return null;
            }
        }

        internal Profile HandleContentPage(string requiredRole)
        {
            NoCache();
            try
            {
                var account = AuthorizePage(accountRole => DashboardFile(accountRole) == DashboardFile(requiredRole));
                if (account == null) return null;

                if (int.TryParse(context.Request.QueryString["photo"], out int photoId))
                {
                    var profile = new DashboardService().FindProfile(account, photoId);
                    SendImage(profile != null, profile?.Picture, "Content/uploads", "~/template/assets/img/users/user-01.jpg");
                    return null;
                }

                ContentAccount = account;
                return new Profile { Id = account.Id, Name = account.Name, Email = account.Email };
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Content page database request failed ({0}).", ex.Number);
                throw new HttpException(503, "The database is unavailable. Please try again.");
            }
        }

        private Account AuthorizePage(Func<string, bool> allowsRole)
        {
            var account = CurrentAccount();
            if (account == null)
                Redirect(PageUrl("login.aspx"));
            else if (!allowsRole(account.Role))
                Redirect(PageUrl(DashboardFile(account.Role)));
            else
                return account;

            return null;
        }


        private void FilterDashboard(string token, string selectedYear)
        {
            if (!CanUseDashboard(token)) return;

            if (int.TryParse(selectedYear, out int year) && year >= 1900 && year <= 2100)
                dashboardYear = year;
            ReturnToDashboard();
        }

        private void ExportDashboard(string token, Dashboard dashboard)
        {
            if (dashboard != null && CanUseDashboard(token)) ExportAttendance(dashboard);
        }

        protected void RequestLeave_Click(object sender, EventArgs e)
        {
            RunDashboardAction(account =>
            {
                if (!int.TryParse(LeaveType.SelectedValue, out int id) || !ReadDate(LeaveStart.Text, out DateTime start) ||
                    !ReadDate(LeaveEnd.Text, out DateTime end))
                    return "Select a leave type and enter both dates.";
                var leave = new LeaveForm
                {
                    TypeId = id,
                    Start = start,
                    End = end,
                    Reason = LeaveReason.Text
                };
                return dashboards.RequestLeave(account, leave);
            });
        }

        protected void RunDashboardAction(Func<Account, string> action)
        {
            if (!CanUseDashboard(DashboardToken.Value)) return;

            try
            {
                context.Session["DashboardMessage"] = action(dashboardAccount);
                ReturnToDashboard();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Dashboard write failed ({0}).", ex.Number);
                Message = "The dashboard database could not save the change. Please try again.";
            }
        }

        private bool CanUseDashboard(string token) => dashboardAccount != null && ValidForm(token);

        private void ReturnToDashboard()
        {
            Redirect(PageUrl(dashboardPage) + "?year=" + dashboardYear);
        }

        protected static bool ReadDate(string value, out DateTime date)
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
