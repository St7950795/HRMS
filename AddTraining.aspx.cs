using System;
using System.Web.UI.WebControls;
using HRMS_Main.Controllers;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class AddTraining : FmPage
    {
        protected override string RequiredRole => "Admin";

        private readonly Trainingservice service = new Trainingservice();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            BindTrainingChoices(service, DropDownList4, DropDownList1, DropDownList2);
            BindTraining();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            var training = ReadTraining(DropDownList4.SelectedValue, DropDownList1.SelectedValue,
                DropDownList2.SelectedValue, TextBox2.Text, TextBox3.Text, DropDownList3.SelectedValue,
                TextBox4.Text, TextBox5.Text);
            if (training == null) return;

            ShowFmMessage(service.addtraining(training));
            BindTraining();
        }

        private void BindTraining()
        {
            Repeater1.DataSource = service.fetchtraining();
            Repeater1.DataBind();
        }

        protected void Repeater1_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out int id)) return;
            if (e.CommandName == "DeleteTraining")
            {
                ShowFmMessage(service.DeleteTraining(id));
                BindTraining();
            }
            else if (e.CommandName == "EditTraining")
                Response.Redirect(ResolveUrl("~/EditTraining.aspx?id=" + id));
        }
    }
}
