using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using HRMS_Main.Interface;
using HRMS_Main.Models;

namespace HRMS_Main.Controller
{
    public class ProjectController
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        public List<ProjectListItem> GetProjects()
        {
            return _projectService.GetProjects();
        }

        public void AddProject(NewProject project)
        {
            _projectService.AddProject(project);
        }
        public NewProject GetProjectForEdit(int projectId)
        {
            return _projectService.GetProjectForEdit(projectId);
        }

        public bool DeleteProject(int projectId)
        {
            return _projectService.DeleteProject(projectId);
        }

    }
}