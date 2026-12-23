using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class AdminLeaveSettingService : IAdminLeaveSettingService
    {
        SqlConnection conn;

        public AdminLeaveSettingService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public List<AdminLeaveSettingModel> GetLeaveSettings()
        {
            var list = new List<AdminLeaveSettingModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_Leave_GetLeaveTypes", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                string status = "Active";
                try { if (r["Status"] != DBNull.Value) status = r["Status"].ToString(); } catch { }

                list.Add(new AdminLeaveSettingModel
                {
                    LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString()),
                    LeaveType = r["LeaveType"].ToString(),
                    Status = status
                });
            }
            r.Close();
            return list;
        }

        public string ToggleLeaveTypeStatus(int leaveTypeId)
        {
            string q = $"exec dbo.sp_Leave_ToggleLeaveTypeStatus {leaveTypeId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Status Updated Successfully";
        }

        public string UpdateLeaveType(int leaveTypeId, string leaveType, string status)
        {
            string lt = (leaveType ?? "").Replace("'", "''");
            string st = string.IsNullOrWhiteSpace(status) ? "Active" : status.Replace("'", "''");
            string q = $"exec dbo.sp_Leave_UpdateLeaveType {leaveTypeId}, '{lt}', '{st}'";
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Leave Settings Updated Successfully";
        }

        public List<LeaveSettingDepartmentModel> GetDepartments()
        {
            var list = new List<LeaveSettingDepartmentModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_GetDepartment", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new LeaveSettingDepartmentModel
                {
                    DepartmentId = int.Parse(r["DepartmentId"].ToString()),
                    Name = r["Name"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public string SaveCustomPolicy(int departmentId, int leaveTypeId, int leavesCount)
        {
            string q = $"exec dbo.sp_Leave_AllocateDepartmentLeaves {departmentId}, {leaveTypeId}, {leavesCount}";
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Custom Policy Saved Successfully";
        }
    }
}