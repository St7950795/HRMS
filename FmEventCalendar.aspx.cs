using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using HRMS_Main.Controllers;
using HRMS_Main.Model;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class FmEventCalendar : FmPage
    {
        protected override string RequiredRole => "Admin";
        private List<AddEvent> events;

        protected void Page_Load(object sender, EventArgs e)
        {
            events = new Eventservice().FetchEvents();
            if (RequiredRole == "Employee")
                events.RemoveAll(item => !string.Equals(item.status, "Active", StringComparison.OrdinalIgnoreCase));
            Repeater1.DataSource = events;
            Repeater1.DataBind();
        }

        protected void Calendar1_DayRender(object sender, DayRenderEventArgs e) => RenderEventDay(e, events);
    }
}
