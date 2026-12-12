using HRMS_Main.Controller;
using HRMS_Main.Service;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_Main
{
    public partial class Tasks : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        private string SelectedPriority
        {
            get { return (string)(ViewState["SelectedPriority"] ?? "All"); }
            set { ViewState["SelectedPriority"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDashboard();
            }
        }

        protected void Priority_Command(object sender, CommandEventArgs e)
        {
            SelectedPriority = Convert.ToString(e.CommandArgument);
            BindDashboard();
        }

        protected void DueDate_Changed(object sender, EventArgs e)
        {
            BindDashboard();
        }

        private void BindDashboard()
        {
            DateTime parsedDate;
            DateTime? dueDate = DateTime.TryParseExact(
                txtDueDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out parsedDate)
                ? parsedDate
                : (DateTime?)null;

            var controller = new TaskController(new TaskService());
            var projects = controller.GetTaskDashboard(SelectedPriority, dueDate);

            rptProjects.DataSource = projects;
            rptProjects.DataBind();

            rptProgress.DataSource = projects;
            rptProgress.DataBind();

            pnlEmpty.Visible = projects.Count == 0;

            foreach (var button in new[] { btnAll, btnHigh, btnMedium, btnLow })
            {
                bool selected = button.CommandArgument == SelectedPriority;
                button.CssClass = selected ? "btn btn-sm active" : "btn btn-sm";
                button.Attributes["aria-current"] = selected ? "true" : "false";
            }
        }

        protected string ProgressWidth(object percentage)
        {
            return Convert.ToDecimal(percentage).ToString("0.##", CultureInfo.InvariantCulture);
        }

        protected string ProjectLogoUrl(object value)
        {
            string path = Convert.ToString(value).Trim().Replace('\\', '/').TrimStart('~', '/');

            if (path.StartsWith("wwwroot/", StringComparison.OrdinalIgnoreCase))
            {
                path = path.Substring("wwwroot/".Length);
            }

            return ResolveUrl("~/" + path);
        }
    }
}