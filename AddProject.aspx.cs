using HRMS_Main.Controller;
using HRMS_Main.Models;
using HRMS_Main.Service;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;


namespace HRMS_Main
{
    public partial class AddProject : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        protected void Page_Load(object sender, EventArgs e)
        {
            int? projectId;
            if (!TryGetProjectId(out projectId))
            {
                lblSaveError.Text = "Invalid project ID.";
                btnSaveProject.Enabled = false;
                return;
            }

            if (projectId.HasValue)
            {
                Title = "Edit Project";
                projectFormTitle.InnerText = "Edit Project";
            }

            if (IsPostBack)
            {
                return;
            }

            var service = new ProjectService();

            try
            {
                LoadTeamMembers(service, projectId);
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                lblSaveError.Text = "The team members could not be loaded.";
                btnSaveProject.Enabled = false;
                return;
            }

            if (!projectId.HasValue)
            {
                return;
            }

            NewProject project;
            try
            {
                var controller = new ProjectController(service);
                project = controller.GetProjectForEdit(projectId.Value);
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                lblSaveError.Text = "The project could not be loaded.";
                btnSaveProject.Enabled = false;
                return;
            }

            if (project == null)
            {
                lblSaveError.Text = "Project not found.";
                btnSaveProject.Enabled = false;
                return;
            }

            txtProjectName.Text = project.ProjectName;
            txtClientName.Text = project.ClientName;
            txtDescription.Text = project.Description;
            txtManagerName.Text = project.ManagerName;
            txtStartDate.Text = project.StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            txtEndDate.Text = project.EndDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            txtProjectValue.Text = project.ProjectValue.ToString("R", CultureInfo.InvariantCulture);

            SelectSavedValue(ddlPriority, project.Priority);
            SelectSavedValue(ddlPriceType, project.PriceType);
            SelectSavedValue(ddlStatus, project.Status);
        }

        private void LoadTeamMembers(ProjectService service, int? projectId)
        {
            using (DataTable employees = service.GetProjectTeamOptions(projectId))
            {
                cblTeamMembers.Items.Clear();

                foreach (DataRow employee in employees.Rows)
                {
                    var item = new ListItem(
                        HttpUtility.HtmlEncode(Convert.ToString(employee["EmployeeName"])),
                        Convert.ToString(employee["UserId"], CultureInfo.InvariantCulture))
                    {
                        Selected = (bool)employee["IsSelected"]
                    };

                    cblTeamMembers.Items.Add(item);
                }
            }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            Page.Form.Enctype = "multipart/form-data";
        }

        private string SaveUpload(FileUpload upload, bool isLogo)
        {
            if (!upload.HasFile)
                return null;

            HttpPostedFile file = upload.PostedFile;
            string extension = (Path.GetExtension(file.FileName) ?? "").ToLowerInvariant();
            int maxBytes = (isLogo ? 1 : 2) * 1024 * 1024;

            if (file.ContentLength > maxBytes)
            {
                throw new InvalidDataException(isLogo
                    ? "The project logo must be 1 MB or smaller."
                    : "The PDF must be 2 MB or smaller.");
            }

            Stream input = file.InputStream;
            bool valid = isLogo
                ? (extension == ".png" &&
                   HasSignature(input, 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A))
                  || ((extension == ".jpg" || extension == ".jpeg") &&
                      HasSignature(input, 0xFF, 0xD8, 0xFF))
                : extension == ".pdf" &&
                  HasSignature(input, 0x25, 0x50, 0x44, 0x46, 0x2D);

            if (!valid)
            {
                throw new InvalidDataException(isLogo
                    ? "Choose a PNG or JPEG for the project logo."
                    : "Choose a PDF for the project attachment.");
            }

            string folder = isLogo ? "uploads/logos" : "App_Data/ProjectUploads/files";
            string diskFolder = Server.MapPath("~/" + folder);
            Directory.CreateDirectory(diskFolder);

            string fileName = Guid.NewGuid().ToString("N") + extension;
            file.SaveAs(Path.Combine(diskFolder, fileName));

            return folder + "/" + fileName;
        }

        private static bool HasSignature(Stream input, params byte[] signature)
        {
            input.Position = 0;

            try
            {
                foreach (byte expected in signature)
                {
                    if (input.ReadByte() != expected)
                        return false;
                }

                return true;
            }
            finally
            {
                input.Position = 0;
            }
        }

        protected void btnSaveProject_Click(object sender, EventArgs e)
        {
            lblSaveError.Text = string.Empty;

            int? projectId;
            if (!TryGetProjectId(out projectId))
            {
                lblSaveError.Text = "Invalid project ID.";
                return;
            }

            var project = new NewProject
            {
                ProjectId = projectId,
                ProjectName = txtProjectName.Text.Trim(),
                ClientName = txtClientName.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Priority = ddlPriority.SelectedValue,
                PriceType = ddlPriceType.SelectedValue,
                Status = ddlStatus.SelectedValue,
                ManagerName = txtManagerName.Text.Trim()
            };

            if (project.ProjectName.Length == 0 ||
                project.ClientName.Length == 0 ||
                project.Description.Length == 0 ||
                project.ManagerName.Length == 0)
            {
                lblSaveError.Text = "Enter the project name, client name, description, and manager name.";
                return;
            }

            if (project.Priority.Length == 0 ||
                project.PriceType.Length == 0 ||
                project.Status.Length == 0)
            {
                lblSaveError.Text = "Select a priority, currency, and status.";
                return;
            }

            if (project.ProjectName.Length > 255 ||
                project.ClientName.Length > 255 ||
                project.Description.Length > 1000)
            {
                lblSaveError.Text = "Project and client names can be up to 255 characters. Description can be up to 1,000.";
                return;
            }

            DateTime startDate;
            DateTime endDate;

            if (!DateTime.TryParseExact(txtStartDate.Text, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate) ||
                !DateTime.TryParseExact(txtEndDate.Text, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out endDate))
            {
                lblSaveError.Text = "Enter a valid start date and end date.";
                return;
            }

            if (endDate < startDate)
            {
                lblSaveError.Text = "End date must be on or after the start date.";
                return;
            }

            double projectValue;
            if (!double.TryParse(txtProjectValue.Text.Trim(),
                    NumberStyles.Float, CultureInfo.InvariantCulture, out projectValue) ||
                double.IsNaN(projectValue) || double.IsInfinity(projectValue) || projectValue < 0)
            {
                lblSaveError.Text = "Enter a valid project value, for example 15000.50.";
                return;
            }

            project.StartDate = startDate;
            project.EndDate = endDate;
            project.ProjectValue = projectValue;
            project.TeamMemberIds = cblTeamMembers.Items.Cast<ListItem>()
                .Where(item => item.Selected)
                .Select(item => int.Parse(item.Value, CultureInfo.InvariantCulture))
                .ToArray();

            try
            {
                project.LogoPath = SaveUpload(fuProjectLogo, isLogo: true);
                project.FilePath = SaveUpload(fuProjectFile, isLogo: false);
            }
            catch (InvalidDataException ex)
            {
                RemoveUpload(project.LogoPath);
                lblSaveError.Text = ex.Message;
                return;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                RemoveUpload(project.LogoPath);
                System.Diagnostics.Trace.TraceError(ex.ToString());
                lblSaveError.Text = "The upload could not be saved. Check the upload folder permissions.";
                return;
            }

            try
            {
                var controller = new ProjectController(new ProjectService());
                controller.AddProject(project);
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                lblSaveError.Text = ex.Number == 50002
                    ? "This project no longer exists."
                    : "The project could not be saved. Check the application log for details.";
                return;
            }

            Response.Redirect("~/Projects.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void RemoveUpload(string path)
        {
            if (string.IsNullOrEmpty(path))
                return;

            try
            {
                File.Delete(Server.MapPath("~/" + path));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
            }
        }


        private bool TryGetProjectId(out int? projectId)
        {
            projectId = null;
            string rawId = Request.QueryString["id"];

            if (rawId == null)
            {
                return true;
            }

            int parsedId;
            if (!int.TryParse(rawId, NumberStyles.None, CultureInfo.InvariantCulture, out parsedId) ||
                parsedId <= 0)
            {
                return false;
            }

            projectId = parsedId;
            return true;
        }

        private static void SelectSavedValue(DropDownList dropdown, string value)
        {
            if (dropdown.Items.FindByValue(value) == null)
            {
                dropdown.Items.Add(new ListItem(value, value));
            }

            dropdown.SelectedValue = value;
        }
    }
}
