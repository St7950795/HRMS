using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class MasterPayrollService : IMasterPayrollService
    {
        SqlConnection conn;

        public MasterPayrollService()
        {
            conn = new SqlConnection(Database.ConnectionString);
            conn.Open();
        }

        private string RunMsg(string q)
        {
            SqlCommand cmd = new SqlCommand(q, conn);
            object res = cmd.ExecuteScalar();
            return res != null ? res.ToString() : "Operation Completed";
        }

        public List<PayrollDeptItemModel> GetDepartments()
        {
            var list = new List<PayrollDeptItemModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_GetDepartment", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new PayrollDeptItemModel
                {
                    DepartmentId = int.Parse(r["DepartmentId"].ToString()),
                    Name = r["Name"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public List<PayrollDesigItemModel> GetDesignationsByDepartment(int departmentId)
        {
            var list = new List<PayrollDesigItemModel>();
            SqlCommand cmd = new SqlCommand($"exec dbo.sp_GetDesignationByDepartment {departmentId}", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new PayrollDesigItemModel
                {
                    DesignationId = int.Parse(r["DesignationId"].ToString()),
                    Name = r["Name"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public List<MasterEarningTypeModel> GetEarningTypes()
        {
            var list = new List<MasterEarningTypeModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_Payroll_GetEarningTypes", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new MasterEarningTypeModel
                {
                    EarntypeId = int.Parse(r["EarntypeId"].ToString()),
                    EarningName = r["EarningName"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public string AddEarningType(string earningName)
        {
            string name = (earningName ?? "").Replace("'", "''");
            return RunMsg($"exec dbo.sp_AddEarningType '{name}'");
        }

        public string UpdateEarningType(int earningTypeId, string earningName)
        {
            string name = (earningName ?? "").Replace("'", "''");
            return RunMsg($"exec dbo.sp_UpdateEarningType {earningTypeId}, '{name}'");
        }

        public string DeleteEarningType(int earningTypeId)
        {
            return RunMsg($"exec dbo.sp_DeleteEarningType {earningTypeId}");
        }

        public List<MasterEarningRuleModel> GetEarnings()
        {
            var list = new List<MasterEarningRuleModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_GetEarnings", conn);
            SqlDataReader r = cmd.ExecuteReader();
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
            r.Close();
            return list;
        }

        public string AddEarning(int earntypeId, decimal percentage, int departmentId, int designationId, string createdBy)
        {
            string by = (createdBy ?? "").Replace("'", "''");
            return RunMsg($"exec dbo.sp_AddEarning {earntypeId}, {percentage}, {departmentId}, {designationId}, '{by}'");
        }

        public string UpdateEarning(int earningsId, int earntypeId, decimal percentage, int departmentId, int designationId, string modifiedBy)
        {
            string by = (modifiedBy ?? "").Replace("'", "''");
            return RunMsg($"exec dbo.sp_Payroll_UpdateEarning {earningsId}, {earntypeId}, {percentage}, {departmentId}, {designationId}, '{by}'");
        }

        public string DeleteEarning(int earningsId)
        {
            return RunMsg($"exec dbo.sp_Payroll_DeleteEarning {earningsId}");
        }

        public List<MasterDeductionTypeModel> GetDeductionTypes()
        {
            var list = new List<MasterDeductionTypeModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_Payroll_GetDeductionTypes", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new MasterDeductionTypeModel
                {
                    DeductionTypeId = int.Parse(r["DeductionTypeId"].ToString()),
                    DeductionsName = r["DeductionsName"].ToString()
                });
            }
            r.Close();
            return list;
        }

        public string AddDeductionType(string deductionName)
        {
            string name = (deductionName ?? "").Replace("'", "''");
            return RunMsg($"exec dbo.sp_AddDeductionType '{name}'");
        }

        public string UpdateDeductionType(int deductionTypeId, string deductionsName)
        {
            string name = (deductionsName ?? "").Replace("'", "''");
            return RunMsg($"exec dbo.sp_Payroll_UpdateDeductionType {deductionTypeId}, '{name}'");
        }

        public string DeleteDeductionType(int deductionTypeId)
        {
            return RunMsg($"exec dbo.sp_DeleteDeductionType {deductionTypeId}");
        }

        public List<MasterDeductionRuleModel> GetDeductions()
        {
            var list = new List<MasterDeductionRuleModel>();
            SqlCommand cmd = new SqlCommand("exec dbo.sp_GetDeductions", conn);
            SqlDataReader r = cmd.ExecuteReader();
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
            r.Close();
            return list;
        }

        public string AddDeduction(int deductionTypeId, decimal percentage, int departmentId, int designationId, string createdBy)
        {
            string by = (createdBy ?? "").Replace("'", "''");
            return RunMsg($"exec dbo.sp_Payroll_AddDeduction {deductionTypeId}, {percentage}, {departmentId}, {designationId}, '{by}'");
        }

        public string UpdateDeduction(int deductionId, int deductionTypeId, decimal percentage, int departmentId, int designationId, string modifiedBy)
        {
            string by = (modifiedBy ?? "").Replace("'", "''");
            return RunMsg($"exec dbo.sp_Payroll_UpdateDeduction {deductionId}, {deductionTypeId}, {percentage}, {departmentId}, {designationId}, '{by}'");
        }

        public string DeleteDeduction(int deductionId)
        {
            return RunMsg($"exec dbo.sp_Payroll_DeleteDeduction {deductionId}");
        }
    }
}