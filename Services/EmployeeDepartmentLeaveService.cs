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
    public class EmployeeDepartmentLeaveService : IEmployeeDepartmentLeaveService, IDisposable
    {
        SqlConnection conn;

        public EmployeeDepartmentLeaveService()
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

        // Get Department Leave Details
        public List<EmployeeDepartmentLeaveModel> GetDepartmentLeaveDetails(int userId)
        {
            List<EmployeeDepartmentLeaveModel> list = new List<EmployeeDepartmentLeaveModel>();

            string userIdSql = userId > 0 ? userId.ToString() : "NULL";
            string q = $"exec dbo.sp_Employee_GetDepartmentLeaveDetails {userIdSql}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    EmployeeDepartmentLeaveModel obj = new EmployeeDepartmentLeaveModel();
                    obj.DepartmentLeavesId = int.Parse(r["DepartmentLeavesId"].ToString());
                    obj.DepartmentId = int.Parse(r["DepartmentId"].ToString());
                    obj.DepartmentName = r["DepartmentName"].ToString();
                    obj.LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString());
                    obj.LeaveType = r["LeaveType"].ToString();
                    obj.LeavesCount = int.Parse(r["LeavesCount"].ToString());
                    obj.Status = r["Status"].ToString();

                    list.Add(obj);
                }
            }

            return list;
        }

        // Delete Department Leave
        public string DeleteDepartmentLeave(int departmentLeavesId)
        {
            string q = $"exec dbo.sp_Leave_DeleteDepartmentLeave {departmentLeavesId}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();

            if (result != null && result != DBNull.Value)
            {
                return result.ToString();
            }

            return "Unable To Delete Department Leave";
        }
    }
}
