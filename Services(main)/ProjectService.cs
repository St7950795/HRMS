using HRMS_Main.Interface;
using HRMS_Main.Models;
using System;
using System.Collections.Generic;
using System.Configuration; 
using System.Data;
using System.Data.Common;
using System.Data.SqlClient; 
using System.Linq;
using System.Web;

namespace HRMS_Main.Service
{
    public class ProjectService : IProjectService
    {
        public List<ProjectListItem> GetProjects()
        {
            var projects = new List<ProjectListItem>();
            string connectionString =
                ConfigurationManager.ConnectionStrings["HRMSConnection"].ConnectionString;

            var conn = new SqlConnection(connectionString);

            try
            {
                string q = "dbo.GetProjectList";
                SqlCommand cmd = new SqlCommand(q, conn);
                conn.Open();
                DbDataReader rdr = cmd.ExecuteReader();


                // First result set: project details
                while (rdr.Read())
                {
                    projects.Add(new ProjectListItem
                    {
                        ProjectId = (int)rdr["ProjectId"],
                        ProjectName = (string)rdr["ProjectName"],
                        Description = (string)rdr["Description"],
                        ManagerName = (string)rdr["ManagerName"],
                        EndDate = (DateTime)rdr["EndDate"],
                        Priority = (string)rdr["Priority"],
                        Status = (string)rdr["Status"],
                        MemberCount = (int)rdr["MemberCount"],
                        CompletedTasks = (int)rdr["CompletedTasks"],
                        TotalTasks = (int)rdr["TotalTasks"]
                    });
                }

                // Second result set: team member photos
                if (rdr.NextResult())
                {
                    var projectsById = projects.ToDictionary(project => project.ProjectId);

                    while (rdr.Read())
                    {
                        int projectId = (int)rdr["ProjectId"];
                        ProjectListItem project;

                        if (projectsById.TryGetValue(projectId, out project))
                        {
                            project.MemberPhotos.Add(new ProjectMemberPhoto
                            {
                                EmployeeName = Convert.ToString(rdr["EmployeeName"]).Trim(),
                                PhotoUrl = "~/Content/uploads/" +
                                    Convert.ToString(rdr["ProfilePicture"]).Trim()
                            });
                        }
                    }
                }

                return projects;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
     
        }

        public void AddProject(NewProject project)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["HRMSConnection"].ConnectionString;

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("dbo.AddProject", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@ProjectName", SqlDbType.NVarChar, 255).Value = project.ProjectName;
                command.Parameters.Add("@ClientName", SqlDbType.NVarChar, 255).Value = project.ClientName;
                command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = project.Description;
                command.Parameters.Add("@StartDate", SqlDbType.DateTime2).Value = project.StartDate;
                command.Parameters.Add("@EndDate", SqlDbType.DateTime2).Value = project.EndDate;
                command.Parameters.Add("@Priority", SqlDbType.NVarChar, 50).Value = project.Priority;
                command.Parameters.Add("@ProjectValue", SqlDbType.Float).Value = project.ProjectValue;
                command.Parameters.Add("@PriceType", SqlDbType.NVarChar, 50).Value = project.PriceType;
                command.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = project.Status;
                command.Parameters.Add("@ManagerName", SqlDbType.NVarChar, -1).Value = project.ManagerName;
                command.Parameters.Add("@ProjectId", SqlDbType.Int).Value = (object)project.ProjectId ?? DBNull.Value;
                command.Parameters.Add("@LogoPath", SqlDbType.NVarChar, 255).Value = (object)project.LogoPath ?? DBNull.Value;
                command.Parameters.Add("@FilePath", SqlDbType.NVarChar, 255).Value =  (object)project.FilePath ?? DBNull.Value;
                var teamMemberIds = project.TeamMemberIds;

                command.Parameters.Add("@TeamMembers", SqlDbType.Xml).Value =
                    teamMemberIds == null
                        ? (object)DBNull.Value
                        : new System.Xml.Linq.XElement("Members",
                            teamMemberIds.Distinct().Select(id =>
                                new System.Xml.Linq.XElement("Id", id)))
                            .ToString();

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public DataTable GetProjectTeamOptions(int? projectId)
        {
            var employees = new DataTable();
            string connectionString =
                ConfigurationManager.ConnectionStrings["HRMSConnection"].ConnectionString;

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("dbo.GetProjectTeamOptions", connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@ProjectId", SqlDbType.Int).Value =
                    (object)projectId ?? DBNull.Value;

                adapter.Fill(employees);
            }

            return employees;
        }

        public NewProject GetProjectForEdit(int projectId)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["HRMSConnection"].ConnectionString;

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("dbo.GetProjectForEdit", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new NewProject
                    {
                        ProjectId = projectId,
                        ProjectName = (string)reader["ProjectName"],
                        ClientName = (string)reader["ClientName"],
                        Description = (string)reader["Description"],
                        StartDate = (DateTime)reader["StartDate"],
                        EndDate = (DateTime)reader["EndDate"],
                        Priority = (string)reader["Priority"],
                        ProjectValue = (double)reader["ProjectValue"],
                        PriceType = (string)reader["PriceType"],
                        Status = (string)reader["Status"],
                        ManagerName = (string)reader["ManagerName"]
                    };
                }
            }
        }

        public bool DeleteProject(int projectId)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["HRMSConnection"].ConnectionString;

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("dbo.DeleteProject", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
                connection.Open();

                return (int)command.ExecuteScalar() == 1;
            }
        }

        
    }
}