using System.Collections.Generic;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IAdminLeaveTypeService
    {
        List<AdminLeaveTypeModel> GetLeaveTypes();
        string AddLeaveType(string leaveType, string status);
        string DeleteLeaveType(int leaveTypeId);
    }
}