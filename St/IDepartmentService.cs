using System.Collections.Generic;
using HRMS_Main.Models;

namespace HRMS_Main.PageHandlers
{
    public interface IDepartmentService
    {
        List<DepartmentModel> FetchDepartments(Account account);
        string AddDepartment(Account account, DepartmentModel department, out bool saved);
    }
}
