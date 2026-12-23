using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class AdminAllocateLeaveService : IAdminAllocateLeaveService
    {
        SqlConnection conn;

        public AdminAllocateLeaveService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public List<DepartmentDropdownModel> GetDepartments()
        {
            var list = new List<DepartmentDropdownModel>();
            string q = "exec dbo.sp_GetDepartment";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new DepartmentDropdownModel
                {
                    DepartmentId = int.Parse(r["DepartmentId"].ToString()),
                    Name = r["Name"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public List<LeaveTypeDropdownModel> GetLeaveTypes()
        {
            var list = new List<LeaveTypeDropdownModel>();
            string q = "exec dbo.sp_Leave_GetLeaveTypes";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                string status = "Active";
                try { if (r["Status"] != DBNull.Value) status = r["Status"].ToString(); } catch { }

                if (status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                {
                    list.Add(new LeaveTypeDropdownModel
                    {
                        LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString()),
                        LeaveType = r["LeaveType"].ToString()
                    });
                }
            }
            r.Close();
            return list;
        }

        public string AllocateDepartmentLeave(AdminAllocateLeaveModel model)
        {
            string q = $"exec dbo.sp_Leave_AllocateDepartmentLeaves {model.DepartmentId}, {model.LeaveTypeId}, {model.LeavesCount}";
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Department Leave Allocated Successfully";
        }
    }
}