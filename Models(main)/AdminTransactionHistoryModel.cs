using System;

namespace HRMS_Main.Model
{
    public class PayslipTransactionItemModel
    {
        public int PayslipId { get; set; }
        public int UserId { get; set; }
        public string EmployeeName { get; set; }
        public string DesignationName { get; set; }
        public string ProfilePicture { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string DepartmentName { get; set; }
        public DateTime GeneratedDate { get; set; }
        public string Month { get; set; }
        public int Year { get; set; }
        public string MonthYearDisplay { get; set; }
        public decimal TotalSalary { get; set; }
        public decimal NetSalary { get; set; }
        public string PayslipPath { get; set; }
    }
}