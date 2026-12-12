using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS_Main.Model
{
    public class training2
    {


        public int trainerid { get; set; }
        public int trainingtypeid { get; set; }
        public int Roleid { get; set; }
        public int trainingid { get; set; }
        public string fname { get; set; }
        public string trainingtype { get; set; }
        public string Rolename { get; set; }
        public double trainingcost { get; set; }
        public string description { get; set; }
        public string status { get; set; }
        public string startDate { get; set; }
        public string EndDate { get; set; }
    }
}