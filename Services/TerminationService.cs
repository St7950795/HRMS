using HRMS_Main.Services;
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

        public List<Termination> GetAllTerminations()
        {
            using (var con = Database.Open())
            {
                List<Termination> list = new List<Termination>();

                SqlCommand cmd = new SqlCommand("dbo.HrmsFs_GetTerminations", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Termination t = new Termination();
                    t.TerminationId = int.Parse(dr["TerminationId"].ToString());
                    t.EmployeeName = dr["EmployeeName"].ToString();
                    t.UserId = Convert.ToInt32(dr["UserID"]);
                    t.ProfilePicture = dr["ProfilePicture"].ToString();
                    t.TerminationType = dr["TerminationType"].ToString();
                    t.NoticeDate = DateTime.Parse(dr["NoticeDate"].ToString());
                    t.ResignDate = DateTime.Parse(dr["ResignDate"].ToString());
                    t.Reason = dr["Reason"].ToString();
                    list.Add(t);
                }

                return list;
            }
        }

        public Termination GetTerminationById(int id)
        {
            using (var con = Database.Open())
            {
                Termination t = new Termination();

                SqlCommand cmd = new SqlCommand("dbo.HrmsFs_GetTerminationById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TerminationId", id);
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

                return t;
            }
        }

        public void AddTermination(Termination termination)
        {
            using (var con = Database.Open())
            {
                SqlCommand cmd = new SqlCommand("dbo.HrmsFs_InsertTermination", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", termination.UserId);
                cmd.Parameters.AddWithValue("@TerminationType", termination.TerminationType);
                cmd.Parameters.AddWithValue("@NoticeDate", termination.NoticeDate);
                cmd.Parameters.AddWithValue("@ResignDate", termination.ResignDate);
                cmd.Parameters.AddWithValue("@Reason", termination.Reason);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateTermination(Termination termination)
        {
            using (var con = Database.Open())
            {
                SqlCommand cmd = new SqlCommand("dbo.HrmsFs_UpdateTermination", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TerminationId", termination.TerminationId);
                cmd.Parameters.AddWithValue("@UserID", termination.UserId);
                cmd.Parameters.AddWithValue("@TerminationType", termination.TerminationType);
                cmd.Parameters.AddWithValue("@NoticeDate", termination.NoticeDate);
                cmd.Parameters.AddWithValue("@ResignDate", termination.ResignDate);
                cmd.Parameters.AddWithValue("@Reason", termination.Reason);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteTermination(int id)
        {
            using (var con = Database.Open())
            {
                SqlCommand cmd = new SqlCommand("dbo.HrmsFs_DeleteTermination", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TerminationId", id);
                cmd.ExecuteNonQuery();
            }
        }

       
        public DataTable GetEmployees()
        {
            using (var con = Database.Open())
            {
                SqlDataAdapter da = new SqlDataAdapter("dbo.HrmsFs_GetTerminationEmployees", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public string GetEmployeeEmail(int userId)
        {
            using (var con = Database.Open())
            {
                string email = "";

                SqlCommand cmd = new SqlCommand(
                    "SELECT Email FROM [User] WHERE UserId = @UserId", con);

                cmd.Parameters.AddWithValue("@UserId", userId);
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    email = result.ToString();
                }

                return email;
            }
        }

        public void SendTerminationEmail(string employeeEmail, string employeeName,
            string terminationType, DateTime noticeDate, DateTime resignDate, string reason)
        {
            string senderEmail = Environment.GetEnvironmentVariable("HRMS_SMTP_EMAIL");
            string senderPassword = Environment.GetEnvironmentVariable("HRMS_SMTP_PASSWORD");
            if (string.IsNullOrWhiteSpace(senderEmail) || string.IsNullOrWhiteSpace(senderPassword)) return;

            MailAddress from;
            MailAddress recipient;
            try
            {
                from = new MailAddress(senderEmail);
                recipient = new MailAddress(employeeEmail);
            }
            catch (FormatException)
            {
                System.Diagnostics.Trace.TraceWarning("HR notification skipped because an email address is invalid.");
                return;
            }

            MailMessage mail = new MailMessage();

            mail.From = from;
            mail.To.Add(recipient);
            mail.Subject = "Employment Termination Notification";

            mail.Body = "Dear " + employeeName + ",\n\n" +
                        "This is to inform you that your employment has been marked for termination by the HR Department.\n\n" +
                        "Termination Type: " + terminationType + "\n" +
                        "Notice Date: " + noticeDate.ToString("dd-MM-yyyy") + "\n" +
                        "Termination Date: " + resignDate.ToString("dd-MM-yyyy") + "\n" +
                        "Reason: " + reason + "\n\n" +
                        "For further information, please contact the HR Department.\n\n" +
                        "Best Regards,\nHR Department";

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(senderEmail, senderPassword);
            smtp.EnableSsl = true;

            using (mail)
            using (smtp)
            {
                try { smtp.Send(mail); }
                catch (SmtpException ex) { System.Diagnostics.Trace.TraceWarning("HR notification failed ({0}).", ex.StatusCode); }
            }
        }
    }
}