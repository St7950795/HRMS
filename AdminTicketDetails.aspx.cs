using System;
using System.Collections.Generic;
using System.IO;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class AdminTicketDetails : HRMS_Main.Controllers.TicketPage
    {
        protected override string RequiredRole => "Admin";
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
            ddlAssignTo.DataSource = Tickets.GetAssignableEmployees(TicketId);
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
            pnlStart.Visible = (t.Status == "Assigned" || t.Status == "Reopened");
            pnlResolve.Visible = (t.Status == "In Progress");
            pnlConfirm.Visible = (t.Status == "Resolved" && t.RaisedBy > 0);

           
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

            // history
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

       
        protected void btnStart_Click(object sender, EventArgs e)
        {
            if (SaveTicketAction(null, _ => Tickets.StartWork(TicketId))) GoBack("Work started.");
        }

        protected void btnResolve_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSolution.Text))
            {
                ShowFmMessage("Enter a solution before resolving the ticket.");
                return;
            }
            if (SaveTicketAction(fuResolution, attachment => Tickets.ResolveTicket(TicketId,
                txtSolution.Text.Trim(), txtNotes.Text.Trim(), attachment))) GoBack("Solution submitted.");
        }

        
        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            if (SaveTicketAction(null, _ => Tickets.CloseTicket(TicketId))) GoBack("Ticket closed.");
        }

        
        protected void btnReopen_Click(object sender, EventArgs e)
        {
            if (SaveTicketAction(null, _ => Tickets.ReopenTicket(TicketId, txtReopenRemarks.Text.Trim()))) GoBack("Ticket reopened.");
        }

  
        protected void btnReply_Click(object sender, EventArgs e)
        {
            if (txtReply.Text.Trim().Length == 0 || txtReply.Text.Trim().Length > 500)
            {
                ShowFmMessage("Enter a reply of up to 500 characters.");
                return;
            }
            if (SaveTicketAction(null, _ => Tickets.AddReply(TicketId, txtReply.Text.Trim()))) GoBack("Reply added.");
        }

       
        private void GoBack(string message)
        {
            Session["TicketMessage"] = message;
            Response.Redirect("AdminTicketDetails.aspx?id=" + TicketId.ToString());
        }

        private void ShowMessage(string message)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "msg",
                "alert('" + message + "');", true);
        }
    }
}