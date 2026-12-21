using System;
using System.Configuration;
using System.IO;
using System.Web;
using HRMS_Main.Interfaces;
using HRMS_Main.Models;
using HRMS_Main.Services;

namespace HRMS_Main.Controllers
{
    public abstract class HrmsRequestController
    {
        protected readonly HttpContext context;
        protected readonly IAuthService auth = new AuthService();
        private const string FormToken = "HrmsFormToken";

        protected HrmsRequestController(HttpContext context)
        {
            this.context = context;
        }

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

        public static string DashboardPage(string role)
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
