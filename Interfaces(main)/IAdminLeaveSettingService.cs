using System.Collections.Generic;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IAdminLeaveSettingService
    {
        List<AdminLeaveSettingModel> GetLeaveSettings();
        string ToggleLeaveTypeStatus(int leaveTypeId);
        string UpdateLeaveType(int leaveTypeId, string leaveType, string status);
        List<LeaveSettingDepartmentModel> GetDepartments();
        string SaveCustomPolicy(int departmentId, int leaveTypeId, int leavesCount);
    }
}