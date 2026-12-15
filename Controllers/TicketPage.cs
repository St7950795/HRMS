using System;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using HRMS_Main.Service;

namespace HRMS_Main.Controllers
{
    public abstract class TicketPage : FmPage
    {
        private ITicketService tickets;
        //protected ITicketService Tickets => tickets ?? (tickets = new TicketService(SignedInProfile.Id));
        protected ITicketService Tickets => tickets ?? (tickets = new TicketService());

        protected int TicketId
        {
            get
            {
                if (int.TryParse(Request.QueryString["id"], out int id) && id > 0) return id;
                throw new HttpException(404, "Ticket unavailable.");
            }
        }

        protected Ticket LoadAuthorizedTicket()
        {
            var ticket = Tickets.GetTicketById(TicketId);
            if (ticket.TicketId == 0) throw new HttpException(404, "Ticket unavailable.");
            if (int.TryParse(Request.QueryString["attachment"], out int attachmentId))
            {
                var attachment = Tickets.GetAttachments(ticket.TicketId)
                    .SingleOrDefault(item => item.AttachmentId == attachmentId);
                SendFmUpload(attachment?.FilePath, false);
            }
            return ticket;
        }

        protected string TicketAttachmentUrl(object id) =>
            Request.Path + "?id=" + TicketId + "&attachment=" + Convert.ToInt32(id);

        protected bool SaveTicketAction(FileUpload upload, Action<TicketAttachment> action)
        {
            try
            {
                if (upload?.HasFile != true)
                {
                    action(null);
                    return true;
                }

                string fileName = Path.GetFileName(upload.FileName);
                string extension = Path.GetExtension(fileName).ToLowerInvariant();
                if (fileName.Length > 255 || upload.PostedFile.ContentLength > MaxFmUploadBytes ||
                    !new[] { ".jpg", ".jpeg", ".png", ".pdf", ".doc", ".docx", ".xls", ".xlsx" }.Contains(extension))
                {
                    ShowFmMessage("Choose a supported image, PDF, Word or Excel file up to 3 MB.");
                    return false;
                }

                SaveFmUpload(upload.PostedFile, key => action(new TicketAttachment { FileName = fileName, FilePath = key }));
                return true;
            }
            catch (SqlException ex) when (ex.Number == 51001 || ex.Number == 51002)
            {
                ShowFmMessage("This ticket action is no longer available. Refresh the page to continue.");
                return false;
            }
        }
    }
}
