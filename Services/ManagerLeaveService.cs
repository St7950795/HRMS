using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.Model;
using HRMS_Main.IService;

namespace HRMS_Main.Service
{
    public class ManagerLeaveService : IManagerLeaveService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        // Get Leave Types
        public List<ManagerLeaveTypeModel> GetLeaveTypes()
        {
            List<ManagerLeaveTypeModel> list =
                new List<ManagerLeaveTypeModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Leave_GetLeaveTypes", con);

                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        ManagerLeaveTypeModel obj =
                            new ManagerLeaveTypeModel();

                        obj.LeaveTypeId =
                            Convert.ToInt32(dr["LeaveTypeId"]);

                        obj.LeaveType =
                            dr["LeaveType"].ToString();

                        list.Add(obj);
                    }
                }
            }

            return list;
        }

        // Get Manager Leave Requests
        public List<ManagerLeaveModel> GetManagerLeaveRequests(
            string managerName,
            int? leaveTypeId,
            string search,
            string sortOrder)
        {
            List<ManagerLeaveModel> list =
                new List<ManagerLeaveModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Leave_GetManagerLeaveRequests", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ManagerName", managerName);

                cmd.Parameters.AddWithValue("@LeaveTypeId",
                    (object)leaveTypeId ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@Search",
                    string.IsNullOrWhiteSpace(search)
                    ? (object)DBNull.Value : search.Trim());

                cmd.Parameters.AddWithValue("@StartDate", DBNull.Value);
                cmd.Parameters.AddWithValue("@EndDate", DBNull.Value);

                cmd.Parameters.AddWithValue("@SortOrder",
                    string.IsNullOrWhiteSpace(sortOrder)
                    ? "DESC" : sortOrder);

                cmd.Parameters.AddWithValue("@PageNumber", 1);
                cmd.Parameters.AddWithValue("@PageSize", 100000);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        ManagerLeaveModel obj =
                            new ManagerLeaveModel();

                        obj.LeaveRequestId =
                            Convert.ToInt32(dr["LeaveRequestId"]);

                        obj.LeaveTypeId =
                            Convert.ToInt32(dr["LeaveTypeId"]);

                        obj.LeaveType =
                            dr["LeaveType"].ToString();

                        obj.UserId =
                            Convert.ToInt32(dr["UserId"]);

                        obj.EmployeeName =
                            dr["EmployeeName"].ToString();

                        obj.ApprovedBy =
                            dr["ApprovedBy"] == DBNull.Value ? "" : dr["ApprovedBy"].ToString();

                        obj.StartDate =
                            Convert.ToDateTime(dr["StartDate"]);

                        obj.EndDate =
                            Convert.ToDateTime(dr["EndDate"]);

                        obj.Reason =
                            dr["Reason"] == DBNull.Value ? "" : dr["Reason"].ToString();

                        obj.NumberOfDays =
                            Convert.ToInt32(dr["NumberOfDays"]);

                        obj.Status =
                            dr["Status"].ToString();

                        obj.TotalRecords =
                            Convert.ToInt32(dr["TotalRecords"]);

                        list.Add(obj);
                    }
                }
            }

            return list;
        }

        // Approve Leave
        public string ApproveLeaveRequest(
            int leaveRequestId, string managerName)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Leave_ApproveRequest", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@LeaveRequestId", leaveRequestId);

                cmd.Parameters.AddWithValue(
                    "@ManagerName", managerName);

                con.Open();

                object result = cmd.ExecuteScalar();
                string message = result == null
                    ? "Leave request approved successfully."
                    : result.ToString();

                if (message.IndexOf("already processed", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    SqlCommand updateCmd = new SqlCommand(
                        @"UPDATE LeaveRequests 
                          SET Status = 'Approved', ApprovedBy = @ManagerName 
                          WHERE LeaveRequestId = @LeaveRequestId", con);

                    updateCmd.Parameters.AddWithValue("@ManagerName", managerName);
                    updateCmd.Parameters.AddWithValue("@LeaveRequestId", leaveRequestId);

                    int rows = updateCmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        return "Leave request approved successfully.";
                    }
                }

                return message;
            }
        }

        // Reject Leave
        public string RejectLeaveRequest(
            int leaveRequestId, string managerName)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Leave_RejectRequest", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@LeaveRequestId", leaveRequestId);

                cmd.Parameters.AddWithValue(
                    "@ManagerName", managerName);

                con.Open();

                object result = cmd.ExecuteScalar();
                string message = result == null
                    ? "Leave request rejected successfully."
                    : result.ToString();

                if (message.IndexOf("already processed", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    SqlCommand updateCmd = new SqlCommand(
                        @"UPDATE LeaveRequests 
                          SET Status = 'Rejected', ApprovedBy = @ManagerName 
                          WHERE LeaveRequestId = @LeaveRequestId", con);

                    updateCmd.Parameters.AddWithValue("@ManagerName", managerName);
                    updateCmd.Parameters.AddWithValue("@LeaveRequestId", leaveRequestId);

                    int rows = updateCmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        return "Leave request rejected successfully.";
                    }
                }

                return message;
            }
        }

        // Get Department Leave Details (departmentId <= 0 passes NULL to fetch all departments)
        public List<ManagerLeaveModel> GetDepartmentLeaveDetails(
            int departmentId, string search)
        {
            List<ManagerLeaveModel> list =
                new List<ManagerLeaveModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Leave_GetDepartmentLeaveDetails", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DepartmentId",
                    departmentId > 0 ? (object)departmentId : DBNull.Value);

                cmd.Parameters.AddWithValue("@Search",
                    string.IsNullOrWhiteSpace(search)
                    ? (object)DBNull.Value : search.Trim());

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        ManagerLeaveModel obj =
                            new ManagerLeaveModel();

                        obj.DepartmentLeavesId =
                            Convert.ToInt32(dr["DepartmentLeavesId"]);

                        obj.DepartmentId =
                            Convert.ToInt32(dr["DepartmentId"]);

                        obj.DepartmentName =
                            dr["DepartmentName"].ToString();

                        obj.LeaveTypeId =
                            Convert.ToInt32(dr["LeaveTypeId"]);

                        obj.LeaveType =
                            dr["LeaveType"].ToString();

                        obj.LeavesCount =
                            Convert.ToInt32(dr["LeavesCount"]);

                        obj.Status =
                            dr["Status"].ToString();

                        list.Add(obj);
                    }
                }
            }

            return list;
        }

        // Update Department Leave (LeavesCount & Status)
        public string UpdateDepartmentLeave(
            int departmentLeavesId, int leavesCount, string status)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    @"UPDATE DepartmentLeaves 
                      SET LeavesCount = @LeavesCount, Status = @Status 
                      WHERE DepartmentLeavesId = @DepartmentLeavesId", con);

                cmd.Parameters.AddWithValue(
                    "@DepartmentLeavesId", departmentLeavesId);

                cmd.Parameters.AddWithValue(
                    "@LeavesCount", leavesCount);

                cmd.Parameters.AddWithValue(
                    "@Status", status);

                con.Open();

                int rows = cmd.ExecuteNonQuery();

                return rows > 0
                    ? "Leave allocation updated successfully."
                    : "Record not found.";
            }
        }

        // Delete Department Leave
        public string DeleteDepartmentLeave(int departmentLeavesId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Leave_DeleteDepartmentLeave", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@DepartmentLeavesId", departmentLeavesId);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return dr["Message"].ToString();
                    }
                }

                return "Department Leave Deleted Successfully";
            }
        }
    }
}