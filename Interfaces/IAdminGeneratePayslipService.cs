using System.Collections.Generic;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IAdminGeneratePayslipService
    {
        List<PayslipEmployeeOptionModel> GetEmployeesForPayslip();
        string GeneratePayslips(int? userId, string month, int year);
    }
}