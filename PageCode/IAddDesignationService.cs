using System.Collections.Generic;
using HRMS_Main.Models;

namespace HRMS_Main.Interfaces
{
    public interface IAddDesignationService
    {
        List<DepartmentModel> FetchActiveDepartments();
        List<AddDesignationModel> FetchDesignations();
        bool AddDesignation(AddDesignationModel designation);
    }
}
