using HRMS_Main.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_Main
{
    public partial class AdminFileUpload : System.Web.UI.Page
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



        protected void btnSave_Click(object sender, EventArgs e)
        {
            string folder = Server.MapPath("~/Documents/");

            string fileName = FileUpload1.FileName;

            FileUpload1.SaveAs(folder + fileName);

            HRMS_Main.Model.AdminFileUpload a = new HRMS_Main.Model.AdminFileUpload();

            a.UserId = Convert.ToInt32(DropDownList1.SelectedValue);
            a.DocumentType = DropDownList2.SelectedValue;
            a.FilePath = "~/Documents/" + fileName;

            string msg = service.SaveDocument(a);

            Response.Write(msg);
        }

     
        public void BindUsers()
        {
            var users = service.GetUsers();

            DropDownList1.DataSource = users;

            DropDownList1.DataTextField = "Email";
            DropDownList1.DataValueField = "UserId";

            DropDownList1.DataBind();

        }
    }
}