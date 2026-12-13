using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.IService;
using HRMS_Main.Service;

namespace HRMS_Main.Controller
{
    public partial class AdminEmployeeSalaryList : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        IAdminEmployeeSalaryListService salaryListService = new AdminEmployeeSalaryListService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                BindSalaryList();
            }
        }

        private void ShowMessage(string msg)
        {
            lblMessage.Text = msg;
            pnlMessage.Visible = !string.IsNullOrWhiteSpace(msg);
        }

        private void BindSalaryList()
        {
            rptEmployeeSalaries.DataSource = salaryListService.GetEmployeeSalaries(null, null, null);
            rptEmployeeSalaries.DataBind();
        }

        protected void btnDeleteSalary_Click(object sender, EventArgs e)
        {
            int salaryId;
            if (!int.TryParse(hfDeleteSalaryId.Value.Trim(), out salaryId) || salaryId <= 0)
            {
                return;
            }

            string msg = salaryListService.DeleteEmployeeSalary(salaryId);
            hfDeleteSalaryId.Value = string.Empty;

            BindSalaryList();
            ShowMessage(msg);
        }

        protected void btnGeneratePayslips_Click(object sender, EventArgs e)
        {
            string rawIds = hfSelectedUserIds.Value.Trim();
            if (string.IsNullOrWhiteSpace(rawIds))
            {
                ShowMessage("Please select at least one employee.");
                return;
            }

            string[] idParts = rawIds.Split(',');
            string monthName = DateTime.Now.ToString("MMMM");
            int yearNum = DateTime.Now.Year;
            int generatedCount = 0;

            foreach (string idStr in idParts)
            {
                int userId;
                if (int.TryParse(idStr.Trim(), out userId) && userId > 0)
                {
                    string filePath = "/Payslips/Payslip_" + userId + "_" + monthName + "_" + yearNum + ".pdf";
                    salaryListService.GeneratePayslipForUser(userId, monthName, yearNum, filePath);
                    generatedCount++;
                }
            }

            hfSelectedUserIds.Value = string.Empty;
            BindSalaryList();
            ShowMessage(generatedCount + " Payslip(s) generated successfully for " + monthName + " " + yearNum + ".");
        }

        protected void rptEmployeeSalaries_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "SinglePayslip")
            {
                int userId = Convert.ToInt32(e.CommandArgument);
                string monthName = DateTime.Now.ToString("MMMM");
                int yearNum = DateTime.Now.Year;
                string filePath = "/Payslips/Payslip_" + userId + "_" + monthName + "_" + yearNum + ".pdf";

                string msg = salaryListService.GeneratePayslipForUser(userId, monthName, yearNum, filePath);
                BindSalaryList();
                ShowMessage(msg);
            }
        }
    }
}