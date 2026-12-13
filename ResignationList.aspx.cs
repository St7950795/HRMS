using System;
using System.Web.UI.WebControls;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class ResignationList : HRMS_Main.Controllers.FmPage
    {
        protected override string RequiredRole => "Admin";
        IResignationService service = new ResignationService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadResignations();
                LoadEmployees();

              
                if (Session["ResignationMessage"] != null)
                {
                    ShowMessage(Session["ResignationMessage"].ToString());
                    Session["ResignationMessage"] = null;
                }
            }
        }

        void LoadResignations()
        {
            rptResignations.DataSource = service.GetAllResignations();
            rptResignations.DataBind();
        }

        void LoadEmployees()
        {
            ddlEmployee.DataSource = service.GetEmployees();
            ddlEmployee.DataTextField = "FullName";
            ddlEmployee.DataValueField = "UserId";
            ddlEmployee.DataBind();
        }

       
        void ShowMessage(string message)
        {
            string script = "window.addEventListener('load', function () { alert('" + message + "'); });";
            ClientScript.RegisterStartupScript(this.GetType(), "showMessage", script, true);
        }

        

        protected void rptResignations_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = int.Parse(e.CommandArgument.ToString());

            if (e.CommandName == "Delete")
            {
                service.DeleteResignation(id);
                LoadResignations();
                ShowMessage("Resignation Deleted Successfully!!!");
            }

            if (e.CommandName == "Edit")
            {
                Resignation r = service.GetResignationById(id);

              
                hfResignationId.Value = r.ResignationId.ToString();

                if (ddlEmployee.Items.FindByValue(r.UserId.ToString()) != null)
                {
                    ddlEmployee.SelectedValue = r.UserId.ToString();
                }

                txtNoticeDate.Text = r.NoticeDate.ToString("yyyy-MM-dd");
                txtResignDate.Text = r.ResignDate.ToString("yyyy-MM-dd");
                txtReason.Text = r.Reason;

               
                string script = "window.addEventListener('load', function () { " +
                                "setMinResignDate(); " +
                                "bootstrap.Modal.getOrCreateInstance(document.getElementById('resignationModal')).show(); });";
                ClientScript.RegisterStartupScript(this.GetType(), "openModal", script, true);
            }
        }

      
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(ddlEmployee.SelectedValue, out int selectedUserId) ||
                !TryFmDate(txtNoticeDate.Text, out DateTime notice) ||
                !TryFmDate(txtResignDate.Text, out DateTime endDate) || endDate < notice ||
                string.IsNullOrWhiteSpace(txtReason.Text) || txtReason.Text.Length > 500)
            {
                ShowFmMessage("Select an employee and enter a reason and valid notice and end dates.");
                return;
            }
            int userId = selectedUserId;

           
            int departmentId = service.GetDepartmentIdByUser(userId);
            if (departmentId == 0)
            {
                ShowMessage("Selected employee has no department.");
                return;
            }

            Resignation r = new Resignation();
            r.ResignationId = int.Parse(hfResignationId.Value);
            r.UserId = userId;
            r.DepartmentId = departmentId;
            r.NoticeDate = notice;
            r.ResignDate = endDate;
            r.Reason = txtReason.Text;

            service.UpdateResignation(r);

            Session["ResignationMessage"] = "Resignation Updated Successfully!!!";
            Response.Redirect("ResignationList.aspx");
        }

        protected string GetImage(object userId) =>
            ResolveUrl("~/admin.aspx?photo=" + Convert.ToInt32(userId));
    }
}