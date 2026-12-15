using System;

namespace HRMS_Main.Model
{
    public class EmployeeAttendanceModel
    {
        public int AttendanceId { get; set; }
        public int UserId { get; set; }
        public DateTime Date { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public string Status { get; set; }
        public decimal WorkingHours { get; set; }
        public decimal BreakHours { get; set; }
        public int Late { get; set; }
        public decimal ProductionHours { get; set; }
        public int TotalRecords { get; set; }
    }

    public class EmployeeAttendanceSummaryModel
    {
        public string EmployeeName { get; set; }
        public decimal TodayProductionHours { get; set; }
        public decimal TargetDailyHours { get; set; }
        public decimal WeekHours { get; set; }
        public decimal TargetWeeklyHours { get; set; }
        public decimal MonthHours { get; set; }
        public decimal TargetMonthlyHours { get; set; }
        public decimal MonthOvertimeHours { get; set; }
        public decimal TargetOvertimeHours { get; set; }
        public decimal TotalWorkingHours { get; set; }
        public decimal BreakHours { get; set; }
        public decimal OvertimeHours { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public DateTime? LunchInTime { get; set; }
        public DateTime? LunchOutTime { get; set; }
        public bool IsCheckedIn => CheckInTime.HasValue && !CheckOutTime.HasValue;
        public bool IsAtLunch => LunchInTime.HasValue && !LunchOutTime.HasValue;
        public string TodayStatus { get; set; }
    }
}