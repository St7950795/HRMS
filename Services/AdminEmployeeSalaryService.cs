using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class AdminEmployeeSalaryService : IAdminEmployeeSalaryService
    {
        SqlConnection conn;

        public AdminEmployeeSalaryService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public List<PayrollEmployeeDropdownModel> GetEmployees()
        {
            var list = new List<PayrollEmployeeDropdownModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_Payroll_GetEmployees", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new PayrollEmployeeDropdownModel
                {
                    UserId = int.Parse(r["UserId"].ToString()),
                    EmployeeName = r["EmployeeName"].ToString(),
                    DepartmentName = r["DepartmentName"].ToString(),
                    DesignationName = r["DesignationName"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public List<SalaryEarningItemModel> GetMasterEarningsPreview()
        {
            var list = new List<SalaryEarningItemModel>();
            var seen = new HashSet<string>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_GetEarnings", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                string name = r["EarningName"].ToString();
                decimal pct = decimal.Parse(r["EarningsPercentage"].ToString());
                string key = name.Trim().ToLower() + "|" + pct;
                if (seen.Add(key))
                {
                    list.Add(new SalaryEarningItemModel
                    {
                        EarningId = int.Parse(r["EarningsId"].ToString()),
                        EarningName = name,
                        EarningsPercentage = pct
                    });
                }
            }
            r.Close();
            return list;
        }

        public List<SalaryDeductionItemModel> GetMasterDeductionsPreview()
        {
            var list = new List<SalaryDeductionItemModel>();
            var seen = new HashSet<string>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_GetDeductions", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                string name = r["DeductionsName"].ToString();
                decimal pct = decimal.Parse(r["DeductionPercentage"].ToString());
                string key = name.Trim().ToLower() + "|" + pct;
                if (seen.Add(key))
                {
                    list.Add(new SalaryDeductionItemModel
                    {
                        DeductionId = int.Parse(r["DeductionId"].ToString()),
                        DeductionsName = name,
                        DeductionPercentage = pct
                    });
                }
            }
            r.Close();
            return list;
        }

        public EmployeeSalaryCalculationResultModel GetEmployeeSalaryBreakdown(int userId, decimal totalSalary)
        {
            var result = new EmployeeSalaryCalculationResultModel();
            decimal salaryForSp = totalSalary > 0 ? totalSalary : 100m;

            string q = "exec dbo.sp_Payroll_CalculateEmployeeSalary " + userId + ", " + salaryForSp;
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();

            if (r.FieldCount == 1 && r.GetName(0).Equals("Message", StringComparison.OrdinalIgnoreCase))
            {
                if (r.Read())
                {
                    string spMsg = r["Message"].ToString();
                    if (!spMsg.Equals("Employee Not Found", StringComparison.OrdinalIgnoreCase))
                    {
                        result.Message = spMsg;
                        r.Close();
                        return result;
                    }
                }
            }
            else
            {
                while (r.Read())
                {
                    result.Earnings.Add(new SalaryEarningItemModel
                    {
                        EarningId = int.Parse(r["EarningId"].ToString()),
                        EarningName = r["EarningName"].ToString(),
                        EarningsPercentage = decimal.Parse(r["EarningsPercentage"].ToString()),
                        EarningAmount = totalSalary > 0 ? decimal.Parse(r["EarningAmount"].ToString()) : 0m
                    });
                }

                if (r.NextResult())
                {
                    while (r.Read())
                    {
                        result.Deductions.Add(new SalaryDeductionItemModel
                        {
                            DeductionId = int.Parse(r["DeductionId"].ToString()),
                            DeductionsName = r["DeductionsName"].ToString(),
                            DeductionPercentage = decimal.Parse(r["DeductionPercentage"].ToString()),
                            DeductionAmount = totalSalary > 0 ? decimal.Parse(r["DeductionAmount"].ToString()) : 0m
                        });
                    }
                }
            }
            r.Close();

            if (result.Earnings.Count == 0) result.Earnings = GetMasterEarningsPreview();
            if (result.Deductions.Count == 0) result.Deductions = GetMasterDeductionsPreview();

            if (totalSalary > 0)
            {
                decimal totalEarn = 0m;
                foreach (var item in result.Earnings)
                {
                    item.EarningAmount = Math.Round((totalSalary * item.EarningsPercentage) / 100m, 2);
                    totalEarn += item.EarningAmount;
                }

                decimal totalDed = 0m;
                foreach (var item in result.Deductions)
                {
                    item.DeductionAmount = Math.Round((totalSalary * item.DeductionPercentage) / 100m, 2);
                    totalDed += item.DeductionAmount;
                }

                result.TotalSalary = totalSalary;
                result.TotalEarnings = totalEarn;
                result.TotalDeductions = totalDed;
                result.NetSalary = totalSalary + totalEarn - totalDed;
            }

            return result;
        }

        public string AddEmployeeSalary(int userId, decimal totalSalary)
        {
            string q = "exec dbo.sp_Payroll_AddEmployeeSalary " + userId + ", " + totalSalary;
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Employee Salary Added Successfully";
        }
    }
}