using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;
using HRMS_Main.Interfaces;
using HRMS_Main.Models;
using HRMS_Main.ViewModels;
using HRMS_Main.Services;

namespace HRMS_Main.Controllers
{
    public class HrmsController
    {
        private readonly HttpContext context;
        private readonly IAuthService auth = new AuthService();
        private readonly IDashboardService dashboards = new DashboardService();
        private const string GoogleState = "GoogleLoginState";
        private const string FormToken = "HrmsFormToken";
        private const string AuthSessionKey = "HrmsAuthenticatedSession";
        private Account dashboardAccount;
        private string dashboardPage;
        private int dashboardYear;

        public HrmsController(HttpContext context)
        {
            this.context = context;
        }

        public string Message { get; private set; }
        public OrganizationBrand Brand { get; private set; }

        public string Token
        {
            get
            {
                if (context.Session[FormToken] == null) context.Session[FormToken] = Guid.NewGuid().ToString("N");
                return (string)context.Session[FormToken];
            }
        }

        public async Task HandleLogin()
        {
            NoCache();
            context.Response.Headers["Referrer-Policy"] = "no-referrer";
            var request = context.Request;
            try
            {
                Brand = auth.LoadBrand();
                if (request.QueryString["organizationLogo"] == "1")
                {
                    SendImage(true, Brand?.Logo, "Uploads/logos", "~/template/assets/img/logo.svg");
                    return;
                }
                if (request.QueryString["state"] != null || request.QueryString["code"] != null ||
                    request.QueryString["error"] != null)
                {
                    var expected = context.Session[GoogleState] as string;
                    context.Session.Remove(GoogleState);
                    if (!request.IsSecureConnection || expected == null || expected != request.QueryString["state"])
                        Message = "Your Google sign-in attempt expired. Please try again.";
                    else if (request.QueryString["error"] != null || string.IsNullOrEmpty(request.QueryString["code"]))
                        Message = "Google sign-in was cancelled or declined.";
                    else
                        FinishSignIn(await auth.SignInWithGoogle(request.QueryString["code"]), false);
                }
                else if (request.QueryString["provider"] == "google")
                {
                    var state = Guid.NewGuid().ToString("N");
                    var url = auth.GoogleSignInUrl(state);
                    if (!request.IsSecureConnection || url == null)
                        Message = "Google sign-in requires HTTPS and a configured OAuth client.";
                    else
                    {
                        context.Session[GoogleState] = state;
                        Redirect(url);
                    }
                }
                else if (request.HttpMethod == "GET" && request.IsAuthenticated)
                {
                    var account = CurrentAccount();
                    if (account == null) ClearSignIn();
                    else Redirect(PageUrl(DashboardPage(account.Role)));
                }
            }
            catch (SqlException ex)
            {
                Trace.TraceError("Login database request failed ({0}).", ex.Number);
                Message = "The login database is unavailable. Please try again.";
            }
            catch (WebException)
            {
                Message = "Google sign-in is temporarily unavailable.";
            }
            catch (InvalidOperationException)
            {
                Message = "Sign-in is temporarily unavailable.";
            }
        }

        public Dashboard HandleDashboard(string file)
        {
            NoCache();
            var request = context.Request;
            bool post = request.HttpMethod == "POST";
            try
            {
                var account = CurrentAccount();
                if (account == null)
                {
                    Redirect(PageUrl("login.aspx"));
                    return null;
                }
                if (!string.Equals(DashboardPage(account.Role), file, StringComparison.OrdinalIgnoreCase) && !(account.Role == "Admin" && file == "departments.aspx"))
                {
                    Redirect(PageUrl(DashboardPage(account.Role)));
                    return null;
                }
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

        public void SignIn(string token, string email, string password, bool rememberMe)
        {
            if (!context.Request.IsSecureConnection)
            {
                Message = "Open the HTTPS login page to sign in.";
                return;
            }
            if (!ValidForm(token)) return;

            try
            {
                var login = new LoginRequest { Email = email, Password = password, RememberMe = rememberMe };
                FinishSignIn(auth.SignIn(login), login.RememberMe);
            }
            catch (SqlException ex)
            {
                Trace.TraceError("Login database request failed ({0}).", ex.Number);
                Message = "The login database is unavailable. Please try again.";
            }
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
            if (!CanUseDashboard(token)) return;

            FormsAuthentication.SignOut();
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

        public void RequireMasterSession(string role)
        {
            var session = ReadSignInSession();
            if (session == null)
                Redirect(PageUrl("login.aspx"));
            else if (!string.Equals(session.Role, role, StringComparison.Ordinal))
                Redirect(PageUrl(DashboardPage(session.Role)));
        }

        private SignedInSession ReadSignInSession()
        {
            var identity = context.User?.Identity as FormsIdentity;
            var session = context.Session?[AuthSessionKey] as SignedInSession;
            if (!context.Request.IsSecureConnection || identity == null || !identity.IsAuthenticated ||
                identity.Ticket.Expired || session == null ||
                identity.Name != session.UserId.ToString(CultureInfo.InvariantCulture) ||
                !string.Equals(identity.Ticket.UserData, session.Key, StringComparison.Ordinal))
                return null;

            return session;
        }

        private Account CurrentAccount()
        {
            var session = ReadSignInSession();
            if (session == null) return null;

            var account = auth.FindAccount(session.UserId);
            if (account != null && account.Role == session.Role) return account;

            ClearSignIn();
            return null;
        }

        private void FinishSignIn(Account account, bool rememberMe)
        {
            if (account == null) { Message = "The sign-in details don't match an active HRMS account."; return; }

            var session = new SignedInSession
            {
                UserId = account.Id,
                Role = account.Role,
                Key = Guid.NewGuid().ToString("N")
            };
            context.Session.Clear();
            context.Session[AuthSessionKey] = session;

            string userId = account.Id.ToString(CultureInfo.InvariantCulture);
            var cookie = FormsAuthentication.GetAuthCookie(userId, rememberMe);
            var issued = FormsAuthentication.Decrypt(cookie.Value);
            var ticket = new FormsAuthenticationTicket(issued.Version, userId, issued.IssueDate, issued.Expiration,
                issued.IsPersistent, session.Key, issued.CookiePath);
            cookie.Value = FormsAuthentication.Encrypt(ticket);
            context.Response.Cookies.Set(cookie);
            Redirect(PageUrl(DashboardPage(account.Role)));
        }

        private void ClearSignIn()
        {
            FormsAuthentication.SignOut();
            context.Session.Remove(AuthSessionKey);
        }

        private sealed class SignedInSession
        {
            public int UserId { get; set; }
            public string Role { get; set; }
            public string Key { get; set; }
        }

        public static string DashboardPage(string role)
        {
            if (role == "Admin") return "admin.aspx";
            if (role == "Manager") return "manager.aspx";
            return "employee.aspx";
        }

        private bool ValidForm(string token)
        {
            var expected = context.Session[FormToken] as string;
            if (expected != null && expected == token) return true;
            context.Response.StatusCode = 400;
            Message = "Refresh the page and try again.";
            return false;
        }

        private void SendImage(bool allowed, string picture, string folder, string fallback)
        {
            if (!allowed)
            {
                context.Response.StatusCode = 404;
                context.Response.SuppressContent = true;
                context.ApplicationInstance.CompleteRequest();
                return;
            }
            var path = context.Server.MapPath(fallback);
            var root = ConfigurationManager.AppSettings["Pulse360ImageRoot"];
            if (!string.IsNullOrWhiteSpace(root) && !string.IsNullOrWhiteSpace(picture))
            {
                picture = picture.Replace('\\', '/').TrimStart('/');
                if (picture.StartsWith("wwwroot/", StringComparison.OrdinalIgnoreCase))
                    picture = picture.Substring("wwwroot/".Length);
                try
                {
                    var uploads = Path.GetFullPath(Path.Combine(root, folder)) + Path.DirectorySeparatorChar;
                    var candidate = Path.GetFullPath(Path.Combine(root, picture));
                    var extension = Path.GetExtension(candidate).ToLowerInvariant();
                    if (candidate.StartsWith(uploads, StringComparison.OrdinalIgnoreCase) &&
                        (extension == ".png" || extension == ".jpg" || extension == ".jpeg" ||
                         extension == ".gif" || extension == ".webp") && File.Exists(candidate))
                        path = candidate;
                }
                catch (ArgumentException) { }
                catch (NotSupportedException) { }
            }
            context.Response.ContentType = MimeMapping.GetMimeMapping(path);
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            context.Response.TransmitFile(path);
            context.Response.End();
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

        private string PageUrl(string file) => VirtualPathUtility.ToAbsolute("~/" + file);

        private void Redirect(string url)
        {
            context.Response.Redirect(url, false);
            context.Response.SuppressContent = true;
            context.ApplicationInstance.CompleteRequest();
        }

        private void NoCache()
        {
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();
        }
    }
}
