using System;
using System.Linq;
using System.Web.UI.WebControls;
using HRMS_Main.Controllers;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class Empuploadeddoc : FmPage
    {
        protected override string RequiredRole => "Employee";

        private readonly docuploadservice service = new docuploadservice();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindDocuments();
        }

        private void BindDocuments()
        {
            rptDocuments.DataSource = service.GetDocuments(SignedInProfile.Id);
            rptDocuments.DataBind();
        }

        protected void rptDocuments_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out int id)) return;
            int userId = SignedInProfile.Id;
            if (e.CommandName == "DownloadDocument")
            {
                var item = service.GetDocuments(userId).SingleOrDefault(document => document.DocumentId == id);
                SendFmUpload(item?.FilePath, false);
            }
            else if (e.CommandName == "DeleteDocument")
            {
                DeleteFmUpload(service.DeleteEmpDocument(id, userId));
                BindDocuments();
            }
        }
    }
}
