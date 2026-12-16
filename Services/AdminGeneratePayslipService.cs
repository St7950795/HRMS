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
    public class AdminGeneratePayslipService : IAdminGeneratePayslipService, IDisposable
    {
        SqlConnection conn;

        public AdminGeneratePayslipService()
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

        public List<PayslipEmployeeOptionModel> GetEmployeesForPayslip()
        {
            List<PayslipEmployeeOptionModel> list = new List<PayslipEmployeeOptionModel>();

            string q = "exec dbo.sp_Payroll_GetEmployees";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new PayslipEmployeeOptionModel
                    {
                        UserId = int.Parse(r["UserId"].ToString()),
                        EmployeeName = r["EmployeeName"].ToString()
                    });
                }
            }

            return list;
        }

        public DataTable GetGeneratedPayslips(int? userId, string month, int year)
        {
            var payslips = new DataTable();
            SqlCommand command = new SqlCommand(@"
                SELECT p.PayslipId, p.UserId, CONCAT(u.FirstName, ' ', u.LastName) AS EmployeeName,
                       u.Email, d.Name AS DepartmentName, j.Name AS DesignationName,
                       p.[Month], p.[Year], p.GeneratedOn, s.TotalSalary, s.NetSalary,
                       earn.Amount AS TotalEarnings, earn.Lines AS Earnings,
                       ded.Amount AS TotalDeductions, ded.Lines AS Deductions
                FROM dbo.Payslips p
                JOIN dbo.[User] u ON u.UserId = p.UserId
                LEFT JOIN dbo.Departments d ON d.DepartmentId = u.DepartmentId
                LEFT JOIN dbo.Designations j ON j.DesignationId = u.DesignationtId
                OUTER APPLY (
                    SELECT TOP (1) es.SalaryId, es.TotalSalary, es.NetSalary
                    FROM dbo.EmployeeSalaries es
                    WHERE es.UserId = p.UserId AND es.CreatedDate <= p.GeneratedOn
                    ORDER BY es.CreatedDate DESC, es.SalaryId DESC
                ) s
                OUTER APPLY (
                    SELECT SUM(ee.EarningAmount) AS Amount,
                           STRING_AGG(CONVERT(nvarchar(max), CONCAT(et.EarningName, ': ', ee.EarningAmount)), CHAR(10)) AS Lines
                    FROM dbo.EmployeeEarnings ee
                    JOIN dbo.Earning e ON e.EarningsId = ee.EarningId
                    JOIN dbo.EarningType et ON et.EarntypeId = e.EarntypeId
                    WHERE ee.SalaryId = s.SalaryId
                ) earn
                OUTER APPLY (
                    SELECT SUM(ed.DeductionAmount) AS Amount,
                           STRING_AGG(CONVERT(nvarchar(max), CONCAT(dt.DeductionsName, ': ', ed.DeductionAmount)), CHAR(10)) AS Lines
                    FROM dbo.EmployeeDeductions ed
                    JOIN dbo.Deduction dd ON dd.DeductionId = ed.DeductionId
                    JOIN dbo.DeductionType dt ON dt.DeductionTypeId = dd.DeductionTypeId
                    WHERE ed.SalaryId = s.SalaryId
                ) ded
                WHERE p.[Month] = @month AND p.[Year] = @year
                  AND (@userId IS NULL OR p.UserId = @userId)
                ORDER BY u.FirstName, u.LastName, p.PayslipId", conn);
            command.Parameters.Add("@userId", SqlDbType.Int).Value = (object)userId ?? DBNull.Value;
            command.Parameters.Add("@month", SqlDbType.NVarChar, 30).Value = month;
            command.Parameters.Add("@year", SqlDbType.Int).Value = year;
            using (var reader = command.ExecuteReader())
                payslips.Load(reader);

            return payslips;
        }

        private bool HasSalaryRecord(int userId)
        {
            SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM EmployeeSalaries WHERE UserId = @UserId", conn);
            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            return count > 0;
        }

        private string CallGeneratePayslipSp(int userId, string month, int year, string path)
        {
            string q = $"exec dbo.sp_Payroll_GeneratePayslip {userId}, {SqlText(month)}, {year}, {SqlText(path)}";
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

        public string GeneratePayslips(int? userId, string month, int year)
        {
            if (userId.HasValue)
            {
                if (!HasSalaryRecord(userId.Value))
                {
                    return "Salary details not found.";
                }

                string singlePath = "/Payslips/Payslip_" + userId.Value + "_" + month + "_" + year + ".pdf";
                return CallGeneratePayslipSp(userId.Value, month, year, singlePath);
            }

            List<int> allUserIds = new List<int>();
            string q = "exec dbo.sp_Payroll_GetEmployees";
            SqlCommand getCmd = new SqlCommand(q, conn);
            using (SqlDataReader r = getCmd.ExecuteReader())
            {
                while (r.Read())
                {
                    allUserIds.Add(int.Parse(r["UserId"].ToString()));
                }
            }

            if (allUserIds.Count == 0)
            {
                return "No employees found to generate payslips.";
            }

            int count = 0;
            int skipped = 0;
            foreach (int id in allUserIds)
            {
                if (!HasSalaryRecord(id))
                {
                    skipped++;
                    continue;
                }

                string path = "/Payslips/Payslip_" + id + "_" + month + "_" + year + ".pdf";
                CallGeneratePayslipSp(id, month, year, path);
                count++;
            }

            if (count == 0)
            {
                return "Salary details not found.";
            }

            return count + " Payslip(s) generated successfully for " + month + " " + year +
                (skipped > 0 ? " (" + skipped + " skipped: salary details not found)." : ".");
        }
    }
}
