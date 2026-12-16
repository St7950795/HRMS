using System;
using System.Globalization;
using System.Web;
using System.Web.Security;
using HRMS_Main.Models;

namespace HRMS_Main
{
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
