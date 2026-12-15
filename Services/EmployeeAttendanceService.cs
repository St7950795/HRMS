using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class EmployeeAttendanceService : IEmployeeAttendanceService
    {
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

            using (var con = Database.Open())
            using (var cmd = Database.Procedure("dbo.sp_Employee_GetAttendanceSummary", con))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        summary.EmployeeName = dr["EmployeeName"] == DBNull.Value
                            ? "Employee"
                            : dr["EmployeeName"].ToString();

                        summary.TodayProductionHours = dr["TodayProductionHours"] == DBNull.Value
                            ? 0m
                            : Convert.ToDecimal(dr["TodayProductionHours"]);

                        summary.TargetDailyHours = dr["TargetDailyHours"] == DBNull.Value
                            ? 9m
                            : Convert.ToDecimal(dr["TargetDailyHours"]);

                        summary.WeekHours = dr["WeekHours"] == DBNull.Value
                            ? 0m
                            : Convert.ToDecimal(dr["WeekHours"]);

                        summary.TargetWeeklyHours = dr["TargetWeeklyHours"] == DBNull.Value
                            ? 40m
                            : Convert.ToDecimal(dr["TargetWeeklyHours"]);

                        summary.MonthHours = dr["MonthHours"] == DBNull.Value
                            ? 0m
                            : Convert.ToDecimal(dr["MonthHours"]);

                        summary.TargetMonthlyHours = dr["TargetMonthlyHours"] == DBNull.Value
                            ? 160m
                            : Convert.ToDecimal(dr["TargetMonthlyHours"]);

                        summary.MonthOvertimeHours = dr["MonthOvertimeHours"] == DBNull.Value
                            ? 0m
                            : Convert.ToDecimal(dr["MonthOvertimeHours"]);

                        summary.TargetOvertimeHours = dr["TargetOvertimeHours"] == DBNull.Value
                            ? 28m
                            : Convert.ToDecimal(dr["TargetOvertimeHours"]);

                        summary.TotalWorkingHours = dr["TotalWorkingHours"] == DBNull.Value
                            ? 0m
                            : Convert.ToDecimal(dr["TotalWorkingHours"]);

                        summary.BreakHours = dr["BreakHours"] == DBNull.Value
                            ? 0m
                            : Convert.ToDecimal(dr["BreakHours"]);

                        summary.OvertimeHours = dr["OvertimeHours"] == DBNull.Value
                            ? 0m
                            : Convert.ToDecimal(dr["OvertimeHours"]);

                        summary.CheckInTime = dr["CheckInTime"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(dr["CheckInTime"]);

                        summary.LunchInTime = dr["LunchInTime"] as DateTime?;
                        summary.LunchOutTime = dr["LunchOutTime"] as DateTime?;
                        summary.CheckOutTime = dr["CheckOutTime"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(dr["CheckOutTime"]);

                        summary.TodayStatus = dr["TodayStatus"] == DBNull.Value
                            ? "Not Checked In"
                            : dr["TodayStatus"].ToString();
                    }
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

            using (var con = Database.Open())
            using (var cmd = Database.Procedure("dbo.sp_Employee_GetAttendanceHistory", con))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@StartDate", (object)startDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EndDate", (object)endDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Status",
                    string.IsNullOrWhiteSpace(status) || status == "All"
                        ? (object)DBNull.Value
                        : status);
                cmd.Parameters.AddWithValue("@Search",
                    string.IsNullOrWhiteSpace(search)
                        ? (object)DBNull.Value
                        : search);
                cmd.Parameters.AddWithValue("@SortOrder",
                    string.IsNullOrWhiteSpace(sortOrder) ? "DESC" : sortOrder);
                cmd.Parameters.AddWithValue("@PageNumber", 1);
                cmd.Parameters.AddWithValue("@PageSize", 10000);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        EmployeeAttendanceModel item = new EmployeeAttendanceModel
                        {
                            AttendanceId = Convert.ToInt32(dr["AttendanceId"]),
                            UserId = userId,
                            Date = Convert.ToDateTime(dr["Date"]),
                            CheckIn = dr["CheckIn"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(dr["CheckIn"]),
                            CheckOut = dr["CheckOut"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(dr["CheckOut"]),
                            Status = dr["Status"] == DBNull.Value
                                ? "Absent"
                                : dr["Status"].ToString(),
                            BreakHours = dr["BreakHours"] == DBNull.Value
                                ? 0m
                                : Convert.ToDecimal(dr["BreakHours"]),
                            Late = dr["Late"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(dr["Late"]),
                            ProductionHours = dr["ProductionHours"] == DBNull.Value
                                ? 0m
                                : Convert.ToDecimal(dr["ProductionHours"]),
                            WorkingHours = dr["WorkingHours"] == DBNull.Value
                                ? 0m
                                : Convert.ToDecimal(dr["WorkingHours"]),
                            TotalRecords = dr["TotalRecords"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(dr["TotalRecords"])
                        };

                        list.Add(item);
                    }
                }
            }

            return list;
        }

        public string CheckIn(int userId)
        {
            using (var con = Database.Open())
            using (var cmd = Database.Procedure("dbo.sp_Employee_CheckIn", con))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);

                object result = cmd.ExecuteScalar();
                return result == null ? "Check-In processed." : result.ToString();
            }
        }

        public string PunchLunch(int userId, bool lunchOut)
        {
            using (var con = Database.Open())
            using (var cmd = Database.Procedure("dbo.sp_Employee_PunchLunch", con))
            {
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@LunchOut", SqlDbType.Bit).Value = lunchOut;
                return (string)cmd.ExecuteScalar();
            }
        }

        public string CheckOut(int userId)
        {
            using (var con = Database.Open())
            using (var cmd = Database.Procedure("dbo.sp_Employee_CheckOut", con))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);

                object result = cmd.ExecuteScalar();
                return result == null ? "Check-Out processed." : result.ToString();
            }
        }
    }
}