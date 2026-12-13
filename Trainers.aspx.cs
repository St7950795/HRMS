using System;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.Controllers;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class Trainers : FmPage
    {
        protected override string RequiredRole => "Admin";

        private readonly Trainingservice service = new Trainingservice();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (int.TryParse(Request.QueryString["trainerPhoto"], out int id))
                SendFmUpload(service.GetTrainerById(id)?.image, true);
            if (!IsPostBack) BindTrainers();
        }

        protected void Unnamed9_Click(object sender, EventArgs e)
        {
            SaveTrainer(new Model.Trainers
            {
                fname = TextBox1.Text.Trim(), lname = TextBox2.Text.Trim(), phone = TextBox3.Text.Trim(),
                email = TextBox5.Text.Trim(), description = TextBox6.Text.Trim(), status = DropDownList1.SelectedValue
            }, FileUpload1.PostedFile, false);
        }

        protected void btnUpdateTrainer_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(HiddenField1.Value, out int id)) return;
            var trainer = service.GetTrainerById(id);
            if (trainer == null) return;
            trainer.fname = txtEditFirstName.Text.Trim();
            trainer.lname = txtEditLastName.Text.Trim();
            trainer.phone = txtEditPhone.Text.Trim();
            trainer.email = txtEditEmail.Text.Trim();
            trainer.description = txtEditDescription.Text.Trim();
            trainer.status = ddlEditStatus.SelectedValue;
            SaveTrainer(trainer, fuEditImage.PostedFile, true);
        }

        private void SaveTrainer(Model.Trainers trainer, HttpPostedFile photo, bool edit)
        {
            if (string.IsNullOrEmpty(trainer.fname) || string.IsNullOrEmpty(trainer.lname) ||
                new[] { trainer.fname, trainer.lname, trainer.phone, trainer.email, trainer.description }.Any(value => value.Length > 100))
            {
                ShowFmMessage("Enter a first name and last name. Fields must be 100 characters or fewer.");
                return;
            }

            string previousPhoto = trainer.image;
            if (photo != null && photo.ContentLength > 0)
            {
                if (!IsFmUpload(photo, true))
                {
                    ShowFmMessage("Choose a JPG or PNG photo up to 3 MB.");
                    return;
                }
                SaveFmUpload(photo, key =>
                {
                    trainer.image = key;
                    PersistTrainer(trainer, edit);
                });
                DeleteFmUpload(previousPhoto);
            }
            else
                PersistTrainer(trainer, edit);
            BindTrainers();
            ShowFmMessage(edit ? "Trainer updated." : "Trainer added.");
        }

        private void PersistTrainer(Model.Trainers trainer, bool edit)
        {
            if (edit) service.UpdateTrainer(trainer);
            else service.addtrainer(trainer);
        }

        private void BindTrainers()
        {
            Repeater1.DataSource = service.fetchtrainer();
            Repeater1.DataBind();
        }

        protected string TrainerPhotoUrl(object key, object id) =>
            string.IsNullOrWhiteSpace(Convert.ToString(key)) ? ResolveUrl("~/template/assets/img/users/user-01.jpg")
                : ResolveUrl("~/Trainers.aspx?trainerPhoto=" + Convert.ToInt32(id));

        protected void Repeater1_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out int id)) return;
            if (e.CommandName == "DeleteTrainer")
            {
                ShowFmMessage(service.DeleteTrainer(id));
                BindTrainers();
            }
            else if (e.CommandName == "EditTrainer")
            {
                var trainer = service.GetTrainerById(id);
                if (trainer == null) return;
                HiddenField1.Value = trainer.trainerid.ToString();
                txtEditFirstName.Text = trainer.fname;
                txtEditLastName.Text = trainer.lname;
                txtEditPhone.Text = trainer.phone;
                txtEditEmail.Text = trainer.email;
                txtEditDescription.Text = trainer.description;
                ddlEditStatus.SelectedValue = trainer.status;
                ClientScript.RegisterStartupScript(GetType(), "EditTrainer",
                    "window.addEventListener('load', function () { new bootstrap.Modal(document.getElementById('editTrainerModal')).show(); });", true);
            }
        }
    }
}
