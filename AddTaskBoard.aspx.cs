using HRMS_Main.Service;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace HRMS_Main
{
    public partial class AddTaskBoard : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        
            private readonly TaskService taskService = new TaskService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            ddlProject.DataSource = taskService.GetActiveTaskBoardProjects();
            ddlProject.DataTextField = "ProjectName";
            ddlProject.DataValueField = "ProjectId";
            ddlProject.DataBind();
            ddlProject.Items.Insert(0, new ListItem("Select Project", ""));

            ddlTask.Items.Add(new ListItem("Select a project first", ""));
            ddlTask.Enabled = false;
        }

        protected void ddlProject_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            ddlTask.Items.Clear();
            ddlTask.Enabled = false;

            int projectId;
            if (!int.TryParse(ddlProject.SelectedValue, out projectId))
            {
                ddlTask.Items.Add(new ListItem("Select a project first", ""));
                return;
            }

            var tasks = taskService.GetTasks()
                .Where(task => task.ProjectId == projectId)
                .OrderBy(task => task.Title)
                .ToList();

            ddlTask.DataSource = tasks;
            ddlTask.DataTextField = "Title";
            ddlTask.DataValueField = "TaskId";
            ddlTask.DataBind();

            ddlTask.Enabled = tasks.Count > 0;
            string prompt = ddlTask.Enabled ? "Select Task" : "No tasks in this project";
            ddlTask.Items.Insert(0, new ListItem(prompt, ""));
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            int projectId;
            int taskId;
            if (!int.TryParse(ddlProject.SelectedValue, out projectId) ||
                !int.TryParse(ddlTask.SelectedValue, out taskId))
            {
                lblMessage.Text = "Select a project and a task.";
                return;
            }

            int percentage;
            if (!int.TryParse(txtPercentage.Text, out percentage) ||
                percentage < 0 || percentage > 100)
            {
                lblMessage.Text = "Enter a whole number from 0 to 100.";
                return;
            }

            DateTime dueDate;
            if (!DateTime.TryParseExact(txtDueDate.Text, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out dueDate))
            {
                lblMessage.Text = "Select a valid due date.";
                return;
            }

            try
            {
                taskService.SaveTaskBoardProgress(projectId, taskId, percentage, dueDate);
            }
            catch (SqlException ex) when (ex.Number == 50003)
            {
                lblMessage.Text = "The selected task no longer belongs to this project.";
                return;
            }

            Response.Redirect(ResolveUrl("TaskBoard.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
        }

    }
    }
