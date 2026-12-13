using System;
using System.Globalization;
using System.Web;
using HRMS_Main.Controllers;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class EditTraining : FmPage
    {
        protected override string RequiredRole => "Admin";

        private readonly Trainingservice service = new Trainingservice();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            var training = service.GetTraining(TrainingId());
            if (training == null) throw new HttpException(404, "Training not found.");

            BindTrainingChoices(service, DropDownList4, DropDownList1, DropDownList2);
            DropDownList4.SelectedValue = training.trainerid.ToString(CultureInfo.InvariantCulture);
            DropDownList1.SelectedValue = training.trainingtypeid.ToString(CultureInfo.InvariantCulture);
            DropDownList2.SelectedValue = training.Roleid.ToString(CultureInfo.InvariantCulture);
            DropDownList3.SelectedValue = training.status;
            TextBox2.Text = training.trainingcost.ToString(CultureInfo.CurrentCulture);
            TextBox3.Text = training.description;
            TextBox4.Text = training.startDate;
            TextBox5.Text = training.EndDate;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            var training = ReadTraining(DropDownList4.SelectedValue, DropDownList1.SelectedValue,
                DropDownList2.SelectedValue, TextBox2.Text, TextBox3.Text, DropDownList3.SelectedValue,
                TextBox4.Text, TextBox5.Text);
            if (training == null) return;

            training.trainingid = TrainingId();
            service.UpdateTraining(training);
            Response.Redirect(ResolveUrl("~/AddTraining.aspx"));
        }

        private int TrainingId()
        {
            if (int.TryParse(Request.QueryString["id"], out int id) && id > 0) return id;
            throw new HttpException(404, "Training not found.");
        }
    }
}
