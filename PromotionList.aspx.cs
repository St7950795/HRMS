using System;
using System.Data;
using System.Web.UI.WebControls;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class PromotionList : HRMS_Main.Controllers.FmPage
    {
        protected override string RequiredRole => "Admin";
        IPromotionService service = new PromotionService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPromotions();
                LoadDropdowns();

                if (Session["Message"] != null)
                {
                    ShowMessage(Session["Message"].ToString());
                    Session["Message"] = null;
                }
            }
        }

        void LoadPromotions()
        {
            rptPromotions.DataSource = service.GetAllPromotions();
            rptPromotions.DataBind();
        }


        void LoadDropdowns()
        {
            ddlEmployee.DataSource = service.GetEmployees();
            ddlEmployee.DataTextField = "FullName";
            ddlEmployee.DataValueField = "UserId";
            ddlEmployee.DataBind();

            DataTable dt = service.GetDesignations();

            ddlDesignationFrom.DataSource = dt;
            ddlDesignationFrom.DataTextField = "Name";
            ddlDesignationFrom.DataValueField = "Name";
            ddlDesignationFrom.DataBind();

            ddlDesignationTo.DataSource = dt;
            ddlDesignationTo.DataTextField = "Name";
            ddlDesignationTo.DataValueField = "Name";
            ddlDesignationTo.DataBind();
        }

        void ShowMessage(string message)
        {
            string script = "window.addEventListener('load', function () { alert('" + message + "'); });";
            ClientScript.RegisterStartupScript(this.GetType(), "showMessage", script, true);
        }


        protected void rptPromotions_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = int.Parse(e.CommandArgument.ToString());

            if (e.CommandName == "Delete")
            {
                service.DeletePromotion(id);
                LoadPromotions();
                ShowMessage("Promotion Deleted Successfully!!!");
            }

            if (e.CommandName == "Edit")
            {
                Promotion p = service.GetPromotionById(id);

                hfPromotionId.Value = p.PromotionId.ToString();
                ddlEmployee.SelectedValue = p.UserId.ToString();

                if (ddlDesignationFrom.Items.FindByValue(p.DesignationFrom) != null)
                {
                    ddlDesignationFrom.SelectedValue = p.DesignationFrom;
                }
                if (ddlDesignationTo.Items.FindByValue(p.DesignationTo) != null)
                {
                    ddlDesignationTo.SelectedValue = p.DesignationTo;
                }

                txtDate.Text = p.PromotionDate.ToString("yyyy-MM-dd");

  
                btnSubmit.Text = "Update";

          
                string script = "window.addEventListener('load', function () { " +
                                "document.getElementById('modalTitle').innerText = 'Edit Promotion'; " +
                                "bootstrap.Modal.getOrCreateInstance(document.getElementById('promotionModal')).show(); });";
                ClientScript.RegisterStartupScript(this.GetType(), "openModal", script, true);
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Promotion p = new Promotion();
            if (!int.TryParse(ddlEmployee.SelectedValue, out int userId) ||
                !TryFmDate(txtDate.Text, out DateTime date) || ddlDesignationTo.SelectedValue.Length == 0)
            {
                ShowFmMessage("Select an employee and designation, and enter a valid promotion date.");
                return;
            }
            p.UserId = userId;
            p.DesignationFrom = ddlDesignationFrom.SelectedValue;
            p.DesignationTo = ddlDesignationTo.SelectedValue;
            p.PromotionDate = date;

            if (hfPromotionId.Value == "")
            {
                
                try { service.AddPromotion(p); }
                catch (System.Data.SqlClient.SqlException ex) when (ex.Number == 51003)
                {
                    ShowFmMessage("Select a designation in the employee’s department.");
                    return;
                }

      
                if (p.PromotionDate.Date == DateTime.Today)
                {
                    string email = service.GetEmployeeEmail(p.UserId);
                    if (!string.IsNullOrWhiteSpace(email))
                        service.SendPromotionEmail(email, ddlEmployee.SelectedItem.Text, p.DesignationTo, p.PromotionDate);
                }

                Session["Message"] = "Promotion Added Successfully!!!";
            }
            else
            {
                p.PromotionId = int.Parse(hfPromotionId.Value);

      
                service.UpdatePromotion(p);

                Session["Message"] = "Promotion Updated Successfully!!!";
            }

            Response.Redirect("PromotionList.aspx");
        }

        protected string GetImage(object userId) =>
            ResolveUrl("~/admin.aspx?photo=" + Convert.ToInt32(userId));
    }
}