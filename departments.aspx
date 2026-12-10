<%@ Page Title="Departments" Language="C#" MasterPageFile="~/Admin.Master" Inherits="HRMS_Main.Controllers.DashboardPage" %>
<asp:Content ID="DepartmentContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <% if (IsAdmin) { %>
        <asp:HiddenField ID="DashboardToken" runat="server" />
        <div class="d-flex align-items-center justify-content-between page-breadcrumb mb-3">
            <h2 class="mb-1">Departments</h2>
            <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign Out" CssClass="btn btn-white" OnClick="SignOut_Click" />
        </div>
        <% if (!String.IsNullOrEmpty(DashboardMessage)) { %>
            <div class="alert bg-secondary-transparent" role="status"><%: DashboardMessage %></div>
        <% } %>
        <div class="card">
            <div class="card-header"><h5>Add Department</h5></div>
            <div class="card-body">
                <asp:Label runat="server" AssociatedControlID="DepartmentName" CssClass="form-label" Text="Department Name" />
                <asp:TextBox ID="DepartmentName" runat="server" CssClass="form-control mb-3" MaxLength="150" />
                <asp:Button ID="AddDepartmentButton" runat="server" Text="Add Department" CssClass="btn btn-primary" OnClick="AddDepartment_Click" />
            </div>
        </div>
        <div class="card">
            <div class="table-responsive">
                <table class="table">
                    <thead><tr><th>Department</th><th>Status</th></tr></thead>
                    <tbody>
                        <asp:Repeater ID="DepartmentRows" runat="server" ItemType="HRMS_Main.ViewModels.DepartmentRow">
                            <ItemTemplate><tr><td><%#: Item.Name %></td><td><%#: Item.Status %></td></tr></ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
        </div>
    <% } else if (!String.IsNullOrEmpty(DashboardMessage)) { %>
        <div class="alert alert-danger" role="alert"><%: DashboardMessage %></div>
    <% } %>
</asp:Content>