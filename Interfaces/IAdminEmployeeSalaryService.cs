using System.Collections.Generic;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IAdminEmployeeSalaryService
    {
        List<PayrollEmployeeDropdownModel> GetEmployees();
        List<SalaryEarningItemModel> GetMasterEarningsPreview();
        List<SalaryDeductionItemModel> GetMasterDeductionsPreview();
        EmployeeSalaryCalculationResultModel GetEmployeeSalaryBreakdown(int userId, decimal totalSalary);
        string AddEmployeeSalary(int userId, decimal totalSalary);
    }
}