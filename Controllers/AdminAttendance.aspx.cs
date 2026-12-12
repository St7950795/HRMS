using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Service;

namespace HRMS_Main.Controller
{
    public partial class AdminAttendance : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        IAdminAttendanceService attendanceService = new AdminAttendanceService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                BindDashboardSummary();
                BindDepartments();
                BindAttendanceList();
            }
        }

        private void BindDashboardSummary()
        {
            AdminAttendanceDashboardModel summary = attendanceService.GetTodayDashboard();

            lblTotalEmployees.Text = summary.TotalRecords.ToString();
            lblPresentCount.Text = summary.PresentDays.ToString();
            lblLateCount.Text = summary.LateCount.ToString();
            lblUninformedCount.Text = "0";
            lblHalfDayCount.Text = summary.HalfDays.ToString();
            lblAbsentCount.Text = summary.AbsentDays.ToString();
        }

        private void BindDepartments()
        {
            ddlDepartment.DataSource = attendanceService.GetDepartments();
            ddlDepartment.DataTextField = "Name";
            ddlDepartment.DataValueField = "DepartmentId";
            ddlDepartment.DataBind();

            ddlDepartment.Items.Insert(0, new ListItem("All Departments", ""));
        }

        private void BindAttendanceList()
        {
            List<AdminAttendanceModel> list = attendanceService.GetAdminAttendanceList();

            rptAttendance.DataSource = list;
            rptAttendance.DataBind();

            DateTime today = DateTime.Today;
            List<AdminAttendanceModel> todayAbsentees = list
                .Where(x => x.Date.Date == today &&
                            x.Status.Equals("Absent", StringComparison.OrdinalIgnoreCase))
                .Take(6)
                .ToList();

            rptAbsentAvatars.DataSource = todayAbsentees;
            rptAbsentAvatars.DataBind();
        }

        // Update Attendance Button Click (Same Page Modal Save)
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int attendanceId = int.Parse(hfAttendanceId.Value);
            DateTime parsedDate = DateTime.Parse(txtEditDate.Text);

            DateTime? checkInDt = null;
            if (!string.IsNullOrWhiteSpace(txtEditCheckIn.Text))
            {
                checkInDt = parsedDate.Date.Add(TimeSpan.Parse(txtEditCheckIn.Text));
            }

            DateTime? checkOutDt = null;
            if (!string.IsNullOrWhiteSpace(txtEditCheckOut.Text))
            {
                checkOutDt = parsedDate.Date.Add(TimeSpan.Parse(txtEditCheckOut.Text));
            }

            AdminAttendanceModel obj = new AdminAttendanceModel()
            {
                AttendanceId = attendanceId,
                Date = parsedDate,
                CheckIn = checkInDt,
                CheckOut = checkOutDt,
                BreakHours = string.IsNullOrWhiteSpace(txtEditBreak.Text) ? 0 : decimal.Parse(txtEditBreak.Text),
                Late = string.IsNullOrWhiteSpace(txtEditLate.Text) ? 0 : int.Parse(txtEditLate.Text),
                ProductionHours = string.IsNullOrWhiteSpace(txtEditProductionHours.Text) ? 0 : decimal.Parse(txtEditProductionHours.Text),
                Status = ddlEditStatus.SelectedValue
            };

            string msg = attendanceService.UpdateAttendance(obj);

            lblMessage.Text = msg;
            pnlMessage.Visible = true;

            BindDashboardSummary();
            BindAttendanceList();
        }

        protected void rptAttendance_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Label lblStatus = (Label)e.Item.FindControl("lblStatus");
                string status = lblStatus.Text.Trim().ToLower();

                if (status == "present")
                {
                    lblStatus.CssClass = "att-status-badge present";
                }
                else if (status == "half day")
                {
                    lblStatus.CssClass = "att-status-badge halfday";
                }
                else
                {
                    lblStatus.CssClass = "att-status-badge absent";
                }
            }
        }
    }
}