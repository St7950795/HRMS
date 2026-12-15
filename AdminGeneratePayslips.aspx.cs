using System;
using System.Web.UI.WebControls;
using HRMS_Main.IService;
using HRMS_Main.Service;

namespace HRMS_Main.Controller
{
    public partial class AdminGeneratePayslips : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        protected Panel pnlGeneratedPayslips;
        protected Repeater rptGeneratedPayslips;
        protected PlaceHolder phNoGeneratedPayslips;

        IAdminGeneratePayslipService payslipService = new AdminGeneratePayslipService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                BindEmployees();
                txtYear.Text = DateTime.Today.Year.ToString();
            }
        }

        private void ShowMessage(string msg)
        {
            lblMessage.Text = msg;
            pnlMessage.Visible = !string.IsNullOrWhiteSpace(msg);
        }

        private void BindEmployees()
        {
            ddlEmployee.DataSource = payslipService.GetEmployeesForPayslip();
            ddlEmployee.DataTextField = "EmployeeName";
            ddlEmployee.DataValueField = "UserId";
            ddlEmployee.DataBind();

            ddlEmployee.Items.Insert(0, new ListItem("All Employees", "0"));
            ddlEmployee.Items.Insert(0, new ListItem("-- Select Employee --", ""));
        }

        protected void btnGeneratePayslips_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ddlEmployee.SelectedValue))
            {
                ShowMessage("Please select an employee or All Employees.");
                return;
            }

            if (string.IsNullOrWhiteSpace(ddlMonth.SelectedValue))
            {
                ShowMessage("Please select a month.");
                return;
            }

            int year;
            if (!int.TryParse(txtYear.Text.Trim(), out year) || year < 2000 || year > 2100)
            {
                ShowMessage("Please enter a valid year.");
                return;
            }

            string selectedEmpVal = ddlEmployee.SelectedValue;
            int? targetUserId = selectedEmpVal == "0" ? (int?)null : Convert.ToInt32(selectedEmpVal);

            string msg = payslipService.GeneratePayslips(targetUserId, ddlMonth.SelectedValue, year);
            ShowMessage(msg);

            var payslips = payslipService.GetGeneratedPayslips(targetUserId, ddlMonth.SelectedValue, year);
            rptGeneratedPayslips.DataSource = payslips;
            rptGeneratedPayslips.DataBind();
            pnlGeneratedPayslips.Visible = true;
            phNoGeneratedPayslips.Visible = payslips.Rows.Count == 0;
        }
    }
}