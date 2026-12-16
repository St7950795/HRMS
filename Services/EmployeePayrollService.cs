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
    public class PayrollService : IPayrollService, IDisposable
    {
        SqlConnection conn;

        public PayrollService()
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

        private static string SqlDate(DateTime? value)
        {
            if (!value.HasValue) return "NULL";
            return "'" + value.Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "'";
        }

        public List<PayrollEmployeeModel> GetEmployees()
        {
            List<PayrollEmployeeModel> list = new List<PayrollEmployeeModel>();

            string q = "exec dbo.sp_Payroll_GetEmployees";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    PayrollEmployeeModel obj = new PayrollEmployeeModel();
                    obj.UserId = int.Parse(r["UserId"].ToString());
                    obj.EmployeeName = r["EmployeeName"].ToString();
                    obj.Email = r["Email"].ToString();
                    obj.PhoneNumber = r["PhoneNumber"].ToString();
                    obj.DepartmentId = r["DepartmentId"] == DBNull.Value
                        ? 0 : int.Parse(r["DepartmentId"].ToString());
                    obj.DepartmentName = r["DepartmentName"].ToString();
                    obj.DesignationId = r["DesignationId"] == DBNull.Value
                        ? 0 : int.Parse(r["DesignationId"].ToString());
                    obj.DesignationName = r["DesignationName"].ToString();

                    list.Add(obj);
                }
            }

            return list;
        }

        public SalarySummaryModel AddEmployeeSalary(int userId, decimal totalSalary)
        {
            SalarySummaryModel obj = new SalarySummaryModel();

            string totalSalarySql = totalSalary.ToString(CultureInfo.InvariantCulture);
            string q = $"exec dbo.sp_Payroll_AddEmployeeSalary {userId}, {totalSalarySql}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    obj.Message = r["Message"].ToString();

                    if (r.FieldCount > 1)
                    {
                        obj.SalaryId = r["SalaryId"] == DBNull.Value
                            ? 0 : int.Parse(r["SalaryId"].ToString());
                        obj.TotalSalary = r["TotalSalary"] == DBNull.Value
                            ? 0 : decimal.Parse(r["TotalSalary"].ToString());
                        obj.TotalEarnings = r["TotalEarnings"] == DBNull.Value
                            ? 0 : decimal.Parse(r["TotalEarnings"].ToString());
                        obj.TotalDeductions = r["TotalDeductions"] == DBNull.Value
                            ? 0 : decimal.Parse(r["TotalDeductions"].ToString());
                        obj.NetSalary = r["NetSalary"] == DBNull.Value
                            ? 0 : decimal.Parse(r["NetSalary"].ToString());
                    }
                }
            }

            return obj;
        }

        public EmployeeSalaryModel GetEmployeeSalary(int salaryId)
        {
            EmployeeSalaryModel obj = null;

            string q = $"exec dbo.sp_Payroll_GetEmployeeSalary {salaryId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    obj = new EmployeeSalaryModel();
                    obj.SalaryId = int.Parse(r["SalaryId"].ToString());
                    obj.UserId = int.Parse(r["UserId"].ToString());
                    obj.EmployeeName = r["EmployeeName"].ToString();
                    obj.TotalSalary = decimal.Parse(r["TotalSalary"].ToString());
                    obj.NetSalary = decimal.Parse(r["NetSalary"].ToString());
                    obj.CreatedDate = Convert.ToDateTime(r["CreatedDate"]);
                    obj.UpdatedDate = r["UpdatedDate"] == DBNull.Value
                        ? (DateTime?)null : Convert.ToDateTime(r["UpdatedDate"]);
                }
            }

            return obj;
        }

        public List<EmployeeSalaryModel> GetEmployeeSalaryList(
            DateTime? startDate, DateTime? endDate, string search)
        {
            List<EmployeeSalaryModel> list = new List<EmployeeSalaryModel>();

            string searchSql = SqlText(string.IsNullOrWhiteSpace(search) ? null : search);
            string q = $"exec dbo.sp_Payroll_GetEmployeeSalaryList {SqlDate(startDate)}, {SqlDate(endDate)}, " +
                       $"{searchSql}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    EmployeeSalaryModel obj = new EmployeeSalaryModel();
                    obj.SalaryId = int.Parse(r["SalaryId"].ToString());
                    obj.UserId = int.Parse(r["UserId"].ToString());
                    obj.EmployeeCode = r["EmployeeCode"].ToString();
                    obj.EmployeeName = r["EmployeeName"].ToString();
                    obj.Email = r["Email"].ToString();
                    obj.PhoneNumber = r["PhoneNumber"].ToString();
                    obj.DateOfJoining = r["DateOfJoining"] == DBNull.Value
                        ? (DateTime?)null : Convert.ToDateTime(r["DateOfJoining"]);
                    obj.TotalSalary = decimal.Parse(r["TotalSalary"].ToString());
                    obj.NetSalary = decimal.Parse(r["NetSalary"].ToString());
                    obj.CreatedDate = Convert.ToDateTime(r["CreatedDate"]);

                    list.Add(obj);
                }
            }

            return list;
        }

        public string DeleteEmployeeSalary(int salaryId)
        {
            string q = $"exec dbo.sp_Payroll_DeleteEmployeeSalary {salaryId}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null
                ? "Employee salary deleted successfully."
                : result.ToString();
        }

        public List<EarningTypeModel> GetEarningTypes()
        {
            List<EarningTypeModel> list = new List<EarningTypeModel>();

            string q = "exec dbo.sp_Payroll_GetEarningTypes";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    EarningTypeModel obj = new EarningTypeModel();
                    obj.EarntypeId = int.Parse(r["EarntypeId"].ToString());
                    obj.EarningName = r["EarningName"].ToString();
                    list.Add(obj);
                }
            }

            return list;
        }

        public string AddEarningType(string earningName)
        {
            string q = $"exec dbo.sp_AddEarningType {SqlText(earningName)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null
                ? "Earning type added successfully."
                : result.ToString();
        }

        public string UpdateEarningType(int earningTypeId, string earningName)
        {
            string q = $"exec dbo.sp_UpdateEarningType {earningTypeId}, {SqlText(earningName)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null
                ? "Earning type updated successfully."
                : result.ToString();
        }

        public string DeleteEarningType(int earningTypeId)
        {
            string q = $"exec dbo.sp_DeleteEarningType {earningTypeId}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null
                ? "Earning type deleted successfully."
                : result.ToString();
        }

        public List<DeductionTypeModel> GetDeductionTypes()
        {
            List<DeductionTypeModel> list = new List<DeductionTypeModel>();

            string q = "exec dbo.sp_Payroll_GetDeductionTypes";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    DeductionTypeModel obj = new DeductionTypeModel();
                    obj.DeductionTypeId = int.Parse(r["DeductionTypeId"].ToString());
                    obj.DeductionsName = r["DeductionsName"].ToString();
                    list.Add(obj);
                }
            }

            return list;
        }

        public string AddDeductionType(string deductionName)
        {
            string q = $"exec dbo.sp_AddDeductionType {SqlText(deductionName)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null
                ? "Deduction type added successfully."
                : result.ToString();
        }

        public string UpdateDeductionType(int deductionTypeId, string deductionsName)
        {
            string q = $"exec dbo.sp_Payroll_UpdateDeductionType {deductionTypeId}, {SqlText(deductionsName)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null
                ? "Deduction type updated successfully."
                : result.ToString();
        }

        public string DeleteDeductionType(int deductionTypeId)
        {
            string q = $"exec dbo.sp_DeleteDeductionType {deductionTypeId}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null
                ? "Deduction type deleted successfully."
                : result.ToString();
        }

        public List<EarningRuleModel> GetEarnings()
        {
            List<EarningRuleModel> list = new List<EarningRuleModel>();

            string q = "exec dbo.sp_GetEarnings";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    EarningRuleModel obj = new EarningRuleModel();
                    obj.EarningsId = int.Parse(r["EarningsId"].ToString());
                    obj.EarntypeId = int.Parse(r["EarntypeId"].ToString());
                    obj.EarningName = r["EarningName"].ToString();
                    obj.EarningsPercentage = decimal.Parse(r["EarningsPercentage"].ToString());
                    obj.DepartmentId = int.Parse(r["DepartmentId"].ToString());
                    obj.DepartmentName = r["DepartmentName"].ToString();
                    obj.DesignationId = int.Parse(r["DesignationId"].ToString());
                    obj.DesignationName = r["DesignationName"].ToString();
                    obj.CreatedAt = r["CreatedAt"] == DBNull.Value
                        ? DateTime.MinValue : Convert.ToDateTime(r["CreatedAt"]);
                    list.Add(obj);
                }
            }

            return list;
        }

        public string AddEarning(
            int earnTypeId, decimal percentage, int departmentId, int designationId, string createdBy)
        {
            string earningsPercentageSql = percentage.ToString(CultureInfo.InvariantCulture);
            string q = $"exec dbo.sp_AddEarning {earnTypeId}, {earningsPercentageSql}, {departmentId}, " +
                       $"{designationId}, {SqlText(createdBy)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null
                ? "Earning added successfully."
                : result.ToString();
        }

        public string UpdateEarning(
            int earningsId, int earnTypeId, decimal percentage, int departmentId, int designationId, string modifiedBy)
        {
            string earningsPercentageSql = percentage.ToString(CultureInfo.InvariantCulture);
            string q = $"exec dbo.sp_Payroll_UpdateEarning {earningsId}, {earnTypeId}, {earningsPercentageSql}, " +
                       $"{departmentId}, {designationId}, {SqlText(modifiedBy)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null
                ? "Earning updated successfully."
                : result.ToString();
        }

        public string DeleteEarning(int earningsId)
        {
            string q = $"exec dbo.sp_Payroll_DeleteEarning {earningsId}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null
                ? "Earning deleted successfully."
                : result.ToString();
        }

        public List<DeductionRuleModel> GetDeductions()
        {
            List<DeductionRuleModel> list = new List<DeductionRuleModel>();

            string q = "exec dbo.sp_GetDeductions";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    DeductionRuleModel obj = new DeductionRuleModel();
                    obj.DeductionId = int.Parse(r["DeductionId"].ToString());
                    obj.DeductionTypeId = int.Parse(r["DeductionTypeId"].ToString());
                    obj.DeductionsName = r["DeductionsName"].ToString();
                    obj.DeductionPercentage = decimal.Parse(r["DeductionPercentage"].ToString());
                    obj.DepartmentId = int.Parse(r["DepartmentId"].ToString());
                    obj.DepartmentName = r["DepartmentName"].ToString();
                    obj.DesignationId = int.Parse(r["DesignationId"].ToString());
                    obj.DesignationName = r["DesignationName"].ToString();
                    obj.CreatedAt = r["CreatedAt"] == DBNull.Value
                        ? DateTime.MinValue : Convert.ToDateTime(r["CreatedAt"]);
                    list.Add(obj);
                }
            }

            return list;
        }

        public string AddDeduction(
            int deductionTypeId, decimal percentage, int departmentId, int designationId, string createdBy)
        {
            string deductionPercentageSql = percentage.ToString(CultureInfo.InvariantCulture);
            string q = $"exec dbo.sp_Payroll_AddDeduction {deductionTypeId}, {deductionPercentageSql}, " +
                       $"{departmentId}, {designationId}, {SqlText(createdBy)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null
                ? "Deduction added successfully."
                : result.ToString();
        }

        public string UpdateDeduction(
            int deductionId, int deductionTypeId, decimal percentage, int departmentId, int designationId, string modifiedBy)
        {
            string deductionPercentageSql = percentage.ToString(CultureInfo.InvariantCulture);
            string q = $"exec dbo.sp_Payroll_UpdateDeduction {deductionId}, {deductionTypeId}, " +
                       $"{deductionPercentageSql}, {departmentId}, {designationId}, {SqlText(modifiedBy)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null
                ? "Deduction updated successfully."
                : result.ToString();
        }

        public string DeleteDeduction(int deductionId)
        {
            string q = $"exec dbo.sp_Payroll_DeleteDeduction {deductionId}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null
                ? "Deduction deleted successfully."
                : result.ToString();
        }

        public List<PayslipEarningModel> GetEmployeeEarnings(int salaryId)
        {
            List<PayslipEarningModel> list = new List<PayslipEarningModel>();

            string q = $"exec dbo.sp_Payroll_GetEmployeeEarnings {salaryId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    PayslipEarningModel obj = new PayslipEarningModel();
                    obj.EmployeeEarningId = int.Parse(r["EmployeeEarningId"].ToString());
                    obj.SalaryId = int.Parse(r["SalaryId"].ToString());
                    obj.UserId = int.Parse(r["UserId"].ToString());
                    obj.EarningId = int.Parse(r["EarningId"].ToString());
                    obj.EarningName = r["EarningName"].ToString();
                    obj.EarningsPercentage = decimal.Parse(r["EarningsPercentage"].ToString());
                    obj.Amount = decimal.Parse(r["EarningAmount"].ToString());
                    list.Add(obj);
                }
            }

            return list;
        }

        public List<PayslipDeductionModel> GetEmployeeDeductions(int salaryId)
        {
            List<PayslipDeductionModel> list = new List<PayslipDeductionModel>();

            string q = $"exec dbo.sp_Payroll_GetEmployeeDeductions {salaryId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    PayslipDeductionModel obj = new PayslipDeductionModel();
                    obj.EmployeeDeductionId = int.Parse(r["EmployeeDeductionId"].ToString());
                    obj.SalaryId = int.Parse(r["SalaryId"].ToString());
                    obj.UserId = int.Parse(r["UserId"].ToString());
                    obj.DeductionId = int.Parse(r["DeductionId"].ToString());
                    obj.DeductionsName = r["DeductionsName"].ToString();
                    obj.DeductionPercentage = decimal.Parse(r["DeductionPercentage"].ToString());
                    obj.Amount = decimal.Parse(r["DeductionAmount"].ToString());
                    list.Add(obj);
                }
            }

            return list;
        }

        public string GeneratePayslip(int userId, string month, int year, string payslipPath)
        {
            string q = $"exec dbo.sp_Payroll_GeneratePayslip {userId}, {SqlText(month)}, {year}, " +
                       $"{SqlText(payslipPath)}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null
                ? "Payslip generated successfully."
                : result.ToString();
        }

        public List<PayslipModel> GetTransactionHistory(
            string month, int? year, int? departmentId, int? designationId, string search)
        {
            List<PayslipModel> list = new List<PayslipModel>();

            string monthSql = SqlText(string.IsNullOrWhiteSpace(month) ? null : month);
            string yearSql = year.HasValue && year.Value > 0 ? year.ToString() : "NULL";
            string departmentIdSql = departmentId.HasValue && departmentId.Value > 0 ? departmentId.ToString() : "NULL";
            string designationIdSql = designationId.HasValue && designationId.Value > 0 ? designationId.ToString() : "NULL";
            string searchSql = SqlText(string.IsNullOrWhiteSpace(search) ? null : search);
            string q = $"exec dbo.sp_Payroll_GetTransactionHistory {monthSql}, {yearSql}, NULL, NULL, " +
                       $"{departmentIdSql}, {designationIdSql}, {searchSql}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    PayslipModel obj = new PayslipModel();
                    obj.PayslipId = int.Parse(r["PayslipId"].ToString());
                    obj.UserId = int.Parse(r["UserId"].ToString());
                    obj.EmployeeName = r["EmployeeName"].ToString();
                    obj.DesignationName = r["DesignationName"].ToString();
                    obj.Email = r["Email"].ToString();
                    obj.PhoneNumber = r["PhoneNumber"].ToString();
                    obj.DepartmentName = r["DepartmentName"].ToString();
                    obj.GeneratedOn = Convert.ToDateTime(r["GeneratedDate"]);
                    obj.Month = r["Month"].ToString();
                    obj.Year = int.Parse(r["Year"].ToString());
                    obj.PayslipPath = r["PayslipPath"].ToString();
                    list.Add(obj);
                }
            }

            return list;
        }

        public PayslipModel GetPayslipById(int payslipId)
        {
            PayslipModel obj = null;

            string q = $"exec dbo.sp_Payroll_GetPayslipById {payslipId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    obj = new PayslipModel();
                    obj.PayslipId = int.Parse(r["PayslipId"].ToString());
                    obj.UserId = int.Parse(r["UserId"].ToString());
                    obj.EmployeeName = r["EmployeeName"].ToString();
                    obj.DesignationName = r["DesignationName"].ToString();
                    obj.Email = r["Email"].ToString();
                    obj.PhoneNumber = r["PhoneNumber"].ToString();
                    obj.DepartmentName = r["DepartmentName"].ToString();
                    obj.Month = r["Month"].ToString();
                    obj.Year = int.Parse(r["Year"].ToString());
                    obj.PayslipPath = r["PayslipPath"].ToString();
                    obj.GeneratedOn = Convert.ToDateTime(r["GeneratedOn"]);
                }
            }

            return obj;
        }

        public string DeletePayslip(int payslipId)
        {
            string q = $"exec dbo.sp_Payroll_DeletePayslip {payslipId}";
            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();
            return result == null
                ? "Payslip deleted successfully."
                : result.ToString();
        }
    }
}
