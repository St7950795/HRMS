using System.Collections.Generic;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IAdminAllocateLeaveService
    {
        List<DepartmentDropdownModel> GetDepartments();
        List<LeaveTypeDropdownModel> GetLeaveTypes();
        string AllocateDepartmentLeave(AdminAllocateLeaveModel model);
    }
}