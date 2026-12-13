using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Service;

namespace HRMS_Main.Controller
{
    public partial class AdminAddEmployeeSalary : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        IAdminEmployeeSalaryService salaryService = new AdminEmployeeSalaryService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                BindEmployees();
                BindDefaultMasterRules();
            }
        }

        private void HideMessages()
        {
            lblSuccess.Visible = false;
            lblError.Visible = false;
            lblSuccess.Text = string.Empty;
            lblError.Text = string.Empty;
        }

        private void ShowSuccess(string message)
        {
            lblError.Visible = false;
            lblSuccess.Text = message;
            lblSuccess.Visible = true;
        }

        private void ShowError(string message)
        {
            lblSuccess.Visible = false;
            lblError.Text = message;
            lblError.Visible = true;
        }

        private void BindEmployees()
        {
            ddlEmployee.DataSource = salaryService.GetEmployees();
            ddlEmployee.DataTextField = "EmployeeName";
            ddlEmployee.DataValueField = "UserId";
            ddlEmployee.DataBind();

            ddlEmployee.Items.Insert(0, new ListItem("-- Select Employee --", ""));
        }

        private void BindDefaultMasterRules()
        {
            List<SalaryEarningItemModel> earnings = salaryService.GetMasterEarningsPreview();
            rptEarnings.DataSource = earnings;
            rptEarnings.DataBind();
            pnlNoEarnings.Visible = earnings.Count == 0;

            List<SalaryDeductionItemModel> deductions = salaryService.GetMasterDeductionsPreview();
            rptDeductions.DataSource = deductions;
            rptDeductions.DataBind();
            pnlNoDeductions.Visible = deductions.Count == 0;
        }

        // Load selected employee's exact Department & Designation rules from Master Payroll
        protected void ddlEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            HideMessages();

            if (string.IsNullOrWhiteSpace(ddlEmployee.SelectedValue))
            {
                BindDefaultMasterRules();
                return;
            }

            int userId = Convert.ToInt32(ddlEmployee.SelectedValue);
            decimal currentSalary = 0m;
            decimal.TryParse(txtTotalSalary.Text.Trim(), out currentSalary);

            EmployeeSalaryCalculationResultModel calc =
                salaryService.GetEmployeeSalaryBreakdown(userId, currentSalary);

            if (!string.IsNullOrWhiteSpace(calc.Message))
            {
                ShowError(calc.Message);
                return;
            }

            rptEarnings.DataSource = calc.Earnings;
            rptEarnings.DataBind();
            pnlNoEarnings.Visible = calc.Earnings.Count == 0;

            rptDeductions.DataSource = calc.Deductions;
            rptDeductions.DataBind();
            pnlNoDeductions.Visible = calc.Deductions.Count == 0;
        }

        // Save Salary into EmployeeSalaries, EmployeeEarnings, and EmployeeDeductions
        protected void btnSaveSalary_Click(object sender, EventArgs e)
        {
            HideMessages();

            if (string.IsNullOrWhiteSpace(ddlEmployee.SelectedValue))
            {
                ShowError("Please select an Employee.");
                return;
            }

            decimal totalSalary;
            if (!decimal.TryParse(txtTotalSalary.Text.Trim(), out totalSalary) || totalSalary <= 0)
            {
                ShowError("Please enter a valid Total Salary greater than zero.");
                return;
            }

            int userId = Convert.ToInt32(ddlEmployee.SelectedValue);
            string msg = salaryService.AddEmployeeSalary(userId, totalSalary);

            if (msg.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                ShowSuccess(msg);
                ddlEmployee.SelectedIndex = 0;
                txtTotalSalary.Text = string.Empty;
                BindDefaultMasterRules();
            }
            else
            {
                ShowError(msg);
            }
        }
    }
}