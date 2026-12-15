using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI.WebControls;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class EmployeeTickets : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Employee";

        ITicketService ticketService = new TicketService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEmployees();

                
                if (Request.QueryString["emp"] != null)
                {
                    ddlEmployee.SelectedValue = Request.QueryString["emp"];
                }
                if (Request.QueryString["view"] != null)
                {
                    ddlView.SelectedValue = Request.QueryString["view"];
                }

                LoadTickets();

                if (Session["TicketMessage"] != null)
                {
                    ShowMessage(Session["TicketMessage"].ToString());
                    Session["TicketMessage"] = null;
                }
            }
        }

        private void LoadEmployees()
        {
            List<TicketEmployee> list = ticketService.GetEmployees();

            ddlEmployee.Items.Clear();
            foreach (TicketEmployee emp in list)
            {
                
                if (emp.EmployeeName == "admin a")
                {
                    continue;
                }
                ddlEmployee.Items.Add(new ListItem(emp.EmployeeName, emp.UserId.ToString()));
            }
        }

        private void LoadTickets()
        {
            int userId = int.Parse(ddlEmployee.SelectedValue);

           
            List<Ticket> list = ticketService.GetTickets(ddlView.SelectedValue, userId);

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

            
            txtTicketNo.Text = ticketService.GetNextTicketNo();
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
            int userId = int.Parse(ddlEmployee.SelectedValue);

            
            string folder = "";
            string savedName = "";
            if (fuAttachment.HasFile)
            {
                string extension = Path.GetExtension(fuAttachment.FileName).ToLower();
                string allowed = ".jpg .jpeg .png .pdf .doc .docx .xls .xlsx";

                if (!allowed.Contains(extension))
                {
                    ShowMessage("This file type is not allowed");
                    return;
                }
                if (fuAttachment.PostedFile.ContentLength > 5 * 1024 * 1024)
                {
                    ShowMessage("The file is bigger than 5 MB");
                    return;
                }

                folder = Server.MapPath("~/Content/uploads/tickets/");
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                savedName = DateTime.Now.Ticks.ToString() + "_" + Path.GetFileName(fuAttachment.FileName);
            }

            Ticket t = new Ticket();
            t.Subject = txtSubject.Text.Trim();
            t.Description = txtDescription.Text.Trim();
            t.Priority = ddlPriority.SelectedValue;
            t.RaisedBy = userId;

            
            int newTicketId = ticketService.InsertTicket(t);

            if (fuAttachment.HasFile)
            {
                fuAttachment.SaveAs(folder + savedName);
                ticketService.InsertAttachment(newTicketId, fuAttachment.FileName,
                    "Content/uploads/tickets/" + savedName, userId);
            }

            Session["TicketMessage"] = "Ticket TKT-" + (10000 + newTicketId) + " Raised Successfully!!!";
            Response.Redirect("EmployeeTickets.aspx?emp=" + userId + "&view=Raised");
        }

        private void ShowMessage(string message)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "msg",
                "alert('" + message + "');", true);
        }
    }
}