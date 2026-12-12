using System.Collections.Generic;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IAdminDepartmentLeaveService
    {
        List<AdminDepartmentLeaveModel> GetAllDepartmentLeaveDetails();
        string DeleteDepartmentLeave(int departmentLeavesId);
    }
}