using System;
using System.Collections.Generic;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class ManagerTicketDetails : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Manager";
        ITicketService ticketService = new TicketService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string idText = Request.QueryString["id"];

                
                if (idText == null)
                {
                    List<Ticket> all = ticketService.GetTickets("All", 0);
                    if (all.Count == 0)
                    {
                        Response.Redirect("ManagerTickets.aspx");
                    }

                    idText = all[0].TicketId.ToString();
                    foreach (Ticket t in all)
                    {
                        if (t.Status == "Open")
                        {
                            idText = t.TicketId.ToString();
                            break;
                        }
                    }
                }

                hfTicketId.Value = idText;
                LoadEmployees();
                LoadTicket();

                
                if (Session["TicketMessage"] != null)
                {
                    ShowMessage(Session["TicketMessage"].ToString());
                    Session["TicketMessage"] = null;
                }
            }
        }

        private void LoadEmployees()
        {
            int ticketId = int.Parse(hfTicketId.Value);
            ddlAssignTo.DataSource = ticketService.GetAssignableEmployees(ticketId, SignedInProfile.Id);
            ddlAssignTo.DataTextField = "EmployeeName";
            ddlAssignTo.DataValueField = "UserId";
            ddlAssignTo.DataBind();
        }

        private void LoadTicket()
        {
            int ticketId = int.Parse(hfTicketId.Value);
            Ticket t = ticketService.GetTicketById(ticketId);

            if (t.TicketId == 0)
            {
                Response.Redirect("ManagerTickets.aspx");
            }

            lblSubject.Text = t.Subject;
            lblPriority.Text = "• " + t.Priority;
            lblPriority.CssClass = "tk-priority tk-" + t.Priority;
            lblTicketNo.Text = t.TicketNo;
            lblRaisedBy.Text = t.RaisedByName;
            lblStatus.Text = t.Status;
            lblAssignedTo.Text = t.AssignedToName;
            lblAssignedBy.Text = t.AssignedByName;
            lblUpdated.Text = t.UpdatedText;
            lblCommentCount.Text = t.CommentCount.ToString();
            lblDescription.Text = t.Description;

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

            
            TicketResolution r = ticketService.GetResolution(ticketId);
            if (r.Solution != null)
            {
                pnlSolution.Visible = true;
                lblSolution.Text = r.Solution;
                lblNotes.Text = ShowDate(r.ResolutionNotes);
                lblResolvedBy.Text = r.ResolvedByName;
                lblResolvedOn.Text = r.ResolvedDate;
            }

            
            List<TicketAttachment> files = ticketService.GetAttachments(ticketId);
            pnlFiles.Visible = (files.Count > 0);
            rptFiles.DataSource = files;
            rptFiles.DataBind();

           
            List<TicketReply> replies = ticketService.GetReplies(ticketId);
            rptReplies.DataSource = replies;
            rptReplies.DataBind();
            lblNoReplies.Visible = (replies.Count == 0);

            
            rptHistory.DataSource = ticketService.GetHistory(ticketId);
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
            int ticketId = int.Parse(hfTicketId.Value);
            Ticket t = ticketService.GetTicketById(ticketId);

           
            if (t.Status != "Open")
            {
                GoBack("This ticket is already assigned");
                return;
            }

            int assignedTo = int.Parse(ddlAssignTo.SelectedValue);
            ticketService.AssignTicketByManager(ticketId, assignedTo, txtAssignComment.Text.Trim(), SignedInProfile.Id);

            GoBack("Ticket Assigned Successfully!!!");
        }

        
        protected void btnContinue_Click(object sender, EventArgs e)
        {
            int ticketId = int.Parse(hfTicketId.Value);
            Ticket t = ticketService.GetTicketById(ticketId);

            if (t.Status != "Reopened")
            {
                GoBack("This ticket is not reopened");
                return;
            }

            
            ticketService.StartWork(ticketId, t.AssignedTo);

            GoBack("Work Started!!!");
        }

       
        private void GoBack(string message)
        {
            Session["TicketMessage"] = message;
            Response.Redirect("ManagerTicketDetails.aspx?id=" + hfTicketId.Value);
        }

        private void ShowMessage(string message)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "msg",
                "alert('" + message + "');", true);
        }
    }
}