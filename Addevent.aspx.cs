using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using HRMS_Main.Controllers;
using HRMS_Main.Model;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class Addeventtype : FmPage
    {
        protected override string RequiredRole => "Admin";
        private readonly Eventservice service = new Eventservice();
        private List<AddEvent> events;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                BindFmChoices(DropDownList1, service.Geteventype(), "Eventtypename", "Eventypeid");
            BindEvents();
        }

        protected void btnAddEvent_Click(object sender, EventArgs e)
        {
            string title = TextBox1.Text.Trim();
            if (title.Length == 0 || title.Length > 100 || !TryFmDate(TextBox2.Text, out DateTime date) ||
                !int.TryParse(DropDownList1.SelectedValue, out int typeId))
            {
                ShowFmMessage("Enter an event title and date, and select an event type.");
                return;
            }

            ShowFmMessage(service.AddEvent(new AddEvent
            {
                Eventtitle = title, date = TextBox2.Text, Eventypeid = typeId, status = DropDownList2.SelectedValue
            }));
            Calendar1.VisibleDate = date;
            TextBox1.Text = "";
            TextBox2.Text = "";
            BindEvents();
        }

        private void BindEvents()
        {
            events = service.Getevent();
            Repeater1.DataSource = events;
            Repeater1.DataBind();
        }

        protected void Calendar1_DayRender(object sender, DayRenderEventArgs e) => RenderEventDay(e, events);
    }
}
