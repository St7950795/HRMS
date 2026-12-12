using HRMS_Main.Controller;
using HRMS_Main.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_Main
{
    public partial class ProjectGrid : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var controller = new ProjectController(new ProjectService());

                rptProjectCards.DataSource = controller.GetProjects();
                rptProjectCards.DataBind();
            }
        }
    }
}