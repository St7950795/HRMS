using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS_Main.Model
{
    public class AdminDepartmentLeaveModel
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