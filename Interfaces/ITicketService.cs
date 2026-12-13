using System.Collections.Generic;
using HRMS_Main.Models;

namespace HRMS_Main.Interface
{
    public interface ITicketService
    {
        List<Ticket> GetTickets(string mode);
        Ticket GetTicketById(int ticketId);
        int InsertTicket(Ticket ticket, TicketAttachment attachment = null);
        List<TicketEmployee> GetEmployees();
        List<TicketEmployee> GetAssignableEmployees(int ticketId);
        void AssignTicket(int ticketId, int assignedTo, string comment);
        void StartWork(int ticketId);
        void ResolveTicket(int ticketId, string solution, string notes, TicketAttachment attachment = null);
        TicketResolution GetResolution(int ticketId);
        void CloseTicket(int ticketId);
        void ReopenTicket(int ticketId, string remarks);
        List<TicketReply> GetReplies(int ticketId);
        void AddReply(int ticketId, string message);
        List<TicketAttachment> GetAttachments(int ticketId);
        List<TicketHistory> GetHistory(int ticketId);
    }
}
