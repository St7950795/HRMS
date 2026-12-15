using System.Collections.Generic;

namespace HRMS_Main.Models
{
    public class EmployeeDashboardModel : Dashboard
    {
        public List<Profile> Colleagues { get; set; }
    }
}
