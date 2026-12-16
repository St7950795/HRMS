using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class EmployeeAttendanceService : IEmployeeAttendanceService, IDisposable
    {
        SqlConnection conn;

        public EmployeeAttendanceService()
        {
            string connStr;
            if (ConfigurationManager.ConnectionStrings["dbconn"] != null)
                connStr = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            else
                connStr = Database.ConnectionString;

            conn = new SqlConnection(connStr);
            conn.Open();
            HttpContext.Current?.DisposeOnPipelineCompleted(conn);
        }

        public void Dispose()
        {
            conn.Dispose();
        }

        private static string SqlText(string value)
        {
            if (value == null) return "NULL";
            return "N'" + value.Replace("'", "''") + "'";
        }

        private static string SqlDate(DateTime? value)
        {
            if (!value.HasValue) return "NULL";
            return "'" + value.Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "'";
        }

        public EmployeeAttendanceSummaryModel GetEmployeeSummary(int userId)
        {
            EmployeeAttendanceSummaryModel summary = new EmployeeAttendanceSummaryModel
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
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    summary.EmployeeName = r["EmployeeName"] == DBNull.Value
                        ? "Employee"
                        : r["EmployeeName"].ToString();
                    summary.TodayProductionHours = r["TodayProductionHours"] == DBNull.Value
                        ? 0m
                        : decimal.Parse(r["TodayProductionHours"].ToString());
                    summary.TargetDailyHours = r["TargetDailyHours"] == DBNull.Value
                        ? 9m
                        : decimal.Parse(r["TargetDailyHours"].ToString());
                    summary.WeekHours = r["WeekHours"] == DBNull.Value
                        ? 0m
                        : decimal.Parse(r["WeekHours"].ToString());
                    summary.TargetWeeklyHours = r["TargetWeeklyHours"] == DBNull.Value
                        ? 40m
                        : decimal.Parse(r["TargetWeeklyHours"].ToString());
                    summary.MonthHours = r["MonthHours"] == DBNull.Value
                        ? 0m
                        : decimal.Parse(r["MonthHours"].ToString());
                    summary.TargetMonthlyHours = r["TargetMonthlyHours"] == DBNull.Value
                        ? 160m
                        : decimal.Parse(r["TargetMonthlyHours"].ToString());
                    summary.MonthOvertimeHours = r["MonthOvertimeHours"] == DBNull.Value
                        ? 0m
                        : decimal.Parse(r["MonthOvertimeHours"].ToString());
                    summary.TargetOvertimeHours = r["TargetOvertimeHours"] == DBNull.Value
                        ? 28m
                        : decimal.Parse(r["TargetOvertimeHours"].ToString());
                    summary.TotalWorkingHours = r["TotalWorkingHours"] == DBNull.Value
                        ? 0m
                        : decimal.Parse(r["TotalWorkingHours"].ToString());
                    summary.BreakHours = r["BreakHours"] == DBNull.Value
                        ? 0m
                        : decimal.Parse(r["BreakHours"].ToString());
                    summary.OvertimeHours = r["OvertimeHours"] == DBNull.Value
                        ? 0m
                        : decimal.Parse(r["OvertimeHours"].ToString());
                    summary.CheckInTime = r["CheckInTime"] == DBNull.Value
                        ? (DateTime?)null
                        : Convert.ToDateTime(r["CheckInTime"]);
                    summary.LunchInTime = r["LunchInTime"] as DateTime?;
                    summary.LunchOutTime = r["LunchOutTime"] as DateTime?;
                    summary.CheckOutTime = r["CheckOutTime"] == DBNull.Value
                        ? (DateTime?)null
                        : Convert.ToDateTime(r["CheckOutTime"]);
                    summary.TodayStatus = r["TodayStatus"] == DBNull.Value
                        ? "Not Checked In"
                        : r["TodayStatus"].ToString();
                }
            }

            return summary;
        }

        public List<EmployeeAttendanceModel> GetAttendanceHistory(
            int userId,
            DateTime? startDate,
            DateTime? endDate,
            string status,
            string search,
            string sortOrder)
        {
            List<EmployeeAttendanceModel> list = new List<EmployeeAttendanceModel>();

            string statusSql = SqlText(string.IsNullOrWhiteSpace(status) || status == "All" ? null : status);
            string searchSql = SqlText(string.IsNullOrWhiteSpace(search) ? null : search);
            string sortOrderSql = SqlText(string.IsNullOrWhiteSpace(sortOrder) ? "DESC" : sortOrder);
            string q = $"exec dbo.sp_Employee_GetAttendanceHistory {userId}, {SqlDate(startDate)}, " +
                       $"{SqlDate(endDate)}, {statusSql}, {searchSql}, {sortOrderSql}, 1, 10000";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    EmployeeAttendanceModel item = new EmployeeAttendanceModel
                    {
                        AttendanceId = int.Parse(r["AttendanceId"].ToString()),
                        UserId = userId,
                        Date = Convert.ToDateTime(r["Date"]),
                        CheckIn = r["CheckIn"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(r["CheckIn"]),
                        CheckOut = r["CheckOut"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(r["CheckOut"]),
                        Status = r["Status"] == DBNull.Value
                            ? "Absent"
                            : r["Status"].ToString(),
                        BreakHours = r["BreakHours"] == DBNull.Value
                            ? 0m
                            : decimal.Parse(r["BreakHours"].ToString()),
                        Late = r["Late"] == DBNull.Value
                            ? 0
                            : int.Parse(r["Late"].ToString()),
                        ProductionHours = r["ProductionHours"] == DBNull.Value
                            ? 0m
                            : decimal.Parse(r["ProductionHours"].ToString()),
                        WorkingHours = r["WorkingHours"] == DBNull.Value
                            ? 0m
                            : decimal.Parse(r["WorkingHours"].ToString()),
                        TotalRecords = r["TotalRecords"] == DBNull.Value
                            ? 0
                            : int.Parse(r["TotalRecords"].ToString())
                    };

                    list.Add(item);
                }
            }

            return list;
        }

        public string CheckIn(int userId)
        {
            string q = $"exec dbo.sp_Employee_CheckIn {userId}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null ? "Check-In processed." : result.ToString();
        }

        public string PunchLunch(int userId, bool lunchOut)
        {
            int lunchOutSql = lunchOut ? 1 : 0;
            string q = $"exec dbo.sp_Employee_PunchLunch {userId}, {lunchOutSql}";
            SqlCommand cmd = new SqlCommand(q, conn);
            return (string)cmd.ExecuteScalar();
        }

        public string CheckOut(int userId)
        {
            string q = $"exec dbo.sp_Employee_CheckOut {userId}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null ? "Check-Out processed." : result.ToString();
        }
    }
}
