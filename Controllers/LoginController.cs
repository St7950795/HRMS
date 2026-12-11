using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI.WebControls;
using HRMS_Main.Models;

namespace HRMS_Main.Controllers
{
    internal sealed class LoginController : HrmsRequestController
    {
        private const string GoogleState = "GoogleLoginState";

        internal LoginController(HttpContext context) : base(context)
        {
        }

        public OrganizationBrand Brand { get; private set; }
        public string LoginDestination { get; private set; }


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
                    if (account == null) AuthenticatedSession.Clear(context);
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

        public void SignIn(string token, TextBox emailAddress, TextBox password, bool rememberMe)
        {
            if (!context.Request.IsSecureConnection)
            {
                Message = "Open the HTTPS login page to sign in.";
                return;
            }
            if (!ValidForm(token)) return;

            try
            {
                var login = new LoginRequest { Email = emailAddress.Text, Password = password.Text, RememberMe = rememberMe };
                FinishSignIn(auth.SignIn(login), login.RememberMe);
            }
            catch (SqlException ex)
            {
                Trace.TraceError("Login database request failed ({0}).", ex.Number);
                Message = "The login database is unavailable. Please try again.";
            }
        }

        private void FinishSignIn(Account account, bool rememberMe)
        {
            if (account == null) { Message = "The sign-in details don't match an active HRMS account."; return; }

            AuthenticatedSession.Create(context, account, rememberMe);
            LoginDestination = PageUrl(DashboardPage(account.Role));
        }
    }
}
