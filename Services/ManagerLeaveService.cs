using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class ManagerLeaveService : IManagerLeaveService
    {
        SqlConnection conn;

        public ManagerLeaveService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public List<ManagerLeaveTypeModel> GetLeaveTypes()
        {
            var list = new List<ManagerLeaveTypeModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_Leave_GetLeaveTypes", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ManagerLeaveTypeModel
                {
                    LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString()),
                    LeaveType = r["LeaveType"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public List<ManagerLeaveModel> GetManagerLeaveRequests(int managerId, int? leaveTypeId, string search, string sortOrder)
        {
            string fullName = GetManagerName(managerId, true);
            string firstName = GetManagerName(managerId, false);

            var list = FetchByManagerName(fullName, leaveTypeId, search, sortOrder);
            if (list.Count == 0 && !string.IsNullOrWhiteSpace(firstName) && firstName != fullName)
            {
                list = FetchByManagerName(firstName, leaveTypeId, search, sortOrder);
            }
            return list;
        }

        private List<ManagerLeaveModel> FetchByManagerName(string managerName, int? leaveTypeId, string search, string sortOrder)
        {
            var list = new List<ManagerLeaveModel>();
            if (string.IsNullOrWhiteSpace(managerName)) return list;

            string mName = managerName.Replace("'", "''");
            string typeId = leaveTypeId.HasValue ? leaveTypeId.Value.ToString() : "NULL";
            string srch = string.IsNullOrWhiteSpace(search) ? "NULL" : "'" + search.Trim().Replace("'", "''") + "'";
            string sort = (sortOrder == "ASC") ? "ASC" : "DESC";

            string q = $"exec dbo.sp_Leave_GetManagerLeaveRequests '{mName}', {typeId}, {srch}, NULL, NULL, '{sort}', 1, 1000";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ManagerLeaveModel
                {
                    LeaveRequestId = int.Parse(r["LeaveRequestId"].ToString()),
                    LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString()),
                    LeaveType = r["LeaveType"].ToString(),
                    UserId = int.Parse(r["UserId"].ToString()),
                    EmployeeName = r["EmployeeName"].ToString(),
                    ApprovedBy = r["ApprovedBy"].ToString(),
                    StartDate = Convert.ToDateTime(r["StartDate"]),
                    EndDate = Convert.ToDateTime(r["EndDate"]),
                    Reason = r["Reason"].ToString(),
                    NumberOfDays = int.Parse(r["NumberOfDays"].ToString()),
                    Status = r["Status"].ToString(),
                    TotalRecords = int.Parse(r["TotalRecords"].ToString())
                });
            }
            r.Close();
            return list;
        }

        public string ApproveLeaveRequest(int leaveRequestId, int managerId)
        {
            string fullName = GetManagerName(managerId, true);
            string firstName = GetManagerName(managerId, false);

            string msg = RunDecision("dbo.sp_Leave_ApproveRequest", leaveRequestId, fullName);
            if (msg.Contains("Not Found") && !string.IsNullOrWhiteSpace(firstName) && firstName != fullName)
            {
                msg = RunDecision("dbo.sp_Leave_ApproveRequest", leaveRequestId, firstName);
            }
            return msg;
        }

        public string RejectLeaveRequest(int leaveRequestId, int managerId)
        {
            string fullName = GetManagerName(managerId, true);
            string firstName = GetManagerName(managerId, false);

            string msg = RunDecision("dbo.sp_Leave_RejectRequest", leaveRequestId, fullName);
            if (msg.Contains("Not Found") && !string.IsNullOrWhiteSpace(firstName) && firstName != fullName)
            {
                msg = RunDecision("dbo.sp_Leave_RejectRequest", leaveRequestId, firstName);
            }
            return msg;
        }

        private string RunDecision(string spName, int leaveRequestId, string managerName)
        {
            string mName = (managerName ?? "").Replace("'", "''");
            SqlCommand cmd = new SqlCommand($"exec {spName} {leaveRequestId}, '{mName}'", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Done";
        }

        private string GetManagerName(int managerId, bool full)
        {
            int flag = full ? 1 : 0;
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Leave_GetManagerNameById {managerId}, {flag}", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString().Trim() : "";
        }

        public List<ManagerLeaveModel> GetDepartmentLeaveDetails(int departmentId, string search)
        {
            var list = new List<ManagerLeaveModel>();
            string deptId = departmentId > 0 ? departmentId.ToString() : "NULL";
            string srch = string.IsNullOrWhiteSpace(search) ? "NULL" : "'" + search.Trim().Replace("'", "''") + "'";

            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Leave_GetDepartmentLeaveDetails {deptId}, {srch}", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ManagerLeaveModel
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

        public string UpdateDepartmentLeave(int departmentLeavesId, int leavesCount, string status)
        {
            string st = (status ?? "Active").Replace("'", "''");
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Leave_UpdateDepartmentLeave {departmentLeavesId}, {leavesCount}, '{st}'", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Leave allocation updated successfully.";
        }

        public string DeleteDepartmentLeave(int departmentLeavesId)
        {
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Leave_DeleteDepartmentLeave {departmentLeavesId}", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Department Leave Deleted Successfully";
        }
    }
}