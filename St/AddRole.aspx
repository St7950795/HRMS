<%@ Page Title="Add Role" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" Inherits="HRMS_Main.PageHandlers.AddRoleController" %>
<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2 class="mb-3">Add Role</h2>
    <div class="card mb-3">
        <div class="card-body">
            <asp:Label ID="Result" runat="server" Visible="false" role="status" />
            <asp:Label runat="server" AssociatedControlID="NameInput" CssClass="form-label" Text="Role name" />
            <asp:TextBox ID="NameInput" runat="server" MaxLength="150" CssClass="form-control mb-3" />
            <asp:Button ID="SaveButton" runat="server" Text="Add Role" CssClass="btn btn-primary" OnClick="Save_Click" />
        </div>
    </div>
    <div class="card table-responsive">
        <table class="table mb-0">
            <thead><tr><th scope="col">Role</th><th scope="col">Status</th></tr></thead>
            <tbody>
                <asp:Repeater ID="Rows" runat="server">
                    <ItemTemplate><tr><td><%#: Eval("RoleName") %></td><td><%#: Eval("Status") %></td></tr></ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>
</asp:Content>
