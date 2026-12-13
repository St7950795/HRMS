using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;

namespace HRMS_Main.Service
{
    public class AdminDepartmentLeaveService : IAdminDepartmentLeaveService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        // 1. Get All Department Leave Allocations
        public List<AdminDepartmentLeaveModel> GetAllDepartmentLeaveDetails()
        {
            List<AdminDepartmentLeaveModel> list = new List<AdminDepartmentLeaveModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Leave_GetAllDepartmentLeaveDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        AdminDepartmentLeaveModel obj = new AdminDepartmentLeaveModel();
                        obj.DepartmentLeavesId = Convert.ToInt32(dr["DepartmentLeavesId"]);
                        obj.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                        obj.DepartmentName = dr["DepartmentName"].ToString();
                        obj.LeaveTypeId = Convert.ToInt32(dr["LeaveTypeId"]);
                        obj.LeaveType = dr["LeaveType"].ToString();
                        obj.LeavesCount = Convert.ToInt32(dr["LeavesCount"]);
                        obj.Status = dr["Status"] == DBNull.Value
                            ? "Active"
                            : dr["Status"].ToString();

                        list.Add(obj);
                    }
                }
            }

            return list;
        }

        // 2. Delete Department Leave Allocation
        public string DeleteDepartmentLeave(int departmentLeavesId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Leave_DeleteDepartmentLeave", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DepartmentLeavesId", departmentLeavesId);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return dr["Message"].ToString();
                    }
                }
            }

            return "Department Leave Deleted Successfully";
        }
    }
}