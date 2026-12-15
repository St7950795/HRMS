using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using System.Net;
using System.Net.Mail;

namespace HRMS_Main.Service
{
    public class ResignationService : IResignationService
    {
        SqlConnection con;

        
        public ResignationService()
        {
            //string cs = ConfigurationManager.ConnectionStrings["Pulse360Connection"].ConnectionString;
            con = new SqlConnection(HRMS_Main.Services.Database.ConnectionString);
            //con = new SqlConnection(cs);
        }

        public List<Resignation> GetAllResignations()
        {
            List<Resignation> list = new List<Resignation>();

            SqlCommand cmd = new SqlCommand("GetResignations", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Resignation r = new Resignation();
                r.ResignationId = int.Parse(dr["ResignationId"].ToString());
                r.EmployeeName = dr["EmployeeName"].ToString();
                r.ProfilePicture = dr["ProfilePicture"].ToString();
                r.DepartmentName = dr["DepartmentName"].ToString();
                r.Reason = dr["Reason"].ToString();
                r.NoticeDate = DateTime.Parse(dr["NoticeDate"].ToString());
                r.ResignDate = DateTime.Parse(dr["ResignDate"].ToString());
                list.Add(r);
            }
            con.Close();

            return list;
        }

        public Resignation GetResignationById(int id)
        {
            Resignation r = new Resignation();

            SqlCommand cmd = new SqlCommand("GetResignationById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ResignationId", id);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                r.ResignationId = int.Parse(dr["ResignationId"].ToString());
                r.UserId = int.Parse(dr["UserID"].ToString());
                r.DepartmentId = int.Parse(dr["DepartmentId"].ToString());
                r.NoticeDate = DateTime.Parse(dr["NoticeDate"].ToString());
                r.ResignDate = DateTime.Parse(dr["ResignDate"].ToString());
                r.Reason = dr["Reason"].ToString();
            }
            con.Close();

            return r;
        }

        public void AddResignation(Resignation resignation)
        {
            SqlCommand cmd = new SqlCommand("InsertResignation", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", resignation.UserId);
            cmd.Parameters.AddWithValue("@DepartmentId", resignation.DepartmentId);
            cmd.Parameters.AddWithValue("@NoticeDate", resignation.NoticeDate);
            cmd.Parameters.AddWithValue("@ResignDate", resignation.ResignDate);
            cmd.Parameters.AddWithValue("@Reason", resignation.Reason);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void UpdateResignation(Resignation resignation)
        {
            SqlCommand cmd = new SqlCommand("UpdateResignation", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ResignationId", resignation.ResignationId);
            cmd.Parameters.AddWithValue("@UserID", resignation.UserId);
            cmd.Parameters.AddWithValue("@DepartmentId", resignation.DepartmentId);
            cmd.Parameters.AddWithValue("@NoticeDate", resignation.NoticeDate);
            cmd.Parameters.AddWithValue("@ResignDate", resignation.ResignDate);
            cmd.Parameters.AddWithValue("@Reason", resignation.Reason);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteResignation(int id)
        {
            SqlCommand cmd = new SqlCommand("DeleteResignation", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ResignationId", id);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        
        public DataTable GetEmployees()
        {
            SqlDataAdapter da = new SqlDataAdapter("GetResignationEmployees", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        
        public int GetDepartmentIdByUser(int userId)
        {
            DataTable dt = GetEmployees();

            foreach (DataRow row in dt.Rows)
            {
                if (int.Parse(row["UserId"].ToString()) == userId)
                {
                    if (row["DepartmentId"].ToString() == "")
                    {
                        return 0;
                    }
                    return int.Parse(row["DepartmentId"].ToString());
                }
            }
            return 0;
        }

        public string GetEmployeeEmail(int userId)
        {
            string email = "";

            SqlCommand cmd = new SqlCommand(
                "SELECT Email FROM [User] WHERE UserId = @UserId", con);

            cmd.Parameters.AddWithValue("@UserId", userId);

            con.Open();
            object result = cmd.ExecuteScalar();
            con.Close();

            if (result != null && result != DBNull.Value)
            {
                email = result.ToString();
            }

            return email;
        }

        public void SendResignationEmail(string employeeEmail, string employeeName,
            DateTime noticeDate, DateTime resignDate, string reason)
        {
            string senderEmail = Environment.GetEnvironmentVariable("HRMS_SMTP_EMAIL")
                ?? ConfigurationManager.AppSettings["EmailAddress"];
            string senderPassword = Environment.GetEnvironmentVariable("HRMS_SMTP_PASSWORD")
                ?? ConfigurationManager.AppSettings["EmailPassword"];

            if (string.IsNullOrWhiteSpace(senderEmail) || string.IsNullOrWhiteSpace(senderPassword) ||
                string.IsNullOrWhiteSpace(employeeEmail))
                return;

            try
            {
                using (var mail = new MailMessage(senderEmail.Trim(), employeeEmail.Trim()))
                using (var smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    mail.Subject = "Resignation Notification";
        
                    mail.Body = "Dear " + employeeName + ",\n\n" +
                                "Your resignation has been recorded by the HR Department.\n\n" +
                                "Notice Date: " + noticeDate.ToString("dd-MM-yyyy") + "\n" +
                                "Resignation Date: " + resignDate.ToString("dd-MM-yyyy") + "\n" +
                                "Reason: " + reason + "\n\n" +
                                "Best Regards,\nHR Department";

                    smtp.Credentials = new NetworkCredential(senderEmail.Trim(), senderPassword);
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }
            }
            catch (FormatException)
            {
                System.Diagnostics.Trace.TraceWarning("Resignation email skipped because an email address was invalid.");
            }
            catch (SmtpException ex)
            {
                System.Diagnostics.Trace.TraceWarning("Resignation email delivery failed ({0}).", ex.StatusCode);
            }
        }
    }
}