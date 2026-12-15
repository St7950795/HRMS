using System.Collections.Generic;
using HRMS_Main.Models;

namespace HRMS_Main.Interfaces
{
    public interface IAddRoleService
    {
        List<AddRoleModel> FetchRoles();
        bool AddRole(AddRoleModel role);
    }
}
