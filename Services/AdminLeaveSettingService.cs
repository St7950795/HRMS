using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;

namespace HRMS_Main.Service
{
    public class AdminLeaveSettingService : IAdminLeaveSettingService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        // 1. Get All Leave Types for Settings Cards
        public List<AdminLeaveSettingModel> GetLeaveSettings()
        {
            List<AdminLeaveSettingModel> list = new List<AdminLeaveSettingModel>();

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
                        AdminLeaveSettingModel obj = new AdminLeaveSettingModel();
                        obj.LeaveTypeId = Convert.ToInt32(dr["LeaveTypeId"]);
                        obj.LeaveType = dr["LeaveType"].ToString();
                        obj.Status = (hasStatusColumn && dr["Status"] != DBNull.Value)
                            ? dr["Status"].ToString()
                            : "Active";

                        list.Add(obj);
                    }
                }
            }

            return list;
        }

        // 2. Toggle Active / Inactive Switch
        public string ToggleLeaveTypeStatus(int leaveTypeId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Leave_ToggleLeaveTypeStatus", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@LeaveTypeId", leaveTypeId);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return dr["Message"].ToString();
                    }
                }
            }

            return "Status Updated Successfully";
        }

        // 3. Update Leave Type from Settings Modal
        public string UpdateLeaveType(int leaveTypeId, string leaveType, string status)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Leave_UpdateLeaveType", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@LeaveTypeId", leaveTypeId);
                cmd.Parameters.AddWithValue("@LeaveType", leaveType ?? string.Empty);
                cmd.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(status) ? "Active" : status);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return dr["Message"].ToString();
                    }
                }
            }

            return "Leave Settings Updated Successfully";
        }

        // 4. Get Departments for Custom Policy Modal
        public List<LeaveSettingDepartmentModel> GetDepartments()
        {
            List<LeaveSettingDepartmentModel> list = new List<LeaveSettingDepartmentModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_GetDepartment", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        LeaveSettingDepartmentModel obj = new LeaveSettingDepartmentModel();
                        obj.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                        obj.Name = dr["Name"].ToString();
                        list.Add(obj);
                    }
                }
            }

            return list;
        }

        // 5. Save Custom Department Policy
        public string SaveCustomPolicy(int departmentId, int leaveTypeId, int leavesCount)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Leave_AllocateDepartmentLeaves", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DepartmentId", departmentId);
                cmd.Parameters.AddWithValue("@LeaveTypeId", leaveTypeId);
                cmd.Parameters.AddWithValue("@LeavesCount", leavesCount);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return dr["Message"].ToString();
                    }
                }
            }

            return "Custom Policy Saved Successfully";
        }
    }
}