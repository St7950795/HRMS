using System;
using System.Data.SqlClient;
using System.Net;
using System.Threading.Tasks;
using System.Configuration;
using System.Web.UI;
using System.Web;
using System.IO;
using System.Globalization;
using System.Web.Security;
using System.Web.UI.WebControls;
using HRMS_Main.Models;

namespace HRMS_Main.PageHandlers
{
    public partial class LoginController : HrmsRequestController
    {
        private const string GoogleState = "GoogleLoginState";

        protected TextBox EmailAddress;
        protected TextBox Password;
        protected CheckBox RememberMe;
        protected HiddenField LoginToken;
        protected string LoginLogo => ConfigurationManager.AppSettings["LoginLogo"] ??
            (string.IsNullOrWhiteSpace(Brand?.Logo) ? "template/assets/img/logo.svg" : "login.aspx?organizationLogo=1");
        protected string OrganizationName => ConfigurationManager.AppSettings["LoginOrganizationName"] ?? Brand?.Name ?? "Pulse360";
        protected string LoginError => Message;
        protected override void OnInit(EventArgs e)
        {
            ViewStateUserKey = Token;
            base.OnInit(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            var logoutToken = Request.Form["LogoutToken"];
            if (Request.HttpMethod == "POST" && logoutToken != null)
            {
                SignOut(logoutToken);
                return;
            }

            if (!IsPostBack) LoginToken.Value = Token;
            RememberMe.InputAttributes["class"] = "form-check-input";
            RegisterAsyncTask(new PageAsyncTask(HandleLogin));
        }

        public OrganizationBrand Brand { get; private set; }

        public async Task HandleLogin()
        {
            NoCache();
            context.Response.Headers["Referrer-Policy"] = "no-referrer";
            var request = context.Request;
            try
            {
                // Branding is optional on databases restored without the organization module.
                try { Brand = auth.LoadBrand(); }
                catch (SqlException ex) when (ex.Number == 208 || ex.Number == 2812)
                {
                    System.Diagnostics.Trace.TraceWarning("Login branding unavailable ({0}).", ex.Number);
                }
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
                    if (account == null) AuthenticatedSession.Clear(context);
                    else Redirect(PageUrl(DashboardFile(account.Role)));
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Login database request failed ({0}).", ex.Number);
                Message = context.Request.IsLocal
                    ? "Check Web.Local.config and install St/HrmsProcedures.sql. For a fresh clone, see Setup-Development.ps1 in the README."
                    : "The login database is unavailable. Please try again.";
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

        protected void SignIn_Click(object sender, EventArgs e)
        {
            if (!context.Request.IsSecureConnection)
            {
                Message = "Open the HTTPS login page to sign in.";
                return;
            }
            if (!ValidForm(LoginToken.Value)) return;

            try
            {
                var login = new LoginModel
                {
                    Email = EmailAddress.Text,
                    Password = Password.Text,
                    RememberMe = RememberMe.Checked
                };
                Account account = auth.SignIn(login);
                FinishSignIn(account, login.RememberMe);
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Login database request failed ({0}).", ex.Number);
                Message = context.Request.IsLocal
                    ? "Check Web.Local.config and install St/HrmsProcedures.sql. For a fresh clone, see Setup-Development.ps1 in the README."
                    : "The login database is unavailable. Please try again.";
            }
        }

        private void FinishSignIn(Account account, bool rememberMe)
        {
            if (account == null) { Message = "The sign-in details don't match an active HRMS account."; return; }

            AuthenticatedSession.Create(context, account, rememberMe);
            Redirect(PageUrl(DashboardFile(account.Role)));
        }
    }

    public abstract class HrmsRequestController : HRMS_Main.Controllers.DashboardPage
    {
        protected override bool UsesPageController => true;
        protected HttpContext context => Context;
        protected readonly ILoginService auth = new LoginService();
        private const string FormToken = "HrmsFormToken";

        public string Message { get; protected set; }

        public string Token
        {
            get
            {
                if (context.Session[FormToken] == null) context.Session[FormToken] = Guid.NewGuid().ToString("N");
                return (string)context.Session[FormToken];
            }
        }

        protected Account CurrentAccount()
        {
            var session = AuthenticatedSession.Read(context);
            if (session == null) return null;

            var account = auth.FindAccount(session.UserId);
            if (account != null && account.Role == session.Role) return account;

            AuthenticatedSession.Clear(context);
            return null;
        }

        public static string DashboardFile(string role)
        {
            if (role == "Admin") return "admin.aspx";
            if (role == "Manager") return "manager.aspx";
            return "employee.aspx";
        }

        public void SignOut(string token)
        {
            if (!ValidForm(token)) return;

            AuthenticatedSession.Clear(context);
            context.Session.Abandon();
            Redirect(PageUrl("login.aspx"));
        }

        protected bool ValidForm(string token)
        {
            var expected = context.Session[FormToken] as string;
            if (expected != null && expected == token) return true;
            context.Response.StatusCode = 400;
            Message = "Refresh the page and try again.";
            return false;
        }

        protected void SendImage(bool allowed, string picture, string folder, string fallback)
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
            if (string.IsNullOrWhiteSpace(root) && folder == "Content/uploads")
                root = context.Server.MapPath("~/");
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

        protected static string PageUrl(string file) => VirtualPathUtility.ToAbsolute("~/" + file);

        protected void Redirect(string url)
        {
            context.Response.Redirect(url, false);
            context.Response.SuppressContent = true;
            context.ApplicationInstance.CompleteRequest();
        }

        protected void NoCache()
        {
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();
        }
    }
}
