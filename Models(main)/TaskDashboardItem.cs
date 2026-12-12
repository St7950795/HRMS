using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS_Main.Models
{
    public class TaskDashboardItem
    {
        public string ProjectName { get; set; }
        public string LogoPath { get; set; }
        public DateTime? Deadline { get; set; }
        public double? ProjectValue { get; set; }
        public decimal TotalHours { get; set; }
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public decimal CompletionPercentage { get; set; }
    }
}