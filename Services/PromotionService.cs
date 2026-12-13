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
    public class PromotionService : IPromotionService
    {

        public List<Promotion> GetAllPromotions()
        {
            using (var con = Database.Open())
            {
                List<Promotion> list = new List<Promotion>();

                SqlCommand cmd = new SqlCommand("dbo.HrmsFs_GetPromotions", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Promotion p = new Promotion();
                    p.PromotionId = int.Parse(dr["PromotionId"].ToString());
                    p.EmployeeName = dr["EmployeeName"].ToString();
                    p.UserId = Convert.ToInt32(dr["UserID"]);
                    p.ProfilePicture = dr["ProfilePicture"].ToString();
                    p.DesignationFrom = dr["DesignationFrom"].ToString();
                    p.DesignationTo = dr["DesignationTo"].ToString();
                    p.PromotionDate = DateTime.Parse(dr["Date"].ToString());
                    list.Add(p);
                }

                return list;
            }
        }

        public Promotion GetPromotionById(int id)
        {
            using (var con = Database.Open())
            {
                Promotion p = new Promotion();

                SqlCommand cmd = new SqlCommand("dbo.HrmsFs_GetPromotionById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PromotionId", id);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    p.PromotionId = int.Parse(dr["PromotionId"].ToString());
                    p.UserId = int.Parse(dr["UserID"].ToString());
                    p.DesignationFrom = dr["DesignationFrom"].ToString();
                    p.DesignationTo = dr["DesignationTo"].ToString();
                    p.PromotionDate = DateTime.Parse(dr["Date"].ToString());
                }

                return p;
            }
        }

        public void AddPromotion(Promotion promotion)
        {
            using (var con = Database.Open())
            {
                SqlCommand cmd = new SqlCommand("dbo.HrmsFs_InsertPromotion", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", promotion.UserId);
                cmd.Parameters.AddWithValue("@DesignationFrom", promotion.DesignationFrom);
                cmd.Parameters.AddWithValue("@DesignationTo", promotion.DesignationTo);
                cmd.Parameters.AddWithValue("@Date", promotion.PromotionDate);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdatePromotion(Promotion promotion)
        {
            using (var con = Database.Open())
            {
                SqlCommand cmd = new SqlCommand("dbo.HrmsFs_UpdatePromotion", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PromotionId", promotion.PromotionId);
                cmd.Parameters.AddWithValue("@UserID", promotion.UserId);
                cmd.Parameters.AddWithValue("@DesignationFrom", promotion.DesignationFrom);
                cmd.Parameters.AddWithValue("@DesignationTo", promotion.DesignationTo);
                cmd.Parameters.AddWithValue("@Date", promotion.PromotionDate);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeletePromotion(int id)
        {
            using (var con = Database.Open())
            {
                SqlCommand cmd = new SqlCommand("dbo.HrmsFs_DeletePromotion", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PromotionId", id);
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetEmployees()
        {
            using (var con = Database.Open())
            {
                SqlDataAdapter da = new SqlDataAdapter("dbo.HrmsFs_GetEmployees", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetDesignations()
        {
            using (var con = Database.Open())
            {
                SqlDataAdapter da = new SqlDataAdapter("dbo.HrmsFs_GetDesignations", con);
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

        public void SendPromotionEmail(string employeeEmail, string employeeName, string designation, DateTime promotionDate)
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
            mail.Subject = "Congratulations on Your Promotion!";

            mail.Body = "Dear " + employeeName + ",\n\n" +
                        "Congratulations on your promotion!\n\n" +
                        "Your new designation is: " + designation + "\n" +
                        "Promotion Date: " + promotionDate.ToString("dd-MM-yyyy") + "\n\n" +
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