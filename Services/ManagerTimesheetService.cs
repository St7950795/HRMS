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
    public class ManagerTimesheetService : IManagerTimesheetService, IDisposable
    {
        SqlConnection conn;

        public ManagerTimesheetService()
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

        private string ReadEmployeeImage(SqlDataReader r)
        {
            for (int i = 0; i < r.FieldCount; i++)
            {
                string colName = r.GetName(i);
                if (colName.Equals("EmployeeImage", StringComparison.OrdinalIgnoreCase) ||
                    colName.Equals("ProfilePicture", StringComparison.OrdinalIgnoreCase))
                {
                    return r.IsDBNull(i) ? null : r.GetValue(i).ToString();
                }
            }
            return null;
        }

        // MANAGER: GET TIMESHEETS
        public List<ManagerTimesheetModel> GetManagerTimesheets(
            string managerName,
            string search,
            string status,
            int? projectId)
        {
            List<ManagerTimesheetModel> list = new List<ManagerTimesheetModel>();

            string searchSql = SqlText(string.IsNullOrWhiteSpace(search) ? null : search);
            string statusSql = SqlText(string.IsNullOrWhiteSpace(status) || status == "All Status" ? null : status);
            string projectIdSql = projectId.HasValue ? projectId.Value.ToString() : "NULL";
            string q = $"exec dbo.sp_Timesheet_GetManagerList {SqlText(managerName)}, {searchSql}, {statusSql}, " +
                       $"{projectIdSql}, 1, 100000";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    ManagerTimesheetModel obj = new ManagerTimesheetModel();
                    obj.TimesheetId = int.Parse(r["TimesheetId"].ToString());
                    obj.UserId = int.Parse(r["UserId"].ToString());
                    obj.EmployeeName = r["EmployeeName"].ToString();
                    obj.EmployeeImage = ReadEmployeeImage(r);
                    obj.CreatedAt = Convert.ToDateTime(r["CreatedAt"]);
                    obj.ProjectName = r["ProjectName"].ToString();
                    obj.WorkHours = decimal.Parse(r["WorkHours"].ToString());
                    obj.Status = r["Status"].ToString();
                    obj.ProjectId = int.Parse(r["ProjectId"].ToString());
                    obj.TotalRecords = int.Parse(r["TotalRecords"].ToString());

                    list.Add(obj);
                }
            }

            return list;
        }

        // COMMON: GET PROJECTS
        public List<ManagerProjectModel> GetProjects()
        {
            List<ManagerProjectModel> list = new List<ManagerProjectModel>();

            string q = "exec dbo.sp_Timesheet_GetProjects";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    ManagerProjectModel obj = new ManagerProjectModel();
                    obj.ProjectId = int.Parse(r["ProjectId"].ToString());
                    obj.ProjectName = r["ProjectName"].ToString();

                    list.Add(obj);
                }
            }

            return list;
        }

        // MANAGER: APPROVE SELECTED
        public string ApproveSelectedTimesheets(
            string ids, string managerName)
        {
            string q = $"exec dbo.sp_Timesheet_ManagerApproveSelected {SqlText(ids)}, {SqlText(managerName)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();

            return result == null
                ? "Approval procedure executed."
                : result.ToString();
        }

        // MANAGER: REJECT SELECTED
        public string RejectSelectedTimesheets(
            string ids, string managerName)
        {
            string q = $"exec dbo.sp_Timesheet_ManagerRejectSelected {SqlText(ids)}, {SqlText(managerName)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();

            return result == null
                ? "Rejection procedure executed."
                : result.ToString();
        }

        // ADMIN: GET ALL TIMESHEETS
        public List<ManagerTimesheetModel> GetAdminTimesheets(
            string search,
            string status,
            int? projectId)
        {
            List<ManagerTimesheetModel> list = new List<ManagerTimesheetModel>();

            string searchSql = SqlText(string.IsNullOrWhiteSpace(search) ? null : search);
            string statusSql = SqlText(string.IsNullOrWhiteSpace(status) || status == "All Status" ? null : status);
            string projectIdSql = projectId.HasValue ? projectId.Value.ToString() : "NULL";
            string q = $"exec dbo.sp_Timesheet_GetAdminList {searchSql}, {statusSql}, {projectIdSql}, 1, 100000";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    ManagerTimesheetModel obj = new ManagerTimesheetModel();
                    obj.TimesheetId = int.Parse(r["TimesheetId"].ToString());
                    obj.UserId = int.Parse(r["UserId"].ToString());
                    obj.EmployeeName = r["EmployeeName"].ToString();
                    obj.EmployeeImage = ReadEmployeeImage(r);
                    obj.CreatedAt = Convert.ToDateTime(r["CreatedAt"]);
                    obj.ProjectName = r["ProjectName"].ToString();
                    obj.WorkHours = decimal.Parse(r["WorkHours"].ToString());
                    obj.Status = r["Status"].ToString();
                    obj.ProjectId = int.Parse(r["ProjectId"].ToString());
                    obj.TotalRecords = int.Parse(r["TotalRecords"].ToString());

                    list.Add(obj);
                }
            }

            return list;
        }

        // ADMIN: APPROVE SELECTED
        public string AdminApproveSelectedTimesheets(
            string ids, string approvedBy)
        {
            string q = $"exec dbo.sp_Timesheet_ApproveSelected {SqlText(ids)}, {SqlText(approvedBy)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();

            return result == null
                ? "Approval procedure executed."
                : result.ToString();
        }

        // ADMIN: REJECT SELECTED
        public string AdminRejectSelectedTimesheets(
            string ids, string rejectedBy)
        {
            string q = $"exec dbo.sp_Timesheet_RejectSelected {SqlText(ids)}, {SqlText(rejectedBy)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();

            return result == null
                ? "Rejection procedure executed."
                : result.ToString();
        }
    }
}
