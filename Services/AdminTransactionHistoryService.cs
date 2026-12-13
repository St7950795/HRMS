using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS_Main.IService;
using HRMS_Main.Model;

namespace HRMS_Main.Service
{
    public class AdminTransactionHistoryService : IAdminTransactionHistoryService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        private string[] _departmentsCache;
        private string[] _designationsCache;

        private void LoadFiltersFromSp()
        {
            List<string> depts = new List<string>();
            List<string> desigs = new List<string>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_GetTransactionFilters", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        depts.Add(dr["DepartmentName"].ToString().Trim());
                    }

                    if (dr.NextResult())
                    {
                        while (dr.Read())
                        {
                            desigs.Add(dr["DesignationName"].ToString().Trim());
                        }
                    }
                }
            }

            _departmentsCache = depts.ToArray();
            _designationsCache = desigs.ToArray();
        }

        public List<string> GetDistinctDepartments()
        {
            if (_departmentsCache == null) LoadFiltersFromSp();
            return new List<string>(_departmentsCache);
        }

        public List<string> GetDistinctDesignations()
        {
            if (_designationsCache == null) LoadFiltersFromSp();
            return new List<string>(_designationsCache);
        }

        public List<PayslipTransactionItemModel> GetPayslipTransactions(
            string month,
            int? year,
            string department,
            string designation)
        {
            List<PayslipTransactionItemModel> list = new List<PayslipTransactionItemModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_GetTransactionHistory", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Month", string.IsNullOrWhiteSpace(month) ? (object)DBNull.Value : month.Trim());
                cmd.Parameters.AddWithValue("@Year", year.HasValue ? (object)year.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Department", string.IsNullOrWhiteSpace(department) ? (object)DBNull.Value : department.Trim());
                cmd.Parameters.AddWithValue("@Designation", string.IsNullOrWhiteSpace(designation) ? (object)DBNull.Value : designation.Trim());

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string m = dr["Month"].ToString();
                        int y = Convert.ToInt32(dr["Year"]);

                        list.Add(new PayslipTransactionItemModel
                        {
                            PayslipId = Convert.ToInt32(dr["PayslipId"]),
                            UserId = Convert.ToInt32(dr["UserId"]),
                            EmployeeName = dr["EmployeeName"].ToString(),
                            DesignationName = dr["DesignationName"].ToString(),
                            ProfilePicture = dr["ProfilePicture"].ToString(),
                            Email = dr["Email"].ToString(),
                            PhoneNumber = dr["PhoneNumber"].ToString(),
                            DepartmentName = dr["DepartmentName"].ToString(),
                            GeneratedDate = Convert.ToDateTime(dr["GeneratedDate"]),
                            Month = m,
                            Year = y,
                            MonthYearDisplay = m + " / " + y,
                            TotalSalary = Convert.ToDecimal(dr["TotalSalary"]),
                            NetSalary = Convert.ToDecimal(dr["NetSalary"]),
                            PayslipPath = dr["PayslipPath"].ToString()
                        });
                    }
                }
            }

            return list;
        }

        public string DeletePayslipTransaction(int payslipId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Payroll_DeleteTransaction", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PayslipId", payslipId);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return dr["Message"].ToString();
                    }
                }
            }

            return "Payslip deleted successfully.";
        }
    }
}