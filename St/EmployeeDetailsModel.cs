using System;

namespace HRMS_Main.PageHandlers
{
    public class EmployeeDetailsModel
    {
        public int UserId { get; set; }
        public string DisplayName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Status { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public string ReportingManager { get; set; }
        public string RoleName { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
    }
}
