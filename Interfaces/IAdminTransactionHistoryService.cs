using System.Collections.Generic;
using HRMS_Main.Model;

namespace HRMS_Main.IService
{
    public interface IAdminTransactionHistoryService
    {
        List<PayslipTransactionItemModel> GetPayslipTransactions(string month, int? year, string department, string designation);
        List<string> GetDistinctDepartments();
        List<string> GetDistinctDesignations();
        string DeletePayslipTransaction(int payslipId);
    }
}