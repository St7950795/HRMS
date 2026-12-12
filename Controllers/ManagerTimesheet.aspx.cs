using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace HRMS_Main.Controller
{
    public class ManagerTimesheetRow
    {
        public int TimesheetId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeImage { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ProjectName { get; set; }
        public decimal WorkHours { get; set; }
        public string Status { get; set; }
    }

    public partial class ManagerTimesheet : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Manager";

        private readonly string cs = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                BindProjectsDropdown();
                BindTimesheetsGrid();
            }
        }

        private void ShowMessage(string msg, string cssClass)
        {
            lblMessage.Text = msg;
            lblMessage.CssClass = "alert " + cssClass + " d-block";
            pnlMessage.Visible = true;
        }

        private void BindProjectsDropdown()
        {
            ddlProjects.Items.Clear();
            ddlProjects.Items.Add(new ListItem("Projects", ""));

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT DISTINCT ProjectName FROM Timesheets WHERE ProjectName IS NOT NULL AND LTRIM(RTRIM(ProjectName)) <> '' ORDER BY ProjectName";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string proj = dr["ProjectName"].ToString().Trim();
                        ddlProjects.Items.Add(new ListItem(proj, proj));
                    }
                }
            }
        }

        private void BindTimesheetsGrid()
        {
            List<ManagerTimesheetRow> list = new List<ManagerTimesheetRow>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT t.TimesheetId,
                           ISNULL(u.FullName, 'Employee') AS EmployeeName,
                           ISNULL(u.ProfileImage, '') AS EmployeeImage,
                           t.CreatedAt,
                           t.ProjectName,
                           t.WorkHours,
                           ISNULL(t.Status, 'Pending') AS Status
                    FROM Timesheets t
                    LEFT JOIN Users u ON t.UserId = u.UserId
                    ORDER BY t.CreatedAt DESC, t.TimesheetId DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new ManagerTimesheetRow
                        {
                            TimesheetId = Convert.ToInt32(dr["TimesheetId"]),
                            EmployeeName = dr["EmployeeName"].ToString(),
                            EmployeeImage = dr["EmployeeImage"].ToString(),
                            CreatedAt = Convert.ToDateTime(dr["CreatedAt"]),
                            ProjectName = dr["ProjectName"].ToString(),
                            WorkHours = Convert.ToDecimal(dr["WorkHours"]),
                            Status = dr["Status"].ToString()
                        });
                    }
                }
            }

            rptTimesheets.DataSource = list;
            rptTimesheets.DataBind();
        }

        protected void btnApproveSelected_Click(object sender, EventArgs e)
        {
            UpdateSelectedTimesheetsStatus("Approved");
        }

        protected void btnRejectSelected_Click(object sender, EventArgs e)
        {
            UpdateSelectedTimesheetsStatus("Rejected");
        }

        private void UpdateSelectedTimesheetsStatus(string newStatus)
        {
            List<int> selectedIds = new List<int>();

            foreach (RepeaterItem item in rptTimesheets.Items)
            {
                CheckBox chk = item.FindControl("chkSelect") as CheckBox;
                HiddenField hf = item.FindControl("hfTimesheetId") as HiddenField;

                if (chk != null && chk.Checked && hf != null)
                {
                    int id;
                    if (int.TryParse(hf.Value, out id))
                    {
                        selectedIds.Add(id);
                    }
                }
            }

            if (selectedIds.Count == 0)
            {
                ShowMessage("Please select at least one timesheet.", "alert-warning");
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                foreach (int id in selectedIds)
                {
                    SqlCommand cmd = new SqlCommand("UPDATE Timesheets SET Status = @Status WHERE TimesheetId = @TimesheetId", con);
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@TimesheetId", id);
                    cmd.ExecuteNonQuery();
                }
            }

            BindTimesheetsGrid();
            ShowMessage(selectedIds.Count + " timesheet(s) marked as " + newStatus + ".", "alert-success");
        }

        protected string GetEmployeeImageUrl(object imageObj)
        {
            string img = imageObj == null ? "" : imageObj.ToString().Trim();
            if (string.IsNullOrEmpty(img))
            {
                return ResolveUrl("~/assets/img/users/user-32.jpg");
            }
            if (img.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                img.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                img.StartsWith("/"))
            {
                return img;
            }
            if (img.StartsWith("~/"))
            {
                return ResolveUrl(img);
            }
            return ResolveUrl("~/" + img.TrimStart('/'));
        }

        protected string GetEmployeeInitials(object nameObj)
        {
            string name = nameObj == null ? "" : nameObj.ToString().Trim();
            if (string.IsNullOrEmpty(name)) return "EM";

            string[] parts = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
            {
                return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpperInvariant();
            }
            return (parts[0][0].ToString() + parts[parts.Length - 1][0].ToString()).ToUpperInvariant();
        }
    }
}