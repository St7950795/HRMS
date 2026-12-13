
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

using HRMS_Main.Model;
using HRMS_Main.IService;

namespace HRMS_Main.Service
{
    public class EmployeeLeaveService : IEmployeeLeaveService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;


        // 1. Get Leave Summary Cards
        public List<EmployeeLeaveSummaryModel> GetLeaveSummary(int userId)
        {
            List<EmployeeLeaveSummaryModel> list =
                new List<EmployeeLeaveSummaryModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_EmployeeLeave_GetSummary", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    EmployeeLeaveSummaryModel obj =
                        new EmployeeLeaveSummaryModel();

                    obj.LeaveTypeId =
                        Convert.ToInt32(dr["LeaveTypeId"]);

                    obj.LeaveType =
                        dr["LeaveType"].ToString();

                    obj.TotalLeaves =
                        Convert.ToInt32(dr["TotalLeaves"]);

                    obj.UsedLeaves =
                        Convert.ToInt32(dr["UsedLeaves"]);

                    obj.RemainingLeaves =
                        Convert.ToInt32(dr["RemainingLeaves"]);

                    list.Add(obj);
                }
            }

            return list;
        }


        // 2. Get Employee Leave Requests
        public List<EmployeeLeaveModel> GetLeaveRequests(int userId)
        {
            List<EmployeeLeaveModel> list =
                new List<EmployeeLeaveModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_EmployeeLeave_GetRequests", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    EmployeeLeaveModel obj =
                        new EmployeeLeaveModel();

                    obj.LeaveRequestId =
                        Convert.ToInt32(dr["LeaveRequestId"]);

                    obj.LeaveTypeId =
                        Convert.ToInt32(dr["LeaveTypeId"]);

                    obj.LeaveType =
                        dr["LeaveType"].ToString();

                    obj.StartDate =
                        Convert.ToDateTime(dr["StartDate"]);

                    obj.EndDate =
                        Convert.ToDateTime(dr["EndDate"]);

                    obj.Reason =
                        dr["Reason"] == DBNull.Value
                        ? "" : dr["Reason"].ToString();

                    obj.NumberOfDays =
                        Convert.ToInt32(dr["NumberOfDays"]);

                    obj.Status =
                        dr["Status"].ToString();

                    list.Add(obj);
                }
            }

            return list;
        }


        // 3. Get Employee Leave Types
        public List<EmployeeLeaveTypeModel> GetLeaveTypes(int userId)
        {
            List<EmployeeLeaveTypeModel> list =
                new List<EmployeeLeaveTypeModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_EmployeeLeave_GetTypes", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    EmployeeLeaveTypeModel obj =
                        new EmployeeLeaveTypeModel();

                    obj.LeaveTypeId =
                        Convert.ToInt32(dr["LeaveTypeId"]);

                    obj.LeaveType =
                        dr["LeaveType"].ToString();

                    list.Add(obj);
                }
            }

            return list;
        }


        // 4. Apply Leave
        public string ApplyLeave(EmployeeApplyLeaveModel model)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_EmployeeLeave_Apply", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@UserId", model.UserId);

                cmd.Parameters.AddWithValue(
                    "@LeaveTypeId", model.LeaveTypeId);

                cmd.Parameters.AddWithValue(
                    "@StartDate", model.StartDate);

                cmd.Parameters.AddWithValue(
                    "@EndDate", model.EndDate);

                cmd.Parameters.AddWithValue(
                    "@Reason", model.Reason);

                con.Open();

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    return result.ToString();
                }

                return "Unable To Apply Leave";
            }
        }
    }
}
