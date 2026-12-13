using System;
using System.Collections.Generic;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IPayrollService
    {
        List<PayrollEmployeeModel> GetEmployees();

        SalarySummaryModel AddEmployeeSalary(int userId, decimal totalSalary);

        EmployeeSalaryModel GetEmployeeSalary(int salaryId);

        List<EmployeeSalaryModel> GetEmployeeSalaryList(
            DateTime? startDate, DateTime? endDate, string search);

        string DeleteEmployeeSalary(int salaryId);

        List<EarningTypeModel> GetEarningTypes();

        string AddEarningType(string earningName);

        string UpdateEarningType(int earningTypeId, string earningName);

        string DeleteEarningType(int earningTypeId);

        List<DeductionTypeModel> GetDeductionTypes();

        string AddDeductionType(string deductionName);

        string UpdateDeductionType(int deductionTypeId, string deductionsName);

        string DeleteDeductionType(int deductionTypeId);

        List<EarningRuleModel> GetEarnings();

        string AddEarning(
            int earnTypeId, decimal percentage, int departmentId, int designationId, string createdBy);

        string UpdateEarning(
            int earningsId, int earnTypeId, decimal percentage, int departmentId, int designationId, string modifiedBy);

        string DeleteEarning(int earningsId);

        List<DeductionRuleModel> GetDeductions();

        string AddDeduction(
            int deductionTypeId, decimal percentage, int departmentId, int designationId, string createdBy);

        string UpdateDeduction(
            int deductionId, int deductionTypeId, decimal percentage, int departmentId, int designationId, string modifiedBy);

        string DeleteDeduction(int deductionId);

        List<PayslipEarningModel> GetEmployeeEarnings(int salaryId);

        List<PayslipDeductionModel> GetEmployeeDeductions(int salaryId);

        string GeneratePayslip(int userId, string month, int year, string payslipPath);

        List<PayslipModel> GetTransactionHistory(
            string month, int? year, int? departmentId, int? designationId, string search);

        PayslipModel GetPayslipById(int payslipId);

        string DeletePayslip(int payslipId);
    }
}