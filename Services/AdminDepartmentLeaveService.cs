using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class AdminDepartmentLeaveService : IAdminDepartmentLeaveService
    {
        SqlConnection conn;

        public AdminDepartmentLeaveService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public List<AdminDepartmentLeaveModel> GetAllDepartmentLeaveDetails()
        {
            var list = new List<AdminDepartmentLeaveModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_Leave_GetAllDepartmentLeaveDetails", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new AdminDepartmentLeaveModel
                {
                    DepartmentLeavesId = int.Parse(r["DepartmentLeavesId"].ToString()),
                    DepartmentId = int.Parse(r["DepartmentId"].ToString()),
                    DepartmentName = r["DepartmentName"].ToString(),
                    LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString()),
                    LeaveType = r["LeaveType"].ToString(),
                    LeavesCount = int.Parse(r["LeavesCount"].ToString()),
                    Status = r["Status"] == DBNull.Value ? "Active" : r["Status"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public string DeleteDepartmentLeave(int departmentLeavesId)
        {
            string q = $"exec dbo.sp_Leave_DeleteDepartmentLeave {departmentLeavesId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Department Leave Deleted Successfully";
        }
    }
}