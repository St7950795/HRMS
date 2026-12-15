using HRMS_Main.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;

namespace HRMS_Main.Service
{
    public class AdminGeneratePayslipService : IAdminGeneratePayslipService
    {
        string cs = Database.ConnectionString;

        public List<PayslipEmployeeOptionModel> GetEmployeesForPayslip()
        {
            List<PayslipEmployeeOptionModel> list = new List<PayslipEmployeeOptionModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_GetEmployees", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new PayslipEmployeeOptionModel
                        {
                            UserId = Convert.ToInt32(dr["UserId"]),
                            EmployeeName = dr["EmployeeName"].ToString()
                        });
                    }
                }
            }

            return list;
        }

        public DataTable GetGeneratedPayslips(int? userId, string month, int year)
        {
            var payslips = new DataTable();
            using (var connection = Database.Open())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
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
                    ORDER BY u.FirstName, u.LastName, p.PayslipId";
                command.Parameters.Add("@userId", SqlDbType.Int).Value = (object)userId ?? DBNull.Value;
                command.Parameters.Add("@month", SqlDbType.NVarChar, 30).Value = month;
                command.Parameters.Add("@year", SqlDbType.Int).Value = year;
                using (var reader = command.ExecuteReader())
                    payslips.Load(reader);
            }

            return payslips;
        }

        private bool HasSalaryRecord(SqlConnection con, int userId)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(1) FROM EmployeeSalaries WHERE UserId = @UserId", con))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        private string CallGeneratePayslipSp(SqlConnection con, int userId, string month, int year, string path)
        {
            using (SqlCommand cmd = new SqlCommand("sp_Payroll_GeneratePayslip", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Month", month);
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@PayslipPath", path);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return dr["Message"].ToString();
                    }
                }
            }

            return "Payslip Generated Successfully";
        }

        public string GeneratePayslips(int? userId, string month, int year)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                if (userId.HasValue)
                {
                    if (!HasSalaryRecord(con, userId.Value))
                    {
                        return "Salary details not found.";
                    }

                    string singlePath = "/Payslips/Payslip_" + userId.Value + "_" + month + "_" + year + ".pdf";
                    return CallGeneratePayslipSp(con, userId.Value, month, year, singlePath);
                }

                List<int> allUserIds = new List<int>();
                using (SqlCommand getCmd = new SqlCommand("sp_Payroll_GetEmployees", con))
                {
                    getCmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader dr = getCmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            allUserIds.Add(Convert.ToInt32(dr["UserId"]));
                        }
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
                    if (!HasSalaryRecord(con, id))
                    {
                        skipped++;
                        continue;
                    }

                    string path = "/Payslips/Payslip_" + id + "_" + month + "_" + year + ".pdf";
                    CallGeneratePayslipSp(con, id, month, year, path);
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
}