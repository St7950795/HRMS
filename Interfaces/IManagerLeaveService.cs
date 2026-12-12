using System.Collections.Generic;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IManagerLeaveService
    {
        List<ManagerLeaveTypeModel> GetLeaveTypes();

        List<ManagerLeaveModel> GetManagerLeaveRequests(
            string managerName,
            int? leaveTypeId,
            string search,
            string sortOrder);

        string ApproveLeaveRequest(int leaveRequestId, string managerName);

        string RejectLeaveRequest(int leaveRequestId, string managerName);

        List<ManagerLeaveModel> GetDepartmentLeaveDetails(
            int departmentId, string search);

        string UpdateDepartmentLeave(
            int departmentLeavesId, int leavesCount, string status);

        string DeleteDepartmentLeave(int departmentLeavesId);
    }
}