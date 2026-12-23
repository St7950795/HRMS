using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class EmployeeAttendanceService : IEmployeeAttendanceService
    {
        SqlConnection conn;

        public EmployeeAttendanceService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public EmployeeAttendanceSummaryModel GetEmployeeSummary(int userId)
        {
            var summary = new EmployeeAttendanceSummaryModel
            {
                EmployeeName = "Employee",
                TargetDailyHours = 9m,
                TargetWeeklyHours = 40m,
                TargetMonthlyHours = 160m,
                TargetOvertimeHours = 28m,
                TodayStatus = "Not Checked In"
            };

            string q = $"exec dbo.sp_Employee_GetAttendanceSummary {userId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();
            if (r.Read())
            {
                summary.EmployeeName = r["EmployeeName"] == DBNull.Value ? "Employee" : r["EmployeeName"].ToString();
                summary.TodayProductionHours = r["TodayProductionHours"] == DBNull.Value ? 0m : decimal.Parse(r["TodayProductionHours"].ToString());
                summary.TargetDailyHours = r["TargetDailyHours"] == DBNull.Value ? 9m : decimal.Parse(r["TargetDailyHours"].ToString());
                summary.WeekHours = r["WeekHours"] == DBNull.Value ? 0m : decimal.Parse(r["WeekHours"].ToString());
                summary.TargetWeeklyHours = r["TargetWeeklyHours"] == DBNull.Value ? 40m : decimal.Parse(r["TargetWeeklyHours"].ToString());
                summary.MonthHours = r["MonthHours"] == DBNull.Value ? 0m : decimal.Parse(r["MonthHours"].ToString());
                summary.TargetMonthlyHours = r["TargetMonthlyHours"] == DBNull.Value ? 160m : decimal.Parse(r["TargetMonthlyHours"].ToString());
                summary.MonthOvertimeHours = r["MonthOvertimeHours"] == DBNull.Value ? 0m : decimal.Parse(r["MonthOvertimeHours"].ToString());
                summary.TargetOvertimeHours = r["TargetOvertimeHours"] == DBNull.Value ? 28m : decimal.Parse(r["TargetOvertimeHours"].ToString());
                summary.TotalWorkingHours = r["TotalWorkingHours"] == DBNull.Value ? 0m : decimal.Parse(r["TotalWorkingHours"].ToString());
                summary.BreakHours = r["BreakHours"] == DBNull.Value ? 0m : decimal.Parse(r["BreakHours"].ToString());
                summary.OvertimeHours = r["OvertimeHours"] == DBNull.Value ? 0m : decimal.Parse(r["OvertimeHours"].ToString());
                summary.CheckInTime = r["CheckInTime"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["CheckInTime"]);
                summary.LunchInTime = r["LunchInTime"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["LunchInTime"]);
                summary.LunchOutTime = r["LunchOutTime"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["LunchOutTime"]);
                summary.CheckOutTime = r["CheckOutTime"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["CheckOutTime"]);
                summary.TodayStatus = r["TodayStatus"] == DBNull.Value ? "Not Checked In" : r["TodayStatus"].ToString();
            }
            r.Close();
            return summary;
        }

        public List<EmployeeAttendanceModel> GetAttendanceHistory(
            int userId, DateTime? startDate, DateTime? endDate, string status, string search, string sortOrder)
        {
            var list = new List<EmployeeAttendanceModel>();
            string sDate = startDate.HasValue ? "'" + startDate.Value.ToString("yyyy-MM-dd") + "'" : "NULL";
            string eDate = endDate.HasValue ? "'" + endDate.Value.ToString("yyyy-MM-dd") + "'" : "NULL";
            string st = (string.IsNullOrWhiteSpace(status) || status == "All") ? "NULL" : "'" + status.Replace("'", "''") + "'";
            string srch = string.IsNullOrWhiteSpace(search) ? "NULL" : "'" + search.Replace("'", "''") + "'";
            string sort = string.IsNullOrWhiteSpace(sortOrder) ? "'DESC'" : "'" + sortOrder.Replace("'", "''") + "'";

            string q = $"exec dbo.sp_Employee_GetAttendanceHistory {userId}, {sDate}, {eDate}, {st}, {srch}, {sort}, 1, 10000";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new EmployeeAttendanceModel
                {
                    AttendanceId = int.Parse(r["AttendanceId"].ToString()),
                    UserId = userId,
                    Date = Convert.ToDateTime(r["Date"]),
                    CheckIn = r["CheckIn"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["CheckIn"]),
                    CheckOut = r["CheckOut"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["CheckOut"]),
                    Status = r["Status"] == DBNull.Value ? "Absent" : r["Status"].ToString(),
                    BreakHours = r["BreakHours"] == DBNull.Value ? 0m : decimal.Parse(r["BreakHours"].ToString()),
                    Late = r["Late"] == DBNull.Value ? 0 : int.Parse(r["Late"].ToString()),
                    ProductionHours = r["ProductionHours"] == DBNull.Value ? 0m : decimal.Parse(r["ProductionHours"].ToString()),
                    WorkingHours = r["WorkingHours"] == DBNull.Value ? 0m : decimal.Parse(r["WorkingHours"].ToString()),
                    TotalRecords = r["TotalRecords"] == DBNull.Value ? 0 : int.Parse(r["TotalRecords"].ToString())
                });
            }
            r.Close();
            return list;
        }

        public string CheckIn(int userId)
        {
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Employee_CheckIn {userId}", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Check-In processed.";
        }

        public string PunchLunch(int userId, bool lunchOut)
        {
            int flag = lunchOut ? 1 : 0;
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Employee_PunchLunch {userId}, {flag}", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "";
        }

        public string CheckOut(int userId)
        {
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Employee_CheckOut {userId}", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Check-Out processed.";
        }
    }
}