using System;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.ViewModels;

namespace HRMS_Main.Controllers
{
    public class DashboardPage : Page
    {
        protected virtual bool UsesPageController => false;
        protected Dashboard Dashboard { get; private set; }
        protected virtual string RequiredRole => null;
        protected int? SignedInDepartmentId => Controller?.SignedInDepartmentId;
        private Profile contentProfile;
        public virtual string LogoutToken => Controller.Token;
        public virtual Profile SignedInProfile => Dashboard?.Profile ?? contentProfile;
        public bool IsAdmin => SidebarRole == "Admin";
        public virtual string SidebarRole => Dashboard?.Account.Role ?? (contentProfile != null ? RequiredRole : "Employee");
        public virtual string DashboardUrl => ResolveUrl(Dashboard == null && contentProfile == null
            ? AppRelativeVirtualPath : "~/" + HrmsController.DashboardPage(SidebarRole));
        protected TextBox DepartmentName;
        protected Repeater DepartmentRows;
        protected string DashboardMessage => Controller.Message;
        protected bool Preview => false;
        private HrmsController Controller { get; set; }
        protected HiddenField DashboardToken;
        private HiddenField ContentPageToken =>
            Master.FindControl("ContentPlaceHolder1").FindControl("ContentPageToken") as HiddenField;
        protected DropDownList YearFilter;
        protected DropDownList LeaveType;
        protected TextBox LeaveStart;
        protected TextBox LeaveEnd;
        protected TextBox LeaveReason;
        protected TextBox ProjectName;
        protected TextBox ProjectClient;
        protected TextBox ProjectStart;
        protected TextBox ProjectEnd;
        protected TextBox ProjectDescription;
        protected Repeater LeaveRows;
        protected Repeater TaskRows;

        protected override void OnInit(EventArgs e)
        {
            if (UsesPageController) { base.OnInit(e); return; }
            Controller = new HrmsController(Context);
            ViewStateUserKey = Controller.Token;
            if (RequiredRole == null)
            {
                base.OnInit(e);
                Dashboard = Controller.HandleDashboard(Path.GetFileName(AppRelativeVirtualPath));
                return;
            }

            if (RequiredRole != "Admin" && RequiredRole != "Manager" && RequiredRole != "Employee")
                throw new InvalidOperationException("RequiredRole must be Admin, Manager, or Employee.");

            contentProfile = Controller.HandleContentPage(RequiredRole);
            if (contentProfile == null)
                Response.End();

            base.OnInit(e);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (UsesPageController || IsPostBack || SignedInProfile == null) return;

            if (Dashboard == null)
            {
                var token = ContentPageToken;
                if (token != null) token.Value = Controller.Token;
                return;
            }

            DashboardToken.Value = Controller.Token;
            if (DepartmentRows != null)
            {
                DepartmentRows.DataSource = Controller.ListDepartments();
                DepartmentRows.DataBind();
                return;
            }
            for (int year = Math.Max(DateTime.Today.Year + 1, Dashboard.Year);
                year >= Math.Min(DateTime.Today.Year - 5, Dashboard.Year); year--)
            {
                YearFilter.Items.Add(year.ToString());
            }
            YearFilter.SelectedValue = Dashboard.Year.ToString();
            LeaveType.DataSource = Dashboard.LeaveTypes;
            LeaveType.DataBind();
            LeaveRows.DataSource = Dashboard.Leaves;
            LeaveRows.DataBind();
            TaskRows.DataSource = Dashboard.Tasks;
            TaskRows.DataBind();
        }

        protected void Filter_Click(object sender, EventArgs e) =>
            Controller.FilterDashboard(DashboardToken.Value, YearFilter.SelectedValue);

        protected void ExportPdf_Click(object sender, EventArgs e) =>
            Controller.ExportAdminReport(DashboardToken.Value, Dashboard, true);

        protected void ExportExcel_Click(object sender, EventArgs e) =>
            Controller.ExportAdminReport(DashboardToken.Value, Dashboard, false);

        protected void Export_Click(object sender, EventArgs e) =>
            Controller.ExportDashboard(DashboardToken.Value, Dashboard);

        protected void AddDepartment_Click(object sender, EventArgs e) =>
            Controller.AddDepartment(DashboardToken.Value, DepartmentName.Text);

        protected void SignOut_Click(object sender, EventArgs e) =>
            Controller.SignOut(RequiredRole == null ? DashboardToken.Value : ContentPageToken?.Value);

        protected void CheckIn_Click(object sender, EventArgs e) =>
            Controller.RecordAttendance(DashboardToken.Value, false);

        protected void CheckOut_Click(object sender, EventArgs e) =>
            Controller.RecordAttendance(DashboardToken.Value, true);

        protected void RequestLeave_Click(object sender, EventArgs e) =>
            Controller.RequestLeave(DashboardToken.Value, LeaveType.SelectedValue, LeaveStart.Text, LeaveEnd.Text, LeaveReason.Text);

        protected void AddProject_Click(object sender, EventArgs e) =>
            Controller.AddProject(DashboardToken.Value, ProjectName.Text, ProjectClient.Text,
                ProjectDescription.Text, ProjectStart.Text, ProjectEnd.Text);

        protected void LeaveRows_ItemCommand(object sender, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Approve" || e.CommandName == "Reject")
                Controller.DecideLeave(DashboardToken.Value, Convert.ToString(e.CommandArgument), e.CommandName == "Approve");
        }

        protected void TaskRows_ItemCommand(object sender, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Complete")
                Controller.CompleteTask(DashboardToken.Value, Convert.ToString(e.CommandArgument));
        }

        protected bool CanReviewLeave(LeaveRow row) =>
            (Dashboard.Account.Role == "Admin" || Dashboard.Account.Role == "Manager") &&
            row.UserId != Dashboard.Account.Id && row.Status == "Pending";
    }
}
