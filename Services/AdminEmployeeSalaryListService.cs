using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class AdminEmployeeSalaryListService : IAdminEmployeeSalaryListService, IDisposable
    {
        SqlConnection conn;

        public AdminEmployeeSalaryListService()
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

        private static string SqlDate(DateTime? value)
        {
            if (!value.HasValue) return "NULL";
            return "'" + value.Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "'";
        }

        public List<EmployeeSalaryListItemModel> GetEmployeeSalaries(DateTime? startDate, DateTime? endDate, string search)
        {
            List<EmployeeSalaryListItemModel> list = new List<EmployeeSalaryListItemModel>();

            string searchSql = SqlText(string.IsNullOrWhiteSpace(search) ? null : search.Trim());
            string q = $"exec dbo.sp_Payroll_GetEmployeeSalaryList {SqlDate(startDate)}, {SqlDate(endDate)}, " +
                       $"{searchSql}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                bool hasProfilePic = false;
                for (int i = 0; i < r.FieldCount; i++)
                {
                    if (r.GetName(i).Equals("ProfilePicture", StringComparison.OrdinalIgnoreCase))
                    {
                        hasProfilePic = true;
                        break;
                    }
                }

                while (r.Read())
                {
                    EmployeeSalaryListItemModel obj = new EmployeeSalaryListItemModel();
                    obj.SalaryId = int.Parse(r["SalaryId"].ToString());
                    obj.UserId = int.Parse(r["UserId"].ToString());
                    obj.EmployeeCode = r["EmployeeCode"] == DBNull.Value
                        ? "Emp-" + obj.UserId
                        : r["EmployeeCode"].ToString().Replace("Emp ", "Emp-");
                    obj.EmployeeName = r["EmployeeName"].ToString();

                    string pic = (hasProfilePic && r["ProfilePicture"] != DBNull.Value)
                        ? r["ProfilePicture"].ToString()
                        : string.Empty;
                    obj.ProfilePicture = string.IsNullOrWhiteSpace(pic)
                        ? "../assets/img/profiles/avatar-01.jpg"
                        : pic;
                    obj.Email = r["Email"].ToString();
                    obj.PhoneNumber = r["PhoneNumber"].ToString();
                    obj.DateOfJoining = r["DateOfJoining"] == DBNull.Value
                        ? (DateTime?)null
                        : Convert.ToDateTime(r["DateOfJoining"]);
                    obj.TotalSalary = r["TotalSalary"] == DBNull.Value ? 0m : decimal.Parse(r["TotalSalary"].ToString());
                    obj.NetSalary = r["NetSalary"] == DBNull.Value ? 0m : decimal.Parse(r["NetSalary"].ToString());
                    obj.CreatedDate = r["CreatedDate"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(r["CreatedDate"]);

                    list.Add(obj);
                }
            }

            return list;
        }

        public string DeleteEmployeeSalary(int salaryId)
        {
            string q = $"exec dbo.sp_Payroll_DeleteEmployeeSalary {salaryId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    return r["Message"].ToString();
                }
            }

            return "Employee Salary Deleted Successfully";
        }

        public string GeneratePayslipForUser(int userId, string month, int year, string payslipPath)
        {
            string q = $"exec dbo.sp_Payroll_GeneratePayslip {userId}, {SqlText(month)}, {year}, " +
                       $"{SqlText(payslipPath)}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    return r["Message"].ToString();
                }
            }

            return "Payslip Generated Successfully";
        }
    }
}
