using System;
using System.Collections.Generic;
using HRMS_Main.Services;
using HRMS_Main.Interface;
using HRMS_Main.Model;
using static HRMS_Main.Services.FmData;

namespace HRMS_Main.Service
{
    public class docuploadservice : IAdminFileUpload
    {
        public List<Model.AdminFileUpload> GetUsers() => Read("sp_getusers", row => new Model.AdminFileUpload
        {
            UserId = (int)row["UserId"],
            Email = Convert.ToString(row["Email"])
        });

        public string SaveDocument(Model.AdminFileUpload item) =>
            Convert.ToString(Scalar("sp_saveadmindocument", Value("userid", item.UserId),
                Value("documenttype", item.DocumentType), Value("filepath", item.FilePath)));

        public List<Model.AdminFileUpload> FetchDocuments() =>
            Read("sp_fetchadmindocuments", row => new Model.AdminFileUpload
            {
                DocumentId = (int)row["DocumentId"],
                DocumentType = Convert.ToString(row["DocumentType"]),
                UserId = (int)row["UserId"],
                Email = Convert.ToString(row["Email"]),
                FilePath = Convert.ToString(row["FilePath"])
            });

        public string DeleteDocument(int id) =>
            Convert.ToString(Scalar("sp_deleteadmindocument", Value("documentid", id)));

        public string SaveDocument(Empdocument item) =>
            Convert.ToString(Scalar("sp_SaveEmployeeDocument", Value("UserId", item.UserId),
                Value("DocumentName", item.DocumentName), Value("FilePath", item.FilePath)));

        public void SaveEmployeeDocuments(IEnumerable<Empdocument> items)
        {
            using (var connection = Database.Open())
            using (var transaction = connection.BeginTransaction())
            using (var command = Database.Procedure("dbo.HrmsFm_sp_SaveEmployeeDocument", connection, transaction))
            {
                foreach (var item in items)
                {
                    command.Parameters.Clear();
                    command.Parameters.Add(Value("UserId", item.UserId));
                    command.Parameters.Add(Value("DocumentName", item.DocumentName));
                    command.Parameters.Add(Value("FilePath", item.FilePath));
                    command.ExecuteNonQuery();
                }
                transaction.Commit();
            }
        }

        public string DeleteEmpDocument(int id, int userId) =>
            Convert.ToString(Scalar("sp_DeleteEmployeeDocument", Value("DocumentId", id), Value("UserId", userId)));

        public List<Empdocument> GetDocuments(int userId) =>
            Read("sp_fetchemployeedocuments", row => new Empdocument
            {
                DocumentId = (int)row["DocumentId"],
                DocumentName = Convert.ToString(row["DocumentName"]),
                UserId = (int)row["UserId"],
                FilePath = Convert.ToString(row["FilePath"])
            }, Value("UserId", userId));
    }
}
