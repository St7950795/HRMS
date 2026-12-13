using System;

namespace HRMS_Main.Model
{
    public class EmployeeSalaryListItemModel
    {
        public int SalaryId { get; set; }
        public int UserId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string ProfilePicture { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public decimal TotalSalary { get; set; }
        public decimal NetSalary { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}