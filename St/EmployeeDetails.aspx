<%@ Page Title="Employee Details" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" Inherits="HRMS_Main.PageHandlers.EmployeeDetailsController" %>
<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2 class="mb-3">Employee Details</h2>
    <div class="card mb-3">
        <div class="card-body">
            <asp:Label runat="server" AssociatedControlID="Employee" CssClass="form-label" Text="Employee" />
            <asp:DropDownList ID="Employee" runat="server" DataTextField="DisplayName" DataValueField="UserId"
                CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Employee_Changed" />
        </div>
    </div>
    <asp:Repeater ID="Details" runat="server">
        <ItemTemplate>
            <div class="card">
                <div class="card-header d-flex align-items-center gap-3">
                    <img src='<%# Eval("UserId", "?photo={0}") %>' class="rounded-circle" width="72" height="72"
                         style="object-fit: cover" alt="Employee photo" visible='<%# Convert.ToString(Eval("Status")) == "Active" %>' runat="server" />
                    <h4 class="mb-0"><%#: Eval("FullName") %></h4>
                </div>
                <div class="card-body">
                    <dl class="row mb-0 text-break">
                        <dt class="col-sm-4">Employee ID</dt><dd class="col-sm-8"><%#: Eval("UserId") %></dd>
                        <dt class="col-sm-4">Email</dt><dd class="col-sm-8"><%#: Eval("Email") %></dd>
                        <dt class="col-sm-4">Phone</dt><dd class="col-sm-8"><%#: Eval("PhoneNumber") %></dd>
                        <dt class="col-sm-4">Role</dt><dd class="col-sm-8"><%#: Eval("RoleName") %></dd>
                        <dt class="col-sm-4">Department</dt><dd class="col-sm-8"><%#: Eval("Department") %></dd>
                        <dt class="col-sm-4">Designation</dt><dd class="col-sm-8"><%#: Eval("Designation") %></dd>
                        <dt class="col-sm-4">Reporting manager</dt><dd class="col-sm-8"><%#: Eval("ReportingManager") %></dd>
                        <dt class="col-sm-4">Joining date</dt><dd class="col-sm-8"><%#: Eval("DateOfJoining", "{0:dd MMM yyyy}") %></dd>
                        <dt class="col-sm-4">Status</dt><dd class="col-sm-8"><%#: Eval("Status") %></dd>
                    </dl>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</asp:Content>
