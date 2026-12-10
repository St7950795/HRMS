using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.Controllers;

namespace HRMS_Main
{
    public partial class Login : Page
    {
        private HrmsController controller;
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
            controller = new HrmsController(Context);
            ViewStateUserKey = controller.Token;
            base.OnInit(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoginToken.Value = controller.Token;
            RememberMe.InputAttributes["class"] = "form-check-input";
            RegisterAsyncTask(new PageAsyncTask(controller.HandleLogin));
        }

        protected void SignIn_Click(object sender, EventArgs e)
        {
            controller.SignIn(LoginToken.Value, EmailAddress.Text, Password.Text, RememberMe.Checked);
        }
    }
}
