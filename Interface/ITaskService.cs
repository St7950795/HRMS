using HRMS_Main.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Main.Interface
{
    public interface ITaskService
    {
        List<TaskList> GetTasks();
        List<TaskDashboardItem> GetTaskDashboard(string priority, DateTime? dueDate);
        int AddTask(int projectId, string title, string description,
         string status, string priority, DateTime deadline, string filePath);
    }
}
