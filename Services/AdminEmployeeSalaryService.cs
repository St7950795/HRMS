using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class AdminEmployeeSalaryService : IAdminEmployeeSalaryService, IDisposable
    {
        SqlConnection conn;

        public AdminEmployeeSalaryService()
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

        // 1. Get All Users/Employees for Dropdown
        public List<PayrollEmployeeDropdownModel> GetEmployees()
        {
            List<PayrollEmployeeDropdownModel> list = new List<PayrollEmployeeDropdownModel>();

            string q = "exec dbo.sp_Payroll_GetEmployees";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    PayrollEmployeeDropdownModel obj = new PayrollEmployeeDropdownModel();
                    obj.UserId = int.Parse(r["UserId"].ToString());
                    obj.EmployeeName = r["EmployeeName"].ToString();
                    obj.DepartmentName = r["DepartmentName"].ToString();
                    obj.DesignationName = r["DesignationName"].ToString();

                    list.Add(obj);
                }
            }

            return list;
        }

        // 2. Get Master Payroll Earnings Preview
        public List<SalaryEarningItemModel> GetMasterEarningsPreview()
        {
            List<SalaryEarningItemModel> rawList = new List<SalaryEarningItemModel>();

            string q = "exec dbo.sp_GetEarnings";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    SalaryEarningItemModel obj = new SalaryEarningItemModel();
                    obj.EarningId = int.Parse(r["EarningsId"].ToString());
                    obj.EarningName = r["EarningName"].ToString();
                    obj.EarningsPercentage = decimal.Parse(r["EarningsPercentage"].ToString());
                    rawList.Add(obj);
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

            string q = "exec dbo.sp_GetDeductions";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    SalaryDeductionItemModel obj = new SalaryDeductionItemModel();
                    obj.DeductionId = int.Parse(r["DeductionId"].ToString());
                    obj.DeductionsName = r["DeductionsName"].ToString();
                    obj.DeductionPercentage = decimal.Parse(r["DeductionPercentage"].ToString());
                    rawList.Add(obj);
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

            string totalSalarySql = salaryForSp.ToString(CultureInfo.InvariantCulture);
            string q = $"exec dbo.sp_Payroll_CalculateEmployeeSalary {userId}, {totalSalarySql}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.FieldCount == 1 && r.GetName(0).Equals("Message", StringComparison.OrdinalIgnoreCase))
                {
                    if (r.Read())
                    {
                        string spMsg = r["Message"].ToString();
                        if (!spMsg.Equals("Employee Not Found", StringComparison.OrdinalIgnoreCase))
                        {
                            result.Message = spMsg;
                            return result;
                        }
                    }
                }
                else
                {
                    while (r.Read())
                    {
                        SalaryEarningItemModel eItem = new SalaryEarningItemModel();
                        eItem.EarningId = int.Parse(r["EarningId"].ToString());
                        eItem.EarningName = r["EarningName"].ToString();
                        eItem.EarningsPercentage = decimal.Parse(r["EarningsPercentage"].ToString());
                        eItem.EarningAmount = totalSalary > 0 ? decimal.Parse(r["EarningAmount"].ToString()) : 0m;
                        result.Earnings.Add(eItem);
                    }

                    if (r.NextResult())
                    {
                        while (r.Read())
                        {
                            SalaryDeductionItemModel dItem = new SalaryDeductionItemModel();
                            dItem.DeductionId = int.Parse(r["DeductionId"].ToString());
                            dItem.DeductionsName = r["DeductionsName"].ToString();
                            dItem.DeductionPercentage = decimal.Parse(r["DeductionPercentage"].ToString());
                            dItem.DeductionAmount = totalSalary > 0 ? decimal.Parse(r["DeductionAmount"].ToString()) : 0m;
                            result.Deductions.Add(dItem);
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
            string totalSalarySql = totalSalary.ToString(CultureInfo.InvariantCulture);
            string q = $"exec dbo.sp_Payroll_AddEmployeeSalary {userId}, {totalSalarySql}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    return r["Message"].ToString();
                }
            }

            return "Employee Salary Added Successfully";
        }
    }
}
