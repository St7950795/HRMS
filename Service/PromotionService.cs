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
        SqlConnection con;

        // Constructor: runs once when the service object is created
        public PromotionService()
        {
            string cs = ConfigurationManager.ConnectionStrings["Pulse360Connection"].ConnectionString;
            con = new SqlConnection(cs);
        }

        public List<Promotion> GetAllPromotions()
        {
            List<Promotion> list = new List<Promotion>();

            SqlCommand cmd = new SqlCommand("GetPromotions", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Promotion p = new Promotion();
                p.PromotionId = int.Parse(dr["PromotionId"].ToString());
                p.EmployeeName = dr["EmployeeName"].ToString();
                p.ProfilePicture = dr["ProfilePicture"].ToString();
                p.DesignationFrom = dr["DesignationFrom"].ToString();
                p.DesignationTo = dr["DesignationTo"].ToString();
                p.PromotionDate = DateTime.Parse(dr["Date"].ToString());
                list.Add(p);
            }
            con.Close();

            return list;
        }

        public Promotion GetPromotionById(int id)
        {
            Promotion p = new Promotion();

            SqlCommand cmd = new SqlCommand("GetPromotionById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PromotionId", id);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                p.PromotionId = int.Parse(dr["PromotionId"].ToString());
                p.UserId = int.Parse(dr["UserID"].ToString());
                p.DesignationFrom = dr["DesignationFrom"].ToString();
                p.DesignationTo = dr["DesignationTo"].ToString();
                p.PromotionDate = DateTime.Parse(dr["Date"].ToString());
            }
            con.Close();

            return p;
        }

        public void AddPromotion(Promotion promotion)
        {
            SqlCommand cmd = new SqlCommand("InsertPromotion", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", promotion.UserId);
            cmd.Parameters.AddWithValue("@DesignationFrom", promotion.DesignationFrom);
            cmd.Parameters.AddWithValue("@DesignationTo", promotion.DesignationTo);
            cmd.Parameters.AddWithValue("@Date", promotion.PromotionDate);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void UpdatePromotion(Promotion promotion)
        {
            SqlCommand cmd = new SqlCommand("UpdatePromotion", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PromotionId", promotion.PromotionId);
            cmd.Parameters.AddWithValue("@UserID", promotion.UserId);
            cmd.Parameters.AddWithValue("@DesignationFrom", promotion.DesignationFrom);
            cmd.Parameters.AddWithValue("@DesignationTo", promotion.DesignationTo);
            cmd.Parameters.AddWithValue("@Date", promotion.PromotionDate);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeletePromotion(int id)
        {
            SqlCommand cmd = new SqlCommand("DeletePromotion", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PromotionId", id);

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

        public DataTable GetDesignations()
        {
            SqlDataAdapter da = new SqlDataAdapter("GetDesignations", con);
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

        public void SendPromotionEmail(string employeeEmail, string employeeName, string designation, DateTime promotionDate)
        {
            string senderEmail = ConfigurationManager.AppSettings["EmailAddress"];
            string senderPassword = ConfigurationManager.AppSettings["EmailPassword"];

            MailMessage mail = new MailMessage();

            mail.From = new MailAddress(senderEmail);
            mail.To.Add(employeeEmail);
            mail.Subject = "Congratulations on Your Promotion!";

            mail.Body = "Dear " + employeeName + ",\n\n" +
                        "Congratulations on your promotion!\n\n" +
                        "Your new designation is: " + designation + "\n" +
                        "Promotion Date: " + promotionDate.ToString("dd-MM-yyyy") + "\n\n" +
                        "Best Regards,\nHR Department";

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(senderEmail, senderPassword);
            smtp.EnableSsl = true;

            smtp.Send(mail);

            mail.Dispose();
            smtp.Dispose();
        }

        public DataTable GetTodaysPromotions()
        {
            SqlDataAdapter da = new SqlDataAdapter("GetTodaysPromotions", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }

        public void UpdateEmployeeDesignation(int userId, string designationTo)
        {
            SqlCommand cmd = new SqlCommand("UpdateEmployeeDesignation", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userId);
            cmd.Parameters.AddWithValue("@DesignationTo", designationTo);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}