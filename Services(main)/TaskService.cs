using HRMS_Main.Interface;
using HRMS_Main.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;


namespace HRMS_Main.Service
{
    public class TaskService : ITaskService
    {
        public List<TaskList> GetTasks()
        {
            var tasks = new List<TaskList>();
            var connectionString =
                ConfigurationManager.ConnectionStrings["HRMSConnection"].ConnectionString;

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("dbo.GetTasks", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

              
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        tasks.Add(new TaskList
                        {
                            TaskId = (int)rdr["TaskId"],
                            ProjectId = (int)rdr["ProjectId"],
                            ProjectName = rdr["ProjectName"] as string,
                            Title = rdr["Title"] as string,
                            Priority = rdr["Priority"] as string,
                            Status = rdr["Status"] as string,
                            Deadline = (DateTime)rdr["Deadline"],
                            Percentage = Convert.ToInt32(rdr["Percentage"]),
                            BoardDueDate = rdr["BoardDueDate"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(rdr["BoardDueDate"])
                        });
                    }
                }
            }

            return tasks;
        }

        public List<TaskDashboardItem> GetTaskDashboard(string priority, DateTime? dueDate)
        {
            var projects = new List<TaskDashboardItem>();
            string connectionString =
                ConfigurationManager.ConnectionStrings["HRMSConnection"].ConnectionString;

            var conn = new SqlConnection(connectionString);
            SqlCommand cmd = null;
            DbDataReader rdr = null;

            try
            {
                string q = "dbo.AllTaks";
                cmd = new SqlCommand(q, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Priority", SqlDbType.NVarChar, 50).Value = priority;
                cmd.Parameters.Add("@DueDate", SqlDbType.Date).Value =
                    (object)dueDate ?? DBNull.Value;

                conn.Open();
                rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    projects.Add(new TaskDashboardItem
                    {
                        ProjectName = Convert.ToString(rdr["ProjectName"]),
                        LogoPath = Convert.ToString(rdr["LogoPath"]),
                        Deadline = rdr["Deadline"] as DateTime?,
                        ProjectValue = rdr["ProjectValue"] as double?,
                        TotalHours = Convert.ToDecimal(rdr["TotalHours"]),
                        TotalTasks = (int)rdr["TotalTasks"],
                        CompletedTasks = (int)rdr["CompletedTasks"],
                        CompletionPercentage = (decimal)rdr["CompletionPercentage"]
                    });
                }

                return projects;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
            finally
            {
                rdr?.Dispose();
                cmd?.Dispose();
                conn.Dispose();
            }
        }

        public int AddTask(int projectId, string title, string description,
         string status, string priority, DateTime deadline, string filePath)
        {
            string connectionString = ConfigurationManager
                .ConnectionStrings["HRMSConnection"].ConnectionString;

            var conn = new SqlConnection(connectionString);
            SqlCommand cmd = null;

            try
            {
                cmd = new SqlCommand("dbo.AddTask", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
                cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 255).Value = title;
                cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = description;
                cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = status;
                cmd.Parameters.Add("@Priority", SqlDbType.NVarChar, 50).Value = priority;
                cmd.Parameters.Add("@Deadline", SqlDbType.DateTime2).Value = deadline;
                cmd.Parameters.Add("@FilePath", SqlDbType.NVarChar, 255).Value =
                    (object)filePath ?? DBNull.Value;

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
            finally
            {
                cmd?.Dispose();
                conn.Dispose();
            }
        }

        public DataTable GetActiveTaskBoardProjects()
        {
            var projects = new DataTable();
            string connectionString =
                ConfigurationManager.ConnectionStrings["HRMSConnection"].ConnectionString;

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("dbo.GetActiveTaskBoardProjects", connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;
                adapter.Fill(projects);
            }

            return projects;
        }

        public void SaveTaskBoardProgress(
            int projectId, int taskId, int percentage, DateTime dueDate)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["HRMSConnection"].ConnectionString;

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("dbo.SaveTaskBoardProgress", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
                command.Parameters.Add("@TaskId", SqlDbType.Int).Value = taskId;
                command.Parameters.Add("@Percentage", SqlDbType.Int).Value = percentage;
                command.Parameters.Add("@DueDate", SqlDbType.Date).Value = dueDate.Date;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

    }
}