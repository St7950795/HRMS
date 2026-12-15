using System.Collections.Generic;
using System.Data;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IAdminGeneratePayslipService
    {
        List<PayslipEmployeeOptionModel> GetEmployeesForPayslip();
        DataTable GetGeneratedPayslips(int? userId, string month, int year);
        string GeneratePayslips(int? userId, string month, int year);
    }
}