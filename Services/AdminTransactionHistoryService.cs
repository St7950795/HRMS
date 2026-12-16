using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class AdminTransactionHistoryService : IAdminTransactionHistoryService, IDisposable
    {
        SqlConnection conn;

        public AdminTransactionHistoryService()
        {
            string connStr;
            if (ConfigurationManager.ConnectionStrings["dbconn"] != null)
                connStr = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            else
                connStr = Database.ConnectionString;

            conn = new SqlConnection(connStr);
            conn.Open();
            HttpContext.Current?.DisposeOnPipelineCompleted(conn);
        }

        public void Dispose()
        {
            conn.Dispose();
        }

        private static string SqlText(string value)
        {
            if (value == null) return "NULL";
            return "N'" + value.Replace("'", "''") + "'";
        }

        private string[] _departmentsCache;
        private string[] _designationsCache;

        private void LoadFiltersFromSp()
        {
            List<string> depts = new List<string>();
            List<string> desigs = new List<string>();

            string q = "exec dbo.sp_Payroll_GetTransactionFilters";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    depts.Add(r["DepartmentName"].ToString().Trim());
                }

                if (r.NextResult())
                {
                    while (r.Read())
                    {
                        desigs.Add(r["DesignationName"].ToString().Trim());
                    }
                }
            }

            _departmentsCache = depts.ToArray();
            _designationsCache = desigs.ToArray();
        }

        public List<string> GetDistinctDepartments()
        {
            if (_departmentsCache == null) LoadFiltersFromSp();
            return new List<string>(_departmentsCache);
        }

        public List<string> GetDistinctDesignations()
        {
            if (_designationsCache == null) LoadFiltersFromSp();
            return new List<string>(_designationsCache);
        }

        public List<PayslipTransactionItemModel> GetPayslipTransactions(
            string month,
            int? year,
            string department,
            string designation)
        {
            List<PayslipTransactionItemModel> list = new List<PayslipTransactionItemModel>();

            string monthSql = SqlText(string.IsNullOrWhiteSpace(month) ? null : month.Trim());
            string yearSql = year.HasValue ? year.ToString() : "NULL";
            string departmentSql = SqlText(string.IsNullOrWhiteSpace(department) ? null : department.Trim());
            string designationSql = SqlText(string.IsNullOrWhiteSpace(designation) ? null : designation.Trim());
            string q = $"exec dbo.sp_Payroll_GetTransactionHistory {monthSql}, {yearSql}, {departmentSql}, " +
                       $"{designationSql}, NULL, NULL, NULL";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    string m = r["Month"].ToString();
                    int y = int.Parse(r["Year"].ToString());

                    list.Add(new PayslipTransactionItemModel
                    {
                        PayslipId = int.Parse(r["PayslipId"].ToString()),
                        UserId = int.Parse(r["UserId"].ToString()),
                        EmployeeName = r["EmployeeName"].ToString(),
                        DesignationName = r["DesignationName"].ToString(),
                        ProfilePicture = r["ProfilePicture"].ToString(),
                        Email = r["Email"].ToString(),
                        PhoneNumber = r["PhoneNumber"].ToString(),
                        DepartmentName = r["DepartmentName"].ToString(),
                        GeneratedDate = Convert.ToDateTime(r["GeneratedDate"]),
                        Month = m,
                        Year = y,
                        MonthYearDisplay = m + " / " + y,
                        TotalSalary = decimal.Parse(r["TotalSalary"].ToString()),
                        NetSalary = decimal.Parse(r["NetSalary"].ToString()),
                        PayslipPath = r["PayslipPath"].ToString()
                    });
                }
            }

            return list;
        }

        public string DeletePayslipTransaction(int payslipId)
        {
            string q = $"exec dbo.sp_Payroll_DeleteTransaction {payslipId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    return r["Message"].ToString();
                }
            }

            return "Payslip deleted successfully.";
        }
    }
}
