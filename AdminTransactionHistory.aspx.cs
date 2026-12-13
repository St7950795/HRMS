using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI.WebControls;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Service;

namespace HRMS_Main.Controller
{
    public partial class AdminTransactionHistory : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        IAdminTransactionHistoryService historyService = new AdminTransactionHistoryService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                BindFilterDropdowns();
                BindTransactions();
            }
        }

        private void ShowMessage(string msg)
        {
            lblMessage.Text = msg;
            pnlMessage.Visible = !string.IsNullOrWhiteSpace(msg);
        }

        private void BindFilterDropdowns()
        {
            ddlDepartment.Items.Clear();
            ddlDepartment.Items.Add(new ListItem("Select Department", ""));
            foreach (string dept in historyService.GetDistinctDepartments())
            {
                ddlDepartment.Items.Add(new ListItem(dept, dept));
            }
            ddlDepartment.Items.Add(new ListItem("-", "-"));

            ddlDesignation.Items.Clear();
            ddlDesignation.Items.Add(new ListItem("Select Designation", ""));
            foreach (string desig in historyService.GetDistinctDesignations())
            {
                ddlDesignation.Items.Add(new ListItem(desig, desig));
            }
        }

        private int? GetSelectedYear()
        {
            int y;
            if (!string.IsNullOrWhiteSpace(ddlYear.SelectedValue) && int.TryParse(ddlYear.SelectedValue, out y))
            {
                return y;
            }
            return null;
        }

        private void BindTransactions()
        {
            rptTransactionHistory.DataSource = historyService.GetPayslipTransactions(
                ddlMonth.SelectedValue,
                GetSelectedYear(),
                ddlDepartment.SelectedValue,
                ddlDesignation.SelectedValue);
            rptTransactionHistory.DataBind();
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            BindTransactions();
        }

        protected void btnDeletePayslip_Click(object sender, EventArgs e)
        {
            int payslipId;
            if (!int.TryParse(hfDeletePayslipId.Value.Trim(), out payslipId) || payslipId <= 0)
            {
                return;
            }

            string msg = historyService.DeletePayslipTransaction(payslipId);
            hfDeletePayslipId.Value = string.Empty;

            BindTransactions();
            ShowMessage(msg);
        }

        protected void btnExportCsv_Click(object sender, EventArgs e)
        {
            List<PayslipTransactionItemModel> rows = historyService.GetPayslipTransactions(
                ddlMonth.SelectedValue,
                GetSelectedYear(),
                ddlDepartment.SelectedValue,
                ddlDesignation.SelectedValue);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Emp ID,Employee,Designation,Email,Phone,Department,Generated On,Month / Year,Total Salary,Net Salary");

            foreach (var r in rows)
            {
                sb.AppendLine(string.Format("\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\",\"{6}\",\"{7}\",\"{8:0.00}\",\"{9:0.00}\"",
                    r.UserId,
                    r.EmployeeName,
                    r.DesignationName,
                    r.Email,
                    r.PhoneNumber,
                    r.DepartmentName,
                    r.GeneratedDate.ToString("dd-MM-yyyy"),
                    r.MonthYearDisplay,
                    r.TotalSalary,
                    r.NetSalary));
            }

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=TransactionHistory.csv");
            Response.Charset = "";
            Response.ContentType = "text/csv";
            Response.Output.Write(sb.ToString());
            Response.Flush();
            Response.End();
        }
    }
}