using HRMS_Main.Service;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_Main
{
    public partial class Empuploadeddoc : System.Web.UI.Page
    {
        docuploadservice service;

        protected void Page_Load(object sender, EventArgs e)
        {
            service = new docuploadservice();

            if (!IsPostBack)
            {
                BindDocuments();
            }
        }

        public void BindDocuments()
        {
            var data = service.GetDocuments();

            rptDocuments.DataSource = data;
            rptDocuments.DataBind();
        }


     
        protected void rptDocuments_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string folder = Server.MapPath("~/EmployeeDocuments/");

            if (e.CommandName == "DeleteDocument")
            {
                int id = int.Parse(e.CommandArgument.ToString());

                service.DeleteEmpDocument(id);

                BindDocuments();

                Response.Write("<script>alert('Document deleted successfully');</script>");
            }
        }
    }
}