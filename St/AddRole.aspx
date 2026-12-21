<%@ Page Title="Add Role" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" Inherits="HRMS_Main.PageHandlers.AddRoleController" %>
<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2 class="mb-3">Add Role</h2>
    <div class="card mb-3">
        <div class="card-body">
            <asp:Label ID="Result" runat="server" Visible="false" role="status" />
            <asp:Label runat="server" AssociatedControlID="NameInput" CssClass="form-label" Text="Role name" />
            <asp:TextBox ID="NameInput" runat="server" MaxLength="150" CssClass="form-control mb-3" />
            <asp:Button ID="SaveButton" runat="server" Text="Add Role" CssClass="btn btn-primary" OnClick="Save_Click" />
            <asp:Button ID="CancelEdit" runat="server" Text="Cancel" Visible="false" CssClass="btn btn-light" OnClick="Cancel_Click" />
        </div>
    </div>
    <div class="card table-responsive">
        <table class="table mb-0">
            <thead><tr><th scope="col">Role</th><th scope="col">Status</th><th scope="col">Actions</th></tr></thead>
            <tbody>
                <asp:Repeater ID="Rows" OnItemCommand="Rows_Command" runat="server">
                    <ItemTemplate><tr><td><%#: Eval("RoleName") %></td><td><%#: Eval("Status") %></td>
                        <td class="text-nowrap">
                            <asp:Button runat="server" Text="Edit" CssClass="btn btn-sm btn-outline-primary"
                                CommandName="Edit" CommandArgument='<%# Eval("RoleId") %>' />
                            <asp:Button runat="server" Text="Delete" CssClass="btn btn-sm btn-outline-danger"
                                CommandName="Delete" CommandArgument='<%# Eval("RoleId") %>'
                                OnClientClick="return confirm('Delete this role?');" />
                        </td>
                    </tr></ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>
</asp:Content>
