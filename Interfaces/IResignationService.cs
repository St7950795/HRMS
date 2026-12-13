using HRMS_Main.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Main.Interface
{
    public interface IResignationService
    {
        List<Resignation> GetAllResignations();
        Resignation GetResignationById(int id);
        void AddResignation(Resignation resignation);
        void UpdateResignation(Resignation resignation);
        void DeleteResignation(int id);

        DataTable GetEmployees();
        int GetDepartmentIdByUser(int userId);
        string GetEmployeeEmail(int userId);

        void SendResignationEmail(string employeeEmail, string employeeName,
            DateTime noticeDate, DateTime resignDate, string reason);
    }
}
