using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS_Main.Model
{
    public class Training
    {
        public int trainingid { get; set; }
        public int trainerid { get; set; }
        public int trainingtypeid { get; set; }
        public int Roleid { get; set; }
        public double trainingcost { get; set; }
        public string description { get; set; }
        public string status { get; set; }
        public string startDate { get; set; }
        public string EndDate { get; set; }



    }
}