using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;

namespace HRMS_Main.Service
{
    public class AdminLeaveTypeService : IAdminLeaveTypeService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        public List<AdminLeaveTypeModel> GetLeaveTypes()
        {
            List<AdminLeaveTypeModel> list = new List<AdminLeaveTypeModel>();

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
                        AdminLeaveTypeModel obj = new AdminLeaveTypeModel();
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

        public string AddLeaveType(string leaveType, string status)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Leave_AddLeaveType", con);
                cmd.CommandType = CommandType.StoredProcedure;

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

            return "Leave Type Added Successfully";
        }

        public string DeleteLeaveType(int leaveTypeId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Leave_DeleteLeaveType", con);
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

            return "Leave Type Deleted Successfully";
        }
    }
}