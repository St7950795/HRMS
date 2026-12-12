using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;

namespace HRMS_Main.Service
{
    public class AdminGeneratePayslipService : IAdminGeneratePayslipService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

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

                if (userId.HasValue && userId.Value > 0)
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