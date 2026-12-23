using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class EmployeeTimesheetService : IEmployeeTimesheetService
    {
        SqlConnection conn;

        public EmployeeTimesheetService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public List<TimesheetProjectModel> GetProjects()
        {
            var list = new List<TimesheetProjectModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_Timesheet_GetProjects", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new TimesheetProjectModel
                {
                    ProjectId = int.Parse(r["ProjectId"].ToString()),
                    ProjectName = r["ProjectName"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public List<EmployeeTimesheetModel> GetTimesheetList(int userId, string period, string search, string sortOrder)
        {
            var list = new List<EmployeeTimesheetModel>();
            string p = string.IsNullOrWhiteSpace(period) ? "All" : period.Replace("'", "''");
            string srch = string.IsNullOrWhiteSpace(search) ? "NULL" : "'" + search.Trim().Replace("'", "''") + "'";
            string sort = string.IsNullOrWhiteSpace(sortOrder) ? "DESC" : sortOrder.Replace("'", "''");

            string q = $"exec dbo.sp_Employee_GetTimesheetList {userId}, '{p}', {srch}, '{sort}', 1, 10000";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new EmployeeTimesheetModel
                {
                    TimesheetId = int.Parse(r["TimesheetId"].ToString()),
                    UserId = int.Parse(r["UserId"].ToString()),
                    ProjectId = r["ProjectId"] == DBNull.Value ? 0 : int.Parse(r["ProjectId"].ToString()),
                    EmployeeName = r["EmployeeName"].ToString(),
                    ProjectName = r["ProjectName"].ToString(),
                    CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                    WorkHours = r["WorkHours"] == DBNull.Value ? 0m : decimal.Parse(r["WorkHours"].ToString()),
                    Status = r["Status"] == DBNull.Value ? "Draft" : r["Status"].ToString(),
                    TotalRecords = r["TotalRecords"] == DBNull.Value ? 0 : int.Parse(r["TotalRecords"].ToString())
                });
            }
            r.Close();
            return list;
        }

        public string AddTimesheet(int userId, int projectId, DateTime workDate, decimal workHours)
        {
            string dt = workDate.ToString("yyyy-MM-dd");
            string q = $"exec dbo.sp_Employee_AddTimesheet {userId}, {projectId}, '{dt}', {workHours}";
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Timesheet added.";
        }

        public string SendForApproval(int userId, string timesheetIds)
        {
            string ids = (timesheetIds ?? "").Replace("'", "''");
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_Employee_SendTimesheetForApproval {userId}, '{ids}'", conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Sent for approval.";
        }

        public List<EmployeeTimesheetModel> GetTimesheetExport(int userId, string period, string search)
        {
            var list = new List<EmployeeTimesheetModel>();
            string p = string.IsNullOrWhiteSpace(period) ? "All" : period.Replace("'", "''");
            string srch = string.IsNullOrWhiteSpace(search) ? "NULL" : "'" + search.Trim().Replace("'", "''") + "'";

            string q = $"exec dbo.sp_Employee_GetTimesheetExport {userId}, '{p}', {srch}";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new EmployeeTimesheetModel
                {
                    TimesheetId = int.Parse(r["TimesheetId"].ToString()),
                    EmployeeName = r["EmployeeName"].ToString(),
                    ProjectName = r["ProjectName"].ToString(),
                    CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                    WorkHours = r["WorkHours"] == DBNull.Value ? 0m : decimal.Parse(r["WorkHours"].ToString()),
                    Status = r["Status"] == DBNull.Value ? "Draft" : r["Status"].ToString()
                });
            }
            r.Close();
            return list;
        }
    }
}