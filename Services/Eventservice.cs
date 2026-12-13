using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using HRMS_Main.Interface;
using HRMS_Main.Model;
using static HRMS_Main.Services.FmData;

namespace HRMS_Main.Service
{
    public class Eventservice : IEvents
    {
        public string AddEvent(AddEvent item) =>
            Convert.ToString(Scalar("sp_addevents", Value("Eventtitle", item.Eventtitle),
                Value("date", item.date), Value("Eventypeid", item.Eventypeid), Value("status", item.status)));

        public string addeventtype(AddEventtype item) =>
            Convert.ToString(Scalar("sp_Eventtype", Value("Eventtypename", item.Eventtypename),
                Value("Eventcolor", item.Eventcolor)));

        public List<AddEvent> Getevent() => Read("fetchevents", ReadEvent);

        public List<AddEventtype> Geteventype() =>
            Read("fetcheventtype", row => new AddEventtype
            {
                Eventypeid = (int)row["Eventypeid"],
                Eventtypename = Convert.ToString(row["Eventtypename"]),
                Eventcolor = Convert.ToString(row["Eventcolor"])
            });

        public string DeleteEventType(int id) =>
            Convert.ToString(Scalar("sp_deleteeventtype", Value("Eventypeid", id)));

        public List<AddEvent> FetchEvents() => Getevent();

        public AddEvent FetchEventById(int id) => Read("sp_FetchEventById", ReadEvent, Value("Eventid", id)).SingleOrDefault();

        public void DeleteEvent(int id) => Execute("sp_DeleteEvent", Value("Eventid", id));

        private static AddEvent ReadEvent(SqlDataReader row) => new AddEvent
        {
            Eventid = (int)row["Eventid"],
            Eventypeid = (int)row["Eventypeid"],
            Eventtitle = Convert.ToString(row["Eventtitle"]),
            date = Convert.ToString(row["date"]),
            status = Convert.ToString(row["status"]),
            Eventcolor = Convert.ToString(row["Eventcolor"])
        };
    }
}
