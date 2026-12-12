using HRMS_Main.Interface;
using HRMS_Main.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS_Main.Controller
{
    public class TaskController
    {
            private readonly ITaskService _taskservice;

            public TaskController(ITaskService taskservice)
            {
                _taskservice = taskservice;
            }

            public List<TaskList> GetTasks()
            {
                return _taskservice.GetTasks();
            }

        public List<TaskDashboardItem> GetTaskDashboard(string priority, DateTime? dueDate)
        {
            return _taskservice.GetTaskDashboard(priority, dueDate);
        }

        public int AddTask(int projectId, string title, string description,
    string status, string priority, DateTime deadline, string filePath)
        {
            return _taskservice.AddTask(
                projectId, title, description, status, priority, deadline, filePath);
        }


    }
}
