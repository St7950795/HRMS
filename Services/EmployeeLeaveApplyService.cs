using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class EmployeeLeaveService : IEmployeeLeaveService
    {
        SqlConnection conn;

        public EmployeeLeaveService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        public List<EmployeeLeaveSummaryModel> GetLeaveSummary(int userId)
        {
            var list = new List<EmployeeLeaveSummaryModel>();
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_EmployeeLeave_GetSummary {userId}", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new EmployeeLeaveSummaryModel
                {
                    LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString()),
                    LeaveType = r["LeaveType"].ToString(),
                    TotalLeaves = int.Parse(r["TotalLeaves"].ToString()),
                    UsedLeaves = int.Parse(r["UsedLeaves"].ToString()),
                    RemainingLeaves = int.Parse(r["RemainingLeaves"].ToString())
                });
            }
            r.Close();
            return list;
        }

        public List<EmployeeLeaveModel> GetLeaveRequests(int userId)
        {
            var list = new List<EmployeeLeaveModel>();
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_EmployeeLeave_GetRequests {userId}", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new EmployeeLeaveModel
                {
                    LeaveRequestId = int.Parse(r["LeaveRequestId"].ToString()),
                    LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString()),
                    LeaveType = r["LeaveType"].ToString(),
                    StartDate = Convert.ToDateTime(r["StartDate"]),
                    EndDate = Convert.ToDateTime(r["EndDate"]),
                    Reason = r["Reason"].ToString(),
                    NumberOfDays = int.Parse(r["NumberOfDays"].ToString()),
                    Status = r["Status"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public List<EmployeeLeaveTypeModel> GetLeaveTypes(int userId)
        {
            var list = new List<EmployeeLeaveTypeModel>();
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_EmployeeLeave_GetTypes {userId}", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new EmployeeLeaveTypeModel
                {
                    LeaveTypeId = int.Parse(r["LeaveTypeId"].ToString()),
                    LeaveType = r["LeaveType"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public string ApplyLeave(EmployeeApplyLeaveModel model)
        {
            string sDate = model.StartDate.ToString("yyyy-MM-dd");
            string eDate = model.EndDate.ToString("yyyy-MM-dd");
            string reason = (model.Reason ?? "").Replace("'", "''");

            string q = $"exec dbo.sp_EmployeeLeave_Apply {model.UserId}, {model.LeaveTypeId}, '{sDate}', '{eDate}', '{reason}'";
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Unable To Apply Leave";
        }
    }
}