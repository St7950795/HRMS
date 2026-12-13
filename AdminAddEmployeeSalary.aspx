<%@ Page Title="Add Employee Salary" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminAddEmployeeSalary.aspx.cs" Inherits="HRMS_Main.Controller.AdminAddEmployeeSalary" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />

    <style>
        .salary-form-card {
            border-radius: 8px;
            border: 1px solid #e5e7eb;
            background-color: #ffffff;
        }

        .salary-field-label {
            display: block;
            font-size: 13px;
            font-weight: 500;
            color: #374151;
            margin-bottom: 6px;
        }

        .salary-input-control {
            height: 42px;
            border: 1px solid #e5e7eb;
            border-radius: 6px;
            font-size: 14px;
            color: #111827;
            background-color: #ffffff;
        }

        .salary-section-title {
            font-size: 16px;
            font-weight: 600;
            color: #1f2937;
            margin-top: 10px;
            margin-bottom: 8px;
        }

        .salary-calc-box {
            height: 40px;
            border: 1px solid #e5e7eb;
            border-radius: 6px;
            background-color: #e9ecef !important;
            color: #111827;
            font-size: 14px;
            font-weight: 500;
            padding: 6px 12px;
            cursor: not-allowed;
        }

        .btn-orange-save {
            background-color: #f26522;
            border-color: #f26522;
            color: #ffffff;
            font-weight: 500;
            font-size: 14px;
            padding: 8px 18px;
            border-radius: 6px;
        }

        .btn-orange-save:hover {
            background-color: #d95314;
            border-color: #d95314;
            color: #ffffff;
        }
    </style>

    <div class="page-wrapper">
        <div class="content">

            <div class="card salary-form-card p-4">

                <h4 class="mb-4 fw-semibold">Add Employee Salary</h4>

                <asp:Label ID="lblSuccess" runat="server"
                    CssClass="alert alert-success d-block"
                    Visible="false">
                </asp:Label>

                <asp:Label ID="lblError" runat="server"
                    CssClass="alert alert-danger d-block"
                    Visible="false">
                </asp:Label>

                <!-- Select Employee -->
                <div class="mb-3">
                    <label for="<%= ddlEmployee.ClientID %>" class="salary-field-label">Select Employee</label>
                    <asp:DropDownList ID="ddlEmployee" runat="server"
                        CssClass="form-select salary-input-control"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlEmployee_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>

                <!-- Total Salary -->
                <div class="mb-3">
                    <label for="<%= txtTotalSalary.ClientID %>" class="salary-field-label">Total Salary</label>
                    <asp:TextBox ID="txtTotalSalary" runat="server"
                        CssClass="form-control salary-input-control"
                        placeholder=""
                        oninput="calculateLiveSalary();"
                        onkeyup="calculateLiveSalary();"
                        onchange="calculateLiveSalary();" />
                </div>

                <!-- Earnings Section -->
                <h5 class="salary-section-title">Earnings</h5>
                <div class="row">
                    <asp:Repeater ID="rptEarnings" runat="server">
                        <ItemTemplate>
                            <div class="col-md-4 mb-3">
                                <label class="salary-field-label">
                                    <%# Eval("EarningName") %> (<%# Eval("EarningsPercentage", "{0:0.00}") %>%)
                                </label>
                                <input type="text"
                                       class="form-control salary-calc-box"
                                       readonly="readonly"
                                       data-percentage='<%# Eval("EarningsPercentage", "{0:0.00}") %>'
                                       value="" />
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>

                    <asp:Panel ID="pnlNoEarnings" runat="server" Visible="false" CssClass="col-12 mb-2">
                        <small class="text-muted">No earnings configured in Master Payroll for this employee's department/designation.</small>
                    </asp:Panel>
                </div>

                <!-- Deductions Section -->
                <h5 class="salary-section-title">Deductions</h5>
                <div class="row">
                    <asp:Repeater ID="rptDeductions" runat="server">
                        <ItemTemplate>
                            <div class="col-md-4 mb-3">
                                <label class="salary-field-label">
                                    <%# Eval("DeductionsName") %> (<%# Eval("DeductionPercentage", "{0:0.00}") %>%)
                                </label>
                                <input type="text"
                                       class="form-control salary-calc-box"
                                       readonly="readonly"
                                       data-percentage='<%# Eval("DeductionPercentage", "{0:0.00}") %>'
                                       value="" />
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>

                    <asp:Panel ID="pnlNoDeductions" runat="server" Visible="false" CssClass="col-12 mb-2">
                        <small class="text-muted">No deductions configured in Master Payroll for this employee's department/designation.</small>
                    </asp:Panel>
                </div>

                <!-- Save Salary Button (Bottom Right) -->
                <div class="d-flex justify-content-end mt-3">
                    <asp:Button ID="btnSaveSalary" runat="server"
                        Text="Save Salary"
                        CssClass="btn btn-orange-save"
                        OnClick="btnSaveSalary_Click" />
                </div>

            </div>

        </div>
    </div>

    <script type="text/javascript">
        // @ts-nocheck
        function calculateLiveSalary() {
    var salaryInput = document.getElementById('<%= txtTotalSalary.ClientID %>');
    if (!salaryInput) {
        return;
    }

    var rawVal = salaryInput.value.trim();
    var totalSalary = parseFloat(rawVal);
    var calcBoxes = document.querySelectorAll('.salary-calc-box');

    for (var i = 0; i < calcBoxes.length; i++) {
        var box = calcBoxes[i];
        if (rawVal === '' || isNaN(totalSalary) || totalSalary <= 0) {
            box.value = '';
        } else {
            var percentage = parseFloat(box.getAttribute('data-percentage')) || 0;
            var calculatedAmount = (totalSalary * percentage) / 100;
            box.value = calculatedAmount.toFixed(2);
        }
    }
}

window.addEventListener('load', function () {
    calculateLiveSalary();
});
</script>

</asp:Content>