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
    public partial class Addtrainingtype : HRMS_Main.Controllers.FmPage
    {
        protected override string RequiredRole => "Admin";
        Trainingservice service;
        protected void Page_Load(object sender, EventArgs e)
        {
            service = new Trainingservice();
            if (!IsPostBack)
            {

                gettrainingtype();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string name, description, status;
            name = TextBox1.Text;
            description = TextBox2.Text;
            status = DropDownList1.SelectedValue;
            if (string.IsNullOrWhiteSpace(name) || name.Length > 100 || description.Length > 100)
            {
                ShowFmMessage("Enter a training type name and a description of up to 100 characters.");
                return;
            }

            var e1 = new Trainingtype()
            {
                trainingtype = name,
                description = description,
                status = status
            };

            string msg = service.addtrainingtype(e1);
            ShowFmMessage(msg);
            gettrainingtype();
        }


        public void gettrainingtype()
        {
            var t = service.fetchtrainingtype();
            Repeater1.DataSource = t;
            Repeater1.DataBind();


        }


        protected void Repeater1_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteTrainingtype")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                string msg = service.DeleteTrainingtype(id);

                ShowFmMessage(msg);

                gettrainingtype();
            }
        }
    }
}
