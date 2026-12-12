using HRMS_Main.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HRMS_Main.Interface
{
    public interface IProjectService
    {
        List<ProjectListItem> GetProjects();
        void AddProject(NewProject project);
        NewProject GetProjectForEdit(int projectId);
        bool DeleteProject(int projectId);
    }
}
