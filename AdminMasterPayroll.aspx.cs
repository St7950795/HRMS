using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.IService;
using HRMS_Main.Model;
using HRMS_Main.Service;

namespace HRMS_Main.Controller
{
    public class MasterPayrollRowItem
    {
        public int Id { get; set; }
        public int TypeId { get; set; }
        public string Name { get; set; }
        public string PercentageText { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DesignationId { get; set; }
        public string DesignationName { get; set; }
    }

    public partial class AdminMasterPayroll : HRMS_Main.Controllers.DashboardPage
    {
        protected override string RequiredRole => "Admin";

        IMasterPayrollService payrollService = new MasterPayrollService();
        string cs = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

        protected global::System.Web.UI.HtmlControls.HtmlButton btnEarningGroup;
        protected global::System.Web.UI.HtmlControls.HtmlButton btnDeductionGroup;

        private string CurrentAdminName =>
            !string.IsNullOrWhiteSpace(SignedInProfile?.Name)
                ? SignedInProfile.Name.Trim()
                : "Admin";

        public string CurrentMode
        {
            get
            {
                return ViewState["CurrentMode"] == null
                    ? "EarningType"
                    : ViewState["CurrentMode"].ToString();
            }
            set { ViewState["CurrentMode"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SignedInProfile == null) return;

            if (!IsPostBack)
            {
                CurrentMode = "EarningType";
                BindDepartmentsAndDesignations();
                ApplyModeAndBind();
            }
            else
            {
                ApplyModeLabelsOnly();
            }
        }

        public bool IsEarningSection()
        {
            return CurrentMode == "EarningType" || CurrentMode == "Earning";
        }

        public bool IsRuleMode()
        {
            return CurrentMode == "Earning" || CurrentMode == "Deduction";
        }

        private void ShowMessage(string msg)
        {
            lblMessage.Text = msg;
            pnlMessage.Visible = !string.IsNullOrWhiteSpace(msg);
        }

        protected void SwitchMode_Command(object sender, CommandEventArgs e)
        {
            CurrentMode = e.CommandName;
            pnlMessage.Visible = false;
            ApplyModeAndBind();
        }

        private void ApplyModeLabelsOnly()
        {
            bool isEarning = IsEarningSection();
            bool isRule = IsRuleMode();

            if (btnEarningGroup != null)
            {
                btnEarningGroup.Attributes["class"] = isEarning
                    ? "dropdown-toggle mp-tab-btn mp-active"
                    : "dropdown-toggle mp-tab-btn";
            }

            if (btnDeductionGroup != null)
            {
                btnDeductionGroup.Attributes["class"] = !isEarning
                    ? "dropdown-toggle mp-tab-btn mp-active"
                    : "dropdown-toggle mp-tab-btn";
            }

            phTypeHeaders.Visible = !isRule;
            phRuleHeaders.Visible = isRule;

            if (CurrentMode == "EarningType")
            {
                lblTopAddText.Text = "Add Earning Type";
                lblTypeColHeader.Text = "Earning Type Name";
                lblAddTypeModalTitle.Text = "Add Earning Type";
                lblAddTypeFieldLabel.Text = "Earning Name";
                btnSaveAddType.Text = "Add Earning Type";
                lblEditTypeModalTitle.Text = "Edit Earning Type";
                lblEditTypeFieldLabel.Text = "Earning Name";
                btnSaveEditType.Text = "Save Changes";
            }
            else if (CurrentMode == "Earning")
            {
                lblTopAddText.Text = "Add Earning";
                lblRuleNameHeader.Text = "Earning";
                lblRulePctHeader.Text = "Earning Percentage";
                lblAddRuleModalTitle.Text = "Add Earning";
                lblAddRuleNameLabel.Text = "Earning Name";
                lblAddRulePctLabel.Text = "Earning Percentage";
                btnSaveAddRule.Text = "Add Earning";
                lblEditRuleModalTitle.Text = "Edit Earning";
                lblEditRuleNameLabel.Text = "Earning Name";
                lblEditRulePctLabel.Text = "Earning Percentage";
                btnSaveEditRule.Text = "Save Changes";
            }
            else if (CurrentMode == "DeductionType")
            {
                lblTopAddText.Text = "Add Deduction Type";
                lblTypeColHeader.Text = "Deduction Type Name";
                lblAddTypeModalTitle.Text = "Add Deduction Type";
                lblAddTypeFieldLabel.Text = "Deduction Name";
                btnSaveAddType.Text = "Add Deduction Type";
                lblEditTypeModalTitle.Text = "Edit Deduction Type";
                lblEditTypeFieldLabel.Text = "Deduction Name";
                btnSaveEditType.Text = "Save Changes";
            }
            else if (CurrentMode == "Deduction")
            {
                lblTopAddText.Text = "Add Deduction";
                lblRuleNameHeader.Text = "Deduction";
                lblRulePctHeader.Text = "Deduction Percentage";
                lblAddRuleModalTitle.Text = "Add Deduction";
                lblAddRuleNameLabel.Text = "Deduction Name";
                lblAddRulePctLabel.Text = "Deduction Percentage";
                btnSaveAddRule.Text = "Add Deduction";
                lblEditRuleModalTitle.Text = "Edit Deduction";
                lblEditRuleNameLabel.Text = "Deduction Name";
                lblEditRulePctLabel.Text = "Deduction Percentage";
                btnSaveEditRule.Text = "Save Changes";
            }
        }

        private void BindDepartmentsAndDesignations()
        {
            var depts = payrollService.GetDepartments();

            ddlAddRuleDept.DataSource = depts;
            ddlAddRuleDept.DataTextField = "Name";
            ddlAddRuleDept.DataValueField = "DepartmentId";
            ddlAddRuleDept.DataBind();
            ddlAddRuleDept.Items.Insert(0, new ListItem("Select a Department", ""));

            ddlEditRuleDept.DataSource = depts;
            ddlEditRuleDept.DataTextField = "Name";
            ddlEditRuleDept.DataValueField = "DepartmentId";
            ddlEditRuleDept.DataBind();
            ddlEditRuleDept.Items.Insert(0, new ListItem("Select a Department", ""));

            ddlAddRuleDesig.Items.Clear();
            ddlEditRuleDesig.Items.Clear();

            ddlAddRuleDesig.Items.Add(new ListItem("Select a Designation", ""));
            ddlEditRuleDesig.Items.Add(new ListItem("Select a Designation", ""));

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("SELECT DesignationId, DepartmentId, Name FROM Designations ORDER BY Name", con);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string id = dr["DesignationId"].ToString();
                        string deptId = dr["DepartmentId"].ToString();
                        string name = dr["Name"].ToString();

                        ListItem addItem = new ListItem(name, id);
                        addItem.Attributes["data-deptid"] = deptId;
                        ddlAddRuleDesig.Items.Add(addItem);

                        ListItem editItem = new ListItem(name, id);
                        editItem.Attributes["data-deptid"] = deptId;
                        ddlEditRuleDesig.Items.Add(editItem);
                    }
                }
            }
        }

        private void BindRuleTypeDropdowns()
        {
            if (CurrentMode == "Deduction" || CurrentMode == "DeductionType")
            {
                var dTypes = payrollService.GetDeductionTypes();
                ddlAddRuleType.DataSource = dTypes;
                ddlAddRuleType.DataTextField = "DeductionsName";
                ddlAddRuleType.DataValueField = "DeductionTypeId";
                ddlAddRuleType.DataBind();
                ddlAddRuleType.Items.Insert(0, new ListItem("Select a Deduction", ""));

                ddlEditRuleType.DataSource = dTypes;
                ddlEditRuleType.DataTextField = "DeductionsName";
                ddlEditRuleType.DataValueField = "DeductionTypeId";
                ddlEditRuleType.DataBind();
                ddlEditRuleType.Items.Insert(0, new ListItem("Select a Deduction", ""));
            }
            else
            {
                var eTypes = payrollService.GetEarningTypes();
                ddlAddRuleType.DataSource = eTypes;
                ddlAddRuleType.DataTextField = "EarningName";
                ddlAddRuleType.DataValueField = "EarntypeId";
                ddlAddRuleType.DataBind();
                ddlAddRuleType.Items.Insert(0, new ListItem("Select an Earning", ""));

                ddlEditRuleType.DataSource = eTypes;
                ddlEditRuleType.DataTextField = "EarningName";
                ddlEditRuleType.DataValueField = "EarntypeId";
                ddlEditRuleType.DataBind();
                ddlEditRuleType.Items.Insert(0, new ListItem("Select an Earning", ""));
            }
        }

        private void ApplyModeAndBind()
        {
            ApplyModeLabelsOnly();
            BindRuleTypeDropdowns();

            List<MasterPayrollRowItem> rows = new List<MasterPayrollRowItem>();

            if (CurrentMode == "EarningType")
            {
                foreach (var item in payrollService.GetEarningTypes())
                {
                    rows.Add(new MasterPayrollRowItem
                    {
                        Id = item.EarntypeId,
                        TypeId = item.EarntypeId,
                        Name = item.EarningName,
                        PercentageText = ""
                    });
                }
            }
            else if (CurrentMode == "Earning")
            {
                foreach (var item in payrollService.GetEarnings())
                {
                    rows.Add(new MasterPayrollRowItem
                    {
                        Id = item.EarningsId,
                        TypeId = item.EarntypeId,
                        Name = item.EarningName,
                        PercentageText = item.EarningsPercentage.ToString("0.##"),
                        DepartmentId = item.DepartmentId,
                        DepartmentName = item.DepartmentName,
                        DesignationId = item.DesignationId,
                        DesignationName = item.DesignationName
                    });
                }
            }
            else if (CurrentMode == "DeductionType")
            {
                foreach (var item in payrollService.GetDeductionTypes())
                {
                    rows.Add(new MasterPayrollRowItem
                    {
                        Id = item.DeductionTypeId,
                        TypeId = item.DeductionTypeId,
                        Name = item.DeductionsName,
                        PercentageText = ""
                    });
                }
            }
            else if (CurrentMode == "Deduction")
            {
                foreach (var item in payrollService.GetDeductions())
                {
                    rows.Add(new MasterPayrollRowItem
                    {
                        Id = item.DeductionId,
                        TypeId = item.DeductionTypeId,
                        Name = item.DeductionsName,
                        PercentageText = item.DeductionPercentage.ToString("0.##"),
                        DepartmentId = item.DepartmentId,
                        DepartmentName = item.DepartmentName,
                        DesignationId = item.DesignationId,
                        DesignationName = item.DesignationName
                    });
                }
            }

            rptMasterPayroll.DataSource = rows;
            rptMasterPayroll.DataBind();
        }

        protected void btnSaveAddType_Click(object sender, EventArgs e)
        {
            string name = txtAddTypeName.Text.Trim();
            string msg = CurrentMode == "DeductionType"
                ? payrollService.AddDeductionType(name)
                : payrollService.AddEarningType(name);

            txtAddTypeName.Text = string.Empty;
            ApplyModeAndBind();
            ShowMessage(msg);
        }

        protected void btnSaveEditType_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(hfEditTypeId.Value, out id))
            {
                ShowMessage("Invalid record selected for edit.");
                return;
            }

            string name = txtEditTypeName.Text.Trim();
            string msg = CurrentMode == "DeductionType"
                ? payrollService.UpdateDeductionType(id, name)
                : payrollService.UpdateEarningType(id, name);

            ApplyModeAndBind();
            ShowMessage(msg);
        }

        protected void btnSaveAddRule_Click(object sender, EventArgs e)
        {
            int typeId, deptId, desigId;
            decimal pct;

            if (!int.TryParse(ddlAddRuleType.SelectedValue, out typeId) ||
                !int.TryParse(ddlAddRuleDept.SelectedValue, out deptId) ||
                !int.TryParse(ddlAddRuleDesig.SelectedValue, out desigId))
            {
                ShowMessage("Please select Type, Department, and Designation.");
                return;
            }

            if (!decimal.TryParse(txtAddRulePct.Text.Trim(), out pct))
            {
                ShowMessage("Please enter a valid percentage.");
                return;
            }

            string admin = CurrentAdminName;

            string msg = CurrentMode == "Deduction"
                ? payrollService.AddDeduction(typeId, pct, deptId, desigId, admin)
                : payrollService.AddEarning(typeId, pct, deptId, desigId, admin);

            ApplyModeAndBind();
            ShowMessage(msg);
        }

        protected void btnSaveEditRule_Click(object sender, EventArgs e)
        {
            int id, typeId, deptId, desigId;
            decimal pct;

            if (!int.TryParse(hfEditRuleId.Value, out id) ||
                !int.TryParse(ddlEditRuleType.SelectedValue, out typeId) ||
                !int.TryParse(ddlEditRuleDept.SelectedValue, out deptId))
            {
                ShowMessage("Please select valid Type and Department.");
                return;
            }

            if (!int.TryParse(ddlEditRuleDesig.SelectedValue, out desigId))
            {
                int.TryParse(hfEditRuleDesigId.Value, out desigId);
            }

            if (desigId <= 0)
            {
                ShowMessage("Please select a valid Designation.");
                return;
            }

            if (!decimal.TryParse(txtEditRulePct.Text.Trim(), out pct))
            {
                ShowMessage("Please enter a valid percentage.");
                return;
            }

            string admin = CurrentAdminName;

            string msg = CurrentMode == "Deduction"
                ? payrollService.UpdateDeduction(id, typeId, pct, deptId, desigId, admin)
                : payrollService.UpdateEarning(id, typeId, pct, deptId, desigId, admin);

            ApplyModeAndBind();
            ShowMessage(msg);
        }

        protected void rptMasterPayroll_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteItem")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                string msg;

                if (CurrentMode == "EarningType")
                    msg = payrollService.DeleteEarningType(id);
                else if (CurrentMode == "Earning")
                    msg = payrollService.DeleteEarning(id);
                else if (CurrentMode == "DeductionType")
                    msg = payrollService.DeleteDeductionType(id);
                else
                    msg = payrollService.DeleteDeduction(id);

                ApplyModeAndBind();
                ShowMessage(msg);
            }
        }
    }
}