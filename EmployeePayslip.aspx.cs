using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;

namespace HRMS_Main.Controller
{
    public class EmpPayslipListRow
    {
        public int PayslipId { get; set; }
        public int UserId { get; set; }
        public string Month { get; set; }
        public int Year { get; set; }
        public DateTime GeneratedOn { get; set; }
        public string DepartmentName { get; set; }
        public string DesignationName { get; set; }
    }

    public partial class EmployeePayslip : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Employee";

        private readonly string cs = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                BindYearsFromDb();
                BindPayslipsList(null, null);
            }
        }

        public int GetLoggedInUserId()
        {
            return SignedInProfile != null ? SignedInProfile.Id : 0;
        }

        private int GetMonthNumber(string monthName)
        {
            if (string.IsNullOrWhiteSpace(monthName))
            {
                return 0;
            }

            switch (monthName.Trim().ToLowerInvariant())
            {
                case "january": return 1;
                case "february": return 2;
                case "march": return 3;
                case "april": return 4;
                case "may": return 5;
                case "june": return 6;
                case "july": return 7;
                case "august": return 8;
                case "september": return 9;
                case "october": return 10;
                case "november": return 11;
                case "december": return 12;
                default: return 0;
            }
        }

        private List<EmpPayslipListRow> GetEmployeePayslips()
        {
            int userId = GetLoggedInUserId();
            List<EmpPayslipListRow> list = new List<EmpPayslipListRow>();

            if (userId <= 0)
            {
                return list;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_GetTransactionHistory", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        int rowUserId = Convert.ToInt32(dr["UserId"]);
                        if (rowUserId == userId)
                        {
                            EmpPayslipListRow obj = new EmpPayslipListRow();
                            obj.PayslipId = Convert.ToInt32(dr["PayslipId"]);
                            obj.UserId = rowUserId;
                            obj.Month = dr["Month"].ToString();
                            obj.Year = Convert.ToInt32(dr["Year"]);
                            obj.GeneratedOn = Convert.ToDateTime(dr["GeneratedOn"]);
                            obj.DepartmentName = dr["DepartmentName"].ToString();
                            obj.DesignationName = dr["DesignationName"].ToString();
                            list.Add(obj);
                        }
                    }
                }
            }

            return list
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => GetMonthNumber(x.Month))
                .ThenByDescending(x => x.PayslipId)
                .ToList();
        }

        private void BindYearsFromDb()
        {
            ddlYear.Items.Clear();
            ddlYear.Items.Add(new ListItem("Select Year", ""));

            HashSet<int> yearSet = new HashSet<int>();
            for (int y = 2000; y <= 2026; y++)
            {
                yearSet.Add(y);
            }

            List<EmpPayslipListRow> list = GetEmployeePayslips();
            foreach (var item in list)
            {
                if (item.Year > 0)
                {
                    yearSet.Add(item.Year);
                }
            }

            foreach (int year in yearSet.OrderByDescending(y => y))
            {
                ddlYear.Items.Add(new ListItem(year.ToString(), year.ToString()));
            }
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            string month = string.IsNullOrWhiteSpace(ddlMonth.SelectedValue)
                ? null
                : ddlMonth.SelectedValue;

            int? year = null;
            int parsedYear;
            if (int.TryParse(ddlYear.SelectedValue, out parsedYear) && parsedYear > 0)
            {
                year = parsedYear;
            }

            BindPayslipsList(month, year);
        }

        private void BindPayslipsList(string month, int? year)
        {
            List<EmpPayslipListRow> list = GetEmployeePayslips();

            if (!string.IsNullOrWhiteSpace(month))
            {
                list = list
                    .Where(x => string.Equals(x.Month, month, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (year.HasValue)
            {
                list = list
                    .Where(x => x.Year == year.Value)
                    .ToList();
            }

            if (list.Count > 0)
            {
                lblEmptyMessage.Visible = false;
                pnlPayslipRecords.Visible = true;
                rptPayslips.DataSource = list;
                rptPayslips.DataBind();
            }
            else
            {
                lblEmptyMessage.Text = "No payslips available.";
                lblEmptyMessage.Visible = true;
                pnlPayslipRecords.Visible = false;
                rptPayslips.DataSource = null;
                rptPayslips.DataBind();
            }
        }
    }
}