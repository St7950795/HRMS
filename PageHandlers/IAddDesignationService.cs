using System.Collections.Generic;

namespace HRMS_Main.PageHandlers
{
    public interface IAddDesignationService
    {
        List<DepartmentModel> FetchActiveDepartments();
        List<AddDesignationModel> FetchDesignations();
        bool AddDesignation(AddDesignationModel designation);
    }
}
