using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS_Main.Model
{
    public class Trainers
    {
        public int trainerid { get; set; }
        public string fname { get; set; }
        public string lname { get; set; }
        public string phone { get; set; }
        public string image { get; set; }
    
        public string email { get; set; }
        public string description { get; set; }
        public string status { get; set; }
    }
}