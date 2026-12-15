using System;
using System.Collections.Generic;
using System.IO;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class AdminTickets : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";
        ITicketService ticketService = new TicketService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTickets();
                LoadEmployees();
                txtTicketNo.Text = ticketService.GetNextTicketNo();

               
                if (Session["TicketMessage"] != null)
                {
                    ShowMessage(Session["TicketMessage"].ToString());
                    Session["TicketMessage"] = null;
                }
            }
        }

        private void LoadTickets()
        {
            List<Ticket> list = ticketService.GetTickets("All", 0);

            rptTickets.DataSource = list;
            rptTickets.DataBind();

            if (list.Count == 0)
            {
                lblEmpty.Visible = true;
            }

           
            int inProgress = 0;
            int high = 0;
            int low = 0;
            foreach (Ticket t in list)
            {
                if (t.Status == "In Progress") { inProgress++; }
                if (t.Priority == "High") { high++; }
                if (t.Priority == "Low") { low++; }
            }
            lblTotal.Text = list.Count.ToString();
            lblInProgress.Text = inProgress.ToString();
            lblHigh.Text = high.ToString();
            lblLow.Text = low.ToString();

            
            Dictionary<string, int> status = new Dictionary<string, int>();
            status.Add("Open", 0);
            status.Add("Assigned", 0);
            status.Add("In Progress", 0);
            status.Add("Resolved", 0);
            status.Add("Closed", 0);
            status.Add("Reopened", 0);

            foreach (Ticket t in list)
            {
                if (status.ContainsKey(t.Status))
                {
                    status[t.Status] = status[t.Status] + 1;
                }
            }

            rptStatus.DataSource = status;
            rptStatus.DataBind();
        }

        private void LoadEmployees()
        {
            ddlRaisedBy.DataSource = ticketService.GetEmployees();
            ddlRaisedBy.DataTextField = "EmployeeName";
            ddlRaisedBy.DataValueField = "UserId";
            ddlRaisedBy.DataBind();
        }

        protected void btnSubmitTicket_Click(object sender, EventArgs e)
        {
            int userId = int.Parse(ddlRaisedBy.SelectedValue);

            Ticket t = new Ticket();
            t.Subject = txtSubject.Text.Trim();
            t.Description = txtDescription.Text.Trim();
            t.Priority = ddlPriority.SelectedValue;
            t.RaisedBy = userId;

            int newTicketId = ticketService.InsertTicket(t);

            
            if (fuAttachment.HasFile)
            {
                string extension = Path.GetExtension(fuAttachment.FileName).ToLower();
                string allowed = ".jpg .jpeg .png .pdf .doc .docx .xls .xlsx";

                if (!allowed.Contains(extension))
                {
                    ShowMessage("Ticket raised, but this file type is not allowed");
                    return;
                }
                if (fuAttachment.PostedFile.ContentLength > 5 * 1024 * 1024)
                {
                    ShowMessage("Ticket raised, but the file is bigger than 5 MB");
                    return;
                }

                string folder = Server.MapPath("~/Content/uploads/tickets/");
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string savedName = DateTime.Now.Ticks.ToString() + "_" + Path.GetFileName(fuAttachment.FileName);
                fuAttachment.SaveAs(folder + savedName);

                ticketService.InsertAttachment(newTicketId, fuAttachment.FileName,
                    "Content/uploads/tickets/" + savedName, userId);
            }

            Session["TicketMessage"] = "Ticket TKT-" + (10000 + newTicketId) + " Raised Successfully!!!";
            Response.Redirect("AdminTickets.aspx");
        }

        private void ShowMessage(string message)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "msg",
                "alert('" + message + "');", true);
        }
    }
}