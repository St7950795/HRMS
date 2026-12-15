using System.Collections.Generic;
using Profile = HRMS_Main.ViewModels.Profile;

namespace HRMS_Main.PageHandlers
{
    public class EmployeeDashboardModel : Dashboard
    {
        public List<Profile> Colleagues { get; set; }
    }
}
