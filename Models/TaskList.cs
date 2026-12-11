using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS_Main.Models
{
    public class TaskList
    {
        public string Title { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public DateTime Deadline { get; set; }
        public int TaskId { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public int Percentage { get; set; }
        public DateTime? BoardDueDate { get; set; }

    }
}