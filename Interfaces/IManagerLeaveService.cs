using System.Collections.Generic;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IManagerLeaveService
    {
        List<ManagerLeaveTypeModel> GetLeaveTypes();

        List<ManagerLeaveModel> GetManagerLeaveRequests(
            int managerId,
            int? leaveTypeId,
            string search,
            string sortOrder);

        string ApproveLeaveRequest(int leaveRequestId, int managerId);

        string RejectLeaveRequest(int leaveRequestId, int managerId);

        List<ManagerLeaveModel> GetDepartmentLeaveDetails(
            int departmentId, string search);

        string UpdateDepartmentLeave(
            int departmentLeavesId, int leavesCount, string status);

        string DeleteDepartmentLeave(int departmentLeavesId);
    }
}