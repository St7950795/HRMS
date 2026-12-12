using HRMS_Main.Service;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_Main
{
    public partial class uploadeddocument : System.Web.UI.Page
    {
        docuploadservice service;
        protected void Page_Load(object sender, EventArgs e)
        {
            service = new docuploadservice();
            if(!IsPostBack)
            {
                binddocuments();

            }
        }


        public void binddocuments()
        {
            var documents = service.FetchDocuments();

            rptDocuments.DataSource = documents;
            rptDocuments.DataBind();
        }


        protected void rptDocuments_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ViewDocument")
            {
                string filePath = e.CommandArgument.ToString();
                string fileName = Path.GetFileName(filePath);
                string path = Server.MapPath("~/Documents/" + fileName);

                if (File.Exists(path))
                {
                    Response.Clear();
                    Response.ContentType = MimeMapping.GetMimeMapping(fileName);
                    Response.AddHeader("Content-Disposition", "inline; filename=\"" + fileName + "\"");
                    Response.TransmitFile(path);
                    Response.Flush();
                    Context.ApplicationInstance.CompleteRequest();
                }
            }
            else if (e.CommandName == "DownloadDocument")
            {
                string filePath = e.CommandArgument.ToString();
                string fileName = Path.GetFileName(filePath);

                string path = Server.MapPath("~/Documents/" + fileName);

                if (File.Exists(path))
                {
                    Response.ContentType = "application/octet-stream";
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
                    Response.TransmitFile(path);
                    Response.Flush();
                    Context.ApplicationInstance.CompleteRequest();
                }
            }

            else if (e.CommandName == "DeleteDocument")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                var documents = service.FetchDocuments();

                foreach (var doc in documents)
                {
                    if (doc.DocumentId == id)
                    {
                        string path = Server.MapPath("~/Documents/" + Path.GetFileName(doc.FilePath));

                        service.DeleteDocument(id);

                        if (File.Exists(path))
                        {
                            File.Delete(path);
                        }

                        break;
                    }
                }

                binddocuments();
            }
        }


    }
}