
using System;

namespace HRMS_Main.Model
{
    public class ManagerLeaveModel
    {
        public int LeaveRequestId { get; set; }
        public int LeaveTypeId { get; set; }
        public int UserId { get; set; }
        public string LeaveType { get; set; }
        public string EmployeeName { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; }
        public int NumberOfDays { get; set; }
        public string Status { get; set; }
        public int TotalRecords { get; set; }

        // Leave Allocation
        public int DepartmentLeavesId { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int LeavesCount { get; set; }
    }

    public class ManagerLeaveTypeModel
    {
        public int LeaveTypeId { get; set; }
        public string LeaveType { get; set; }
    }
}
