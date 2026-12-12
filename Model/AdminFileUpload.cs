using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS_Main.Model
{
    public class AdminFileUpload
    {

        public int DocumentId { get; set; }

        public int UserId { get; set; }

        public string Email { get; set; }

        public string DocumentType { get; set; }

        public string FilePath { get; set; }

        public string UploadDate { get; set; }
    }
}