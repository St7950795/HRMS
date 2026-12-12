using HRMS_Main.Model;
using HRMS_Main.Service;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_Main
{
    public partial class EmpFileupload1 : System.Web.UI.Page
    {
        docuploadservice service;
        protected void Page_Load(object sender, EventArgs e)
        {
            service = new docuploadservice();
            if (!IsPostBack)
            {
                BindUsers();
            }
        }


        public void BindUsers()
        {
            var users = service.GetUsers();

            DropDownList1.DataSource = users;

            DropDownList1.DataTextField = "Email";
            DropDownList1.DataValueField = "UserId";

            DropDownList1.DataBind();

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string folder = Server.MapPath("~/EmployeeDocuments/");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string[] names = Request.Form.GetValues("documentNames");

            // Get only files having name="documents"
            IList<HttpPostedFile> files = Request.Files.GetMultiple("documents");

            if (names == null || files.Count == 0)
            {
                Response.Write("Please enter document name and select a file.");
                return;
            }

            for (int i = 0; i < names.Length && i < files.Count; i++)
            {
                HttpPostedFile file = files[i];

                if (file != null && file.ContentLength > 0)
                {
                    string documentName = names[i];

                    string fileName = Path.GetFileName(file.FileName);

                    file.SaveAs(folder + fileName);

                    HRMS_Main.Model.Empdocument a =
                        new HRMS_Main.Model.Empdocument();

                    a.UserId = Convert.ToInt32(DropDownList1.SelectedValue);
                    a.DocumentName = documentName;
                    a.FilePath = "~/EmployeeDocuments/" + fileName;

                    string msg = service.SaveDocument(a);

                    Response.Write(msg + "<br/>");
                }
            }
        }

    }
}