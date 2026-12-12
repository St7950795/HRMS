using HRMS_Main.Interface;
using HRMS_Main.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Xml.Linq;

namespace HRMS_Main.Service
{
    public class Eventservice : IEvents
    {

        SqlConnection conn;

        public Eventservice()
        {
            string cnf = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(cnf);
            conn.Open();
        }

        public string AddEvent(AddEvent a)
        {
            string q = $"execute sp_addevents '{a.Eventtitle}','{a.date}','{a.Eventypeid}','{a.status}'";
            SqlCommand cmd = new SqlCommand(q, conn);
            string msg = cmd.ExecuteScalar().ToString();
            return msg;

        }

        public string addeventtype(AddEventtype e)
        {
            string q = $"execute sp_Eventtype '{e.Eventtypename}','{e.Eventcolor}'";
            SqlCommand cmd = new SqlCommand(q, conn);
            string msg = cmd.ExecuteScalar().ToString();
            return msg;
        }

        public List<AddEvent> Getevent()
        {
            var em1 = new List<AddEvent>();

            string q = "execute fetchevents";

            SqlCommand cmd = new SqlCommand(q, conn);

            

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                var e1 = new AddEvent()
                {
                    Eventid = int.Parse(rdr["Eventid"].ToString()),
                    Eventtitle = rdr["Eventtitle"].ToString(),
                    date = rdr["date"].ToString(),
                    Eventypeid = int.Parse(rdr["Eventypeid"].ToString()),
                    status = rdr["status"].ToString(),
                    Eventcolor = rdr["Eventcolor"].ToString()
                };

                em1.Add(e1);
            }



            return em1;
        }


        public List<AddEventtype> Geteventype()
        {
            var em1 = new List<AddEventtype>();

            string q = "execute fetcheventtype";

            SqlCommand cmd = new SqlCommand(q, conn);


            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                var e1 = new AddEventtype()
                {
                    Eventypeid  = int.Parse(rdr["Eventypeid"].ToString()),
                    Eventtypename = rdr["Eventtypename"].ToString(),
                    Eventcolor = rdr["Eventcolor"].ToString()
                };

                em1.Add(e1);
            }

          
            return em1;
        }



        public string DeleteEventType(int id)
        {
            string q = "execute sp_deleteeventtype '" + id + "'";

            SqlCommand cmd = new SqlCommand(q, conn);

            int i = cmd.ExecuteNonQuery();

            return "Event type deleted successfully";
        }


        public List<AddEvent> FetchEvents()
        {
            List<AddEvent> events = new List<AddEvent>();

            string q = "execute fetchevents";

            SqlCommand cmd = new SqlCommand(q, conn);

           

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                int Eventid = int.Parse(rdr["Eventid"].ToString());
                string Eventtitle = rdr["Eventtitle"].ToString();
                string Status = rdr["Status"].ToString();
                string Date = rdr["Date"].ToString();

                var a = new AddEvent()
                {
                    Eventid = Eventid,
                    Eventtitle = Eventtitle,
                    status = Status,
                    date = Date
                };

                events.Add(a);
            }

          

            return events;
        }


        public AddEvent FetchEventById(int id)
        {
            AddEvent a = new AddEvent();
            string q = "execute sp_FetchEventById '"+id+"'";
            SqlCommand cmd = new SqlCommand(q,conn);
            SqlDataReader rdr = cmd.ExecuteReader();

            if (rdr.Read())
            {
                int Eventid = int.Parse(rdr["Eventid"].ToString());
                string Eventtitle = rdr["Eventtitle"].ToString();
                string status = rdr["Status"].ToString();
                string date =(rdr["Date"]).ToString();
            }
            return a;
        }



        public void DeleteEvent(int id)
        {
            string q = "execute sp_DeleteEvent '" + id + "'";

            SqlCommand cmd = new SqlCommand(q, conn);
            cmd.ExecuteNonQuery();
        }
    }
}