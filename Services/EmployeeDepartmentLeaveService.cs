using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;

namespace HRMS_Main.Service
{
    public class EmployeeDepartmentLeaveService : IEmployeeDepartmentLeaveService
    {
        private string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        // Get Department Leave Details
        public List<EmployeeDepartmentLeaveModel> GetDepartmentLeaveDetails(int userId)
        {
            List<EmployeeDepartmentLeaveModel> list =
                new List<EmployeeDepartmentLeaveModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "sp_Employee_GetDepartmentLeaveDetails", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value =
                        userId > 0 ? (object)userId : DBNull.Value;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            EmployeeDepartmentLeaveModel obj =
                                new EmployeeDepartmentLeaveModel();

                            obj.DepartmentLeavesId =
                                Convert.ToInt32(dr["DepartmentLeavesId"]);

                            obj.DepartmentId =
                                Convert.ToInt32(dr["DepartmentId"]);

                            obj.DepartmentName =
                                Convert.ToString(dr["DepartmentName"]);

                            obj.LeaveTypeId =
                                Convert.ToInt32(dr["LeaveTypeId"]);

                            obj.LeaveType =
                                Convert.ToString(dr["LeaveType"]);

                            obj.LeavesCount =
                                Convert.ToInt32(dr["LeavesCount"]);

                            obj.Status =
                                Convert.ToString(dr["Status"]);

                            list.Add(obj);
                        }
                    }
                }
            }

            return list;
        }

        // Delete Department Leave
        public string DeleteDepartmentLeave(int departmentLeavesId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "sp_Leave_DeleteDepartmentLeave", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@DepartmentLeavesId", SqlDbType.Int)
                        .Value = departmentLeavesId;

                    con.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        return result.ToString();
                    }

                    return "Unable To Delete Department Leave";
                }
            }
        }
    }
}