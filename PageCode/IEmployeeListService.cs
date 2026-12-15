using System.Collections.Generic;
using HRMS_Main.Models;

namespace HRMS_Main.Interfaces
{
    public interface IEmployeeListService
    {
        List<EmployeeListModel> FetchEmployeeList(Account account);
    }
}
