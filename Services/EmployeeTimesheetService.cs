using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class EmployeeTimesheetService : IEmployeeTimesheetService, IDisposable
    {
        SqlConnection conn;

        public EmployeeTimesheetService()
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

        private static string SqlDate(DateTime? value)
        {
            if (!value.HasValue) return "NULL";
            return "'" + value.Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "'";
        }

        public List<TimesheetProjectModel> GetProjects()
        {
            List<TimesheetProjectModel> list = new List<TimesheetProjectModel>();

            string q = "exec dbo.sp_Timesheet_GetProjects";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new TimesheetProjectModel
                    {
                        ProjectId = int.Parse(r["ProjectId"].ToString()),
                        ProjectName = r["ProjectName"].ToString()
                    });
                }
            }

            return list;
        }

        public List<EmployeeTimesheetModel> GetTimesheetList(
            int userId,
            string period,
            string search,
            string sortOrder)
        {
            List<EmployeeTimesheetModel> list = new List<EmployeeTimesheetModel>();

            string periodSql = SqlText(string.IsNullOrWhiteSpace(period) ? "All" : period);
            string searchSql = SqlText(string.IsNullOrWhiteSpace(search) ? null : search.Trim());
            string sortOrderSql = SqlText(string.IsNullOrWhiteSpace(sortOrder) ? "DESC" : sortOrder);
            string q = $"exec dbo.sp_Employee_GetTimesheetList {userId}, {periodSql}, {searchSql}, " +
                       $"{sortOrderSql}, 1, 10000";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new EmployeeTimesheetModel
                    {
                        TimesheetId = int.Parse(r["TimesheetId"].ToString()),
                        UserId = int.Parse(r["UserId"].ToString()),
                        ProjectId = r["ProjectId"] == DBNull.Value
                            ? 0
                            : int.Parse(r["ProjectId"].ToString()),
                        EmployeeName = r["EmployeeName"].ToString(),
                        ProjectName = r["ProjectName"].ToString(),
                        CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                        WorkHours = r["WorkHours"] == DBNull.Value
                            ? 0m
                            : decimal.Parse(r["WorkHours"].ToString()),
                        Status = r["Status"] == DBNull.Value
                            ? "Draft"
                            : r["Status"].ToString(),
                        TotalRecords = r["TotalRecords"] == DBNull.Value
                            ? 0
                            : int.Parse(r["TotalRecords"].ToString())
                    });
                }
            }

            return list;
        }

        public string AddTimesheet(
            int userId,
            int projectId,
            DateTime workDate,
            decimal workHours)
        {
            string workHoursSql = workHours.ToString(CultureInfo.InvariantCulture);
            string q = $"exec dbo.sp_Employee_AddTimesheet {userId}, {projectId}, {SqlDate(workDate.Date)}, " +
                       $"{workHoursSql}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null ? "Timesheet added." : result.ToString();
        }

        public string SendForApproval(
            int userId,
            string timesheetIds)
        {
            string q = $"exec dbo.sp_Employee_SendTimesheetForApproval {userId}, {SqlText(timesheetIds)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null ? "Sent for approval." : result.ToString();
        }

        public List<EmployeeTimesheetModel> GetTimesheetExport(
            int userId,
            string period,
            string search)
        {
            List<EmployeeTimesheetModel> list = new List<EmployeeTimesheetModel>();

            string periodSql = SqlText(string.IsNullOrWhiteSpace(period) ? "All" : period);
            string searchSql = SqlText(string.IsNullOrWhiteSpace(search) ? null : search.Trim());
            string q = $"exec dbo.sp_Employee_GetTimesheetExport {userId}, {periodSql}, {searchSql}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new EmployeeTimesheetModel
                    {
                        TimesheetId = int.Parse(r["TimesheetId"].ToString()),
                        EmployeeName = r["EmployeeName"].ToString(),
                        ProjectName = r["ProjectName"].ToString(),
                        CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                        WorkHours = r["WorkHours"] == DBNull.Value
                            ? 0m
                            : decimal.Parse(r["WorkHours"].ToString()),
                        Status = r["Status"] == DBNull.Value
                            ? "Draft"
                            : r["Status"].ToString()
                    });
                }
            }

            return list;
        }
    }
}
