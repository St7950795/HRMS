using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using HRMS_Main.Services;

namespace HRMS_Main.Service
{
    public class TicketService : ITicketService
    {
        private readonly int actorId;

        public TicketService(int actorId)
        {
            this.actorId = actorId;
        }

        public List<Ticket> GetTickets(string mode) =>
            Read("GetTickets", ReadTicket, Param("Mode", mode));

        public Ticket GetTicketById(int ticketId) =>
            Read("GetTicketById", ReadTicket, Param("TicketId", ticketId)).SingleOrDefault() ?? new Ticket();

        public int InsertTicket(Ticket ticket, TicketAttachment attachment = null)
        {
            var result = Run("InsertTicket", attachment, null, Param("Subject", ticket.Subject),
                Param("Description", ticket.Description), Param("Priority", ticket.Priority), Param("RaisedBy", ticket.RaisedBy));
            return Convert.ToInt32(result);
        }

        public List<TicketEmployee> GetEmployees() => Read("GetTicketEmployees", ReadEmployee);

        public List<TicketEmployee> GetAssignableEmployees(int ticketId) =>
            Read("GetAssignableEmployees", ReadEmployee, Param("TicketId", ticketId));

        public void AssignTicket(int ticketId, int assignedTo, string comment) =>
            Run("AssignTicket", null, ticketId, Param("TicketId", ticketId), Param("AssignedTo", assignedTo), Param("Comment", comment));

        public void StartWork(int ticketId) => Run("StartTicketWork", null, ticketId, Param("TicketId", ticketId));

        public void ResolveTicket(int ticketId, string solution, string notes, TicketAttachment attachment = null) =>
            Run("ResolveTicket", attachment, ticketId, Param("TicketId", ticketId), Param("Solution", solution), Param("Notes", notes));

        public TicketResolution GetResolution(int ticketId) => Read("GetTicketResolution", row => new TicketResolution
        {
            Solution = Text(row, "Solution"),
            ResolutionNotes = Text(row, "ResolutionNotes"),
            ResolvedDate = DateText(row, "ResolvedDate"),
            ResolvedByName = Text(row, "ResolvedByName")
        }, Param("TicketId", ticketId)).SingleOrDefault() ?? new TicketResolution();

        public void CloseTicket(int ticketId) => Run("CloseTicket", null, ticketId, Param("TicketId", ticketId));

        public void ReopenTicket(int ticketId, string remarks) =>
            Run("ReopenTicket", null, ticketId, Param("TicketId", ticketId), Param("Remarks", remarks));

        public void AddReply(int ticketId, string message) =>
            Run("AddTicketReply", null, ticketId, Param("TicketId", ticketId), Param("Message", message));

        public List<TicketReply> GetReplies(int ticketId) => Read("GetTicketReplies", row => new TicketReply
        {
            ReplyId = (int)row["ReplyId"],
            ReplyMessage = Text(row, "ReplyMessage"),
            RepliedBy = Text(row, "RepliedBy"),
            RepliedAt = DateText(row, "RepliedAt")
        }, Param("TicketId", ticketId));

        public List<TicketAttachment> GetAttachments(int ticketId) => Read("GetTicketAttachments", row => new TicketAttachment
        {
            AttachmentId = (int)row["AttachmentId"],
            FileName = Text(row, "FileName"),
            FilePath = Text(row, "FilePath"),
            UploadedDate = DateText(row, "UploadedDate")
        }, Param("TicketId", ticketId));

        public List<TicketHistory> GetHistory(int ticketId) => Read("GetTicketHistory", row => new TicketHistory
        {
            OldStatus = Text(row, "OldStatus"),
            NewStatus = Text(row, "NewStatus"),
            ChangedDate = DateText(row, "ChangedDate"),
            ChangedByName = Text(row, "ChangedByName"),
            Remarks = Text(row, "Remarks")
        }, Param("TicketId", ticketId));

        private List<T> Read<T>(string name, Func<SqlDataReader, T> map, params SqlParameter[] parameters)
        {
            using (var connection = Database.Open())
            using (var command = CreateCommand(name, connection, null, parameters))
            using (var reader = command.ExecuteReader())
            {
                var items = new List<T>();
                while (reader.Read()) items.Add(map(reader));
                return items;
            }
        }

        private object Run(string name, TicketAttachment attachment, int? ticketId, params SqlParameter[] parameters)
        {
            using (var connection = Database.Open())
            using (var transaction = connection.BeginTransaction())
            {
                object result;
                using (var command = CreateCommand(name, connection, transaction, parameters))
                    result = command.ExecuteScalar();
                if (attachment != null)
                {
                    using (var command = CreateCommand("InsertTicketAttachment", connection, transaction,
                        new[] { Param("TicketId", ticketId ?? Convert.ToInt32(result)), Param("FileName", attachment.FileName),
                            Param("FilePath", attachment.FilePath) }))
                        command.ExecuteNonQuery();
                }
                transaction.Commit();
                return result;
            }
        }

        private SqlCommand CreateCommand(string name, SqlConnection connection, SqlTransaction transaction, SqlParameter[] parameters)
        {
            var command = Database.Procedure("dbo.HrmsFs_" + name, connection, transaction);
            command.Parameters.Add(Param("ActorId", actorId));
            command.Parameters.AddRange(parameters);
            return command;
        }

        private static TicketEmployee ReadEmployee(SqlDataReader row) => new TicketEmployee
        {
            UserId = (int)row["UserId"], EmployeeName = Text(row, "EmployeeName")
        };

        private static Ticket ReadTicket(SqlDataReader row)
        {
            int id = (int)row["TicketId"];
            string number = Text(row, "TicketNo");
            return new Ticket
            {
                TicketId = id, TicketNo = number.Length == 0 ? "TKT-" + (10000 + id) : number,
                TicketTitle = Text(row, "TicketTitle"), EventCategory = Text(row, "EventCategory"),
                Subject = Text(row, "Subject"), Description = Text(row, "TicketDescription"),
                Status = Text(row, "Status"), Priority = Text(row, "Priority"), Visibility = Text(row, "Visibility"),
                RaisedBy = row["RaisedBy"] as int? ?? 0, AssignedTo = row["AssignedTo"] as int? ?? 0,
                RaisedByName = Text(row, "RaisedByName"), AssignedToName = Text(row, "AssignedToName"),
                AssignedByName = Text(row, "AssignedByName"), CommentCount = (int)row["CommentCount"],
                CreatedAt = DateText(row, "CreatedAt"), UpdatedText = DateText(row, "CreatedAt"),
                AssignedDate = DateText(row, "AssignedDate"), StartedDate = DateText(row, "StartedDate"),
                ResolvedDate = DateText(row, "ResolvedDate"), ClosedDate = DateText(row, "ClosedDate")
            };
        }

        private static string Text(SqlDataReader reader, string column) => Convert.ToString(reader[column]);

        private static string DateText(SqlDataReader reader, string column) =>
            reader[column] is DateTime date ? date.ToString("dd MMM yyyy HH:mm") : string.Empty;

        private static SqlParameter Param(string name, object value) =>
            new SqlParameter("@" + name, value ?? DBNull.Value);
    }
}
