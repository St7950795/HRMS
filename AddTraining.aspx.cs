using HRMS_Main.Model;
using HRMS_Main.Service;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_Main
{
    public partial class AddTraining : System.Web.UI.Page
    {
        Trainingservice service;
        protected void Page_Load(object sender, EventArgs e)
        {
            service = new Trainingservice();

            if (!IsPostBack)
            {
                GetRole();
                GetTrainer();
                GetTrainingtype();

                BindTraining();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

        }


        public void gettrainingtype()
        {
            var t = service.fetchtrainingtype();
            Repeater1.DataSource = t;
            Repeater1.DataBind();


        }

        public void GetRole()
        {
            var role = service.fetchrole();
            DropDownList2.DataSource = role;
            DropDownList2.DataTextField = "Rolename";
            DropDownList2.DataValueField = "Roleid";
            DropDownList2.DataBind();
        }

        
        public void GetTrainer()
        {
            var trainer = service.fetchtrainer();
            DropDownList4.DataSource = trainer;
            DropDownList4.DataTextField = "fname";
            DropDownList4.DataValueField = "trainerid";
            DropDownList4.DataBind();
        }

        public void GetTrainingtype()
        {
            var trainingtype = service.fetchtrainingtype();
            DropDownList1.DataSource = trainingtype;
            DropDownList1.DataTextField = "trainingtype";
            DropDownList1.DataValueField = "trainingtypeid";
            DropDownList1.DataBind();
        }

        public void BindTraining()
        {
            var ts = service.fetchtraining();
            Repeater1.DataSource = ts;
            Repeater1.DataBind();
        }


      

        protected void Repeater1_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteTraining")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                service.DeleteTraining(id);

                BindTraining();
            }

            if (e.CommandName == "EditTraining")
            {
                int id = int.Parse(e.CommandArgument.ToString());

                Response.Redirect("EditTraining.aspx?id=" + id);
            }
        }
    }
}