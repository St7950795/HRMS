using HRMS_Main.Controller;
using HRMS_Main.Service;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_Main
{
    public partial class AddTask : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Form.Enctype = "multipart/form-data";

            if (!IsPostBack)
            {
                var controller = new ProjectController(new ProjectService());

                ddlProject.DataSource = controller.GetProjects()
                    .Where(project => string.Equals(
                        project.Status, "Active", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(project => project.ProjectName)
                    .ToList();

                ddlProject.DataTextField = "ProjectName";
                ddlProject.DataValueField = "ProjectId";
                ddlProject.DataBind();
                ddlProject.Items.Insert(0, new ListItem("Select a project", ""));
            }
        }

        protected void SaveTask_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            string title = txtTitle.Text.Trim();
            string description = txtDescription.Text.Trim();

            if (title.Length == 0 || title.Length > 255 ||
                description.Length == 0 || description.Length > 1000)
            {
                ShowError("Enter a title of up to 255 characters and a description of up to 1,000 characters.");
                return;
            }

            if (!int.TryParse(ddlProject.SelectedValue, out int projectId) ||
                !DateTime.TryParseExact(txtDeadline.Text, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime deadline) ||
                ddlStatus.SelectedValue == "" || ddlPriority.SelectedValue == "")
            {
                ShowError("Select a project, due date, status, and priority.");
                return;
            }

            if (!fuAttachment.HasFile)
            {
                ShowError("Select an attachment.");
                return;
            }

            string folder = Server.MapPath("~/App_Data/TaskAttachments");
            string storedName = Guid.NewGuid().ToString("N");
            string physicalPath = Path.Combine(folder, storedName);
            string filePath = "~/App_Data/TaskAttachments/" + storedName;

            try
            {
                Directory.CreateDirectory(folder);
                fuAttachment.SaveAs(physicalPath);

                var controller = new TaskController(new TaskService());
                controller.AddTask(projectId, title, description, ddlStatus.SelectedValue,
                    ddlPriority.SelectedValue, deadline, filePath);
            }
            catch (SqlException ex) when (ex.Number >= 50001 && ex.Number <= 50005)
            {
                File.Delete(physicalPath);
                ShowError("Check the task details and choose an active project. Select the attachment again before saving.");
                return;
            }

            Response.Redirect("Tasks.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }
    }
}