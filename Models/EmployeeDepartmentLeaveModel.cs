
namespace HRMS_Main.Model
{
    public class EmployeeDepartmentLeaveModel
    {
        public int DepartmentLeavesId { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int LeaveTypeId { get; set; }
        public string LeaveType { get; set; }
        public int LeavesCount { get; set; }
        public string Status { get; set; }
    }
}
