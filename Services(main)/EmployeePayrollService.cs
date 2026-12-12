using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.Model;
using HRMS_Main.IService;

namespace HRMS_Main.Service
{
    public class PayrollService : IPayrollService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        public List<PayrollEmployeeModel> GetEmployees()
        {
            List<PayrollEmployeeModel> list =
                new List<PayrollEmployeeModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_GetEmployees", con);

                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    PayrollEmployeeModel obj =
                        new PayrollEmployeeModel();

                    obj.UserId = Convert.ToInt32(dr["UserId"]);
                    obj.EmployeeName = dr["EmployeeName"].ToString();
                    obj.Email = dr["Email"].ToString();
                    obj.PhoneNumber = dr["PhoneNumber"].ToString();
                    obj.DepartmentId = dr["DepartmentId"] == DBNull.Value
                        ? 0 : Convert.ToInt32(dr["DepartmentId"]);
                    obj.DepartmentName = dr["DepartmentName"].ToString();
                    obj.DesignationId = dr["DesignationId"] == DBNull.Value
                        ? 0 : Convert.ToInt32(dr["DesignationId"]);
                    obj.DesignationName = dr["DesignationName"].ToString();

                    list.Add(obj);
                }
            }

            return list;
        }

        public SalarySummaryModel AddEmployeeSalary(int userId, decimal totalSalary)
        {
            SalarySummaryModel obj = new SalarySummaryModel();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_AddEmployeeSalary", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@TotalSalary", totalSalary);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    obj.Message = dr["Message"].ToString();

                    if (dr.FieldCount > 1)
                    {
                        obj.SalaryId = dr["SalaryId"] == DBNull.Value
                            ? 0 : Convert.ToInt32(dr["SalaryId"]);
                        obj.TotalSalary = dr["TotalSalary"] == DBNull.Value
                            ? 0 : Convert.ToDecimal(dr["TotalSalary"]);
                        obj.TotalEarnings = dr["TotalEarnings"] == DBNull.Value
                            ? 0 : Convert.ToDecimal(dr["TotalEarnings"]);
                        obj.TotalDeductions = dr["TotalDeductions"] == DBNull.Value
                            ? 0 : Convert.ToDecimal(dr["TotalDeductions"]);
                        obj.NetSalary = dr["NetSalary"] == DBNull.Value
                            ? 0 : Convert.ToDecimal(dr["NetSalary"]);
                    }
                }
            }

            return obj;
        }

        public EmployeeSalaryModel GetEmployeeSalary(int salaryId)
        {
            EmployeeSalaryModel obj = null;

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_GetEmployeeSalary", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@SalaryId", salaryId);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    obj = new EmployeeSalaryModel();
                    obj.SalaryId = Convert.ToInt32(dr["SalaryId"]);
                    obj.UserId = Convert.ToInt32(dr["UserId"]);
                    obj.EmployeeName = dr["EmployeeName"].ToString();
                    obj.TotalSalary = Convert.ToDecimal(dr["TotalSalary"]);
                    obj.NetSalary = Convert.ToDecimal(dr["NetSalary"]);
                    obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);
                    obj.UpdatedDate = dr["UpdatedDate"] == DBNull.Value
                        ? (DateTime?)null : Convert.ToDateTime(dr["UpdatedDate"]);
                }
            }

            return obj;
        }

        public List<EmployeeSalaryModel> GetEmployeeSalaryList(
            DateTime? startDate, DateTime? endDate, string search)
        {
            List<EmployeeSalaryModel> list =
                new List<EmployeeSalaryModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_GetEmployeeSalaryList", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StartDate",
                    (object)startDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EndDate",
                    (object)endDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Search",
                    string.IsNullOrWhiteSpace(search)
                    ? (object)DBNull.Value : search);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    EmployeeSalaryModel obj =
                        new EmployeeSalaryModel();

                    obj.SalaryId = Convert.ToInt32(dr["SalaryId"]);
                    obj.UserId = Convert.ToInt32(dr["UserId"]);
                    obj.EmployeeCode = dr["EmployeeCode"].ToString();
                    obj.EmployeeName = dr["EmployeeName"].ToString();
                    obj.Email = dr["Email"].ToString();
                    obj.PhoneNumber = dr["PhoneNumber"].ToString();
                    obj.DateOfJoining = dr["DateOfJoining"] == DBNull.Value
                        ? (DateTime?)null : Convert.ToDateTime(dr["DateOfJoining"]);
                    obj.TotalSalary = Convert.ToDecimal(dr["TotalSalary"]);
                    obj.NetSalary = Convert.ToDecimal(dr["NetSalary"]);
                    obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);

                    list.Add(obj);
                }
            }

            return list;
        }

        public string DeleteEmployeeSalary(int salaryId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_DeleteEmployeeSalary", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@SalaryId", salaryId);

                con.Open();

                object result = cmd.ExecuteScalar();
                return result == null
                    ? "Employee salary deleted successfully."
                    : result.ToString();
            }
        }

        public List<EarningTypeModel> GetEarningTypes()
        {
            List<EarningTypeModel> list =
                new List<EarningTypeModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_GetEarningTypes", con);

                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    EarningTypeModel obj = new EarningTypeModel();
                    obj.EarntypeId = Convert.ToInt32(dr["EarntypeId"]);
                    obj.EarningName = dr["EarningName"].ToString();
                    list.Add(obj);
                }
            }

            return list;
        }

        public string AddEarningType(string earningName)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_AddEarningType", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EarningName",
                    (object)earningName ?? DBNull.Value);

                con.Open();

                object result = cmd.ExecuteScalar();
                return result == null
                    ? "Earning type added successfully."
                    : result.ToString();
            }
        }

        public string UpdateEarningType(int earningTypeId, string earningName)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_UpdateEarningType", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EarningTypeId", earningTypeId);
                cmd.Parameters.AddWithValue("@EarningName",
                    (object)earningName ?? DBNull.Value);

                con.Open();

                object result = cmd.ExecuteScalar();
                return result == null
                    ? "Earning type updated successfully."
                    : result.ToString();
            }
        }

        public string DeleteEarningType(int earningTypeId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_DeleteEarningType", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EarningTypeId", earningTypeId);

                con.Open();

                object result = cmd.ExecuteScalar();
                return result == null
                    ? "Earning type deleted successfully."
                    : result.ToString();
            }
        }

        public List<DeductionTypeModel> GetDeductionTypes()
        {
            List<DeductionTypeModel> list =
                new List<DeductionTypeModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_GetDeductionTypes", con);

                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    DeductionTypeModel obj = new DeductionTypeModel();
                    obj.DeductionTypeId = Convert.ToInt32(dr["DeductionTypeId"]);
                    obj.DeductionsName = dr["DeductionsName"].ToString();
                    list.Add(obj);
                }
            }

            return list;
        }

        public string AddDeductionType(string deductionName)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_AddDeductionType", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DeductionName",
                    (object)deductionName ?? DBNull.Value);

                con.Open();

                object result = cmd.ExecuteScalar();
                return result == null
                    ? "Deduction type added successfully."
                    : result.ToString();
            }
        }

        public string UpdateDeductionType(int deductionTypeId, string deductionsName)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_UpdateDeductionType", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DeductionTypeId", deductionTypeId);
                cmd.Parameters.AddWithValue("@DeductionsName",
                    (object)deductionsName ?? DBNull.Value);

                con.Open();

                object result = cmd.ExecuteScalar();
                return result == null
                    ? "Deduction type updated successfully."
                    : result.ToString();
            }
        }

        public string DeleteDeductionType(int deductionTypeId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_DeleteDeductionType", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DeductionTypeId", deductionTypeId);

                con.Open();

                object result = cmd.ExecuteScalar();
                return result == null
                    ? "Deduction type deleted successfully."
                    : result.ToString();
            }
        }

        public List<EarningRuleModel> GetEarnings()
        {
            List<EarningRuleModel> list =
                new List<EarningRuleModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_GetEarnings", con);

                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    EarningRuleModel obj = new EarningRuleModel();
                    obj.EarningsId = Convert.ToInt32(dr["EarningsId"]);
                    obj.EarntypeId = Convert.ToInt32(dr["EarntypeId"]);
                    obj.EarningName = dr["EarningName"].ToString();
                    obj.EarningsPercentage = Convert.ToDecimal(dr["EarningsPercentage"]);
                    obj.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                    obj.DepartmentName = dr["DepartmentName"].ToString();
                    obj.DesignationId = Convert.ToInt32(dr["DesignationId"]);
                    obj.DesignationName = dr["DesignationName"].ToString();
                    obj.CreatedAt = dr["CreatedAt"] == DBNull.Value
                        ? DateTime.MinValue : Convert.ToDateTime(dr["CreatedAt"]);
                    list.Add(obj);
                }
            }

            return list;
        }

        public string AddEarning(
            int earnTypeId, decimal percentage, int departmentId, int designationId, string createdBy)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_AddEarning", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EarntypeId", earnTypeId);
                cmd.Parameters.AddWithValue("@EarningsPercentage", percentage);
                cmd.Parameters.AddWithValue("@DepartmentId", departmentId);
                cmd.Parameters.AddWithValue("@DesignationId", designationId);
                cmd.Parameters.AddWithValue("@CreatedBy",
                    (object)createdBy ?? DBNull.Value);

                con.Open();

                object result = cmd.ExecuteScalar();
                return result == null
                    ? "Earning added successfully."
                    : result.ToString();
            }
        }

        public string UpdateEarning(
            int earningsId, int earnTypeId, decimal percentage, int departmentId, int designationId, string modifiedBy)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_UpdateEarning", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EarningsId", earningsId);
                cmd.Parameters.AddWithValue("@EarntypeId", earnTypeId);
                cmd.Parameters.AddWithValue("@EarningsPercentage", percentage);
                cmd.Parameters.AddWithValue("@DepartmentId", departmentId);
                cmd.Parameters.AddWithValue("@DesignationId", designationId);
                cmd.Parameters.AddWithValue("@ModifiedBy",
                    (object)modifiedBy ?? DBNull.Value);

                con.Open();

                object result = cmd.ExecuteScalar();
                return result == null
                    ? "Earning updated successfully."
                    : result.ToString();
            }
        }

        public string DeleteEarning(int earningsId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_DeleteEarning", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EarningsId", earningsId);

                con.Open();

                object result = cmd.ExecuteScalar();
                return result == null
                    ? "Earning deleted successfully."
                    : result.ToString();
            }
        }

        public List<DeductionRuleModel> GetDeductions()
        {
            List<DeductionRuleModel> list =
                new List<DeductionRuleModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_GetDeductions", con);

                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    DeductionRuleModel obj = new DeductionRuleModel();
                    obj.DeductionId = Convert.ToInt32(dr["DeductionId"]);
                    obj.DeductionTypeId = Convert.ToInt32(dr["DeductionTypeId"]);
                    obj.DeductionsName = dr["DeductionsName"].ToString();
                    obj.DeductionPercentage = Convert.ToDecimal(dr["DeductionPercentage"]);
                    obj.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                    obj.DepartmentName = dr["DepartmentName"].ToString();
                    obj.DesignationId = Convert.ToInt32(dr["DesignationId"]);
                    obj.DesignationName = dr["DesignationName"].ToString();
                    obj.CreatedAt = dr["CreatedAt"] == DBNull.Value
                        ? DateTime.MinValue : Convert.ToDateTime(dr["CreatedAt"]);
                    list.Add(obj);
                }
            }

            return list;
        }

        public string AddDeduction(
            int deductionTypeId, decimal percentage, int departmentId, int designationId, string createdBy)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_AddDeduction", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DeductionTypeId", deductionTypeId);
                cmd.Parameters.AddWithValue("@DeductionPercentage", percentage);
                cmd.Parameters.AddWithValue("@DepartmentId", departmentId);
                cmd.Parameters.AddWithValue("@DesignationId", designationId);
                cmd.Parameters.AddWithValue("@CreatedBy",
                    (object)createdBy ?? DBNull.Value);

                con.Open();

                object result = cmd.ExecuteScalar();
                return result == null
                    ? "Deduction added successfully."
                    : result.ToString();
            }
        }

        public string UpdateDeduction(
            int deductionId, int deductionTypeId, decimal percentage, int departmentId, int designationId, string modifiedBy)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_UpdateDeduction", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DeductionId", deductionId);
                cmd.Parameters.AddWithValue("@DeductionTypeId", deductionTypeId);
                cmd.Parameters.AddWithValue("@DeductionPercentage", percentage);
                cmd.Parameters.AddWithValue("@DepartmentId", departmentId);
                cmd.Parameters.AddWithValue("@DesignationId", designationId);
                cmd.Parameters.AddWithValue("@ModifiedBy",
                    (object)modifiedBy ?? DBNull.Value);

                con.Open();

                object result = cmd.ExecuteScalar();
                return result == null
                    ? "Deduction updated successfully."
                    : result.ToString();
            }
        }

        public string DeleteDeduction(int deductionId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_DeleteDeduction", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DeductionId", deductionId);

                con.Open();

                object result = cmd.ExecuteScalar();
                return result == null
                    ? "Deduction deleted successfully."
                    : result.ToString();
            }
        }

        public List<PayslipEarningModel> GetEmployeeEarnings(int salaryId)
        {
            List<PayslipEarningModel> list =
                new List<PayslipEarningModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_GetEmployeeEarnings", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@SalaryId", salaryId);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    PayslipEarningModel obj = new PayslipEarningModel();
                    obj.EmployeeEarningId = Convert.ToInt32(dr["EmployeeEarningId"]);
                    obj.SalaryId = Convert.ToInt32(dr["SalaryId"]);
                    obj.UserId = Convert.ToInt32(dr["UserId"]);
                    obj.EarningId = Convert.ToInt32(dr["EarningId"]);
                    obj.EarningName = dr["EarningName"].ToString();
                    obj.EarningsPercentage = Convert.ToDecimal(dr["EarningsPercentage"]);
                    obj.Amount = Convert.ToDecimal(dr["EarningAmount"]);
                    list.Add(obj);
                }
            }

            return list;
        }

        public List<PayslipDeductionModel> GetEmployeeDeductions(int salaryId)
        {
            List<PayslipDeductionModel> list =
                new List<PayslipDeductionModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_GetEmployeeDeductions", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@SalaryId", salaryId);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    PayslipDeductionModel obj = new PayslipDeductionModel();
                    obj.EmployeeDeductionId = Convert.ToInt32(dr["EmployeeDeductionId"]);
                    obj.SalaryId = Convert.ToInt32(dr["SalaryId"]);
                    obj.UserId = Convert.ToInt32(dr["UserId"]);
                    obj.DeductionId = Convert.ToInt32(dr["DeductionId"]);
                    obj.DeductionsName = dr["DeductionsName"].ToString();
                    obj.DeductionPercentage = Convert.ToDecimal(dr["DeductionPercentage"]);
                    obj.Amount = Convert.ToDecimal(dr["DeductionAmount"]);
                    list.Add(obj);
                }
            }

            return list;
        }

        public string GeneratePayslip(int userId, string month, int year, string payslipPath)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_GeneratePayslip", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Month",
                    (object)month ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@PayslipPath",
                    (object)payslipPath ?? DBNull.Value);

                con.Open();

                object result = cmd.ExecuteScalar();
                return result == null
                    ? "Payslip generated successfully."
                    : result.ToString();
            }
        }

        public List<PayslipModel> GetTransactionHistory(
            string month, int? year, int? departmentId, int? designationId, string search)
        {
            List<PayslipModel> list =
                new List<PayslipModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_GetTransactionHistory", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Month",
                    string.IsNullOrWhiteSpace(month) ? (object)DBNull.Value : month);
                cmd.Parameters.AddWithValue("@Year",
                    year.HasValue && year.Value > 0 ? (object)year.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@DepartmentId",
                    departmentId.HasValue && departmentId.Value > 0 ? (object)departmentId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@DesignationId",
                    designationId.HasValue && designationId.Value > 0 ? (object)designationId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Search",
                    string.IsNullOrWhiteSpace(search) ? (object)DBNull.Value : search);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    PayslipModel obj = new PayslipModel();
                    obj.PayslipId = Convert.ToInt32(dr["PayslipId"]);
                    obj.UserId = Convert.ToInt32(dr["UserId"]);
                    obj.EmployeeName = dr["EmployeeName"].ToString();
                    obj.DesignationName = dr["DesignationName"].ToString();
                    obj.Email = dr["Email"].ToString();
                    obj.PhoneNumber = dr["PhoneNumber"].ToString();
                    obj.DepartmentName = dr["DepartmentName"].ToString();
                    obj.GeneratedOn = Convert.ToDateTime(dr["GeneratedOn"]);
                    obj.Month = dr["Month"].ToString();
                    obj.Year = Convert.ToInt32(dr["Year"]);
                    obj.PayslipPath = dr["PayslipPath"].ToString();
                    list.Add(obj);
                }
            }

            return list;
        }

        public PayslipModel GetPayslipById(int payslipId)
        {
            PayslipModel obj = null;

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_GetPayslipById", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PayslipId", payslipId);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    obj = new PayslipModel();
                    obj.PayslipId = Convert.ToInt32(dr["PayslipId"]);
                    obj.UserId = Convert.ToInt32(dr["UserId"]);
                    obj.EmployeeName = dr["EmployeeName"].ToString();
                    obj.DesignationName = dr["DesignationName"].ToString();
                    obj.Email = dr["Email"].ToString();
                    obj.PhoneNumber = dr["PhoneNumber"].ToString();
                    obj.DepartmentName = dr["DepartmentName"].ToString();
                    obj.Month = dr["Month"].ToString();
                    obj.Year = Convert.ToInt32(dr["Year"]);
                    obj.PayslipPath = dr["PayslipPath"].ToString();
                    obj.GeneratedOn = Convert.ToDateTime(dr["GeneratedOn"]);
                }
            }

            return obj;
        }

        public string DeletePayslip(int payslipId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_Payroll_DeletePayslip", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PayslipId", payslipId);

                con.Open();

                object result = cmd.ExecuteScalar();
                return result == null
                    ? "Payslip deleted successfully."
                    : result.ToString();
            }
        }
    }
}