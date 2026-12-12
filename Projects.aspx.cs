using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.Controller;
using HRMS_Main.Service;

namespace HRMS_Main.WebForms
{
    public partial class Projects : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var controller = new ProjectController(new ProjectService());
                rptProjects.DataSource = controller.GetProjects();
                rptProjects.DataBind();
            }
        }

        protected void rptProjects_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int projectId;
            if (e.CommandName != "DeleteProject" ||
                !int.TryParse(Convert.ToString(e.CommandArgument), out projectId) ||
                projectId <= 0)
            {
                return;
            }

            try
            {
                var controller = new ProjectController(new ProjectService());

                if (!controller.DeleteProject(projectId))
                {
                    lblProjectActionError.Text =
                        "This project has linked records or has already been deleted.";
                    return;
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                lblProjectActionError.Text = "The project could not be deleted.";
                return;
            }

            Response.Redirect("~/Projects.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}