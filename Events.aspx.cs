
using HRMS_Main.Model;
using HRMS_Main.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_Main
{
    public partial class Events : System.Web.UI.Page
    {

        Eventservice service;
        List<AddEvent> eventlist = new List<AddEvent>();
        protected void Page_Load(object sender, EventArgs e)
        {

            service = new Eventservice();

            if (!IsPostBack)
            {
                bindEvents();
            }
        }

        public void bindEvents()
        {
            var events = service.FetchEvents();

            Repeater1.DataSource = events;
            Repeater1.DataBind();
        }

        protected void Calendar1_DayRender(object sender, DayRenderEventArgs e)
        {
            var events = service.FetchEvents();

            foreach (var ev in events)
            {
                if (Convert.ToDateTime(ev.date).Date == e.Day.Date)
                {
                    e.Cell.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFE0B2");
                    e.Cell.ForeColor = System.Drawing.Color.Black;

                    e.Cell.Controls.Add(new LiteralControl(
                        "<br/><span style='color:#e85a18;font-weight:bold;'>"
                        + Server.HtmlEncode(ev.Eventtitle) +
                        "</span>"
                    ));
                }
            }
        }
    }
}
