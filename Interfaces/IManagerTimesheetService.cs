
using System.Collections.Generic;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IManagerTimesheetService
    {
        // Manager Methods
        List<ManagerTimesheetModel> GetManagerTimesheets(
            string managerName,
            string search,
            string status,
            int? projectId);

        List<ManagerProjectModel> GetProjects();

        string ApproveSelectedTimesheets(string ids, string managerName);

        string RejectSelectedTimesheets(string ids, string managerName);


        // Admin Methods
        List<ManagerTimesheetModel> GetAdminTimesheets(
            string search,
            string status,
            int? projectId);

        string AdminApproveSelectedTimesheets(
            string ids, string approvedBy);

        string AdminRejectSelectedTimesheets(
            string ids, string rejectedBy);
    }
}
