using System.Collections.Generic;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IAdminTimesheetService
    {
        List<AdminTimesheetProjectModel> GetProjects();
        List<AdminTimesheetModel> GetAdminTimesheetList();
        string ApproveSelectedTimesheets(string timesheetIds, string approvedBy);
        string RejectSelectedTimesheets(string timesheetIds, string rejectedBy);
    }
}