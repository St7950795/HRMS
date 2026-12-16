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
    public class AdminAttendanceService : IAdminAttendanceService, IDisposable
    {
        SqlConnection conn;

        public AdminAttendanceService()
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

        private static string SqlTime(DateTime? value)
        {
            if (!value.HasValue) return "NULL";
            return "'" + value.Value.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture) + "'";
        }

        // 1. Get Today's Dashboard Summary + Total Employees Count
        public AdminAttendanceDashboardModel GetTodayDashboard()
        {
            AdminAttendanceDashboardModel summary = new AdminAttendanceDashboardModel();

            SqlCommand empCmd = new SqlCommand("SELECT COUNT(*) FROM [User]", conn);
            object totalEmpObj = empCmd.ExecuteScalar();
            summary.TotalRecords = totalEmpObj == null || totalEmpObj == DBNull.Value
                ? 0 : Convert.ToInt32(totalEmpObj);

            string q = "exec dbo.sp_GetAdmin_Dashboard";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    summary.PresentDays = r["PresentDays"] == DBNull.Value
                        ? 0 : int.Parse(r["PresentDays"].ToString());
                    summary.AbsentDays = r["AbsentDays"] == DBNull.Value
                        ? 0 : int.Parse(r["AbsentDays"].ToString());
                    summary.HalfDays = r["HalfDays"] == DBNull.Value
                        ? 0 : int.Parse(r["HalfDays"].ToString());
                    summary.LateCount = r["Late"] == DBNull.Value
                        ? 0 : int.Parse(r["Late"].ToString());
                }
            }

            return summary;
        }

        // 2. Get Departments for Filter Dropdown
        public List<AttendanceDepartmentModel> GetDepartments()
        {
            List<AttendanceDepartmentModel> list = new List<AttendanceDepartmentModel>();

            string q = "exec dbo.sp_GetDepartment";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    AttendanceDepartmentModel obj = new AttendanceDepartmentModel();
                    obj.DepartmentId = int.Parse(r["DepartmentId"].ToString());
                    obj.Name = r["Name"].ToString();
                    list.Add(obj);
                }
            }

            return list;
        }

        // 3. Get All Admin Attendance Records
        public List<AdminAttendanceModel> GetAdminAttendanceList()
        {
            List<AdminAttendanceModel> list = new List<AdminAttendanceModel>();

            string q = "exec dbo.sp_Attendance_GetAdminList NULL, NULL, NULL, NULL, NULL";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                bool hasProfilePic = false;
                for (int i = 0; i < r.FieldCount; i++)
                {
                    if (r.GetName(i).Equals("ProfilePicture", StringComparison.OrdinalIgnoreCase))
                    {
                        hasProfilePic = true;
                        break;
                    }
                }

                while (r.Read())
                {
                    AdminAttendanceModel obj = new AdminAttendanceModel();
                    obj.AttendanceId = int.Parse(r["AttendanceId"].ToString());
                    obj.UserId = int.Parse(r["UserId"].ToString());
                    obj.Date = Convert.ToDateTime(r["Date"]);
                    obj.EmployeeName = r["EmployeeName"].ToString();
                    obj.DepartmentName = r["DepartmentName"].ToString();

                    string pic = (hasProfilePic && r["ProfilePicture"] != DBNull.Value)
                        ? r["ProfilePicture"].ToString()
                        : string.Empty;
                    obj.ProfilePicture = string.IsNullOrWhiteSpace(pic)
                        ? "../assets/img/profiles/avatar-01.jpg"
                        : pic;
                    obj.Status = r["Status"] == DBNull.Value
                        ? "Absent" : r["Status"].ToString();
                    obj.CheckIn = r["CheckIn"] == DBNull.Value
                        ? (DateTime?)null : Convert.ToDateTime(r["CheckIn"]);
                    obj.CheckOut = r["CheckOut"] == DBNull.Value
                        ? (DateTime?)null : Convert.ToDateTime(r["CheckOut"]);
                    obj.BreakHours = r["BreakHours"] == DBNull.Value
                        ? 0 : decimal.Parse(r["BreakHours"].ToString());
                    obj.Late = r["Late"] == DBNull.Value
                        ? 0 : int.Parse(r["Late"].ToString());
                    obj.ProductionHours = r["ProductionHours"] == DBNull.Value
                        ? 0 : decimal.Parse(r["ProductionHours"].ToString());

                    list.Add(obj);
                }
            }

            return list;
        }

        // 4. Update Attendance From Modal
        public string UpdateAttendance(AdminAttendanceModel model)
        {
            string breakHoursSql = model.BreakHours.ToString(CultureInfo.InvariantCulture);
            string productionHoursSql = model.ProductionHours.ToString(CultureInfo.InvariantCulture);
            string q = $"exec dbo.sp_EditAttendence {model.AttendanceId}, {SqlDate(model.Date.Date)}, " +
                       $"{SqlTime(model.CheckIn)}, {SqlTime(model.CheckOut)}, {model.Late}, {breakHoursSql}, " +
                       $"{productionHoursSql}, {SqlText(model.Status)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.ExecuteNonQuery();

            return "Attendance Updated Successfully";
        }
    }
}
