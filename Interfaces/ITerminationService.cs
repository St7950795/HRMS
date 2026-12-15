using HRMS_Main.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Main.Interface
{
    public interface ITerminationService
    {
        List<Termination> GetAllTerminations();
        Termination GetTerminationById(int id);
        void AddTermination(Termination termination);
        void UpdateTermination(Termination termination);
        void DeleteTermination(int id);

        DataTable GetEmployees();
        string GetEmployeeEmail(int userId);

        void SendTerminationEmail(string employeeEmail, string employeeName,
            string terminationType, DateTime noticeDate, DateTime resignDate, string reason);
    }
}
