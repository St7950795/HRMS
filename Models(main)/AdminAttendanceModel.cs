using System;

namespace HRMS_Main.Model
{
    public class AdminAttendanceModel
    {
        public int AttendanceId { get; set; }
        public int UserId { get; set; }
        public DateTime Date { get; set; }
        public string EmployeeName { get; set; }
        public string DepartmentName { get; set; }
        public string ProfilePicture { get; set; }
        public string Status { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public decimal BreakHours { get; set; }
        public int Late { get; set; }
        public decimal ProductionHours { get; set; }
    }

    public class AdminAttendanceDashboardModel
    {
        public int TotalRecords { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public int HalfDays { get; set; }
        public int LateCount { get; set; }
    }

    public class AttendanceDepartmentModel
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
    }
}