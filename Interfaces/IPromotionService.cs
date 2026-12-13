using HRMS_Main.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Main.Interface
{
    public interface IPromotionService
    {
        List<Promotion> GetAllPromotions();
        Promotion GetPromotionById(int id);
        void AddPromotion(Promotion promotion);
        void UpdatePromotion(Promotion promotion);
        void DeletePromotion(int id);

        DataTable GetEmployees();
        DataTable GetDesignations();
        string GetEmployeeEmail(int userId);
        void SendPromotionEmail(string employeeEmail, string employeeName, string designation, DateTime promotionDate);

    }
}
