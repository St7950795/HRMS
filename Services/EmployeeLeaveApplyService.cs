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
    public class EmployeeLeaveService : IEmployeeLeaveService, IDisposable
    {
        SqlConnection conn;

        public EmployeeLeaveService()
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

        // 1. Get Leave Summary Cards
        public List<EmployeeLeaveSummaryModel> GetLeaveSummary(int userId)
        {
            List<EmployeeLeaveSummaryModel> list = new List<EmployeeLeaveSummaryModel>();

            string q = $"exec dbo.sp_EmployeeLeave_GetSummary {userId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    EmployeeLeaveSummaryModel obj = new EmployeeLeaveSummaryModel();
                    obj.LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString());
                    obj.LeaveType = r["LeaveType"].ToString();
                    obj.TotalLeaves = int.Parse(r["TotalLeaves"].ToString());
                    obj.UsedLeaves = int.Parse(r["UsedLeaves"].ToString());
                    obj.RemainingLeaves = int.Parse(r["RemainingLeaves"].ToString());

                    list.Add(obj);
                }
            }

            return list;
        }

        // 2. Get Employee Leave Requests
        public List<EmployeeLeaveModel> GetLeaveRequests(int userId)
        {
            List<EmployeeLeaveModel> list = new List<EmployeeLeaveModel>();

            string q = $"exec dbo.sp_EmployeeLeave_GetRequests {userId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    EmployeeLeaveModel obj = new EmployeeLeaveModel();
                    obj.LeaveRequestId = int.Parse(r["LeaveRequestId"].ToString());
                    obj.LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString());
                    obj.LeaveType = r["LeaveType"].ToString();
                    obj.StartDate = Convert.ToDateTime(r["StartDate"]);
                    obj.EndDate = Convert.ToDateTime(r["EndDate"]);
                    obj.Reason = r["Reason"].ToString();
                    obj.NumberOfDays = int.Parse(r["NumberOfDays"].ToString());
                    obj.Status = r["Status"].ToString();

                    list.Add(obj);
                }
            }

            return list;
        }

        // 3. Get Employee Leave Types
        public List<EmployeeLeaveTypeModel> GetLeaveTypes(int userId)
        {
            List<EmployeeLeaveTypeModel> list = new List<EmployeeLeaveTypeModel>();

            string q = $"exec dbo.sp_EmployeeLeave_GetTypes {userId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    EmployeeLeaveTypeModel obj = new EmployeeLeaveTypeModel();
                    obj.LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString());
                    obj.LeaveType = r["LeaveType"].ToString();

                    list.Add(obj);
                }
            }

            return list;
        }

        // 4. Apply Leave
        public string ApplyLeave(EmployeeApplyLeaveModel model)
        {
            string q = $"exec dbo.sp_EmployeeLeave_Apply {model.UserId}, {model.LeaveTypeId}, " +
                       $"{SqlDate(model.StartDate)}, {SqlDate(model.EndDate)}, {SqlText(model.Reason)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();

            if (result != null)
            {
                return result.ToString();
            }

            return "Unable To Apply Leave";
        }
    }
}
