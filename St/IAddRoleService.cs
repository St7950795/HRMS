using System.Collections.Generic;

namespace HRMS_Main.PageHandlers
{
    public interface IAddRoleService
    {
        List<AddRoleModel> FetchRoles();
        bool AddRole(AddRoleModel role);
    }
}
