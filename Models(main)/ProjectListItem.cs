using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS_Main.Models
{
    public class ProjectListItem
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string Description { get; set; }
        public string ManagerName { get; set; }
        public DateTime EndDate { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public int MemberCount { get; set; }
        public int CompletedTasks { get; set; }
        public int TotalTasks { get; set; }
        public List<ProjectMemberPhoto> MemberPhotos { get; } = new List<ProjectMemberPhoto>();
    }
    public class ProjectMemberPhoto
    {
        public string EmployeeName { get; set; }
        public string PhotoUrl { get; set; }
    }
}