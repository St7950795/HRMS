using HRMS_Main.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_Main
{
    public partial class TaskBoard : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindBoard();
            }
        }

        private void BindBoard()
        {
            var taskService = new TaskService();
            var statuses = new[] { "Pending", "In Progress", "On Hold", "Completed" };

            var projects = taskService.GetTasks()
                .GroupBy(task => new { task.ProjectId, task.ProjectName })
                .OrderBy(project => project.Key.ProjectName)
                .Select(project => new
                {
                    ProjectName = project.Key.ProjectName,
                    Total = project.Count(),
                    Pending = project.Count(task => StatusKey(task.Status) == "PENDING"),
                    Completed = project.Count(task => StatusKey(task.Status) == "COMPLETED"),
                    Columns = statuses.Select(status => new
                    {
                        Name = status,
                        Tasks = project
                            .Where(task => StatusKey(task.Status) == StatusKey(status))
                            .ToList()
                    }).ToList()
                })
                .ToList();

            rptProjects.DataSource = projects;
            rptProjects.DataBind();
        }

        private static string StatusKey(string status)
        {
            return (status ?? string.Empty).Replace(" ", "").ToUpperInvariant();
        }
    }
}