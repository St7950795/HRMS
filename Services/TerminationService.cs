using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using HRMS_Main.Interface;
using HRMS_Main.Models;

namespace HRMS_Main.Service
{
    public class TerminationService : ITerminationService
    {
        SqlConnection con;

       
        public TerminationService()
        {
            string cs = HRMS_Main.Services.Database.ConnectionString;
            con = new SqlConnection(cs);
        }

        public List<Termination> GetAllTerminations()
        {
            List<Termination> list = new List<Termination>();

            SqlCommand cmd = new SqlCommand("GetTerminations", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Termination t = new Termination();
                t.TerminationId = int.Parse(dr["TerminationId"].ToString());
                t.EmployeeName = dr["EmployeeName"].ToString();
                t.ProfilePicture = dr["ProfilePicture"].ToString();
                t.TerminationType = dr["TerminationType"].ToString();
                t.NoticeDate = DateTime.Parse(dr["NoticeDate"].ToString());
                t.ResignDate = DateTime.Parse(dr["ResignDate"].ToString());
                t.Reason = dr["Reason"].ToString();
                list.Add(t);
            }
            con.Close();

            return list;
        }

        public Termination GetTerminationById(int id)
        {
            Termination t = new Termination();

            SqlCommand cmd = new SqlCommand("GetTerminationById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TerminationId", id);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                t.TerminationId = int.Parse(dr["TerminationId"].ToString());
                t.UserId = int.Parse(dr["UserID"].ToString());
                t.TerminationType = dr["TerminationType"].ToString();
                t.NoticeDate = DateTime.Parse(dr["NoticeDate"].ToString());
                t.ResignDate = DateTime.Parse(dr["ResignDate"].ToString());
                t.Reason = dr["Reason"].ToString();
            }
            con.Close();

            return t;
        }

        public void AddTermination(Termination termination)
        {
            SqlCommand cmd = new SqlCommand("InsertTermination", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", termination.UserId);
            cmd.Parameters.AddWithValue("@TerminationType", termination.TerminationType);
            cmd.Parameters.AddWithValue("@NoticeDate", termination.NoticeDate);
            cmd.Parameters.AddWithValue("@ResignDate", termination.ResignDate);
            cmd.Parameters.AddWithValue("@Reason", termination.Reason);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void UpdateTermination(Termination termination)
        {
            SqlCommand cmd = new SqlCommand("UpdateTermination", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TerminationId", termination.TerminationId);
            cmd.Parameters.AddWithValue("@UserID", termination.UserId);
            cmd.Parameters.AddWithValue("@TerminationType", termination.TerminationType);
            cmd.Parameters.AddWithValue("@NoticeDate", termination.NoticeDate);
            cmd.Parameters.AddWithValue("@ResignDate", termination.ResignDate);
            cmd.Parameters.AddWithValue("@Reason", termination.Reason);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteTermination(int id)
        {
            SqlCommand cmd = new SqlCommand("DeleteTermination", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TerminationId", id);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

       
        public DataTable GetEmployees()
        {
            SqlDataAdapter da = new SqlDataAdapter("GetEmployees", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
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

        public void SendTerminationEmail(string employeeEmail, string employeeName,
            string terminationType, DateTime noticeDate, DateTime resignDate, string reason)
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
                    mail.Subject = "Employment Termination Notification";

                    mail.Body = "Dear " + employeeName + ",\n\n" +
                                "This is to inform you that your employment has been marked for termination by the HR Department.\n\n" +
                                "Termination Type: " + terminationType + "\n" +
                                "Notice Date: " + noticeDate.ToString("dd-MM-yyyy") + "\n" +
                                "Termination Date: " + resignDate.ToString("dd-MM-yyyy") + "\n" +
                                "Reason: " + reason + "\n\n" +
                                "For further information, please contact the HR Department.\n\n" +
                                "Best Regards,\nHR Department";

                    smtp.Credentials = new NetworkCredential(senderEmail.Trim(), senderPassword);
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }
            }
            catch (FormatException)
            {
                System.Diagnostics.Trace.TraceWarning("Termination email skipped because an email address was invalid.");
            }
            catch (SmtpException ex)
            {
                System.Diagnostics.Trace.TraceWarning("Termination email delivery failed ({0}).", ex.StatusCode);
            }
        }
    }
}