using HRMS_Main.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_Main
{
    public partial class Eventtype : HRMS_Main.Controllers.FmPage
    {
        protected override string RequiredRole => "Admin";
        private static bool IsEventColor(string value) => Regex.IsMatch(value ?? "", @"\A#[0-9A-Fa-f]{6}\z");

        protected string EventColor(object value)
        {
            string color = Convert.ToString(value);
            return IsEventColor(color) ? color : "#e85a18";
        }
        Eventservice service;
        protected void Page_Load(object sender, EventArgs e)
        {
            service = new Eventservice();
            if (!IsPostBack)
            {
                Bindtype();
            }
        }


        protected void Button1_Click(object sender, EventArgs e)
        {
            string type = TextBox1.Text.Trim();
            string color = TextBox2.Text;
            if (type.Length == 0 || type.Length > 100 || !IsEventColor(color))
            {
                ShowFmMessage("Enter an event type name and choose a color.");
                return;
            }

            var a = new HRMS_Main.Model.AddEventtype()
            {
             Eventtypename=type,
             Eventcolor=color

            };

            string msg = service.addeventtype(a);
            ShowFmMessage(msg);
            Bindtype();

        }

        public void Bindtype()
        {
            var ts = service.Geteventype();
            GridView1.DataSource = ts;
            GridView1.DataBind();
        }


        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteEvent")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                ShowFmMessage(service.DeleteEventType(id));

                Bindtype();
            }
        }
    }
}
