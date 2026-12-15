using System;
using System.Collections.Generic;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IEmployeeAttendanceService
    {
        EmployeeAttendanceSummaryModel GetEmployeeSummary(int userId);

        List<EmployeeAttendanceModel> GetAttendanceHistory(
            int userId,
            DateTime? startDate,
            DateTime? endDate,
            string status,
            string search,
            string sortOrder);

        string CheckIn(int userId);

        string CheckOut(int userId);

        string PunchLunch(int userId, bool lunchOut);
    }
}