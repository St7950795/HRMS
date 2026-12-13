using System;
using HRMS_Main.Controllers;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class AdminFileUpload : FmPage
    {
        protected override string RequiredRole => "Admin";

        private readonly docuploadservice service = new docuploadservice();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                BindFmChoices(DropDownList1, service.GetUsers(), "Email", "UserId");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            var file = FileUpload1.PostedFile;
            if (!int.TryParse(DropDownList1.SelectedValue, out int userId) ||
                string.IsNullOrWhiteSpace(DropDownList2.SelectedValue) || !IsFmUpload(file, false))
            {
                ShowFmMessage("Choose a user, document type, and a PDF or DOCX file up to 3 MB.");
                return;
            }
            SaveFmUpload(file, key => service.SaveDocument(new Model.AdminFileUpload
            {
                UserId = userId, DocumentType = DropDownList2.SelectedValue, FilePath = key
            }));
            ShowFmMessage("Document uploaded.");
        }
    }
}
