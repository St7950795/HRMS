using System;
using HRMS_Main.Interface;
using HRMS_Main.Models;
using HRMS_Main.Service;

namespace HRMS_Main
{
    public partial class AddResignation : HRMS_Main.Controllers.FmPage
    {
        protected override string RequiredRole => "Admin";
        IResignationService service = new ResignationService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlEmployee.DataSource = service.GetEmployees();
                ddlEmployee.DataTextField = "FullName";
                ddlEmployee.DataValueField = "UserId";
                ddlEmployee.DataBind();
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
            if (ddlEmployee.SelectedValue == "")
            {
                ClientScript.RegisterStartupScript(this.GetType(), "msg",
                    "alert('Please select an employee.');", true);
                return;
            }

            if (txtNoticeDate.Text == "" || txtResignDate.Text == "" || txtReason.Text == "")
            {
                ClientScript.RegisterStartupScript(this.GetType(), "msg",
                    "alert('Please fill all fields.');", true);
                return;
            }

            int userId = selectedUserId;

            DateTime noticeDate = notice;
            DateTime resignDate = endDate;

            if (resignDate < noticeDate)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "msg",
                    "alert('Resignation Date cannot be before Notice Date.');", true);
                return;
            }

            int departmentId = service.GetDepartmentIdByUser(userId);

            if (departmentId == 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "msg",
                    "alert('Selected employee has no department.');", true);
                return;
            }

            Resignation r = new Resignation();
            r.UserId = userId;
            r.DepartmentId = departmentId;
            r.NoticeDate = noticeDate;
            r.ResignDate = resignDate;
            r.Reason = txtReason.Text;

            service.AddResignation(r);

            string employeeEmail = service.GetEmployeeEmail(userId);

            if (employeeEmail != null && employeeEmail != "")
            {
                service.SendResignationEmail(
                    employeeEmail,
                    ddlEmployee.SelectedItem.Text,
                    r.NoticeDate,
                    r.ResignDate,
                    r.Reason
                );
            }

            Session["ResignationMessage"] = "Resignation Added Successfully!!!";
            Response.Redirect("ResignationList.aspx");
        }

    }
}