using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;

namespace HRMS_Main.Service
{
    public class MasterPayrollService : IMasterPayrollService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        private string ReadMessage(SqlCommand cmd)
        {
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (dr.Read())
                {
                    return dr["Message"].ToString();
                }
            }
            return "Operation Completed";
        }

        // Departments Dropdown
        public List<PayrollDeptItemModel> GetDepartments()
        {
            List<PayrollDeptItemModel> list = new List<PayrollDeptItemModel>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_GetDepartment", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new PayrollDeptItemModel
                        {
                            DepartmentId = Convert.ToInt32(dr["DepartmentId"]),
                            Name = dr["Name"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        // Designations Dropdown by Department
        public List<PayrollDesigItemModel> GetDesignationsByDepartment(int departmentId)
        {
            List<PayrollDesigItemModel> list = new List<PayrollDesigItemModel>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_GetDesignationByDepartment", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DepartmentId", departmentId);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new PayrollDesigItemModel
                        {
                            DesignationId = Convert.ToInt32(dr["DesignationId"]),
                            Name = dr["Name"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        // Earning Types
        public List<MasterEarningTypeModel> GetEarningTypes()
        {
            List<MasterEarningTypeModel> list = new List<MasterEarningTypeModel>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_GetEarningTypes", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new MasterEarningTypeModel
                        {
                            EarntypeId = Convert.ToInt32(dr["EarntypeId"]),
                            EarningName = dr["EarningName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public string AddEarningType(string earningName)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_AddEarningType", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EarningName", earningName ?? string.Empty);
                con.Open();
                return ReadMessage(cmd);
            }
        }

        public string UpdateEarningType(int earningTypeId, string earningName)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateEarningType", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EarningTypeId", earningTypeId);
                cmd.Parameters.AddWithValue("@EarningName", earningName ?? string.Empty);
                con.Open();
                return ReadMessage(cmd);
            }
        }

        public string DeleteEarningType(int earningTypeId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteEarningType", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EarningTypeId", earningTypeId);
                con.Open();
                return ReadMessage(cmd);
            }
        }

        // Earning Rules
        public List<MasterEarningRuleModel> GetEarnings()
        {
            List<MasterEarningRuleModel> list = new List<MasterEarningRuleModel>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_GetEarnings", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new MasterEarningRuleModel
                        {
                            EarningsId = Convert.ToInt32(dr["EarningsId"]),
                            EarntypeId = Convert.ToInt32(dr["EarntypeId"]),
                            EarningName = dr["EarningName"].ToString(),
                            EarningsPercentage = Convert.ToDecimal(dr["EarningsPercentage"]),
                            DepartmentId = Convert.ToInt32(dr["DepartmentId"]),
                            DepartmentName = dr["DepartmentName"].ToString(),
                            DesignationId = Convert.ToInt32(dr["DesignationId"]),
                            DesignationName = dr["DesignationName"].ToString(),
                            CreatedAt = dr["CreatedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["CreatedAt"])
                        });
                    }
                }
            }
            return list;
        }

        public string AddEarning(int earntypeId, decimal percentage, int departmentId, int designationId, string createdBy)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_AddEarning", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EarntypeId", earntypeId);
                cmd.Parameters.AddWithValue("@EarningsPercentage", percentage);
                cmd.Parameters.AddWithValue("@DepartmentId", departmentId);
                cmd.Parameters.AddWithValue("@DesignationId", designationId);
                cmd.Parameters.AddWithValue("@CreatedBy", (object)createdBy ?? DBNull.Value);
                con.Open();
                return ReadMessage(cmd);
            }
        }

        public string UpdateEarning(int earningsId, int earntypeId, decimal percentage, int departmentId, int designationId, string modifiedBy)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_UpdateEarning", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EarningsId", earningsId);
                cmd.Parameters.AddWithValue("@EarntypeId", earntypeId);
                cmd.Parameters.AddWithValue("@EarningsPercentage", percentage);
                cmd.Parameters.AddWithValue("@DepartmentId", departmentId);
                cmd.Parameters.AddWithValue("@DesignationId", designationId);
                cmd.Parameters.AddWithValue("@ModifiedBy", (object)modifiedBy ?? DBNull.Value);
                con.Open();
                return ReadMessage(cmd);
            }
        }

        public string DeleteEarning(int earningsId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_DeleteEarning", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EarningsId", earningsId);
                con.Open();
                return ReadMessage(cmd);
            }
        }

        // Deduction Types
        public List<MasterDeductionTypeModel> GetDeductionTypes()
        {
            List<MasterDeductionTypeModel> list = new List<MasterDeductionTypeModel>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_GetDeductionTypes", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new MasterDeductionTypeModel
                        {
                            DeductionTypeId = Convert.ToInt32(dr["DeductionTypeId"]),
                            DeductionsName = dr["DeductionsName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public string AddDeductionType(string deductionName)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_AddDeductionType", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DeductionName", deductionName ?? string.Empty);
                con.Open();
                return ReadMessage(cmd);
            }
        }

        public string UpdateDeductionType(int deductionTypeId, string deductionsName)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_UpdateDeductionType", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DeductionTypeId", deductionTypeId);
                cmd.Parameters.AddWithValue("@DeductionsName", deductionsName ?? string.Empty);
                con.Open();
                return ReadMessage(cmd);
            }
        }

        public string DeleteDeductionType(int deductionTypeId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteDeductionType", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DeductionTypeId", deductionTypeId);
                con.Open();
                return ReadMessage(cmd);
            }
        }

        // Deduction Rules
        public List<MasterDeductionRuleModel> GetDeductions()
        {
            List<MasterDeductionRuleModel> list = new List<MasterDeductionRuleModel>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_GetDeductions", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new MasterDeductionRuleModel
                        {
                            DeductionId = Convert.ToInt32(dr["DeductionId"]),
                            DeductionTypeId = Convert.ToInt32(dr["DeductionTypeId"]),
                            DeductionsName = dr["DeductionsName"].ToString(),
                            DeductionPercentage = Convert.ToDecimal(dr["DeductionPercentage"]),
                            DepartmentId = Convert.ToInt32(dr["DepartmentId"]),
                            DepartmentName = dr["DepartmentName"].ToString(),
                            DesignationId = Convert.ToInt32(dr["DesignationId"]),
                            DesignationName = dr["DesignationName"].ToString(),
                            CreatedAt = dr["CreatedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["CreatedAt"])
                        });
                    }
                }
            }
            return list;
        }

        public string AddDeduction(int deductionTypeId, decimal percentage, int departmentId, int designationId, string createdBy)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_AddDeduction", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DeductionTypeId", deductionTypeId);
                cmd.Parameters.AddWithValue("@DeductionPercentage", percentage);
                cmd.Parameters.AddWithValue("@DepartmentId", departmentId);
                cmd.Parameters.AddWithValue("@DesignationId", designationId);
                cmd.Parameters.AddWithValue("@CreatedBy", (object)createdBy ?? DBNull.Value);
                con.Open();
                return ReadMessage(cmd);
            }
        }

        public string UpdateDeduction(int deductionId, int deductionTypeId, decimal percentage, int departmentId, int designationId, string modifiedBy)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_UpdateDeduction", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DeductionId", deductionId);
                cmd.Parameters.AddWithValue("@DeductionTypeId", deductionTypeId);
                cmd.Parameters.AddWithValue("@DeductionPercentage", percentage);
                cmd.Parameters.AddWithValue("@DepartmentId", departmentId);
                cmd.Parameters.AddWithValue("@DesignationId", designationId);
                cmd.Parameters.AddWithValue("@ModifiedBy", (object)modifiedBy ?? DBNull.Value);
                con.Open();
                return ReadMessage(cmd);
            }
        }

        public string DeleteDeduction(int deductionId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_DeleteDeduction", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DeductionId", deductionId);
                con.Open();
                return ReadMessage(cmd);
            }
        }
    }
}