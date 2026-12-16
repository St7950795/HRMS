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
    public class AdminTimesheetService : IAdminTimesheetService, IDisposable
    {
        SqlConnection conn;

        public AdminTimesheetService()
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

        // 1. Get Projects for Filter Dropdown
        public List<AdminTimesheetProjectModel> GetProjects()
        {
            List<AdminTimesheetProjectModel> list = new List<AdminTimesheetProjectModel>();

            string q = "exec dbo.sp_Timesheet_GetProjects";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    AdminTimesheetProjectModel obj = new AdminTimesheetProjectModel();
                    obj.ProjectId = int.Parse(r["ProjectId"].ToString());
                    obj.ProjectName = r["ProjectName"].ToString();
                    list.Add(obj);
                }
            }

            return list;
        }

        // 2. Get All Admin Timesheets
        public List<AdminTimesheetModel> GetAdminTimesheetList()
        {
            List<AdminTimesheetModel> list = new List<AdminTimesheetModel>();

            string q = "exec dbo.sp_Timesheet_GetAdminList NULL, NULL, NULL, 1, 100000";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                bool hasEmployeeImage = false;
                for (int i = 0; i < r.FieldCount; i++)
                {
                    if (r.GetName(i).Equals("EmployeeImage", StringComparison.OrdinalIgnoreCase))
                    {
                        hasEmployeeImage = true;
                        break;
                    }
                }

                while (r.Read())
                {
                    AdminTimesheetModel obj = new AdminTimesheetModel();
                    obj.TimesheetId = int.Parse(r["TimesheetId"].ToString());
                    obj.UserId = int.Parse(r["UserId"].ToString());
                    obj.EmployeeName = r["EmployeeName"].ToString();

                    string pic = (hasEmployeeImage && r["EmployeeImage"] != DBNull.Value)
                        ? r["EmployeeImage"].ToString()
                        : string.Empty;
                    obj.EmployeeImage = string.IsNullOrWhiteSpace(pic)
                        ? "../assets/img/profiles/avatar-01.jpg"
                        : pic;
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

        // 3. Approve Selected Timesheets
        public string ApproveSelectedTimesheets(string timesheetIds, string approvedBy)
        {
            string q = $"exec dbo.sp_Timesheet_ApproveSelected {SqlText(timesheetIds)}, {SqlText(approvedBy)}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    return r["Message"].ToString();
                }
            }

            return "Timesheet Approved Successfully";
        }

        // 4. Reject Selected Timesheets
        public string RejectSelectedTimesheets(string timesheetIds, string rejectedBy)
        {
            string q = $"exec dbo.sp_Timesheet_RejectSelected {SqlText(timesheetIds)}, {SqlText(rejectedBy)}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    return r["Message"].ToString();
                }
            }

            return "Timesheet Rejected Successfully";
        }
    }
}
