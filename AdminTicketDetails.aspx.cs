using System;
using System.Collections.Generic;
using System.IO;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class AdminTicketDetails : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";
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
                        Response.Redirect("AdminTickets.aspx");
                    }
                    idText = all[0].TicketId.ToString();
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
            ddlAssignTo.DataSource = ticketService.GetEmployees();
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
                Response.Redirect("AdminTickets.aspx");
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
            pnlStart.Visible = (t.Status == "Assigned" || t.Status == "Reopened");
            pnlResolve.Visible = (t.Status == "In Progress");
            pnlConfirm.Visible = (t.Status == "Resolved" && t.RaisedBy > 0);

           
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

            // history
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
            int assignedTo = int.Parse(ddlAssignTo.SelectedValue);

            ticketService.AssignTicketByAdmin(ticketId, assignedTo, txtAssignComment.Text.Trim(), SignedInProfile.Id);

            GoBack("Ticket Assigned Successfully!!!");
        }

       
        protected void btnStart_Click(object sender, EventArgs e)
        {
            int ticketId = int.Parse(hfTicketId.Value);
            Ticket t = ticketService.GetTicketById(ticketId);

            ticketService.StartWork(ticketId, t.AssignedTo);

            GoBack("Work Started!!!");
        }

        protected void btnResolve_Click(object sender, EventArgs e)
        {
            int ticketId = int.Parse(hfTicketId.Value);
            Ticket t = ticketService.GetTicketById(ticketId);

            
            string savedName = "";
            if (fuResolution.HasFile)
            {
                string extension = Path.GetExtension(fuResolution.FileName).ToLower();
                string allowed = ".jpg .jpeg .png .pdf .doc .docx .xls .xlsx";

                if (!allowed.Contains(extension))
                {
                    ShowMessage("This file type is not allowed");
                    return;
                }
                if (fuResolution.PostedFile.ContentLength > 5 * 1024 * 1024)
                {
                    ShowMessage("The file is bigger than 5 MB");
                    return;
                }

                string folder = Server.MapPath("~/Content/uploads/tickets/");
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                savedName = DateTime.Now.Ticks.ToString() + "_" + Path.GetFileName(fuResolution.FileName);
                fuResolution.SaveAs(folder + savedName);
            }

            ticketService.ResolveTicket(ticketId, t.AssignedTo, txtSolution.Text.Trim(), txtNotes.Text.Trim());

            if (savedName != "")
            {
                ticketService.InsertAttachment(ticketId, fuResolution.FileName,
                    "Content/uploads/tickets/" + savedName, t.AssignedTo);
            }

            GoBack("Ticket Resolved Successfully!!!");
        }

        
        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            int ticketId = int.Parse(hfTicketId.Value);
            Ticket t = ticketService.GetTicketById(ticketId);

            ticketService.CloseTicket(ticketId, t.RaisedBy);

            GoBack("Ticket Closed Successfully!!!");
        }

        
        protected void btnReopen_Click(object sender, EventArgs e)
        {
            int ticketId = int.Parse(hfTicketId.Value);
            Ticket t = ticketService.GetTicketById(ticketId);

            string remarks = txtReopenRemarks.Text.Trim();
            if (remarks == "")
            {
                remarks = "Solution not accepted";
            }

            ticketService.ReopenTicket(ticketId, t.RaisedBy, remarks);

            GoBack("Ticket Reopened!!!");
        }

  
        protected void btnReply_Click(object sender, EventArgs e)
        {
            int ticketId = int.Parse(hfTicketId.Value);

            ticketService.AddAdminReply(ticketId, txtReply.Text.Trim());

            GoBack("Reply Added Successfully!!!");
        }

       
        private void GoBack(string message)
        {
            Session["TicketMessage"] = message;
            Response.Redirect("AdminTicketDetails.aspx?id=" + hfTicketId.Value);
        }

        private void ShowMessage(string message)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "msg",
                "alert('" + message + "');", true);
        }
    }
}