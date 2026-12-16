using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class AdminLeaveSettingService : IAdminLeaveSettingService, IDisposable
    {
        SqlConnection conn;

        public AdminLeaveSettingService()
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

        // 1. Get All Leave Types for Settings Cards
        public List<AdminLeaveSettingModel> GetLeaveSettings()
        {
            List<AdminLeaveSettingModel> list = new List<AdminLeaveSettingModel>();

            string q = "exec dbo.sp_Leave_GetLeaveTypes";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                bool hasStatusColumn = false;
                for (int i = 0; i < r.FieldCount; i++)
                {
                    if (r.GetName(i).Equals("Status", StringComparison.OrdinalIgnoreCase))
                    {
                        hasStatusColumn = true;
                        break;
                    }
                }

                while (r.Read())
                {
                    AdminLeaveSettingModel obj = new AdminLeaveSettingModel();
                    obj.LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString());
                    obj.LeaveType = r["LeaveType"].ToString();
                    obj.Status = (hasStatusColumn && r["Status"] != DBNull.Value)
                        ? r["Status"].ToString()
                        : "Active";

                    list.Add(obj);
                }
            }

            return list;
        }

        // 2. Toggle Active / Inactive Switch
        public string ToggleLeaveTypeStatus(int leaveTypeId)
        {
            string q = $"exec dbo.sp_Leave_ToggleLeaveTypeStatus {leaveTypeId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    return r["Message"].ToString();
                }
            }

            return "Status Updated Successfully";
        }

        // 3. Update Leave Type from Settings Modal
        public string UpdateLeaveType(int leaveTypeId, string leaveType, string status)
        {
            string leaveTypeSql = SqlText(leaveType ?? string.Empty);
            string statusSql = SqlText(string.IsNullOrWhiteSpace(status) ? "Active" : status);
            string q = $"exec dbo.sp_Leave_UpdateLeaveType {leaveTypeId}, {leaveTypeSql}, {statusSql}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    return r["Message"].ToString();
                }
            }

            return "Leave Settings Updated Successfully";
        }

        // 4. Get Departments for Custom Policy Modal
        public List<LeaveSettingDepartmentModel> GetDepartments()
        {
            List<LeaveSettingDepartmentModel> list = new List<LeaveSettingDepartmentModel>();

            string q = "exec dbo.sp_GetDepartment";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    LeaveSettingDepartmentModel obj = new LeaveSettingDepartmentModel();
                    obj.DepartmentId = int.Parse(r["DepartmentId"].ToString());
                    obj.Name = r["Name"].ToString();
                    list.Add(obj);
                }
            }

            return list;
        }

        // 5. Save Custom Department Policy
        public string SaveCustomPolicy(int departmentId, int leaveTypeId, int leavesCount)
        {
            string q = $"exec dbo.sp_Leave_AllocateDepartmentLeaves {departmentId}, {leaveTypeId}, {leavesCount}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    return r["Message"].ToString();
                }
            }

            return "Custom Policy Saved Successfully";
        }
    }
}
