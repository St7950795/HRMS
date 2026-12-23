using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class AdminTimesheetService : IAdminTimesheetService
    {
        SqlConnection conn;

        public AdminTimesheetService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public List<AdminTimesheetProjectModel> GetProjects()
        {
            var list = new List<AdminTimesheetProjectModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_Timesheet_GetProjects", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new AdminTimesheetProjectModel
                {
                    ProjectId = int.Parse(r["ProjectId"].ToString()),
                    ProjectName = r["ProjectName"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public List<AdminTimesheetModel> GetAdminTimesheetList()
        {
            var list = new List<AdminTimesheetModel>();
            string q = "exec dbo.sp_Timesheet_GetAdminList NULL, NULL, NULL, 1, 100000";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                string pic = "";
                try { if (r["EmployeeImage"] != DBNull.Value) pic = r["EmployeeImage"].ToString(); } catch { }

                list.Add(new AdminTimesheetModel
                {
                    TimesheetId = int.Parse(r["TimesheetId"].ToString()),
                    UserId = int.Parse(r["UserId"].ToString()),
                    EmployeeName = r["EmployeeName"].ToString(),
                    EmployeeImage = string.IsNullOrWhiteSpace(pic) ? "../assets/img/profiles/avatar-01.jpg" : pic,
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

        public string ApproveSelectedTimesheets(string timesheetIds, string approvedBy)
        {
            string ids = (timesheetIds ?? "").Replace("'", "''");
            string by = (approvedBy ?? "").Replace("'", "''");
            string q = $"exec dbo.sp_Timesheet_ApproveSelected '{ids}', '{by}'";
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Timesheet Approved Successfully";
        }

        public string RejectSelectedTimesheets(string timesheetIds, string rejectedBy)
        {
            string ids = (timesheetIds ?? "").Replace("'", "''");
            string by = (rejectedBy ?? "").Replace("'", "''");
            string q = $"exec dbo.sp_Timesheet_RejectSelected '{ids}', '{by}'";
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Timesheet Rejected Successfully";
        }
    }
}