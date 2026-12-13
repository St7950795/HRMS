
using System.Collections.Generic;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IEmployeeDepartmentLeaveService
    {
        List<EmployeeDepartmentLeaveModel> GetDepartmentLeaveDetails(int userId);

        string DeleteDepartmentLeave(int departmentLeavesId);
    }
}
