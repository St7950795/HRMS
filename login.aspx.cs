using System;
using System.Configuration;
using System.Globalization;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.Controllers;
using HRMS_Main.Models;

namespace HRMS_Main
{
    public partial class Login : Page
    {
        private LoginController controller;
        protected TextBox EmailAddress;
        protected TextBox Password;
        protected CheckBox RememberMe;
        protected HiddenField LoginToken;
        protected string LoginLogo => ConfigurationManager.AppSettings["LoginLogo"] ??
            (string.IsNullOrWhiteSpace(controller.Brand?.Logo) ? "template/assets/img/logo.svg" : "login.aspx?organizationLogo=1");
        protected string OrganizationName => ConfigurationManager.AppSettings["LoginOrganizationName"] ?? controller.Brand?.Name ?? "Pulse360";
        protected string LoginError => controller.Message;
        protected override void OnInit(EventArgs e)
        {
            controller = new LoginController(Context);
            ViewStateUserKey = controller.Token;
            base.OnInit(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            var logoutToken = Request.Form["LogoutToken"];
            if (Request.HttpMethod == "POST" && logoutToken != null)
            {
                controller.SignOut(logoutToken);
                return;
            }

            if (!IsPostBack) LoginToken.Value = controller.Token;
            RememberMe.InputAttributes["class"] = "form-check-input";
            RegisterAsyncTask(new PageAsyncTask(controller.HandleLogin));
        }

        protected void SignIn_Click(object sender, EventArgs e)
        {
            controller.SignIn(LoginToken.Value, EmailAddress, Password, RememberMe.Checked);
        }
    }

    internal sealed class AuthenticatedSession
    {
        private const string SessionKey = "HrmsAuthenticatedSession";

        private AuthenticatedSession(Account account)
        {
            UserId = account.Id;
            Role = account.Role;
            TicketKey = Guid.NewGuid().ToString("N");
        }

        internal int UserId { get; }
        internal string Role { get; }
        private string TicketKey { get; }

        internal static void Create(HttpContext context, Account account, bool rememberMe)
        {
            var session = new AuthenticatedSession(account);
            string userId = session.UserId.ToString(CultureInfo.InvariantCulture);
            var cookie = FormsAuthentication.GetAuthCookie(userId, rememberMe);
            var issued = FormsAuthentication.Decrypt(cookie.Value);
            var ticket = new FormsAuthenticationTicket(issued.Version, userId, issued.IssueDate, issued.Expiration,
                issued.IsPersistent, session.TicketKey, issued.CookiePath);
            cookie.Value = FormsAuthentication.Encrypt(ticket);

            context.Session.Clear();
            context.Session[SessionKey] = session;
            context.Response.Cookies.Set(cookie);
        }

        internal static AuthenticatedSession Read(HttpContext context)
        {
            var identity = context.User?.Identity as FormsIdentity;
            var session = context.Session?[SessionKey] as AuthenticatedSession;
            if (!context.Request.IsSecureConnection || identity == null || !identity.IsAuthenticated ||
                identity.Ticket.Expired || session == null ||
                identity.Name != session.UserId.ToString(CultureInfo.InvariantCulture) ||
                !string.Equals(identity.Ticket.UserData, session.TicketKey, StringComparison.Ordinal))
                return null;

            return session;
        }

        internal static void Clear(HttpContext context)
        {
            FormsAuthentication.SignOut();
            context.Session.Remove(SessionKey);
        }
    }
}
