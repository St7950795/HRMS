using System;
using System.Collections.Generic;
using System.Linq;
using HRMS_Main.Controllers;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class EmpFileupload1 : FmPage
    {
        protected override string RequiredRole => "Employee";

        private readonly docuploadservice service = new docuploadservice();

        protected void Page_Load(object sender, EventArgs e) => Form.Enctype = "multipart/form-data";

        protected void btnSave_Click(object sender, EventArgs e)
        {
            var names = Request.Form.GetValues("documentNames");
            var files = Request.Files.GetMultiple("documents");
            if (names == null || names.Length != files.Count || names.Length == 0 ||
                names.Any(name => string.IsNullOrWhiteSpace(name) || name.Trim().Length > 200) ||
                files.Any(file => !IsFmUpload(file, false)) ||
                files.Sum(file => (long)file.ContentLength) > MaxFmUploadBytes)
            {
                ShowFmMessage("Give every document a name and choose PDF or DOCX files totaling up to 3 MB.");
                return;
            }

            var uploads = new List<Model.Empdocument>();
            try
            {
                for (int i = 0; i < files.Count; i++)
                {
                    uploads.Add(new Model.Empdocument
                    {
                        UserId = SignedInProfile.Id, DocumentName = names[i].Trim(), FilePath = StoreFmUpload(files[i])
                    });
                }
                service.SaveEmployeeDocuments(uploads);
            }
            catch
            {
                foreach (var upload in uploads)
                    DeleteFmUpload(upload.FilePath);
                throw;
            }
            Response.Redirect(ResolveUrl("~/Empuploadeddoc.aspx"));
        }
    }
}
