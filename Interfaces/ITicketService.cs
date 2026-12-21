using System.Collections.Generic;
using HRMS_Main.Models;

namespace HRMS_Main.Interface
{
    public interface ITicketService
    {
        List<Ticket> GetTickets(string mode, int userId);
        Ticket GetTicketById(int ticketId);
        int InsertTicket(Ticket t);
        string GetNextTicketNo();
        List<TicketEmployee> GetEmployees();

        void AssignTicketByAdmin(int ticketId, int assignedTo, string comment, int actorId);
        void StartWork(int ticketId, int userId);
        void ResolveTicket(int ticketId, int resolvedBy, string solution, string notes);
        TicketResolution GetResolution(int ticketId);
        void CloseTicket(int ticketId, int userId);
        void ReopenTicket(int ticketId, int userId, string remarks);

        List<TicketReply> GetReplies(int ticketId);
        void AddAdminReply(int ticketId, string message);

        void InsertAttachment(int ticketId, string fileName, string filePath, int uploadedBy);
        List<TicketAttachment> GetAttachments(int ticketId);
        List<TicketHistory> GetHistory(int ticketId);

        List<TicketEmployee> GetAssignableEmployees(int ticketId, int actorId);
        void AssignTicketByManager(int ticketId, int assignedTo, string comment, int actorId);
        List<Ticket> GetMyTickets(string mode, int userId);
        void AddReply(int ticketId, int userId, string message);
    }
}