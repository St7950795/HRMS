using HRMS_Main.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_Main
{
    public partial class Eventtype : System.Web.UI.Page
    {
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
            string type = TextBox1.Text;
            string color = TextBox2.Text;

            var a = new HRMS_Main.Model.AddEventtype()
            {
             Eventtypename=type,
             Eventcolor=color

            };

            string msg = service.addeventtype(a);
            Response.Write(msg);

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

                service.DeleteEventType(id);

                Bindtype();
            }
        }
    }
}