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
    public class AdminAllocateLeaveService : IAdminAllocateLeaveService, IDisposable
    {
        SqlConnection conn;

        public AdminAllocateLeaveService()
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

        // 1. Get Departments for Dropdown
        public List<DepartmentDropdownModel> GetDepartments()
        {
            List<DepartmentDropdownModel> list = new List<DepartmentDropdownModel>();

            string q = "exec dbo.sp_GetDepartment";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    DepartmentDropdownModel obj = new DepartmentDropdownModel();
                    obj.DepartmentId = int.Parse(r["DepartmentId"].ToString());
                    obj.Name = r["Name"].ToString();
                    list.Add(obj);
                }
            }

            return list;
        }

        // 2. Get Active Leave Types for Dropdown
        public List<LeaveTypeDropdownModel> GetLeaveTypes()
        {
            List<LeaveTypeDropdownModel> list = new List<LeaveTypeDropdownModel>();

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
                    string status = (hasStatusColumn && r["Status"] != DBNull.Value)
                        ? r["Status"].ToString()
                        : "Active";

                    if (status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                    {
                        LeaveTypeDropdownModel obj = new LeaveTypeDropdownModel();
                        obj.LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString());
                        obj.LeaveType = r["LeaveType"].ToString();
                        list.Add(obj);
                    }
                }
            }

            return list;
        }

        // 3. Allocate Leave Department-Wise
        public string AllocateDepartmentLeave(AdminAllocateLeaveModel model)
        {
            string q = $"exec dbo.sp_Leave_AllocateDepartmentLeaves {model.DepartmentId}, {model.LeaveTypeId}, " +
                       $"{model.LeavesCount}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    return r["Message"].ToString();
                }
            }

            return "Department Leave Allocated Successfully";
        }
    }
}
