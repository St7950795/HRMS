using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_Main
{
    public partial class WebForm1 : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Employee";

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect(DashboardUrl);
        }
    }
}
