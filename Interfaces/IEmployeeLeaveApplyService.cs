
using System.Collections.Generic;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IEmployeeLeaveService
    {
        // Summary Cards
        List<EmployeeLeaveSummaryModel> GetLeaveSummary(int userId);

        // Leave Requests
        List<EmployeeLeaveModel> GetLeaveRequests(int userId);

        // Leave Type Dropdown
        List<EmployeeLeaveTypeModel> GetLeaveTypes(int userId);

        // Apply Leave
        string ApplyLeave(EmployeeApplyLeaveModel model);
    }
}
