<%@ Page Title="Departments" Language="C#" AutoEventWireup="true" MasterPageFile="~/Admin.Master" Inherits="HRMS_Main.PageHandlers.DepartmentController" %>
<asp:Content ID="DepartmentContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <% if (IsAdmin) { %>
        <asp:HiddenField ID="ContentPageToken" runat="server" />
        <div class="d-flex align-items-center justify-content-between page-breadcrumb mb-3">
            <h2 class="mb-1">Departments</h2>
            <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign Out" CssClass="btn btn-white" OnClick="SignOut_Click" />
        </div>
        <% if (!String.IsNullOrEmpty(DashboardMessage)) { %>
            <div class="alert bg-secondary-transparent" role="status"><%: DashboardMessage %></div>
        <% } %>
        <div class="card">
            <div class="card-header"><h5>Add Department</h5></div>
            <asp:Label ID="Result" runat="server" Visible="false" role="status" />
            <div class="card-body">
                <asp:Label runat="server" AssociatedControlID="NameInput" CssClass="form-label" Text="Department Name" />
                <asp:TextBox ID="NameInput" runat="server" CssClass="form-control mb-3" MaxLength="150" />
                <asp:Button ID="SaveButton" runat="server" Text="Add Department" CssClass="btn btn-primary" OnClick="AddDepartment_Click" />
            <asp:Button ID="CancelEdit" runat="server" Text="Cancel" Visible="false" CssClass="btn btn-light" OnClick="Cancel_Click" />
            </div>
        </div>
        <div class="card">
            <div class="table-responsive">
                <table class="table">
                    <thead><tr><th>Department</th><th>Status</th><th scope="col">Actions</th></tr></thead>
                    <tbody>
                        <asp:Repeater ID="Rows" OnItemCommand="Rows_Command" runat="server" ItemType="HRMS_Main.PageHandlers.DepartmentModel">
                            <ItemTemplate><tr><td><%#: Item.Name %></td><td><%#: Item.Status %></td>
                        <td class="text-nowrap">
                            <asp:Button runat="server" Text="Edit" CssClass="btn btn-sm btn-outline-primary"
                                CommandName="Edit" CommandArgument='<%# Eval("DepartmentId") %>' />
                            <asp:Button runat="server" Text="Delete" CssClass="btn btn-sm btn-outline-danger"
                                CommandName="Delete" CommandArgument='<%# Eval("DepartmentId") %>'
                                OnClientClick="return confirm('Delete this department?');" />
                        </td>
                    </tr></ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
        </div>
    <% } else if (!String.IsNullOrEmpty(DashboardMessage)) { %>
        <div class="alert alert-danger" role="alert"><%: DashboardMessage %></div>
    <% } %>
</asp:Content>
