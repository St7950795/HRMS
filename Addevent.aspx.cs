using HRMS_Main.Interface;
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
    public partial class Addeventtype : System.Web.UI.Page
    {
        Eventservice service;
        List<AddEvent> eventlist = new List<AddEvent>();

        protected void Page_Load(object sender, EventArgs e)
        {
            service = new Eventservice();

            if (!IsPostBack)
            {
                BindEvent();

            }

            
            BindCalendar();
            BindEvents();
        }

        protected void btnAddEvent_Click(object sender, EventArgs e)
        {
            string Eventtitle, date, status;
            int Eventypeid;
            Eventtitle = TextBox1.Text;
            date = TextBox2.Text;
            Eventypeid = int.Parse(DropDownList1.SelectedValue);
            status =DropDownList2.SelectedValue;
            AddEvent e1 = new AddEvent()
            {
                Eventtitle = Eventtitle,
                date = date,
                Eventypeid = Eventypeid,
                status = status
            };




            string msg = service.AddEvent(e1);
            BindCalendar();

            BindEvents();

            Calendar1.VisibleDate = Convert.ToDateTime(e1.date);
            Calendar1.DataBind();


            BindCalendar();


            Calendar1.VisibleDate = Convert.ToDateTime(e1.date);


            Calendar1.DataBind();

            TextBox1.Text = "";
            TextBox2.Text = "";

            Response.Write("<script>alert('" + msg + "');</script>");
        }

        public void BindCalendar()
        {
            eventlist = service.Getevent();
        }

        protected void Calendar1_DayRender(object sender, DayRenderEventArgs e)
        {
            foreach (AddEvent ev in eventlist)
            {
                DateTime eventdate;

                if (DateTime.TryParse(ev.date, out eventdate))
                {
                    if (eventdate.Date == e.Day.Date)
                    {
                        e.Cell.BackColor =
                            System.Drawing.ColorTranslator.FromHtml(
                                ev.Eventcolor);

                        Label lbl = new Label();

                        lbl.Text = ev.Eventtitle;
                        lbl.ForeColor = System.Drawing.Color.White;
                        lbl.Font.Bold = true;

                        e.Cell.Controls.Add(new LiteralControl("<br/>"));
                        e.Cell.Controls.Add(lbl);
                    }
                }
            }
        }

        public void BindEvent()
        {
            var ev = service.Geteventype();

            DropDownList1.DataSource = ev;
            DropDownList1.DataTextField = "Eventtypename";
            DropDownList1.DataValueField = "Eventypeid";
            DropDownList1.DataBind();
        }

        public void BindEvents()
        {
            var ev = service.Getevent();

            Repeater1.DataSource = ev;
            Repeater1.DataBind();
        }
    }











}
