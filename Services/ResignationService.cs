using HRMS_Main.Services;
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

        public List<Resignation> GetAllResignations()
        {
            using (var con = Database.Open())
            {
                List<Resignation> list = new List<Resignation>();

                SqlCommand cmd = new SqlCommand("dbo.HrmsFs_GetResignations", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Resignation r = new Resignation();
                    r.ResignationId = int.Parse(dr["ResignationId"].ToString());
                    r.EmployeeName = dr["EmployeeName"].ToString();
                    r.UserId = Convert.ToInt32(dr["UserID"]);
                    r.ProfilePicture = dr["ProfilePicture"].ToString();
                    r.DepartmentName = dr["DepartmentName"].ToString();
                    r.Reason = dr["Reason"].ToString();
                    r.NoticeDate = DateTime.Parse(dr["NoticeDate"].ToString());
                    r.ResignDate = DateTime.Parse(dr["ResignDate"].ToString());
                    list.Add(r);
                }

                return list;
            }
        }

        public Resignation GetResignationById(int id)
        {
            using (var con = Database.Open())
            {
                Resignation r = new Resignation();

                SqlCommand cmd = new SqlCommand("dbo.HrmsFs_GetResignationById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ResignationId", id);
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

                return r;
            }
        }

        public void AddResignation(Resignation resignation)
        {
            using (var con = Database.Open())
            {
                SqlCommand cmd = new SqlCommand("dbo.HrmsFs_InsertResignation", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", resignation.UserId);
                cmd.Parameters.AddWithValue("@DepartmentId", resignation.DepartmentId);
                cmd.Parameters.AddWithValue("@NoticeDate", resignation.NoticeDate);
                cmd.Parameters.AddWithValue("@ResignDate", resignation.ResignDate);
                cmd.Parameters.AddWithValue("@Reason", resignation.Reason);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateResignation(Resignation resignation)
        {
            using (var con = Database.Open())
            {
                SqlCommand cmd = new SqlCommand("dbo.HrmsFs_UpdateResignation", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ResignationId", resignation.ResignationId);
                cmd.Parameters.AddWithValue("@UserID", resignation.UserId);
                cmd.Parameters.AddWithValue("@DepartmentId", resignation.DepartmentId);
                cmd.Parameters.AddWithValue("@NoticeDate", resignation.NoticeDate);
                cmd.Parameters.AddWithValue("@ResignDate", resignation.ResignDate);
                cmd.Parameters.AddWithValue("@Reason", resignation.Reason);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteResignation(int id)
        {
            using (var con = Database.Open())
            {
                SqlCommand cmd = new SqlCommand("dbo.HrmsFs_DeleteResignation", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ResignationId", id);
                cmd.ExecuteNonQuery();
            }
        }

        
        public DataTable GetEmployees()
        {
            using (var con = Database.Open())
            {
                SqlDataAdapter da = new SqlDataAdapter("dbo.HrmsFs_GetResignationEmployees", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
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

        public void SendResignationEmail(string employeeEmail, string employeeName,
            DateTime noticeDate, DateTime resignDate, string reason)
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
            mail.Subject = "Resignation Notification";

            mail.Body = "Dear " + employeeName + ",\n\n" +
                        "Your resignation has been recorded by the HR Department.\n\n" +
                        "Notice Date: " + noticeDate.ToString("dd-MM-yyyy") + "\n" +
                        "Resignation Date: " + resignDate.ToString("dd-MM-yyyy") + "\n" +
                        "Reason: " + reason + "\n\n" +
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