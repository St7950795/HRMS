using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class AdminGeneratePayslipService : IAdminGeneratePayslipService
    {
        SqlConnection conn;

        public AdminGeneratePayslipService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public List<PayslipEmployeeOptionModel> GetEmployeesForPayslip()
        {
            var list = new List<PayslipEmployeeOptionModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_Payroll_GetEmployees", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new PayslipEmployeeOptionModel
                {
                    UserId = int.Parse(r["UserId"].ToString()),
                    EmployeeName = r["EmployeeName"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public DataTable GetGeneratedPayslips(int? userId, string month, int year)
        {
            var dt = new DataTable();
            string uId = userId.HasValue ? userId.Value.ToString() : "NULL";
            string m = (month ?? "").Replace("'", "''");
            string q = $"exec dbo.sp_Payroll_GetGeneratedPayslips {uId}, '{m}', {year}";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();
            dt.Load(r);
            r.Close();
            return dt;
        }

        private bool HasSalaryRecord(int userId)
        {
            string q = $"exec dbo.sp_Payroll_HasSalaryRecord {userId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        private string CallGeneratePayslipSp(int userId, string month, int year, string path)
        {
            string m = (month ?? "").Replace("'", "''");
            string p = (path ?? "").Replace("'", "''");
            string q = $"exec dbo.sp_Payroll_GeneratePayslip {userId}, '{m}', {year}, '{p}'";
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Payslip Generated Successfully";
        }

        public string GeneratePayslips(int? userId, string month, int year)
        {
            if (userId.HasValue)
            {
                if (!HasSalaryRecord(userId.Value)) return "Salary details not found.";
                string singlePath = "/Payslips/Payslip_" + userId.Value + "_" + month + "_" + year + ".pdf";
                return CallGeneratePayslipSp(userId.Value, month, year, singlePath);
            }

            var allUserIds = new List<int>();
            SqlCommand getCmd = new SqlCommand("exec dbo.sp_Payroll_GetEmployees", conn);
            SqlDataReader r = getCmd.ExecuteReader();
            while (r.Read())
            {
                allUserIds.Add(int.Parse(r["UserId"].ToString()));
            }
            r.Close();

            if (allUserIds.Count == 0) return "No employees found to generate payslips.";

            int count = 0;
            int skipped = 0;
            foreach (int id in allUserIds)
            {
                if (!HasSalaryRecord(id)) { skipped++; continue; }
                string path = "/Payslips/Payslip_" + id + "_" + month + "_" + year + ".pdf";
                CallGeneratePayslipSp(id, month, year, path);
                count++;
            }

            if (count == 0) return "Salary details not found.";

            return count + " Payslip(s) generated successfully for " + month + " " + year +
                (skipped > 0 ? " (" + skipped + " skipped: salary details not found)." : ".");
        }
    }
}