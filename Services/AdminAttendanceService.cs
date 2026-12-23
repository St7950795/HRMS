using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class AdminAttendanceService : IAdminAttendanceService
    {
        SqlConnection conn;

        public AdminAttendanceService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public AdminAttendanceDashboardModel GetTodayDashboard()
        {
            var summary = new AdminAttendanceDashboardModel();

            SqlCommand empCmd = new SqlCommand("exec dbo.sp_Attendance_GetTotalUsersCount", conn);
            object totalObj = empCmd.ExecuteScalar();
            summary.TotalRecords = (totalObj == null || totalObj == DBNull.Value) ? 0 : Convert.ToInt32(totalObj);

            SqlCommand cmd = new SqlCommand("exec dbo.sp_GetAdmin_Dashboard", conn);
            SqlDataReader r = cmd.ExecuteReader();
            if (r.Read())
            {
                summary.PresentDays = r["PresentDays"] == DBNull.Value ? 0 : int.Parse(r["PresentDays"].ToString());
                summary.AbsentDays = r["AbsentDays"] == DBNull.Value ? 0 : int.Parse(r["AbsentDays"].ToString());
                summary.HalfDays = r["HalfDays"] == DBNull.Value ? 0 : int.Parse(r["HalfDays"].ToString());
                summary.LateCount = r["Late"] == DBNull.Value ? 0 : int.Parse(r["Late"].ToString());
            }
            r.Close();
            return summary;
        }

        public List<AttendanceDepartmentModel> GetDepartments()
        {
            var list = new List<AttendanceDepartmentModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_GetDepartment", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new AttendanceDepartmentModel
                {
                    DepartmentId = int.Parse(r["DepartmentId"].ToString()),
                    Name = r["Name"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public List<AdminAttendanceModel> GetAdminAttendanceList()
        {
            var list = new List<AdminAttendanceModel>();
            string q = "exec dbo.sp_Attendance_GetAdminList NULL, NULL, NULL, NULL, NULL";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                string pic = "";
                try { if (r["ProfilePicture"] != DBNull.Value) pic = r["ProfilePicture"].ToString(); } catch { }

                list.Add(new AdminAttendanceModel
                {
                    AttendanceId = int.Parse(r["AttendanceId"].ToString()),
                    UserId = int.Parse(r["UserId"].ToString()),
                    Date = Convert.ToDateTime(r["Date"]),
                    EmployeeName = r["EmployeeName"].ToString(),
                    DepartmentName = r["DepartmentName"].ToString(),
                    ProfilePicture = string.IsNullOrWhiteSpace(pic) ? "../assets/img/profiles/avatar-01.jpg" : pic,
                    Status = r["Status"] == DBNull.Value ? "Absent" : r["Status"].ToString(),
                    CheckIn = r["CheckIn"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["CheckIn"]),
                    CheckOut = r["CheckOut"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["CheckOut"]),
                    BreakHours = r["BreakHours"] == DBNull.Value ? 0 : decimal.Parse(r["BreakHours"].ToString()),
                    Late = r["Late"] == DBNull.Value ? 0 : int.Parse(r["Late"].ToString()),
                    ProductionHours = r["ProductionHours"] == DBNull.Value ? 0 : decimal.Parse(r["ProductionHours"].ToString())
                });
            }
            r.Close();
            return list;
        }

        public string UpdateAttendance(AdminAttendanceModel model)
        {
            string date = "'" + model.Date.ToString("yyyy-MM-dd") + "'";
            string checkIn = model.CheckIn.HasValue ? "'" + model.CheckIn.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'" : "NULL";
            string checkOut = model.CheckOut.HasValue ? "'" + model.CheckOut.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'" : "NULL";
            string status = model.Status == null ? "NULL" : "'" + model.Status.Replace("'", "''") + "'";

            string q = $"exec dbo.sp_EditAttendence {model.AttendanceId}, {date}, {checkIn}, {checkOut}, {model.Late}, {model.BreakHours}, {model.ProductionHours}, {status}";
            SqlCommand cmd = new SqlCommand(q, conn);
            cmd.ExecuteNonQuery();
            return "Attendance Updated Successfully";
        }
    }
}