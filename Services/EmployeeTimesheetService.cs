using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;

namespace HRMS_Main.Service
{
    public class EmployeeTimesheetService : IEmployeeTimesheetService
    {
        private readonly string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        public List<TimesheetProjectModel> GetProjects()
        {
            List<TimesheetProjectModel> list = new List<TimesheetProjectModel>();

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_Timesheet_GetProjects", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new TimesheetProjectModel
                        {
                            ProjectId = Convert.ToInt32(dr["ProjectId"]),
                            ProjectName = dr["ProjectName"] == DBNull.Value
                                ? ""
                                : dr["ProjectName"].ToString()
                        });
                    }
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

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_Employee_GetTimesheetList", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Period",
                    string.IsNullOrWhiteSpace(period) ? "All" : period);
                cmd.Parameters.AddWithValue("@Search",
                    string.IsNullOrWhiteSpace(search) ? (object)DBNull.Value : search.Trim());
                cmd.Parameters.AddWithValue("@SortOrder",
                    string.IsNullOrWhiteSpace(sortOrder) ? "DESC" : sortOrder);
                cmd.Parameters.AddWithValue("@PageNumber", 1);
                cmd.Parameters.AddWithValue("@PageSize", 10000);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new EmployeeTimesheetModel
                        {
                            TimesheetId = Convert.ToInt32(dr["TimesheetId"]),
                            UserId = Convert.ToInt32(dr["UserId"]),
                            ProjectId = dr["ProjectId"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(dr["ProjectId"]),
                            EmployeeName = dr["EmployeeName"] == DBNull.Value
                                ? ""
                                : dr["EmployeeName"].ToString(),
                            ProjectName = dr["ProjectName"] == DBNull.Value
                                ? ""
                                : dr["ProjectName"].ToString(),
                            CreatedAt = Convert.ToDateTime(dr["CreatedAt"]),
                            WorkHours = dr["WorkHours"] == DBNull.Value
                                ? 0m
                                : Convert.ToDecimal(dr["WorkHours"]),
                            Status = dr["Status"] == DBNull.Value
                                ? "Draft"
                                : dr["Status"].ToString(),
                            TotalRecords = dr["TotalRecords"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(dr["TotalRecords"])
                        });
                    }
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
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_Employee_AddTimesheet", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@ProjectId", projectId);
                cmd.Parameters.AddWithValue("@WorkDate", workDate.Date);
                cmd.Parameters.AddWithValue("@WorkHours", workHours);

                con.Open();
                object result = cmd.ExecuteScalar();
                return result == null ? "Timesheet added." : result.ToString();
            }
        }

        public string SendForApproval(
            int userId,
            string timesheetIds)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_Employee_SendTimesheetForApproval", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@TimesheetIds", timesheetIds);

                con.Open();
                object result = cmd.ExecuteScalar();
                return result == null ? "Sent for approval." : result.ToString();
            }
        }

        public List<EmployeeTimesheetModel> GetTimesheetExport(
            int userId,
            string period,
            string search)
        {
            List<EmployeeTimesheetModel> list = new List<EmployeeTimesheetModel>();

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_Employee_GetTimesheetExport", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Period",
                    string.IsNullOrWhiteSpace(period) ? "All" : period);
                cmd.Parameters.AddWithValue("@Search",
                    string.IsNullOrWhiteSpace(search) ? (object)DBNull.Value : search.Trim());

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new EmployeeTimesheetModel
                        {
                            TimesheetId = Convert.ToInt32(dr["TimesheetId"]),
                            EmployeeName = dr["EmployeeName"] == DBNull.Value
                                ? ""
                                : dr["EmployeeName"].ToString(),
                            ProjectName = dr["ProjectName"] == DBNull.Value
                                ? ""
                                : dr["ProjectName"].ToString(),
                            CreatedAt = Convert.ToDateTime(dr["CreatedAt"]),
                            WorkHours = dr["WorkHours"] == DBNull.Value
                                ? 0m
                                : Convert.ToDecimal(dr["WorkHours"]),
                            Status = dr["Status"] == DBNull.Value
                                ? "Draft"
                                : dr["Status"].ToString()
                        });
                    }
                }
            }

            return list;
        }
    }
}