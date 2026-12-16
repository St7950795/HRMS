using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class MasterPayrollService : IMasterPayrollService, IDisposable
    {
        SqlConnection conn;

        public MasterPayrollService()
        {
            string connStr;
            if (ConfigurationManager.ConnectionStrings["dbconn"] != null)
                connStr = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            else
                connStr = Database.ConnectionString;

            conn = new SqlConnection(connStr);
            conn.Open();
            HttpContext.Current?.DisposeOnPipelineCompleted(conn);
        }

        public void Dispose()
        {
            conn.Dispose();
        }

        private static string SqlText(string value)
        {
            if (value == null) return "NULL";
            return "N'" + value.Replace("'", "''") + "'";
        }

        private string ReadMessage(SqlCommand cmd)
        {
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    return r["Message"].ToString();
                }
            }
            return "Operation Completed";
        }

        // Departments Dropdown
        public List<PayrollDeptItemModel> GetDepartments()
        {
            List<PayrollDeptItemModel> list = new List<PayrollDeptItemModel>();
            string q = "exec dbo.sp_GetDepartment";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new PayrollDeptItemModel
                    {
                        DepartmentId = int.Parse(r["DepartmentId"].ToString()),
                        Name = r["Name"].ToString()
                    });
                }
            }
            return list;
        }

        // Designations Dropdown by Department
        public List<PayrollDesigItemModel> GetDesignationsByDepartment(int departmentId)
        {
            List<PayrollDesigItemModel> list = new List<PayrollDesigItemModel>();
            string q = $"exec dbo.sp_GetDesignationByDepartment {departmentId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new PayrollDesigItemModel
                    {
                        DesignationId = int.Parse(r["DesignationId"].ToString()),
                        Name = r["Name"].ToString()
                    });
                }
            }
            return list;
        }

        // Earning Types
        public List<MasterEarningTypeModel> GetEarningTypes()
        {
            List<MasterEarningTypeModel> list = new List<MasterEarningTypeModel>();
            string q = "exec dbo.sp_Payroll_GetEarningTypes";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new MasterEarningTypeModel
                    {
                        EarntypeId = int.Parse(r["EarntypeId"].ToString()),
                        EarningName = r["EarningName"].ToString()
                    });
                }
            }
            return list;
        }

        public string AddEarningType(string earningName)
        {
            string earningNameSql = SqlText(earningName ?? string.Empty);
            string q = $"exec dbo.sp_AddEarningType {earningNameSql}";
            SqlCommand cmd = new SqlCommand(q, conn);

            return ReadMessage(cmd);
        }

        public string UpdateEarningType(int earningTypeId, string earningName)
        {
            string earningNameSql = SqlText(earningName ?? string.Empty);
            string q = $"exec dbo.sp_UpdateEarningType {earningTypeId}, {earningNameSql}";
            SqlCommand cmd = new SqlCommand(q, conn);

            return ReadMessage(cmd);
        }

        public string DeleteEarningType(int earningTypeId)
        {
            string q = $"exec dbo.sp_DeleteEarningType {earningTypeId}";
            SqlCommand cmd = new SqlCommand(q, conn);

            return ReadMessage(cmd);
        }

        // Earning Rules
        public List<MasterEarningRuleModel> GetEarnings()
        {
            List<MasterEarningRuleModel> list = new List<MasterEarningRuleModel>();
            string q = "exec dbo.sp_GetEarnings";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new MasterEarningRuleModel
                    {
                        EarningsId = int.Parse(r["EarningsId"].ToString()),
                        EarntypeId = int.Parse(r["EarntypeId"].ToString()),
                        EarningName = r["EarningName"].ToString(),
                        EarningsPercentage = decimal.Parse(r["EarningsPercentage"].ToString()),
                        DepartmentId = int.Parse(r["DepartmentId"].ToString()),
                        DepartmentName = r["DepartmentName"].ToString(),
                        DesignationId = int.Parse(r["DesignationId"].ToString()),
                        DesignationName = r["DesignationName"].ToString(),
                        CreatedAt = r["CreatedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["CreatedAt"])
                    });
                }
            }
            return list;
        }

        public string AddEarning(int earntypeId, decimal percentage, int departmentId, int designationId, string createdBy)
        {
            string earningsPercentageSql = percentage.ToString(CultureInfo.InvariantCulture);
            string q = $"exec dbo.sp_AddEarning {earntypeId}, {earningsPercentageSql}, {departmentId}, " +
                       $"{designationId}, {SqlText(createdBy)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            return ReadMessage(cmd);
        }

        public string UpdateEarning(int earningsId, int earntypeId, decimal percentage, int departmentId, int designationId, string modifiedBy)
        {
            string earningsPercentageSql = percentage.ToString(CultureInfo.InvariantCulture);
            string q = $"exec dbo.sp_Payroll_UpdateEarning {earningsId}, {earntypeId}, {earningsPercentageSql}, " +
                       $"{departmentId}, {designationId}, {SqlText(modifiedBy)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            return ReadMessage(cmd);
        }

        public string DeleteEarning(int earningsId)
        {
            string q = $"exec dbo.sp_Payroll_DeleteEarning {earningsId}";
            SqlCommand cmd = new SqlCommand(q, conn);

            return ReadMessage(cmd);
        }

        // Deduction Types
        public List<MasterDeductionTypeModel> GetDeductionTypes()
        {
            List<MasterDeductionTypeModel> list = new List<MasterDeductionTypeModel>();
            string q = "exec dbo.sp_Payroll_GetDeductionTypes";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new MasterDeductionTypeModel
                    {
                        DeductionTypeId = int.Parse(r["DeductionTypeId"].ToString()),
                        DeductionsName = r["DeductionsName"].ToString()
                    });
                }
            }
            return list;
        }

        public string AddDeductionType(string deductionName)
        {
            string deductionNameSql = SqlText(deductionName ?? string.Empty);
            string q = $"exec dbo.sp_AddDeductionType {deductionNameSql}";
            SqlCommand cmd = new SqlCommand(q, conn);

            return ReadMessage(cmd);
        }

        public string UpdateDeductionType(int deductionTypeId, string deductionsName)
        {
            string deductionsNameSql = SqlText(deductionsName ?? string.Empty);
            string q = $"exec dbo.sp_Payroll_UpdateDeductionType {deductionTypeId}, {deductionsNameSql}";
            SqlCommand cmd = new SqlCommand(q, conn);

            return ReadMessage(cmd);
        }

        public string DeleteDeductionType(int deductionTypeId)
        {
            string q = $"exec dbo.sp_DeleteDeductionType {deductionTypeId}";
            SqlCommand cmd = new SqlCommand(q, conn);

            return ReadMessage(cmd);
        }

        // Deduction Rules
        public List<MasterDeductionRuleModel> GetDeductions()
        {
            List<MasterDeductionRuleModel> list = new List<MasterDeductionRuleModel>();
            string q = "exec dbo.sp_GetDeductions";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new MasterDeductionRuleModel
                    {
                        DeductionId = int.Parse(r["DeductionId"].ToString()),
                        DeductionTypeId = int.Parse(r["DeductionTypeId"].ToString()),
                        DeductionsName = r["DeductionsName"].ToString(),
                        DeductionPercentage = decimal.Parse(r["DeductionPercentage"].ToString()),
                        DepartmentId = int.Parse(r["DepartmentId"].ToString()),
                        DepartmentName = r["DepartmentName"].ToString(),
                        DesignationId = int.Parse(r["DesignationId"].ToString()),
                        DesignationName = r["DesignationName"].ToString(),
                        CreatedAt = r["CreatedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["CreatedAt"])
                    });
                }
            }
            return list;
        }

        public string AddDeduction(int deductionTypeId, decimal percentage, int departmentId, int designationId, string createdBy)
        {
            string deductionPercentageSql = percentage.ToString(CultureInfo.InvariantCulture);
            string q = $"exec dbo.sp_Payroll_AddDeduction {deductionTypeId}, {deductionPercentageSql}, " +
                       $"{departmentId}, {designationId}, {SqlText(createdBy)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            return ReadMessage(cmd);
        }

        public string UpdateDeduction(int deductionId, int deductionTypeId, decimal percentage, int departmentId, int designationId, string modifiedBy)
        {
            string deductionPercentageSql = percentage.ToString(CultureInfo.InvariantCulture);
            string q = $"exec dbo.sp_Payroll_UpdateDeduction {deductionId}, {deductionTypeId}, " +
                       $"{deductionPercentageSql}, {departmentId}, {designationId}, {SqlText(modifiedBy)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            return ReadMessage(cmd);
        }

        public string DeleteDeduction(int deductionId)
        {
            string q = $"exec dbo.sp_Payroll_DeleteDeduction {deductionId}";
            SqlCommand cmd = new SqlCommand(q, conn);

            return ReadMessage(cmd);
        }
    }
}
