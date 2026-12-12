using HRMS_Main.Interface;
using HRMS_Main.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace HRMS_Main.Service
{
    public class docuploadservice : IAdminFileUpload
    {


        SqlConnection conn;

        public docuploadservice()
        {
            string cnf = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(cnf);
            conn.Open();
        }





        public List<HRMS_Main.Model.AdminFileUpload> GetUsers()
        {
            List<HRMS_Main.Model.AdminFileUpload> list = new List<HRMS_Main.Model.AdminFileUpload>();

            string q = "execute sp_getusers";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                var u = new HRMS_Main.Model.AdminFileUpload()
                {
                    UserId = int.Parse(rdr["UserId"].ToString()),
                    Email = rdr["Email"].ToString()
                };

                list.Add(u);
            }


            return list;
        }

        public string SaveDocument(HRMS_Main.Model.AdminFileUpload a)
        {
            string q = $"execute sp_saveadmindocument '{a.UserId}','{a.DocumentType}','{a.FilePath}'";
            SqlCommand cmd = new SqlCommand(q, conn);
            string msg = cmd.ExecuteScalar().ToString();
            return msg;
        }



        public List<HRMS_Main.Model.AdminFileUpload> FetchDocuments()
        {
            List<HRMS_Main.Model.AdminFileUpload> list = new List<HRMS_Main.Model.AdminFileUpload>();
            string q = "execute  sp_fetchadmindocuments";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                int id = int.Parse(rdr["DocumentId"].ToString());
                string docname = rdr["DocumentType"].ToString();
                int uid = int.Parse(rdr["UserId"].ToString());
                string email = rdr["Email"].ToString();
                string filepath = rdr["FilePath"].ToString();


                var d = new HRMS_Main.Model.AdminFileUpload()
                {
                    DocumentId = id,
                    DocumentType = docname,
                    UserId = uid,
                    Email = email,
                    FilePath = filepath

                };

                list.Add(d);

            }
            return list;
        }


        public void DeleteDocument(int id)
        {
            string q = "execute sp_deleteadmindocument '" + id + "'";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.ExecuteNonQuery();
        }

        public string SaveDocument(Empdocument doc)
        {
            string q = $"execute sp_SaveEmployeeDocument '{doc.UserId}','{doc.DocumentName}','{doc.FilePath}'";

            SqlCommand cmd = new SqlCommand(q, conn);

            string msg = cmd.ExecuteScalar().ToString();

            return msg;

        }


        public void DeleteEmpDocument(int id)
        {
            string q = "execute sp_DeleteEmployeeDocument '" + id + "'";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.ExecuteNonQuery();
        }

        public List<HRMS_Main.Model.Empdocument> GetDocuments()
        {
            List<HRMS_Main.Model.Empdocument> list =
                new List<HRMS_Main.Model.Empdocument>();

            string q = "execute sp_fetchemployeedocuments";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                int id = int.Parse(rdr["DocumentId"].ToString());
                string docname = rdr["DocumentName"].ToString();
                int uid = int.Parse(rdr["UserId"].ToString());
                string filepath = rdr["FilePath"].ToString();

                var d = new HRMS_Main.Model.Empdocument()
                {
                    DocumentId = id,
                    DocumentName = docname,
                    UserId = uid,
                    FilePath = filepath
                };

                list.Add(d);
            }

            return list;
        }


    }
}