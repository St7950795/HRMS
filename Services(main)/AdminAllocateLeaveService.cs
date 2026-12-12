using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;

namespace HRMS_Main.Service
{
    public class AdminAllocateLeaveService : IAdminAllocateLeaveService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        // 1. Get Departments for Dropdown
        public List<DepartmentDropdownModel> GetDepartments()
        {
            List<DepartmentDropdownModel> list = new List<DepartmentDropdownModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_GetDepartment", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        DepartmentDropdownModel obj = new DepartmentDropdownModel();
                        obj.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                        obj.Name = dr["Name"].ToString();
                        list.Add(obj);
                    }
                }
            }

            return list;
        }

        // 2. Get Active Leave Types for Dropdown
        public List<LeaveTypeDropdownModel> GetLeaveTypes()
        {
            List<LeaveTypeDropdownModel> list = new List<LeaveTypeDropdownModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Leave_GetLeaveTypes", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    bool hasStatusColumn = false;
                    for (int i = 0; i < dr.FieldCount; i++)
                    {
                        if (dr.GetName(i).Equals("Status", StringComparison.OrdinalIgnoreCase))
                        {
                            hasStatusColumn = true;
                            break;
                        }
                    }

                    while (dr.Read())
                    {
                        string status = (hasStatusColumn && dr["Status"] != DBNull.Value)
                            ? dr["Status"].ToString()
                            : "Active";

                        if (status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                        {
                            LeaveTypeDropdownModel obj = new LeaveTypeDropdownModel();
                            obj.LeaveTypeId = Convert.ToInt32(dr["LeaveTypeId"]);
                            obj.LeaveType = dr["LeaveType"].ToString();
                            list.Add(obj);
                        }
                    }
                }
            }

            return list;
        }

        // 3. Allocate Leave Department-Wise
        public string AllocateDepartmentLeave(AdminAllocateLeaveModel model)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Leave_AllocateDepartmentLeaves", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DepartmentId", model.DepartmentId);
                cmd.Parameters.AddWithValue("@LeaveTypeId", model.LeaveTypeId);
                cmd.Parameters.AddWithValue("@LeavesCount", model.LeavesCount);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return dr["Message"].ToString();
                    }
                }
            }

            return "Department Leave Allocated Successfully";
        }
    }
}