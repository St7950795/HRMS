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
    public class AdminDepartmentLeaveService : IAdminDepartmentLeaveService, IDisposable
    {
        SqlConnection conn;

        public AdminDepartmentLeaveService()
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

        // 1. Get All Department Leave Allocations
        public List<AdminDepartmentLeaveModel> GetAllDepartmentLeaveDetails()
        {
            List<AdminDepartmentLeaveModel> list = new List<AdminDepartmentLeaveModel>();

            string q = "exec dbo.sp_Leave_GetAllDepartmentLeaveDetails";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    AdminDepartmentLeaveModel obj = new AdminDepartmentLeaveModel();
                    obj.DepartmentLeavesId = int.Parse(r["DepartmentLeavesId"].ToString());
                    obj.DepartmentId = int.Parse(r["DepartmentId"].ToString());
                    obj.DepartmentName = r["DepartmentName"].ToString();
                    obj.LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString());
                    obj.LeaveType = r["LeaveType"].ToString();
                    obj.LeavesCount = int.Parse(r["LeavesCount"].ToString());
                    obj.Status = r["Status"] == DBNull.Value
                        ? "Active"
                        : r["Status"].ToString();

                    list.Add(obj);
                }
            }

            return list;
        }

        // 2. Delete Department Leave Allocation
        public string DeleteDepartmentLeave(int departmentLeavesId)
        {
            string q = $"exec dbo.sp_Leave_DeleteDepartmentLeave {departmentLeavesId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    return r["Message"].ToString();
                }
            }

            return "Department Leave Deleted Successfully";
        }
    }
}
