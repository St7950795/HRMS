using System;
using System.Collections.Generic;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class ManagerTicketDetails : HRMS_Main.Controllers.TicketPage
    {
        protected override string RequiredRole => "Manager";
        private Ticket currentTicket;

        protected void Page_Load(object sender, EventArgs e)
        {
            currentTicket = LoadAuthorizedTicket();
            if (IsPostBack) return;
            LoadEmployees();
            LoadTicket();
            if (Session["TicketMessage"] is string message)
            {
                Session.Remove("TicketMessage");
                ShowFmMessage(message);
            }
        }

        private void LoadEmployees()
        {
            int ticketId = TicketId;
            ddlAssignTo.DataSource = Tickets.GetAssignableEmployees(ticketId);
            ddlAssignTo.DataTextField = "EmployeeName";
            ddlAssignTo.DataValueField = "UserId";
            ddlAssignTo.DataBind();
        }

        private void LoadTicket()
        {
            int ticketId = TicketId;
            Ticket t = currentTicket;


            lblSubject.Text = Server.HtmlEncode(t.Subject);
            lblPriority.Text = Server.HtmlEncode("• " + t.Priority);
            lblPriority.CssClass = "tk-priority tk-" + t.Priority;
            lblTicketNo.Text = Server.HtmlEncode(t.TicketNo);
            lblRaisedBy.Text = Server.HtmlEncode(t.RaisedByName);
            lblStatus.Text = Server.HtmlEncode(t.Status);
            lblAssignedTo.Text = Server.HtmlEncode(t.AssignedToName);
            lblAssignedBy.Text = Server.HtmlEncode(t.AssignedByName);
            lblUpdated.Text = t.UpdatedText;
            lblCommentCount.Text = t.CommentCount.ToString();
            lblDescription.Text = Server.HtmlEncode(t.Description);

            lblCreated.Text = ShowDate(t.CreatedAt);
            lblAssignedDate.Text = ShowDate(t.AssignedDate);
            lblStartedDate.Text = ShowDate(t.StartedDate);
            lblResolvedDate.Text = ShowDate(t.ResolvedDate);
            lblClosedDate.Text = ShowDate(t.ClosedDate);

           
            pnlAssign.Visible = (t.Status == "Open");
            pnlContinue.Visible = (t.Status == "Reopened");

            pnlInfo.Visible = (t.Status != "Open" && t.Status != "Reopened");
            if (pnlInfo.Visible)
            {
                lblInfo.Text = "Status: " + t.Status + ". The assigned employee and the sender continue from here.";
            }

            
            TicketResolution r = Tickets.GetResolution(ticketId);
            if (r.Solution != null)
            {
                pnlSolution.Visible = true;
                lblSolution.Text = Server.HtmlEncode(r.Solution);
                lblNotes.Text = Server.HtmlEncode(ShowDate(r.ResolutionNotes));
                lblResolvedBy.Text = Server.HtmlEncode(r.ResolvedByName);
                lblResolvedOn.Text = Server.HtmlEncode(r.ResolvedDate);
            }

            
            List<TicketAttachment> files = Tickets.GetAttachments(ticketId);
            pnlFiles.Visible = (files.Count > 0);
            rptFiles.DataSource = files;
            rptFiles.DataBind();

           
            List<TicketReply> replies = Tickets.GetReplies(ticketId);
            rptReplies.DataSource = replies;
            rptReplies.DataBind();
            lblNoReplies.Visible = (replies.Count == 0);

            
            rptHistory.DataSource = Tickets.GetHistory(ticketId);
            rptHistory.DataBind();
        }

       
        private string ShowDate(string value)
        {
            if (value == null || value == "")
                return "-";
            return value;
        }

        
        protected void btnAssign_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(ddlAssignTo.SelectedValue, out int assignedTo) || txtAssignComment.Text.Trim().Length > 500)
            {
                ShowFmMessage("Choose an assignee and enter a comment of up to 500 characters.");
                return;
            }
            if (SaveTicketAction(null, _ => Tickets.AssignTicket(TicketId, assignedTo, txtAssignComment.Text.Trim())))
                GoBack("Ticket assigned.");
        }

        
        protected void btnContinue_Click(object sender, EventArgs e)
        {
            if (SaveTicketAction(null, _ => Tickets.StartWork(TicketId))) GoBack("Work started.");
        }

       
        private void GoBack(string message)
        {
            Session["TicketMessage"] = message;
            Response.Redirect("ManagerTicketDetails.aspx?id=" + TicketId.ToString());
        }

        private void ShowMessage(string message)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "msg",
                "alert('" + message + "');", true);
        }
    }
}