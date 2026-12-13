using System;
using System.Collections.Generic;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class ManagerTickets : HRMS_Main.Controllers.TicketPage
    {
        protected override string RequiredRole => "Manager";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTickets();
            }
        }

       
        private void LoadTickets()
        {
            List<Ticket> all = Tickets.GetTickets("All");
            List<Ticket> show = new List<Ticket>();

            foreach (Ticket t in all)
            {
                if (t.Status == "Open" || t.Status == "Reopened")
                {
                    show.Add(t);
                }
            }

            rptTickets.DataSource = show;
            rptTickets.DataBind();
            lblEmpty.Visible = (show.Count == 0);
        }
    }
}