using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using HRMS_Main.IService;
using HRMS_Main.Model;

namespace HRMS_Main.Service
{
    public class AdminEmployeeSalaryService : IAdminEmployeeSalaryService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        // 1. Get All Users/Employees for Dropdown
        public List<PayrollEmployeeDropdownModel> GetEmployees()
        {
            List<PayrollEmployeeDropdownModel> list = new List<PayrollEmployeeDropdownModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_GetEmployees", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        PayrollEmployeeDropdownModel obj = new PayrollEmployeeDropdownModel();
                        obj.UserId = Convert.ToInt32(dr["UserId"]);
                        obj.EmployeeName = dr["EmployeeName"].ToString();
                        obj.DepartmentName = dr["DepartmentName"] == DBNull.Value
                            ? "" : dr["DepartmentName"].ToString();
                        obj.DesignationName = dr["DesignationName"] == DBNull.Value
                            ? "" : dr["DesignationName"].ToString();

                        list.Add(obj);
                    }
                }
            }

            return list;
        }

        // 2. Get Master Payroll Earnings Preview
        public List<SalaryEarningItemModel> GetMasterEarningsPreview()
        {
            List<SalaryEarningItemModel> rawList = new List<SalaryEarningItemModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_GetEarnings", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        SalaryEarningItemModel obj = new SalaryEarningItemModel();
                        obj.EarningId = Convert.ToInt32(dr["EarningsId"]);
                        obj.EarningName = dr["EarningName"].ToString();
                        obj.EarningsPercentage = Convert.ToDecimal(dr["EarningsPercentage"]);
                        rawList.Add(obj);
                    }
                }
            }

            return rawList
                .GroupBy(x => new { Name = x.EarningName.Trim().ToLower(), x.EarningsPercentage })
                .Select(g => g.First())
                .ToList();
        }

        // 3. Get Master Payroll Deductions Preview
        public List<SalaryDeductionItemModel> GetMasterDeductionsPreview()
        {
            List<SalaryDeductionItemModel> rawList = new List<SalaryDeductionItemModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_GetDeductions", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        SalaryDeductionItemModel obj = new SalaryDeductionItemModel();
                        obj.DeductionId = Convert.ToInt32(dr["DeductionId"]);
                        obj.DeductionsName = dr["DeductionsName"].ToString();
                        obj.DeductionPercentage = Convert.ToDecimal(dr["DeductionPercentage"]);
                        rawList.Add(obj);
                    }
                }
            }

            return rawList
                .GroupBy(x => new { Name = x.DeductionsName.Trim().ToLower(), x.DeductionPercentage })
                .Select(g => g.First())
                .ToList();
        }

        // 4. Get Selected Employee's Salary Rules (with Master Payroll fallback if dept/designation rule is empty)
        public EmployeeSalaryCalculationResultModel GetEmployeeSalaryBreakdown(int userId, decimal totalSalary)
        {
            EmployeeSalaryCalculationResultModel result = new EmployeeSalaryCalculationResultModel();
            decimal salaryForSp = totalSalary > 0 ? totalSalary : 100m;

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_CalculateEmployeeSalary", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@TotalSalary", salaryForSp);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.FieldCount == 1 && dr.GetName(0).Equals("Message", StringComparison.OrdinalIgnoreCase))
                    {
                        if (dr.Read())
                        {
                            string spMsg = dr["Message"].ToString();
                            if (!spMsg.Equals("Employee Not Found", StringComparison.OrdinalIgnoreCase))
                            {
                                result.Message = spMsg;
                                return result;
                            }
                        }
                    }
                    else
                    {
                        while (dr.Read())
                        {
                            SalaryEarningItemModel eItem = new SalaryEarningItemModel();
                            eItem.EarningId = Convert.ToInt32(dr["EarningId"]);
                            eItem.EarningName = dr["EarningName"].ToString();
                            eItem.EarningsPercentage = Convert.ToDecimal(dr["EarningsPercentage"]);
                            eItem.EarningAmount = totalSalary > 0 ? Convert.ToDecimal(dr["EarningAmount"]) : 0m;
                            result.Earnings.Add(eItem);
                        }

                        if (dr.NextResult())
                        {
                            while (dr.Read())
                            {
                                SalaryDeductionItemModel dItem = new SalaryDeductionItemModel();
                                dItem.DeductionId = Convert.ToInt32(dr["DeductionId"]);
                                dItem.DeductionsName = dr["DeductionsName"].ToString();
                                dItem.DeductionPercentage = Convert.ToDecimal(dr["DeductionPercentage"]);
                                dItem.DeductionAmount = totalSalary > 0 ? Convert.ToDecimal(dr["DeductionAmount"]) : 0m;
                                result.Deductions.Add(dItem);
                            }
                        }
                    }
                }
            }

            // Fallback to Master Payroll rules if employee's dept/designation has no specific rows
            if (result.Earnings.Count == 0)
            {
                result.Earnings = GetMasterEarningsPreview();
            }

            if (result.Deductions.Count == 0)
            {
                result.Deductions = GetMasterDeductionsPreview();
            }

            if (totalSalary > 0)
            {
                foreach (var item in result.Earnings)
                {
                    item.EarningAmount = Math.Round((totalSalary * item.EarningsPercentage) / 100m, 2);
                }

                foreach (var item in result.Deductions)
                {
                    item.DeductionAmount = Math.Round((totalSalary * item.DeductionPercentage) / 100m, 2);
                }

                result.TotalSalary = totalSalary;
                result.TotalEarnings = result.Earnings.Sum(x => x.EarningAmount);
                result.TotalDeductions = result.Deductions.Sum(x => x.DeductionAmount);
                result.NetSalary = result.TotalSalary + result.TotalEarnings - result.TotalDeductions;
            }

            return result;
        }

        // 5. Save Employee Salary + Earnings + Deductions in DB
        public string AddEmployeeSalary(int userId, decimal totalSalary)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_AddEmployeeSalary", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@TotalSalary", totalSalary);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return dr["Message"].ToString();
                    }
                }
            }

            return "Employee Salary Added Successfully";
        }
    }
}