using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS_Main.Model
{
    public class Empdocument
    {
        public int DocumentId { get; set; }
        public int UserId { get; set; }

        public string DocumentName { get; set; }

        public string FilePath { get; set; }
    }

}