using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI.WebControls;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class EmployeeTickets : HRMS_Main.Controllers.TicketPage
    {
        protected override string RequiredRole => "Employee";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            ddlView.SelectedValue = Request.QueryString["view"] == "Assigned" ? "Assigned" : "Raised";
            LoadTickets();
            if (Session["TicketMessage"] is string message)
            {
                Session.Remove("TicketMessage");
                ShowFmMessage(message);
            }
        }

        private void LoadTickets()
        {
            List<Ticket> list = Tickets.GetTickets(ddlView.SelectedValue);

            rptTickets.DataSource = list;
            rptTickets.DataBind();

            lblEmpty.Visible = (list.Count == 0);

           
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

            
            txtTicketNo.Text = "Assigned on save";
        }

        protected void ddlEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTickets();
        }

        protected string GetButtonText(object status)
        {
            string s = status.ToString();

            if (ddlView.SelectedValue == "Assigned")
            {
                if (s == "Assigned") return "Start Work";
                if (s == "In Progress" || s == "Reopened") return "Continue Work";
                return "View";
            }

            if (s == "Resolved") return "Review Solution";
            return "View";
        }

        protected void btnSubmitTicket_Click(object sender, EventArgs e)
        {
            string subject = txtSubject.Text.Trim();
            string description = txtDescription.Text.Trim();
            if (subject.Length == 0 || subject.Length > 200 || description.Length == 0)
            {
                ShowFmMessage("Enter a subject of up to 200 characters and a description.");
                return;
            }
            var ticket = new Ticket { Subject = subject, Description = description, Priority = ddlPriority.SelectedValue, RaisedBy = SignedInProfile.Id };
            int newTicketId = 0;
            if (!SaveTicketAction(fuAttachment, attachment => newTicketId = Tickets.InsertTicket(ticket, attachment))) return;
            Session["TicketMessage"] = "Ticket TKT-" + (10000 + newTicketId) + " raised.";
            Response.Redirect(ResolveUrl("~/EmployeeTickets.aspx?view=Raised"));
        }

        private void ShowMessage(string message)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "msg",
                "alert('" + message + "');", true);
        }
    }
}
