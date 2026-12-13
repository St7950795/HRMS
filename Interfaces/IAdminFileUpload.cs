using HRMS_Main.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Main.Interface
{
    internal interface IAdminFileUpload
    {
        List<HRMS_Main.Model.AdminFileUpload> GetUsers();

        string SaveDocument(HRMS_Main.Model.AdminFileUpload a);


        List<HRMS_Main.Model.AdminFileUpload> FetchDocuments();

        string DeleteDocument(int id);

        string SaveDocument(Empdocument doc);

        string DeleteEmpDocument(int id, int userId);


    }

}
