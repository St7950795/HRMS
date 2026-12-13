using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.Model;
using HRMS_Main.IService;

namespace HRMS_Main.Service
{
    public class ManagerTimesheetService : IManagerTimesheetService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        private string ReadEmployeeImage(SqlDataReader dr)
        {
            for (int i = 0; i < dr.FieldCount; i++)
            {
                string colName = dr.GetName(i);
                if (colName.Equals("EmployeeImage", StringComparison.OrdinalIgnoreCase) ||
                    colName.Equals("ProfilePicture", StringComparison.OrdinalIgnoreCase))
                {
                    return dr.IsDBNull(i) ? null : dr.GetValue(i).ToString();
                }
            }
            return null;
        }


        // =========================================
        // MANAGER: GET TIMESHEETS
        // =========================================
        public List<ManagerTimesheetModel> GetManagerTimesheets(
            string managerName,
            string search,
            string status,
            int? projectId)
        {
            List<ManagerTimesheetModel> list =
                new List<ManagerTimesheetModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Timesheet_GetManagerList", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ManagerName", managerName);

                cmd.Parameters.AddWithValue("@Search",
                    string.IsNullOrWhiteSpace(search)
                    ? (object)DBNull.Value : search);

                cmd.Parameters.AddWithValue("@Status",
                    string.IsNullOrWhiteSpace(status) ||
                    status == "All Status"
                    ? (object)DBNull.Value : status);

                cmd.Parameters.AddWithValue("@ProjectId",
                    (object)projectId ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@PageNumber", 1);
                cmd.Parameters.AddWithValue("@PageSize", 100000);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    ManagerTimesheetModel obj =
                        new ManagerTimesheetModel();

                    obj.TimesheetId = Convert.ToInt32(dr["TimesheetId"]);
                    obj.UserId = Convert.ToInt32(dr["UserId"]);
                    obj.EmployeeName = dr["EmployeeName"].ToString();
                    obj.EmployeeImage = ReadEmployeeImage(dr);
                    obj.CreatedAt = Convert.ToDateTime(dr["CreatedAt"]);
                    obj.ProjectName = dr["ProjectName"].ToString();
                    obj.WorkHours = Convert.ToInt32(dr["WorkHours"]);
                    obj.Status = dr["Status"].ToString();
                    obj.ProjectId = Convert.ToInt32(dr["ProjectId"]);
                    obj.TotalRecords = Convert.ToInt32(dr["TotalRecords"]);

                    list.Add(obj);
                }
            }

            return list;
        }


        // =========================================
        // COMMON: GET PROJECTS
        // =========================================
        public List<ManagerProjectModel> GetProjects()
        {
            List<ManagerProjectModel> list =
                new List<ManagerProjectModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Timesheet_GetProjects", con);

                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    ManagerProjectModel obj =
                        new ManagerProjectModel();

                    obj.ProjectId = Convert.ToInt32(dr["ProjectId"]);
                    obj.ProjectName = dr["ProjectName"].ToString();

                    list.Add(obj);
                }
            }

            return list;
        }


        // =========================================
        // MANAGER: APPROVE SELECTED
        // =========================================
        public string ApproveSelectedTimesheets(
            string ids, string managerName)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Timesheet_ManagerApproveSelected", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TimesheetIds", ids);
                cmd.Parameters.AddWithValue("@ManagerName", managerName);

                con.Open();

                object result = cmd.ExecuteScalar();

                return result == null
                    ? "Approval procedure executed."
                    : result.ToString();
            }
        }


        // =========================================
        // MANAGER: REJECT SELECTED
        // =========================================
        public string RejectSelectedTimesheets(
            string ids, string managerName)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Timesheet_ManagerRejectSelected", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TimesheetIds", ids);
                cmd.Parameters.AddWithValue("@ManagerName", managerName);

                con.Open();

                object result = cmd.ExecuteScalar();

                return result == null
                    ? "Rejection procedure executed."
                    : result.ToString();
            }
        }


        // =========================================
        // ADMIN: GET ALL TIMESHEETS
        // =========================================
        public List<ManagerTimesheetModel> GetAdminTimesheets(
            string search,
            string status,
            int? projectId)
        {
            List<ManagerTimesheetModel> list =
                new List<ManagerTimesheetModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Timesheet_GetAdminList", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Search",
                    string.IsNullOrWhiteSpace(search)
                    ? (object)DBNull.Value : search);

                cmd.Parameters.AddWithValue("@Status",
                    string.IsNullOrWhiteSpace(status) ||
                    status == "All Status"
                    ? (object)DBNull.Value : status);

                cmd.Parameters.AddWithValue("@ProjectId",
                    (object)projectId ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@PageNumber", 1);
                cmd.Parameters.AddWithValue("@PageSize", 100000);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    ManagerTimesheetModel obj =
                        new ManagerTimesheetModel();

                    obj.TimesheetId = Convert.ToInt32(dr["TimesheetId"]);
                    obj.UserId = Convert.ToInt32(dr["UserId"]);
                    obj.EmployeeName = dr["EmployeeName"].ToString();
                    obj.EmployeeImage = ReadEmployeeImage(dr);
                    obj.CreatedAt = Convert.ToDateTime(dr["CreatedAt"]);
                    obj.ProjectName = dr["ProjectName"].ToString();
                    obj.WorkHours = Convert.ToInt32(dr["WorkHours"]);
                    obj.Status = dr["Status"].ToString();
                    obj.ProjectId = Convert.ToInt32(dr["ProjectId"]);
                    obj.TotalRecords = Convert.ToInt32(dr["TotalRecords"]);

                    list.Add(obj);
                }
            }

            return list;
        }


        // =========================================
        // ADMIN: APPROVE SELECTED
        // =========================================
        public string AdminApproveSelectedTimesheets(
            string ids, string approvedBy)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Timesheet_ApproveSelected", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TimesheetIds", ids);
                cmd.Parameters.AddWithValue("@ApprovedBy", approvedBy);

                con.Open();

                object result = cmd.ExecuteScalar();

                return result == null
                    ? "Approval procedure executed."
                    : result.ToString();
            }
        }


        // =========================================
        // ADMIN: REJECT SELECTED
        // =========================================
        public string AdminRejectSelectedTimesheets(
            string ids, string rejectedBy)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Timesheet_RejectSelected", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TimesheetIds", ids);
                cmd.Parameters.AddWithValue("@RejectedBy", rejectedBy);

                con.Open();

                object result = cmd.ExecuteScalar();

                return result == null
                    ? "Rejection procedure executed."
                    : result.ToString();
            }
        }
    }
}