using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using HRMS_Main.Service;
using System.Data;

namespace HRMS_Main
{
    public partial class TerminationList : HRMS_Main.Controllers.FmPage
    {
        protected override string RequiredRole => "Admin";
        ITerminationService terminationService = new TerminationService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEmployees();
                LoadTerminations();

                // message saved before the redirect
                if (Session["TerminationMessage"] != null)
                {
                    ShowMessage(Session["TerminationMessage"].ToString());
                    Session["TerminationMessage"] = null;
                }
            }
        }

        private void LoadEmployees()
        {
            DataTable dt = terminationService.GetEmployees();

            foreach (DataRow row in dt.Rows)
            {
                
                ddlEmployee.Items.Add(new ListItem(row[1].ToString(), row[0].ToString()));
            }
        }

        private void LoadTerminations()
        {
            rptTerminations.DataSource = terminationService.GetAllTerminations();
            rptTerminations.DataBind();
        }

        
       protected string GetImage(object userId) =>
            ResolveUrl("~/admin.aspx?photo=" + Convert.ToInt32(userId));

        
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(ddlEmployee.SelectedValue, out int selectedUserId) ||
                !TryFmDate(txtNoticeDate.Text, out DateTime notice) ||
                !TryFmDate(txtResignDate.Text, out DateTime endDate) || endDate < notice ||
                string.IsNullOrWhiteSpace(txtReason.Text) || txtReason.Text.Length > 500)
            {
                ShowFmMessage("Select an employee and enter a reason and valid notice and end dates.");
                return;
            }
            Termination t = new Termination();
            t.UserId = selectedUserId;
            t.TerminationType = ddlType.SelectedValue;
            t.NoticeDate = notice;
            t.ResignDate = endDate;
            t.Reason = txtReason.Text.Trim();

            if (hfTerminationId.Value == "")
            {
                terminationService.AddTermination(t);

                string employeeEmail = terminationService.GetEmployeeEmail(t.UserId);

                if (employeeEmail != "")
                {
                    terminationService.SendTerminationEmail(
                        employeeEmail,
                        ddlEmployee.SelectedItem.Text,
                        t.TerminationType,
                        t.NoticeDate,
                        t.ResignDate,
                        t.Reason
                    );
                }

                Session["TerminationMessage"] = "Termination Added Successfully!!!";
            }
            else
            {
                t.TerminationId = int.Parse(hfTerminationId.Value);
                terminationService.UpdateTermination(t);
                Session["TerminationMessage"] = "Termination Updated Successfully!!!";
            }

            Response.Redirect("TerminationList.aspx");
        }

       
        protected void rptTerminations_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = int.Parse(e.CommandArgument.ToString());

            if (e.CommandName == "Edit")
            {
                Termination t = terminationService.GetTerminationById(id);

                hfTerminationId.Value = t.TerminationId.ToString();
                ddlEmployee.SelectedValue = t.UserId.ToString();
                ddlType.SelectedValue = t.TerminationType;
                txtNoticeDate.Text = t.NoticeDate.ToString("yyyy-MM-dd");
                txtResignDate.Text = t.ResignDate.ToString("yyyy-MM-dd");
                txtReason.Text = t.Reason;
                btnSubmit.Text = "Save Changes";

               
                ClientScript.RegisterStartupScript(this.GetType(), "openEdit",
                    "window.addEventListener('load', function () {" +
                    "document.getElementById('modalTitle').innerText = 'Edit Termination';" +
                    "bootstrap.Modal.getOrCreateInstance(document.getElementById('terminationModal')).show();" +
                    "});", true);
            }

            if (e.CommandName == "Delete")
            {
                terminationService.DeleteTermination(id);
                Session["TerminationMessage"] = "Termination Deleted Successfully!!!";
                Response.Redirect("TerminationList.aspx");
            }
        }

        private void ShowMessage(string message)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "msg",
                "alert('" + message + "');", true);
        }
    }
}