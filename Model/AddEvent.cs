using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS_Main.Model
{
    public class AddEvent
    {

        public int Eventid { get; set; }
        public string Eventtitle { get; set; }
        public string Eventtypename { get; set; }
        public string date { get; set; }
        public int Eventypeid { get; set; }
        public string status { get; set; }
        public string Eventcolor { get; set; }
    }
    
}