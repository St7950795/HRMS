using System;
using HRMS_Main.Models;
using Profile = HRMS_Main.ViewModels.Profile;

namespace HRMS_Main.PageHandlers
{
    public interface IAdminDashboardService : IDashboardService
    {
        AdminDashboardModel FetchDashboard(Account account, int year);
        string AddProject(Account account, ProjectForm form);
        byte[] CreatePdf(AdminDashboardModel dashboard);
        byte[] CreateExcel(AdminDashboardModel dashboard);
    }

    public interface IDashboardService
    {
        Profile FindProfile(Account account, int profileId);
        ProjectRow FindProject(Account account, int projectId);
        string RequestLeave(Account account, LeaveForm form);
        string DecideLeave(Account account, int leaveId, bool approve);
        string RecordAttendance(Account account, DateTime now, bool checkOut);
        string CompleteTask(Account account, int taskId);
    }
}
