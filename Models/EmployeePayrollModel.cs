using System;

namespace HRMS_Main.Model
{
    public class PayrollEmployeeModel
    {
        public int UserId { get; set; }
        public string EmployeeName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DesignationId { get; set; }
        public string DesignationName { get; set; }
    }

    public class EarningTypeModel
    {
        public int EarntypeId { get; set; }
        public string EarningName { get; set; }
    }

    public class DeductionTypeModel
    {
        public int DeductionTypeId { get; set; }
        public string DeductionsName { get; set; }
    }

    public class EarningRuleModel
    {
        public int EarningsId { get; set; }
        public int EarntypeId { get; set; }
        public string EarningName { get; set; }
        public decimal EarningsPercentage { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DesignationId { get; set; }
        public string DesignationName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class DeductionRuleModel
    {
        public int DeductionId { get; set; }
        public int DeductionTypeId { get; set; }
        public string DeductionsName { get; set; }
        public decimal DeductionPercentage { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DesignationId { get; set; }
        public string DesignationName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PayslipEarningModel
    {
        public int EmployeeEarningId { get; set; }
        public int SalaryId { get; set; }
        public int UserId { get; set; }
        public int EarningId { get; set; }
        public string EarningName { get; set; }
        public decimal EarningsPercentage { get; set; }
        public decimal Amount { get; set; }
    }

    public class PayslipDeductionModel
    {
        public int EmployeeDeductionId { get; set; }
        public int SalaryId { get; set; }
        public int UserId { get; set; }
        public int DeductionId { get; set; }
        public string DeductionsName { get; set; }
        public decimal DeductionPercentage { get; set; }
        public decimal Amount { get; set; }
    }

    public class SalarySummaryModel
    {
        public string Message { get; set; }
        public int SalaryId { get; set; }
        public decimal TotalSalary { get; set; }
        public decimal TotalEarnings { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetSalary { get; set; }
    }

    public class EmployeeSalaryModel
    {
        public int SalaryId { get; set; }
        public int UserId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public decimal TotalSalary { get; set; }
        public decimal NetSalary { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class PayslipModel
    {
        public int PayslipId { get; set; }
        public int UserId { get; set; }
        public string EmployeeName { get; set; }
        public string DesignationName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string DepartmentName { get; set; }
        public DateTime GeneratedOn { get; set; }
        public string Month { get; set; }
        public int Year { get; set; }
        public string PayslipPath { get; set; }
    }
}