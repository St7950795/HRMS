
using System;

namespace HRMS_Main.Model
{
    // Leave Request List Model
    public class EmployeeLeaveModel
    {
        public int LeaveRequestId { get; set; }
        public int UserId { get; set; }
        public int LeaveTypeId { get; set; }

        public string LeaveType { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int NumberOfDays { get; set; }
    }


    // Leave Summary Cards Model
    public class EmployeeLeaveSummaryModel
    {
        public int LeaveTypeId { get; set; }

        public string LeaveType { get; set; }

        public int TotalLeaves { get; set; }

        public int UsedLeaves { get; set; }

        public int RemainingLeaves { get; set; }
    }


    // Leave Type Dropdown Model
    public class EmployeeLeaveTypeModel
    {
        public int LeaveTypeId { get; set; }

        public string LeaveType { get; set; }
    }


    // Apply Leave Form Model
    public class EmployeeApplyLeaveModel
    {
        public int UserId { get; set; }

        public int LeaveTypeId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Reason { get; set; }
    }
}
