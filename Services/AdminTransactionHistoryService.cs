using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class AdminTransactionHistoryService : IAdminTransactionHistoryService
    {
        SqlConnection conn;

        public AdminTransactionHistoryService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public List<string> GetDistinctDepartments()
        {
            var list = new List<string>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_Payroll_GetTransactionFilters", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(r["DepartmentName"].ToString().Trim());
            }
            r.Close();
            return list;
        }

        public List<string> GetDistinctDesignations()
        {
            var list = new List<string>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_Payroll_GetTransactionFilters", conn);
            SqlDataReader r = cmd.ExecuteReader();
            if (r.NextResult())
            {
                while (r.Read())
                {
                    list.Add(r["DesignationName"].ToString().Trim());
                }
            }
            r.Close();
            return list;
        }

        public List<PayslipTransactionItemModel> GetPayslipTransactions(string month, int? year, string department, string designation)
        {
            var list = new List<PayslipTransactionItemModel>();
            string m = string.IsNullOrWhiteSpace(month) ? "NULL" : "'" + month.Trim().Replace("'", "''") + "'";
            string y = year.HasValue ? year.Value.ToString() : "NULL";
            string dept = string.IsNullOrWhiteSpace(department) ? "NULL" : "'" + department.Trim().Replace("'", "''") + "'";
            string desig = string.IsNullOrWhiteSpace(designation) ? "NULL" : "'" + designation.Trim().Replace("'", "''") + "'";

            string q = $"exec dbo.sp_Payroll_GetTransactionHistory {m}, {y}, {dept}, {desig}, NULL, NULL, NULL";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                string rowMonth = r["Month"].ToString();
                int rowYear = int.Parse(r["Year"].ToString());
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
                    Month = rowMonth,
                    Year = rowYear,
                    MonthYearDisplay = rowMonth + " / " + rowYear,
                    TotalSalary = decimal.Parse(r["TotalSalary"].ToString()),
                    NetSalary = decimal.Parse(r["NetSalary"].ToString()),
                    PayslipPath = r["PayslipPath"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public string DeletePayslipTransaction(int payslipId)
        {
            string q = $"exec dbo.sp_Payroll_DeleteTransaction {payslipId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Payslip deleted successfully.";
        }
    }
}