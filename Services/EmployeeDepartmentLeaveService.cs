using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class EmployeeDepartmentLeaveService : IEmployeeDepartmentLeaveService
    {
        SqlConnection conn;

        public EmployeeDepartmentLeaveService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public List<EmployeeDepartmentLeaveModel> GetDepartmentLeaveDetails(int userId)
        {
            var list = new List<EmployeeDepartmentLeaveModel>();
            string uId = userId > 0 ? userId.ToString() : "NULL";
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Employee_GetDepartmentLeaveDetails {uId}", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new EmployeeDepartmentLeaveModel
                {
                    DepartmentLeavesId = int.Parse(r["DepartmentLeavesId"].ToString()),
                    DepartmentId = int.Parse(r["DepartmentId"].ToString()),
                    DepartmentName = r["DepartmentName"].ToString(),
                    LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString()),
                    LeaveType = r["LeaveType"].ToString(),
                    LeavesCount = int.Parse(r["LeavesCount"].ToString()),
                    Status = r["Status"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public string DeleteDepartmentLeave(int departmentLeavesId)
        {
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Leave_DeleteDepartmentLeave {departmentLeavesId}", conn);
            object res = cmd.ExecuteScalar();
            return (res != null && res != DBNull.Value) ? res.ToString() : "Unable To Delete Department Leave";
        }
    }
}