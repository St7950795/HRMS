using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class AdminLeaveTypeService : IAdminLeaveTypeService
    {
        SqlConnection conn;

        public AdminLeaveTypeService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public List<AdminLeaveTypeModel> GetLeaveTypes()
        {
            var list = new List<AdminLeaveTypeModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_Leave_GetLeaveTypes", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                string status = "Active";
                try { if (r["Status"] != DBNull.Value) status = r["Status"].ToString(); } catch { }

                list.Add(new AdminLeaveTypeModel
                {
                    LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString()),
                    LeaveType = r["LeaveType"].ToString(),
                    Status = status
                });
            }
            r.Close();
            return list;
        }

        public string AddLeaveType(string leaveType, string status)
        {
            string lt = (leaveType ?? "").Replace("'", "''");
            string st = string.IsNullOrWhiteSpace(status) ? "Active" : status.Replace("'", "''");
            string q = $"exec dbo.sp_Leave_AddLeaveType '{lt}', '{st}'";
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Leave Type Added Successfully";
        }

        public string DeleteLeaveType(int leaveTypeId)
        {
            string q = $"exec dbo.sp_Leave_DeleteLeaveType {leaveTypeId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Leave Type Deleted Successfully";
        }
    }
}