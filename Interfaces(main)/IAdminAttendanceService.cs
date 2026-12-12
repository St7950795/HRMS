using System.Collections.Generic;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IAdminAttendanceService
    {
        AdminAttendanceDashboardModel GetTodayDashboard();
        List<AttendanceDepartmentModel> GetDepartments();
        List<AdminAttendanceModel> GetAdminAttendanceList();
        string UpdateAttendance(AdminAttendanceModel model);
    }
}