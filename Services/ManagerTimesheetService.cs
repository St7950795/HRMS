using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class ManagerTimesheetService : IManagerTimesheetService
    {
        SqlConnection conn;

        public ManagerTimesheetService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public List<ManagerTimesheetModel> GetManagerTimesheets(string managerName, string search, string status, int? projectId)
        {
            var list = new List<ManagerTimesheetModel>();
            string mName = (managerName ?? "").Replace("'", "''");
            string srch = string.IsNullOrWhiteSpace(search) ? "NULL" : "'" + search.Replace("'", "''") + "'";
            string st = (string.IsNullOrWhiteSpace(status) || status == "All Status") ? "NULL" : "'" + status.Replace("'", "''") + "'";
            string pId = projectId.HasValue ? projectId.Value.ToString() : "NULL";

            string q = $"exec dbo.sp_Timesheet_GetManagerList '{mName}', {srch}, {st}, {pId}, 1, 100000";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                string pic = null;
                try { if (r["EmployeeImage"] != DBNull.Value) pic = r["EmployeeImage"].ToString(); } catch { }

                list.Add(new ManagerTimesheetModel
                {
                    TimesheetId = int.Parse(r["TimesheetId"].ToString()),
                    UserId = int.Parse(r["UserId"].ToString()),
                    EmployeeName = r["EmployeeName"].ToString(),
                    EmployeeImage = pic,
                    CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                    ProjectName = r["ProjectName"].ToString(),
                    WorkHours = decimal.Parse(r["WorkHours"].ToString()),
                    Status = r["Status"].ToString(),
                    ProjectId = int.Parse(r["ProjectId"].ToString()),
                    TotalRecords = int.Parse(r["TotalRecords"].ToString())
                });
            }
            r.Close();
            return list;
        }

        public List<ManagerProjectModel> GetProjects()
        {
            var list = new List<ManagerProjectModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_Timesheet_GetProjects", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ManagerProjectModel
                {
                    ProjectId = int.Parse(r["ProjectId"].ToString()),
                    ProjectName = r["ProjectName"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public string ApproveSelectedTimesheets(string ids, string managerName)
        {
            string idStr = (ids ?? "").Replace("'", "''");
            string mName = (managerName ?? "").Replace("'", "''");
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Timesheet_ManagerApproveSelected '{idStr}', '{mName}'", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Approval procedure executed.";
        }

        public string RejectSelectedTimesheets(string ids, string managerName)
        {
            string idStr = (ids ?? "").Replace("'", "''");
            string mName = (managerName ?? "").Replace("'", "''");
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Timesheet_ManagerRejectSelected '{idStr}', '{mName}'", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Rejection procedure executed.";
        }

        public List<ManagerTimesheetModel> GetAdminTimesheets(string search, string status, int? projectId)
        {
            var list = new List<ManagerTimesheetModel>();
            string srch = string.IsNullOrWhiteSpace(search) ? "NULL" : "'" + search.Replace("'", "''") + "'";
            string st = (string.IsNullOrWhiteSpace(status) || status == "All Status") ? "NULL" : "'" + status.Replace("'", "''") + "'";
            string pId = projectId.HasValue ? projectId.Value.ToString() : "NULL";

            string q = $"exec dbo.sp_Timesheet_GetAdminList {srch}, {st}, {pId}, 1, 100000";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                string pic = null;
                try { if (r["EmployeeImage"] != DBNull.Value) pic = r["EmployeeImage"].ToString(); } catch { }

                list.Add(new ManagerTimesheetModel
                {
                    TimesheetId = int.Parse(r["TimesheetId"].ToString()),
                    UserId = int.Parse(r["UserId"].ToString()),
                    EmployeeName = r["EmployeeName"].ToString(),
                    EmployeeImage = pic,
                    CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                    ProjectName = r["ProjectName"].ToString(),
                    WorkHours = decimal.Parse(r["WorkHours"].ToString()),
                    Status = r["Status"].ToString(),
                    ProjectId = int.Parse(r["ProjectId"].ToString()),
                    TotalRecords = int.Parse(r["TotalRecords"].ToString())
                });
            }
            r.Close();
            return list;
        }

        public string AdminApproveSelectedTimesheets(string ids, string approvedBy)
        {
            string idStr = (ids ?? "").Replace("'", "''");
            string by = (approvedBy ?? "").Replace("'", "''");
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Timesheet_ApproveSelected '{idStr}', '{by}'", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Approval procedure executed.";
        }

        public string AdminRejectSelectedTimesheets(string ids, string rejectedBy)
        {
            string idStr = (ids ?? "").Replace("'", "''");
            string by = (rejectedBy ?? "").Replace("'", "''");
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Timesheet_RejectSelected '{idStr}', '{by}'", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Rejection procedure executed.";
        }
    }
}