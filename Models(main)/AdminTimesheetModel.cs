using System;

namespace HRMS_Main.Model
{
    public class AdminTimesheetModel
    {
        public int TimesheetId { get; set; }
        public int UserId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeImage { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ProjectName { get; set; }
        public decimal WorkHours { get; set; }
        public string Status { get; set; }
        public int ProjectId { get; set; }
        public int TotalRecords { get; set; }
    }

    public class AdminTimesheetProjectModel
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
    }
}