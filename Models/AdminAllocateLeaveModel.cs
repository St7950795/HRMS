using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS_Main.Model
{
    public class DepartmentDropdownModel
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
    }

    public class LeaveTypeDropdownModel
    {
        public int LeaveTypeId { get; set; }
        public string LeaveType { get; set; }
    }

    public class AdminAllocateLeaveModel
    {
        public int DepartmentId { get; set; }
        public int LeaveTypeId { get; set; }
        public int LeavesCount { get; set; }
    }
}