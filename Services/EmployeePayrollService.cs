using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class PayrollService : IPayrollService
    {
        SqlConnection conn;

        public PayrollService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public List<PayrollEmployeeModel> GetEmployees()
        {
            var list = new List<PayrollEmployeeModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_Payroll_GetEmployees", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new PayrollEmployeeModel
                {
                    UserId = int.Parse(r["UserId"].ToString()),
                    EmployeeName = r["EmployeeName"].ToString(),
                    Email = r["Email"].ToString(),
                    PhoneNumber = r["PhoneNumber"].ToString(),
                    DepartmentId = r["DepartmentId"] == DBNull.Value ? 0 : int.Parse(r["DepartmentId"].ToString()),
                    DepartmentName = r["DepartmentName"].ToString(),
                    DesignationId = r["DesignationId"] == DBNull.Value ? 0 : int.Parse(r["DesignationId"].ToString()),
                    DesignationName = r["DesignationName"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public SalarySummaryModel AddEmployeeSalary(int userId, decimal totalSalary)
        {
            var obj = new SalarySummaryModel();
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Payroll_AddEmployeeSalary {userId}, {totalSalary}", conn);
            SqlDataReader r = cmd.ExecuteReader();
            if (r.Read())
            {
                obj.Message = r["Message"].ToString();
                if (r.FieldCount > 1)
                {
                    obj.SalaryId = r["SalaryId"] == DBNull.Value ? 0 : int.Parse(r["SalaryId"].ToString());
                    obj.TotalSalary = r["TotalSalary"] == DBNull.Value ? 0 : decimal.Parse(r["TotalSalary"].ToString());
                    obj.TotalEarnings = r["TotalEarnings"] == DBNull.Value ? 0 : decimal.Parse(r["TotalEarnings"].ToString());
                    obj.TotalDeductions = r["TotalDeductions"] == DBNull.Value ? 0 : decimal.Parse(r["TotalDeductions"].ToString());
                    obj.NetSalary = r["NetSalary"] == DBNull.Value ? 0 : decimal.Parse(r["NetSalary"].ToString());
                }
            }
            r.Close();
            return obj;
        }

        public EmployeeSalaryModel GetEmployeeSalary(int salaryId)
        {
            EmployeeSalaryModel obj = null;
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Payroll_GetEmployeeSalary {salaryId}", conn);
            SqlDataReader r = cmd.ExecuteReader();
            if (r.Read())
            {
                obj = new EmployeeSalaryModel
                {
                    SalaryId = int.Parse(r["SalaryId"].ToString()),
                    UserId = int.Parse(r["UserId"].ToString()),
                    EmployeeName = r["EmployeeName"].ToString(),
                    TotalSalary = decimal.Parse(r["TotalSalary"].ToString()),
                    NetSalary = decimal.Parse(r["NetSalary"].ToString()),
                    CreatedDate = Convert.ToDateTime(r["CreatedDate"]),
                    UpdatedDate = r["UpdatedDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["UpdatedDate"])
                };
            }
            r.Close();
            return obj;
        }

        public List<EmployeeSalaryModel> GetEmployeeSalaryList(DateTime? startDate, DateTime? endDate, string search)
        {
            var list = new List<EmployeeSalaryModel>();
            string sDate = startDate.HasValue ? "'" + startDate.Value.ToString("yyyy-MM-dd") + "'" : "NULL";
            string eDate = endDate.HasValue ? "'" + endDate.Value.ToString("yyyy-MM-dd") + "'" : "NULL";
            string srch = string.IsNullOrWhiteSpace(search) ? "NULL" : "'" + search.Replace("'", "''") + "'";

            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Payroll_GetEmployeeSalaryList {sDate}, {eDate}, {srch}", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new EmployeeSalaryModel
                {
                    SalaryId = int.Parse(r["SalaryId"].ToString()),
                    UserId = int.Parse(r["UserId"].ToString()),
                    EmployeeCode = r["EmployeeCode"].ToString(),
                    EmployeeName = r["EmployeeName"].ToString(),
                    Email = r["Email"].ToString(),
                    PhoneNumber = r["PhoneNumber"].ToString(),
                    DateOfJoining = r["DateOfJoining"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["DateOfJoining"]),
                    TotalSalary = decimal.Parse(r["TotalSalary"].ToString()),
                    NetSalary = decimal.Parse(r["NetSalary"].ToString()),
                    CreatedDate = Convert.ToDateTime(r["CreatedDate"])
                });
            }
            r.Close();
            return list;
        }

        public string DeleteEmployeeSalary(int salaryId)
        {
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Payroll_DeleteEmployeeSalary {salaryId}", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Employee salary deleted successfully.";
        }

        public List<EarningTypeModel> GetEarningTypes()
        {
            var list = new List<EarningTypeModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_Payroll_GetEarningTypes", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new EarningTypeModel
                {
                    EarntypeId = int.Parse(r["EarntypeId"].ToString()),
                    EarningName = r["EarningName"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public string AddEarningType(string earningName)
        {
            string name = (earningName ?? "").Replace("'", "''");
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_AddEarningType '{name}'", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Earning type added successfully.";
        }

        public string UpdateEarningType(int earningTypeId, string earningName)
        {
            string name = (earningName ?? "").Replace("'", "''");
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_UpdateEarningType {earningTypeId}, '{name}'", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Earning type updated successfully.";
        }

        public string DeleteEarningType(int earningTypeId)
        {
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_DeleteEarningType {earningTypeId}", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Earning type deleted successfully.";
        }

        public List<DeductionTypeModel> GetDeductionTypes()
        {
            var list = new List<DeductionTypeModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_Payroll_GetDeductionTypes", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new DeductionTypeModel
                {
                    DeductionTypeId = int.Parse(r["DeductionTypeId"].ToString()),
                    DeductionsName = r["DeductionsName"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public string AddDeductionType(string deductionName)
        {
            string name = (deductionName ?? "").Replace("'", "''");
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_AddDeductionType '{name}'", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Deduction type added successfully.";
        }

        public string UpdateDeductionType(int deductionTypeId, string deductionsName)
        {
            string name = (deductionsName ?? "").Replace("'", "''");
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Payroll_UpdateDeductionType {deductionTypeId}, '{name}'", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Deduction type updated successfully.";
        }

        public string DeleteDeductionType(int deductionTypeId)
        {
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_DeleteDeductionType {deductionTypeId}", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Deduction type deleted successfully.";
        }

        public List<EarningRuleModel> GetEarnings()
        {
            var list = new List<EarningRuleModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_GetEarnings", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new EarningRuleModel
                {
                    EarningsId = int.Parse(r["EarningsId"].ToString()),
                    EarntypeId = int.Parse(r["EarntypeId"].ToString()),
                    EarningName = r["EarningName"].ToString(),
                    EarningsPercentage = decimal.Parse(r["EarningsPercentage"].ToString()),
                    DepartmentId = int.Parse(r["DepartmentId"].ToString()),
                    DepartmentName = r["DepartmentName"].ToString(),
                    DesignationId = int.Parse(r["DesignationId"].ToString()),
                    DesignationName = r["DesignationName"].ToString(),
                    CreatedAt = r["CreatedAt"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["CreatedAt"])
                });
            }
            r.Close();
            return list;
        }

        public string AddEarning(int earnTypeId, decimal percentage, int departmentId, int designationId, string createdBy)
        {
            string by = (createdBy ?? "").Replace("'", "''");
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_AddEarning {earnTypeId}, {percentage}, {departmentId}, {designationId}, '{by}'", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Earning added successfully.";
        }

        public string UpdateEarning(int earningsId, int earnTypeId, decimal percentage, int departmentId, int designationId, string modifiedBy)
        {
            string by = (modifiedBy ?? "").Replace("'", "''");
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Payroll_UpdateEarning {earningsId}, {earnTypeId}, {percentage}, {departmentId}, {designationId}, '{by}'", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Earning updated successfully.";
        }

        public string DeleteEarning(int earningsId)
        {
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Payroll_DeleteEarning {earningsId}", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Earning deleted successfully.";
        }

        public List<DeductionRuleModel> GetDeductions()
        {
            var list = new List<DeductionRuleModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_GetDeductions", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new DeductionRuleModel
                {
                    DeductionId = int.Parse(r["DeductionId"].ToString()),
                    DeductionTypeId = int.Parse(r["DeductionTypeId"].ToString()),
                    DeductionsName = r["DeductionsName"].ToString(),
                    DeductionPercentage = decimal.Parse(r["DeductionPercentage"].ToString()),
                    DepartmentId = int.Parse(r["DepartmentId"].ToString()),
                    DepartmentName = r["DepartmentName"].ToString(),
                    DesignationId = int.Parse(r["DesignationId"].ToString()),
                    DesignationName = r["DesignationName"].ToString(),
                    CreatedAt = r["CreatedAt"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["CreatedAt"])
                });
            }
            r.Close();
            return list;
        }

        public string AddDeduction(int deductionTypeId, decimal percentage, int departmentId, int designationId, string createdBy)
        {
            string by = (createdBy ?? "").Replace("'", "''");
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Payroll_AddDeduction {deductionTypeId}, {percentage}, {departmentId}, {designationId}, '{by}'", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Deduction added successfully.";
        }

        public string UpdateDeduction(int deductionId, int deductionTypeId, decimal percentage, int departmentId, int designationId, string modifiedBy)
        {
            string by = (modifiedBy ?? "").Replace("'", "''");
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Payroll_UpdateDeduction {deductionId}, {deductionTypeId}, {percentage}, {departmentId}, {designationId}, '{by}'", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Deduction updated successfully.";
        }

        public string DeleteDeduction(int deductionId)
        {
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Payroll_DeleteDeduction {deductionId}", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Deduction deleted successfully.";
        }

        public List<PayslipEarningModel> GetEmployeeEarnings(int salaryId)
        {
            var list = new List<PayslipEarningModel>();
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Payroll_GetEmployeeEarnings {salaryId}", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new PayslipEarningModel
                {
                    EmployeeEarningId = int.Parse(r["EmployeeEarningId"].ToString()),
                    SalaryId = int.Parse(r["SalaryId"].ToString()),
                    UserId = int.Parse(r["UserId"].ToString()),
                    EarningId = int.Parse(r["EarningId"].ToString()),
                    EarningName = r["EarningName"].ToString(),
                    EarningsPercentage = decimal.Parse(r["EarningsPercentage"].ToString()),
                    Amount = decimal.Parse(r["EarningAmount"].ToString())
                });
            }
            r.Close();
            return list;
        }

        public List<PayslipDeductionModel> GetEmployeeDeductions(int salaryId)
        {
            var list = new List<PayslipDeductionModel>();
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Payroll_GetEmployeeDeductions {salaryId}", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new PayslipDeductionModel
                {
                    EmployeeDeductionId = int.Parse(r["EmployeeDeductionId"].ToString()),
                    SalaryId = int.Parse(r["SalaryId"].ToString()),
                    UserId = int.Parse(r["UserId"].ToString()),
                    DeductionId = int.Parse(r["DeductionId"].ToString()),
                    DeductionsName = r["DeductionsName"].ToString(),
                    DeductionPercentage = decimal.Parse(r["DeductionPercentage"].ToString()),
                    Amount = decimal.Parse(r["DeductionAmount"].ToString())
                });
            }
            r.Close();
            return list;
        }

        public string GeneratePayslip(int userId, string month, int year, string payslipPath)
        {
            string m = (month ?? "").Replace("'", "''");
            string p = (payslipPath ?? "").Replace("'", "''");
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Payroll_GeneratePayslip {userId}, '{m}', {year}, '{p}'", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Payslip generated successfully.";
        }

        public List<PayslipModel> GetTransactionHistory(string month, int? year, int? departmentId, int? designationId, string search)
        {
            var list = new List<PayslipModel>();
            string m = string.IsNullOrWhiteSpace(month) ? "NULL" : "'" + month.Replace("'", "''") + "'";
            string y = (year.HasValue && year.Value > 0) ? year.Value.ToString() : "NULL";
            string dept = (departmentId.HasValue && departmentId.Value > 0) ? departmentId.Value.ToString() : "NULL";
            string desig = (designationId.HasValue && designationId.Value > 0) ? designationId.Value.ToString() : "NULL";
            string srch = string.IsNullOrWhiteSpace(search) ? "NULL" : "'" + search.Replace("'", "''") + "'";

            string q = $"exec dbo.sp_Payroll_GetTransactionHistory {m}, {y}, NULL, NULL, {dept}, {desig}, {srch}";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new PayslipModel
                {
                    PayslipId = int.Parse(r["PayslipId"].ToString()),
                    UserId = int.Parse(r["UserId"].ToString()),
                    EmployeeName = r["EmployeeName"].ToString(),
                    DesignationName = r["DesignationName"].ToString(),
                    Email = r["Email"].ToString(),
                    PhoneNumber = r["PhoneNumber"].ToString(),
                    DepartmentName = r["DepartmentName"].ToString(),
                    GeneratedOn = Convert.ToDateTime(r["GeneratedDate"]),
                    Month = r["Month"].ToString(),
                    Year = int.Parse(r["Year"].ToString()),
                    PayslipPath = r["PayslipPath"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public PayslipModel GetPayslipById(int payslipId)
        {
            PayslipModel obj = null;
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Payroll_GetPayslipById {payslipId}", conn);
            SqlDataReader r = cmd.ExecuteReader();
            if (r.Read())
            {
                obj = new PayslipModel
                {
                    PayslipId = int.Parse(r["PayslipId"].ToString()),
                    UserId = int.Parse(r["UserId"].ToString()),
                    EmployeeName = r["EmployeeName"].ToString(),
                    DesignationName = r["DesignationName"].ToString(),
                    Email = r["Email"].ToString(),
                    PhoneNumber = r["PhoneNumber"].ToString(),
                    DepartmentName = r["DepartmentName"].ToString(),
                    Month = r["Month"].ToString(),
                    Year = int.Parse(r["Year"].ToString()),
                    PayslipPath = r["PayslipPath"].ToString(),
                    GeneratedOn = Convert.ToDateTime(r["GeneratedOn"])
                };
            }
            r.Close();
            return obj;
        }

        public string DeletePayslip(int payslipId)
        {
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Payroll_DeletePayslip {payslipId}", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Payslip deleted successfully.";
        }
    }
}