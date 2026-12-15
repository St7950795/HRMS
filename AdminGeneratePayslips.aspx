<%@ Page Title="Generate Payslips for All Users" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminGeneratePayslips.aspx.cs" Inherits="HRMS_Main.Controller.AdminGeneratePayslips" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .gp-outer-wrap {
            display: flex;
            align-items: flex-start;
            justify-content: center;
            padding: 48px 15px 30px 15px;
        }

        .gp-card-box {
            width: 100%;
            max-width: 480px;
            background-color: #ffffff;
            border: 1px solid #e5e7eb;
            border-radius: 8px;
            padding: 26px 28px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.03);
        }

        .gp-label {
            display: block;
            font-size: 13px;
            font-weight: 500;
            color: #374151;
            margin-bottom: 6px;
        }

        .gp-control {
            height: 42px;
            font-size: 14px;
            color: #111827;
            border: 1px solid #e5e7eb;
            border-radius: 6px;
            background-color: #ffffff;
        }

        .gp-btn-orange {
            width: 100%;
            height: 42px;
            background-color: #f26522 !important;
            border-color: #f26522 !important;
            color: #ffffff !important;
            font-size: 14px;
            font-weight: 500;
            border-radius: 6px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
        }

        .gp-btn-orange:hover {
            background-color: #d95314 !important;
            border-color: #d95314 !important;
            color: #ffffff !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />

    <div>
        <div>
            <div class="gp-outer-wrap">
                <div class="gp-card-box">

                    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-info mb-3">
                        <asp:Label ID="lblMessage" runat="server"></asp:Label>
                    </asp:Panel>

                    <div class="mb-3">
                        <label for="ddlEmployee" class="gp-label">Select Employee</label>
                        <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="form-select gp-control">
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label for="ddlMonth" class="gp-label">Select Month</label>
                        <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-select gp-control">
                            <asp:ListItem Text="-- Select Month --" Value="" />
                            <asp:ListItem Text="January" Value="January" />
                            <asp:ListItem Text="February" Value="February" />
                            <asp:ListItem Text="March" Value="March" />
                            <asp:ListItem Text="April" Value="April" />
                            <asp:ListItem Text="May" Value="May" />
                            <asp:ListItem Text="June" Value="June" />
                            <asp:ListItem Text="July" Value="July" />
                            <asp:ListItem Text="August" Value="August" />
                            <asp:ListItem Text="September" Value="September" />
                            <asp:ListItem Text="October" Value="October" />
                            <asp:ListItem Text="November" Value="November" />
                            <asp:ListItem Text="December" Value="December" />
                        </asp:DropDownList>
                    </div>

                    <div class="mb-4">
                        <label for="txtYear" class="gp-label">Enter Year</label>
                        <asp:TextBox ID="txtYear" runat="server" CssClass="form-control gp-control" Text="2026" />
                    </div>

                    <div>
                        <asp:LinkButton ID="btnGeneratePayslips" runat="server"
                            CssClass="btn gp-btn-orange"
                            OnClick="btnGeneratePayslips_Click">
                            <i class="ti ti-file-text fs-16"></i>
                            <span>Generate Payslips</span>
                        </asp:LinkButton>
                    </div>

                </div>
            </div>
        </div>
    </div>

    <asp:Panel ID="pnlGeneratedPayslips" runat="server" Visible="false" CssClass="mx-auto mb-4">
        <h3 class="mb-3">Payslip Details for Selected Period</h3>
        <asp:PlaceHolder ID="phNoGeneratedPayslips" runat="server" Visible="false">
            <p>No payslips found for the selected employee and period.</p>
        </asp:PlaceHolder>
        <asp:Repeater ID="rptGeneratedPayslips" runat="server" EnableViewState="false">
            <ItemTemplate>
                <section class="card mb-3">
                    <div class="card-header">
                        <h4 class="mb-1"><%#: Eval("EmployeeName") %></h4>
                        <div class="text-muted">Payslip #<%#: Eval("PayslipId") %> · <%#: Eval("Month") %> <%#: Eval("Year") %></div>
                    </div>
                    <div class="card-body">
                        <dl class="row mb-0">
                            <dt class="col-sm-3">Employee ID</dt><dd class="col-sm-3"><%#: Eval("UserId") %></dd>
                            <dt class="col-sm-3">Generated On</dt><dd class="col-sm-3"><%#: Eval("GeneratedOn", "{0:dd MMM yyyy HH:mm}") %></dd>
                            <dt class="col-sm-3">Department</dt><dd class="col-sm-3"><%#: Eval("DepartmentName") %></dd>
                            <dt class="col-sm-3">Designation</dt><dd class="col-sm-3"><%#: Eval("DesignationName") %></dd>
                            <dt class="col-sm-3">Email</dt><dd class="col-sm-9 text-break"><%#: Eval("Email") %></dd>
                            <dt class="col-sm-3">Salary</dt><dd class="col-sm-3"><%#: Eval("TotalSalary", "{0:N2}") %></dd>
                            <dt class="col-sm-3">Net Salary</dt><dd class="col-sm-3"><%#: Eval("NetSalary", "{0:N2}") %></dd>
                            <dt class="col-sm-3">Earnings</dt>
                            <dd class="col-sm-3"><div style="white-space: pre-line"><%#: Eval("Earnings") %></div><strong><%#: Eval("TotalEarnings", "{0:N2}") %></strong></dd>
                            <dt class="col-sm-3">Deductions</dt>
                            <dd class="col-sm-3"><div style="white-space: pre-line"><%#: Eval("Deductions") %></div><strong><%#: Eval("TotalDeductions", "{0:N2}") %></strong></dd>
                        </dl>
                    </div>
                </section>
            </ItemTemplate>
        </asp:Repeater>
    </asp:Panel>

</asp:Content>