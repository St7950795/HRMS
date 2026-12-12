using System;
using System.Collections.Generic;
using System.IO;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class EmployeeTicketDetails : System.Web.UI.Page
    {
        ITicketService ticketService = new TicketService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
               
                if (Request.QueryString["id"] == null || Request.QueryString["emp"] == null)
                {
                    Response.Redirect("EmployeeTickets.aspx");
                    return;
                }

                hfTicketId.Value = Request.QueryString["id"];
                hfEmpId.Value = Request.QueryString["emp"];

                LoadTicket();

                if (Session["TicketMessage"] != null)
                {
                    ShowMessage(Session["TicketMessage"].ToString());
                    Session["TicketMessage"] = null;
                }
            }
        }

        private void LoadTicket()
        {
            int ticketId = int.Parse(hfTicketId.Value);
            int empId = int.Parse(hfEmpId.Value);
            Ticket t = ticketService.GetTicketById(ticketId);

            if (t.TicketId == 0)
            {
                Response.Redirect("EmployeeTickets.aspx?emp=" + empId);
                return;
            }

            
            bool isAssignee = (t.AssignedTo == empId);
            bool isSender = (t.RaisedBy == empId);

            
           
            if (isAssignee && !isSender)
                lnkBack.HRef = "EmployeeTickets.aspx?emp=" + empId + "&view=Assigned";
            else
                lnkBack.HRef = "EmployeeTickets.aspx?emp=" + empId + "&view=Raised";

           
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

            
            pnlStart.Visible = isAssignee && (t.Status == "Assigned" || t.Status == "Reopened");
            pnlResolve.Visible = isAssignee && (t.Status == "In Progress");
            pnlConfirm.Visible = isSender && (t.Status == "Resolved");

           
            pnlReply.Visible = (isSender || isAssignee) && (t.Status != "Closed");

       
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

       
        protected void btnStart_Click(object sender, EventArgs e)
        {
            int ticketId = int.Parse(hfTicketId.Value);
            int empId = int.Parse(hfEmpId.Value);

            ticketService.StartWork(ticketId, empId);

            GoBack("Work Started!!!");
        }

        
        protected void btnResolve_Click(object sender, EventArgs e)
        {
            int ticketId = int.Parse(hfTicketId.Value);
            int empId = int.Parse(hfEmpId.Value);

            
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

            ticketService.ResolveTicket(ticketId, empId, txtSolution.Text.Trim(), txtNotes.Text.Trim());

            if (savedName != "")
            {
                ticketService.InsertAttachment(ticketId, fuResolution.FileName,
                    "Content/uploads/tickets/" + savedName, empId);
            }

            GoBack("Ticket Resolved Successfully!!!");
        }

       
        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            int ticketId = int.Parse(hfTicketId.Value);
            int empId = int.Parse(hfEmpId.Value);

            ticketService.CloseTicket(ticketId, empId);

            GoBack("Ticket Closed Successfully!!!");
        }

       
        protected void btnReopen_Click(object sender, EventArgs e)
        {
            int ticketId = int.Parse(hfTicketId.Value);
            int empId = int.Parse(hfEmpId.Value);

            string remarks = txtReopenRemarks.Text.Trim();
            if (remarks == "")
            {
                remarks = "Solution not accepted";
            }

            ticketService.ReopenTicket(ticketId, empId, remarks);

            GoBack("Ticket Reopened!!!");
        }

        
        protected void btnReply_Click(object sender, EventArgs e)
        {
            int ticketId = int.Parse(hfTicketId.Value);
            int empId = int.Parse(hfEmpId.Value);

            ticketService.AddReply(ticketId, empId, txtReply.Text.Trim());

            GoBack("Reply Added Successfully!!!");
        }

        private void GoBack(string message)
        {
            Session["TicketMessage"] = message;
            Response.Redirect("EmployeeTicketDetails.aspx?id=" + hfTicketId.Value + "&emp=" + hfEmpId.Value);
        }

        private void ShowMessage(string message)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "msg",
                "alert('" + message + "');", true);
        }
    }
}