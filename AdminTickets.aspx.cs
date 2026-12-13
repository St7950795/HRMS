using System;
using System.Collections.Generic;
using System.IO;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class AdminTickets : HRMS_Main.Controllers.TicketPage
    {
        protected override string RequiredRole => "Admin";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTickets();
                LoadEmployees();
                txtTicketNo.Text = "Assigned on save";

               
                if (Session["TicketMessage"] != null)
                {
                    ShowMessage(Session["TicketMessage"].ToString());
                    Session["TicketMessage"] = null;
                }
            }
        }

        private void LoadTickets()
        {
            List<Ticket> list = Tickets.GetTickets("All");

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
            ddlRaisedBy.DataSource = Tickets.GetEmployees();
            ddlRaisedBy.DataTextField = "EmployeeName";
            ddlRaisedBy.DataValueField = "UserId";
            ddlRaisedBy.DataBind();
        }

        protected void btnSubmitTicket_Click(object sender, EventArgs e)
        {
            string subject = txtSubject.Text.Trim();
            string description = txtDescription.Text.Trim();
            if (!int.TryParse(ddlRaisedBy.SelectedValue, out int userId) || subject.Length == 0 || subject.Length > 200 ||
                description.Length == 0)
            {
                ShowFmMessage("Choose a sender and enter a subject of up to 200 characters and a description.");
                return;
            }
            var ticket = new Ticket { Subject = subject, Description = description, Priority = ddlPriority.SelectedValue, RaisedBy = userId };
            int newTicketId = 0;
            if (!SaveTicketAction(fuAttachment, attachment => newTicketId = Tickets.InsertTicket(ticket, attachment))) return;
            Session["TicketMessage"] = "Ticket TKT-" + (10000 + newTicketId) + " raised.";
            Response.Redirect(ResolveUrl("~/AdminTickets.aspx"));
        }

        private void ShowMessage(string message)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "msg",
                "alert('" + message + "');", true);
        }
    }
}
