using HRMS_Main.Service;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace HRMS_Main
{
    public partial class Trainers : System.Web.UI.Page
    {
        Trainingservice service;
        protected void Page_Load(object sender, EventArgs e)
        {
            service = new Trainingservice();
            if (!IsPostBack)
            {
                bindtrainer();
            }
        }

        protected void Unnamed9_Click(object sender, EventArgs e)
        {
            String firstname, lastname, phone, image, role, email, description, status;
            firstname = TextBox1.Text;
            lastname = TextBox2.Text;

            email = TextBox5.Text;
            description = TextBox6.Text;

            status = DropDownList1.SelectedValue;

            phone = TextBox3.Text;

            FileUpload1.SaveAs(Server.MapPath("~/profile/") + Path.GetFileName(FileUpload1.FileName));

            image = "profile/" + Path.GetFileName(FileUpload1.FileName);



            var t = new HRMS_Main.Model.Trainers()
            {
                fname = firstname,
                lname = lastname,

                email = email,
                description = description,
                status = status,
                phone = phone,
                image = image,




            };

            string msg = service.addtrainer(t);
            Response.Write(msg);
            bindtrainer();
        }


        public void bindtrainer()
        {
            var traini = service.fetchtrainer();
            //GridView1.DataSource = traini;
            //GridView1.DataBind();
            Repeater1.DataSource = traini;
            Repeater1.DataBind();


        }


        protected void btnUpdateTrainer_Click(object sender, EventArgs e)
        {
            // Update code will be added here
        }


        protected void Repeater1_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "EditTrainer")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                HRMS_Main.Model.Trainers t = service.GetTrainerById(id);

                if (t != null)
                {
                    HiddenField1.Value = t.trainerid.ToString();
                    txtEditFirstName.Text = t.fname;
                    txtEditLastName.Text = t.lname;
                    txtEditPhone.Text = t.phone;
                    txtEditEmail.Text = t.email;
                    txtEditDescription.Text = t.description;
                    ddlEditStatus.SelectedValue = t.status;
                    HiddenImage.Value = t.image;

                    ScriptManager.RegisterStartupScript(
                        this,
                        this.GetType(),
                        "ShowEditModal",
                        "var modal = new bootstrap.Modal(document.getElementById('editTrainerModal')); modal.show();",
                        true
                    );
                }
            }


            if (e.CommandName == "DeleteTrainer")
                {
                    int id1 = int.Parse(e.CommandArgument.ToString());

                    string msg = service.DeleteTrainer(id1);

                    Response.Write("<script>alert('" + msg + "');</script>");

                    bindtrainer();
                }
            }
        }
    }
