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
    public class AdminLeaveTypeService : IAdminLeaveTypeService, IDisposable
    {
        SqlConnection conn;

        public AdminLeaveTypeService()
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

        public List<AdminLeaveTypeModel> GetLeaveTypes()
        {
            List<AdminLeaveTypeModel> list = new List<AdminLeaveTypeModel>();

            string q = "exec dbo.sp_Leave_GetLeaveTypes";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                bool hasStatusColumn = false;
                for (int i = 0; i < r.FieldCount; i++)
                {
                    if (r.GetName(i).Equals("Status", StringComparison.OrdinalIgnoreCase))
                    {
                        hasStatusColumn = true;
                        break;
                    }
                }

                while (r.Read())
                {
                    AdminLeaveTypeModel obj = new AdminLeaveTypeModel();
                    obj.LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString());
                    obj.LeaveType = r["LeaveType"].ToString();
                    obj.Status = (hasStatusColumn && r["Status"] != DBNull.Value)
                        ? r["Status"].ToString()
                        : "Active";

                    list.Add(obj);
                }
            }

            return list;
        }

        public string AddLeaveType(string leaveType, string status)
        {
            string leaveTypeSql = SqlText(leaveType ?? string.Empty);
            string statusSql = SqlText(string.IsNullOrWhiteSpace(status) ? "Active" : status);
            string q = $"exec dbo.sp_Leave_AddLeaveType {leaveTypeSql}, {statusSql}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    return r["Message"].ToString();
                }
            }

            return "Leave Type Added Successfully";
        }

        public string DeleteLeaveType(int leaveTypeId)
        {
            string q = $"exec dbo.sp_Leave_DeleteLeaveType {leaveTypeId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    return r["Message"].ToString();
                }
            }

            return "Leave Type Deleted Successfully";
        }
    }
}
