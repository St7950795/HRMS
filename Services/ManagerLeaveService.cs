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
    public class ManagerLeaveService : IManagerLeaveService, IDisposable
    {
        SqlConnection conn;

        public ManagerLeaveService()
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

        private static string SqlText(string value)
        {
            if (value == null) return "NULL";
            return "N'" + value.Replace("'", "''") + "'";
        }

        // Get Leave Types
        public List<ManagerLeaveTypeModel> GetLeaveTypes()
        {
            List<ManagerLeaveTypeModel> list = new List<ManagerLeaveTypeModel>();

            string q = "exec dbo.sp_Leave_GetLeaveTypes";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    ManagerLeaveTypeModel obj = new ManagerLeaveTypeModel();
                    obj.LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString());
                    obj.LeaveType = r["LeaveType"].ToString();

                    list.Add(obj);
                }
            }

            return list;
        }

        // Legacy employee records may contain only the manager's first name.
        // Require an unambiguous match in the department for those records.
        private const string ManagerScope = @"
            FROM dbo.LeaveRequests L
            JOIN dbo.MasterLeaveTypes T ON T.LeaveTypeId = L.LeaveTypeId
            JOIN dbo.[User] U ON U.UserId = L.UserId
            JOIN dbo.[User] M ON M.UserId = @ManagerId
            JOIN dbo.Role R ON R.RoleId = M.RoleId AND R.RoleName = 'Manager'
            WHERE (LTRIM(RTRIM(U.ReportingManager)) = LTRIM(RTRIM(CONCAT(M.FirstName, ' ', M.LastName)))
                OR (LTRIM(RTRIM(U.ReportingManager)) = M.FirstName
                    AND U.DepartmentId = M.DepartmentId
                    AND NOT EXISTS (
                        SELECT 1 FROM dbo.[User] OtherManager
                        WHERE OtherManager.RoleId = M.RoleId AND OtherManager.UserId <> M.UserId
                          AND OtherManager.DepartmentId = M.DepartmentId
                          AND OtherManager.FirstName = M.FirstName)))";

        // Get Manager Leave Requests
        public List<ManagerLeaveModel> GetManagerLeaveRequests(
            int managerId,
            int? leaveTypeId,
            string search,
            string sortOrder)
        {
            List<ManagerLeaveModel> list = new List<ManagerLeaveModel>();

            string q = @"
                SELECT L.LeaveRequestId, L.LeaveTypeId, T.LeaveType, L.UserId,
                       CONCAT(U.FirstName, ' ', U.LastName) AS EmployeeName, L.ApprovedBy,
                       L.StartDate, L.EndDate, L.Reason, L.NumberOfDays, L.Status,
                       COUNT(*) OVER() AS TotalRecords
                " + ManagerScope + @"
                AND (@Type IS NULL OR L.LeaveTypeId = @Type)
                AND (@Search IS NULL OR U.FirstName LIKE @Search OR U.LastName LIKE @Search)
                ORDER BY L.StartDate " + (sortOrder == "ASC" ? "ASC" : "DESC") + ", L.LeaveRequestId DESC";
            using (var cmd = new SqlCommand(q, conn))
            {
                cmd.Parameters.Add("@ManagerId", SqlDbType.Int).Value = managerId;
                cmd.Parameters.Add("@Type", SqlDbType.Int).Value = (object)leaveTypeId ?? DBNull.Value;
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 102).Value =
                    string.IsNullOrWhiteSpace(search) ? (object)DBNull.Value : "%" + search.Trim() + "%";
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        ManagerLeaveModel obj = new ManagerLeaveModel();
                        obj.LeaveRequestId = int.Parse(r["LeaveRequestId"].ToString());
                        obj.LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString());
                        obj.LeaveType = r["LeaveType"].ToString();
                        obj.UserId = int.Parse(r["UserId"].ToString());
                        obj.EmployeeName = r["EmployeeName"].ToString();
                        obj.ApprovedBy = r["ApprovedBy"].ToString();
                        obj.StartDate = Convert.ToDateTime(r["StartDate"]);
                        obj.EndDate = Convert.ToDateTime(r["EndDate"]);
                        obj.Reason = r["Reason"].ToString();
                        obj.NumberOfDays = int.Parse(r["NumberOfDays"].ToString());
                        obj.Status = r["Status"].ToString();
                        obj.TotalRecords = int.Parse(r["TotalRecords"].ToString());

                        list.Add(obj);
                    }
                }
            }
            return list;
        }

        public string ApproveLeaveRequest(int leaveRequestId, int managerId)
        {
            return DecideLeave(leaveRequestId, managerId, true);
        }

        public string RejectLeaveRequest(int leaveRequestId, int managerId)
        {
            return DecideLeave(leaveRequestId, managerId, false);
        }

        private string DecideLeave(int leaveRequestId, int managerId, bool approve)
        {
            const string sql = @"
                DECLARE @Employee int, @Type int, @Days int;
                UPDATE L SET Status = @Decision, ApprovedBy = CONCAT(M.FirstName, ' ', M.LastName),
                       @Employee = L.UserId, @Type = L.LeaveTypeId, @Days = L.NumberOfDays
                " + ManagerScope + @"
                  AND L.LeaveRequestId = @RequestId AND L.Status = 'Pending';
                IF @@ROWCOUNT = 0 RETURN;
                IF @Decision = 'Approved'
                BEGIN
                    -- Consume each active allocation only up to its available balance.
                    DECLARE @Id int, @Take int;
                    IF @Days IS NULL OR @Days <= 0 RETURN;
                    WHILE @Days > 0
                    BEGIN
                        SELECT TOP (1) @Id = B.LeaveBalanceId,
                            @Take = CASE WHEN B.TotalLeaves - B.UsedLeaves < @Days
                                         THEN B.TotalLeaves - B.UsedLeaves ELSE @Days END
                        FROM dbo.LeaveBalances B WITH (UPDLOCK)
                        JOIN dbo.DepartmentLeaves D ON D.DepartmentLeavesId = B.DepartmentLeavesId
                        WHERE B.UserId = @Employee AND B.LeaveTypeId = @Type
                          AND D.Status = 'Active' AND B.TotalLeaves > B.UsedLeaves
                        ORDER BY B.LeaveBalanceId;
                        IF @@ROWCOUNT = 0 BEGIN SELECT 0; RETURN; END;
                        UPDATE dbo.LeaveBalances SET UsedLeaves = UsedLeaves + @Take
                        WHERE LeaveBalanceId = @Id;
                        SET @Days = @Days - @Take;
                    END;
                END;
                SELECT 1;";
            using (var transaction = conn.BeginTransaction())
            using (var cmd = new SqlCommand(sql, conn, transaction))
            {
                cmd.Parameters.Add("@ManagerId", SqlDbType.Int).Value = managerId;
                cmd.Parameters.Add("@RequestId", SqlDbType.Int).Value = leaveRequestId;
                cmd.Parameters.Add("@Decision", SqlDbType.NVarChar, 10).Value = approve ? "Approved" : "Rejected";
                object result = cmd.ExecuteScalar();
                if (result == null) return "Leave request unavailable or already processed.";
                if ((int)result == 0) return "Insufficient remaining leaves.";
                transaction.Commit();
                return approve ? "Leave request approved successfully." : "Leave request rejected successfully.";
            }
        }
        // Get Department Leave Details (departmentId <= 0 passes NULL to fetch all departments)
        public List<ManagerLeaveModel> GetDepartmentLeaveDetails(
            int departmentId, string search)
        {
            List<ManagerLeaveModel> list = new List<ManagerLeaveModel>();

            string departmentIdSql = departmentId > 0 ? departmentId.ToString() : "NULL";
            string searchSql = SqlText(string.IsNullOrWhiteSpace(search) ? null : search.Trim());
            string q = $"exec dbo.sp_Leave_GetDepartmentLeaveDetails {departmentIdSql}, {searchSql}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    ManagerLeaveModel obj = new ManagerLeaveModel();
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

        // Update Department Leave (LeavesCount & Status)
        public string UpdateDepartmentLeave(
            int departmentLeavesId, int leavesCount, string status)
        {
            SqlCommand cmd = new SqlCommand(
                @"UPDATE DepartmentLeaves
                  SET LeavesCount = @LeavesCount, Status = @Status
                  WHERE DepartmentLeavesId = @DepartmentLeavesId", conn);

            cmd.Parameters.Add("@DepartmentLeavesId", SqlDbType.Int).Value = departmentLeavesId;
            cmd.Parameters.Add("@LeavesCount", SqlDbType.Int).Value = leavesCount;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 4000).Value = status;

            int rows = cmd.ExecuteNonQuery();

            return rows > 0
                ? "Leave allocation updated successfully."
                : "Record not found.";
        }

        // Delete Department Leave
        public string DeleteDepartmentLeave(int departmentLeavesId)
        {
            string q = $"exec dbo.sp_Leave_DeleteDepartmentLeave {departmentLeavesId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    return r["Message"].ToString();
                }
            }

            return "Department Leave Deleted Successfully";
        }
    }
}
