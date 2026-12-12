using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;

namespace HRMS_Main.Service
{
    public class AdminAttendanceService : IAdminAttendanceService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        // 1. Get Today's Dashboard Summary + Total Employees Count
        public AdminAttendanceDashboardModel GetTodayDashboard()
        {
            AdminAttendanceDashboardModel summary = new AdminAttendanceDashboardModel();

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                SqlCommand empCmd = new SqlCommand("SELECT COUNT(*) FROM [User]", con);
                object totalEmpObj = empCmd.ExecuteScalar();
                summary.TotalRecords = totalEmpObj == null || totalEmpObj == DBNull.Value
                    ? 0 : Convert.ToInt32(totalEmpObj);

                SqlCommand cmd = new SqlCommand("sp_GetAdmin_Dashboard", con);
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        summary.PresentDays = dr["PresentDays"] == DBNull.Value
                            ? 0 : Convert.ToInt32(dr["PresentDays"]);

                        summary.AbsentDays = dr["AbsentDays"] == DBNull.Value
                            ? 0 : Convert.ToInt32(dr["AbsentDays"]);

                        summary.HalfDays = dr["HalfDays"] == DBNull.Value
                            ? 0 : Convert.ToInt32(dr["HalfDays"]);

                        summary.LateCount = dr["Late"] == DBNull.Value
                            ? 0 : Convert.ToInt32(dr["Late"]);
                    }
                }
            }

            return summary;
        }

        // 2. Get Departments for Filter Dropdown
        public List<AttendanceDepartmentModel> GetDepartments()
        {
            List<AttendanceDepartmentModel> list = new List<AttendanceDepartmentModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_GetDepartment", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        AttendanceDepartmentModel obj = new AttendanceDepartmentModel();
                        obj.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                        obj.Name = dr["Name"].ToString();
                        list.Add(obj);
                    }
                }
            }

            return list;
        }

        // 3. Get All Admin Attendance Records
        public List<AdminAttendanceModel> GetAdminAttendanceList()
        {
            List<AdminAttendanceModel> list = new List<AdminAttendanceModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Attendance_GetAdminList", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Search", DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", DBNull.Value);
                cmd.Parameters.AddWithValue("@DepartmentId", DBNull.Value);
                cmd.Parameters.AddWithValue("@StartDate", DBNull.Value);
                cmd.Parameters.AddWithValue("@EndDate", DBNull.Value);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    bool hasProfilePic = false;
                    for (int i = 0; i < dr.FieldCount; i++)
                    {
                        if (dr.GetName(i).Equals("ProfilePicture", StringComparison.OrdinalIgnoreCase))
                        {
                            hasProfilePic = true;
                            break;
                        }
                    }

                    while (dr.Read())
                    {
                        AdminAttendanceModel obj = new AdminAttendanceModel();
                        obj.AttendanceId = Convert.ToInt32(dr["AttendanceId"]);
                        obj.UserId = Convert.ToInt32(dr["UserId"]);
                        obj.Date = Convert.ToDateTime(dr["Date"]);
                        obj.EmployeeName = dr["EmployeeName"].ToString();
                        obj.DepartmentName = dr["DepartmentName"] == DBNull.Value
                            ? "" : dr["DepartmentName"].ToString();

                        string pic = (hasProfilePic && dr["ProfilePicture"] != DBNull.Value)
                            ? dr["ProfilePicture"].ToString()
                            : string.Empty;

                        obj.ProfilePicture = string.IsNullOrWhiteSpace(pic)
                            ? "../assets/img/profiles/avatar-01.jpg"
                            : pic;

                        obj.Status = dr["Status"] == DBNull.Value
                            ? "Absent" : dr["Status"].ToString();

                        obj.CheckIn = dr["CheckIn"] == DBNull.Value
                            ? (DateTime?)null : Convert.ToDateTime(dr["CheckIn"]);

                        obj.CheckOut = dr["CheckOut"] == DBNull.Value
                            ? (DateTime?)null : Convert.ToDateTime(dr["CheckOut"]);

                        obj.BreakHours = dr["BreakHours"] == DBNull.Value
                            ? 0 : Convert.ToDecimal(dr["BreakHours"]);

                        obj.Late = dr["Late"] == DBNull.Value
                            ? 0 : Convert.ToInt32(dr["Late"]);

                        obj.ProductionHours = dr["ProductionHours"] == DBNull.Value
                            ? 0 : Convert.ToDecimal(dr["ProductionHours"]);

                        list.Add(obj);
                    }
                }
            }

            return list;
        }

        // 4. Update Attendance From Modal
        public string UpdateAttendance(AdminAttendanceModel model)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_EditAttendence", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@attendid", model.AttendanceId);
                cmd.Parameters.AddWithValue("@date", model.Date.Date);
                cmd.Parameters.AddWithValue("@checkin", (object)model.CheckIn ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@checkout", (object)model.CheckOut ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@late", model.Late);
                cmd.Parameters.AddWithValue("@BreackHours", model.BreakHours);
                cmd.Parameters.AddWithValue("@ProductionHours", model.ProductionHours);
                cmd.Parameters.AddWithValue("@status", model.Status);

                con.Open();
                cmd.ExecuteNonQuery();

                return "Attendance Updated Successfully";
            }
        }
    }
}