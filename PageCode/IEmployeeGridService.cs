using System.Collections.Generic;
using HRMS_Main.Models;

namespace HRMS_Main.Interfaces
{
    public interface IEmployeeGridService
    {
        List<EmployeeGridModel> FetchEmployeeGrid(Account account);
    }
}
