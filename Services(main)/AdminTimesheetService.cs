using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;

namespace HRMS_Main.Service
{
    public class AdminTimesheetService : IAdminTimesheetService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        // 1. Get Projects for Filter Dropdown
        public List<AdminTimesheetProjectModel> GetProjects()
        {
            List<AdminTimesheetProjectModel> list = new List<AdminTimesheetProjectModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Timesheet_GetProjects", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        AdminTimesheetProjectModel obj = new AdminTimesheetProjectModel();
                        obj.ProjectId = Convert.ToInt32(dr["ProjectId"]);
                        obj.ProjectName = dr["ProjectName"].ToString();
                        list.Add(obj);
                    }
                }
            }

            return list;
        }

        // 2. Get All Admin Timesheets
        public List<AdminTimesheetModel> GetAdminTimesheetList()
        {
            List<AdminTimesheetModel> list = new List<AdminTimesheetModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Timesheet_GetAdminList", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Search", DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", DBNull.Value);
                cmd.Parameters.AddWithValue("@ProjectId", DBNull.Value);
                cmd.Parameters.AddWithValue("@PageNumber", 1);
                cmd.Parameters.AddWithValue("@PageSize", 100000);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    bool hasEmployeeImage = false;
                    for (int i = 0; i < dr.FieldCount; i++)
                    {
                        if (dr.GetName(i).Equals("EmployeeImage", StringComparison.OrdinalIgnoreCase))
                        {
                            hasEmployeeImage = true;
                            break;
                        }
                    }

                    while (dr.Read())
                    {
                        AdminTimesheetModel obj = new AdminTimesheetModel();
                        obj.TimesheetId = Convert.ToInt32(dr["TimesheetId"]);
                        obj.UserId = Convert.ToInt32(dr["UserId"]);
                        obj.EmployeeName = dr["EmployeeName"].ToString();

                        string pic = (hasEmployeeImage && dr["EmployeeImage"] != DBNull.Value)
                            ? dr["EmployeeImage"].ToString()
                            : string.Empty;

                        obj.EmployeeImage = string.IsNullOrWhiteSpace(pic)
                            ? "../assets/img/profiles/avatar-01.jpg"
                            : pic;

                        obj.CreatedAt = Convert.ToDateTime(dr["CreatedAt"]);
                        obj.ProjectName = dr["ProjectName"].ToString();
                        obj.WorkHours = Convert.ToDecimal(dr["WorkHours"]);
                        obj.Status = dr["Status"].ToString();
                        obj.ProjectId = Convert.ToInt32(dr["ProjectId"]);
                        obj.TotalRecords = Convert.ToInt32(dr["TotalRecords"]);

                        list.Add(obj);
                    }
                }
            }

            return list;
        }

        // 3. Approve Selected Timesheets
        public string ApproveSelectedTimesheets(string timesheetIds, string approvedBy)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Timesheet_ApproveSelected", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TimesheetIds", timesheetIds);
                cmd.Parameters.AddWithValue("@ApprovedBy", approvedBy);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return dr["Message"].ToString();
                    }
                }
            }

            return "Timesheet Approved Successfully";
        }

        // 4. Reject Selected Timesheets
        public string RejectSelectedTimesheets(string timesheetIds, string rejectedBy)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Timesheet_RejectSelected", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TimesheetIds", timesheetIds);
                cmd.Parameters.AddWithValue("@RejectedBy", rejectedBy);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return dr["Message"].ToString();
                    }
                }
            }

            return "Timesheet Rejected Successfully";
        }
    }
}