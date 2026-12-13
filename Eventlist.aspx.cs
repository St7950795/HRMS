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
    public partial class Eventlist : HRMS_Main.Controllers.FmPage
    {
        protected override string RequiredRole => "Admin";

        Eventservice service;
        protected void Page_Load(object sender, EventArgs e)
        {
            service = new Eventservice();

            if (!IsPostBack)
            {
                bindEvent();
            }
        }


        public void bindEvent()
        {
          
           Repeater1.DataSource = service.FetchEvents();
           Repeater1.DataBind();
        }

        protected void Repeater1_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteEvent")
            {
                int id = int.Parse(e.CommandArgument.ToString());

                service.DeleteEvent(id);

                bindEvent();
            }
        }

        
    }
}