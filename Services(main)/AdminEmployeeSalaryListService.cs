using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;

namespace HRMS_Main.Service
{
    public class AdminEmployeeSalaryListService : IAdminEmployeeSalaryListService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        public List<EmployeeSalaryListItemModel> GetEmployeeSalaries(DateTime? startDate, DateTime? endDate, string search)
        {
            List<EmployeeSalaryListItemModel> list = new List<EmployeeSalaryListItemModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_GetEmployeeSalaryList", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StartDate", (object)startDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EndDate", (object)endDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? (object)DBNull.Value : search.Trim());

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    bool hasProfilePic = false;
                    for (int i = 0; i < dr.FieldCount; i++)
                    {
                        if (dr.GetName(i).Equals("ProfilePicture", StringComparison.OrdinalIgnoreCase))
                        {
                            hasProfilePic = true;
                            break;
                        }
                    }

                    while (dr.Read())
                    {
                        EmployeeSalaryListItemModel obj = new EmployeeSalaryListItemModel();
                        obj.SalaryId = Convert.ToInt32(dr["SalaryId"]);
                        obj.UserId = Convert.ToInt32(dr["UserId"]);
                        obj.EmployeeCode = dr["EmployeeCode"] == DBNull.Value
                            ? "Emp-" + obj.UserId
                            : dr["EmployeeCode"].ToString().Replace("Emp ", "Emp-");
                        obj.EmployeeName = dr["EmployeeName"].ToString();

                        string pic = (hasProfilePic && dr["ProfilePicture"] != DBNull.Value)
                            ? dr["ProfilePicture"].ToString()
                            : string.Empty;
                        obj.ProfilePicture = string.IsNullOrWhiteSpace(pic)
                            ? "../assets/img/profiles/avatar-01.jpg"
                            : pic;

                        obj.Email = dr["Email"] == DBNull.Value ? "" : dr["Email"].ToString();
                        obj.PhoneNumber = dr["PhoneNumber"] == DBNull.Value ? "" : dr["PhoneNumber"].ToString();
                        obj.DateOfJoining = dr["DateOfJoining"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(dr["DateOfJoining"]);
                        obj.TotalSalary = dr["TotalSalary"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["TotalSalary"]);
                        obj.NetSalary = dr["NetSalary"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["NetSalary"]);
                        obj.CreatedDate = dr["CreatedDate"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(dr["CreatedDate"]);

                        list.Add(obj);
                    }
                }
            }

            return list;
        }

        public string DeleteEmployeeSalary(int salaryId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_DeleteEmployeeSalary", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SalaryId", salaryId);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return dr["Message"].ToString();
                    }
                }
            }

            return "Employee Salary Deleted Successfully";
        }

        public string GeneratePayslipForUser(int userId, string month, int year, string payslipPath)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_GeneratePayslip", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Month", month);
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@PayslipPath", payslipPath);

                con.Open();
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
    }
}