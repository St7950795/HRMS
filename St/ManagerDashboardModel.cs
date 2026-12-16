using System.Collections.Generic;
using Profile = HRMS_Main.ViewModels.Profile;

namespace HRMS_Main.PageHandlers
{
    public class ManagerDashboardModel : Dashboard
    {
        public List<Profile> Team { get; set; }
    }
}
