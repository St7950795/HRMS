using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class AdminEmployeeSalaryListService : IAdminEmployeeSalaryListService
    {
        SqlConnection conn;

        public AdminEmployeeSalaryListService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public List<EmployeeSalaryListItemModel> GetEmployeeSalaries(DateTime? startDate, DateTime? endDate, string search)
        {
            var list = new List<EmployeeSalaryListItemModel>();
            string sDate = startDate.HasValue ? "'" + startDate.Value.ToString("yyyy-MM-dd") + "'" : "NULL";
            string eDate = endDate.HasValue ? "'" + endDate.Value.ToString("yyyy-MM-dd") + "'" : "NULL";
            string sText = string.IsNullOrWhiteSpace(search) ? "NULL" : "'" + search.Trim().Replace("'", "''") + "'";

            string q = "exec dbo.sp_Payroll_GetEmployeeSalaryList " + sDate + ", " + eDate + ", " + sText;
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                int userId = int.Parse(r["UserId"].ToString());
                string pic = "";
                try { if (r["ProfilePicture"] != DBNull.Value) pic = r["ProfilePicture"].ToString(); } catch { }

                list.Add(new EmployeeSalaryListItemModel
                {
                    SalaryId = int.Parse(r["SalaryId"].ToString()),
                    UserId = userId,
                    EmployeeCode = r["EmployeeCode"] == DBNull.Value ? "Emp-" + userId : r["EmployeeCode"].ToString().Replace("Emp ", "Emp-"),
                    EmployeeName = r["EmployeeName"].ToString(),
                    ProfilePicture = string.IsNullOrWhiteSpace(pic) ? "../assets/img/profiles/avatar-01.jpg" : pic,
                    Email = r["Email"].ToString(),
                    PhoneNumber = r["PhoneNumber"].ToString(),
                    DateOfJoining = r["DateOfJoining"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["DateOfJoining"]),
                    TotalSalary = r["TotalSalary"] == DBNull.Value ? 0m : decimal.Parse(r["TotalSalary"].ToString()),
                    NetSalary = r["NetSalary"] == DBNull.Value ? 0m : decimal.Parse(r["NetSalary"].ToString()),
                    CreatedDate = r["CreatedDate"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(r["CreatedDate"])
                });
            }
            r.Close();
            return list;
        }

        public string DeleteEmployeeSalary(int salaryId)
        {
            string q = "exec dbo.sp_Payroll_DeleteEmployeeSalary " + salaryId;
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Employee Salary Deleted Successfully";
        }

        public string GeneratePayslipForUser(int userId, string month, int year, string payslipPath)
        {
            string m = (month ?? "").Replace("'", "''");
            string p = (payslipPath ?? "").Replace("'", "''");
            string q = "exec dbo.sp_Payroll_GeneratePayslip " + userId + ", '" + m + "', " + year + ", '" + p + "'";
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Payslip Generated Successfully";
        }
    }
}