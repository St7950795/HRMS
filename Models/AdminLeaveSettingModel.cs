using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS_Main.Model
{
    public class AdminLeaveSettingModel
    {
        public int LeaveTypeId { get; set; }
        public string LeaveType { get; set; }
        public string Status { get; set; }
    }

    public class LeaveSettingDepartmentModel
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
    }
}