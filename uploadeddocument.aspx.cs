using System;
using System.Linq;
using System.Web.UI.WebControls;
using HRMS_Main.Controllers;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class uploadeddocument : FmPage
    {
        protected override string RequiredRole => "Admin";

        private readonly docuploadservice service = new docuploadservice();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindDocuments();
        }

        private void BindDocuments()
        {
            rptDocuments.DataSource = service.FetchDocuments();
            rptDocuments.DataBind();
        }

        protected void rptDocuments_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out int id)) return;
            if (e.CommandName == "DownloadDocument" || e.CommandName == "ViewDocument")
            {
                var item = service.FetchDocuments().SingleOrDefault(document => document.DocumentId == id);
                SendFmUpload(item?.FilePath, false, e.CommandName == "ViewDocument");
            }
            else if (e.CommandName == "DeleteDocument")
            {
                DeleteFmUpload(service.DeleteDocument(id));
                BindDocuments();
            }
        }
    }
}
