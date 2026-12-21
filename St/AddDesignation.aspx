<%@ Page Title="Add Designation" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" Inherits="HRMS_Main.PageHandlers.AddDesignationController" %>
<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2 class="mb-3">Add Designation</h2>
    <div class="card mb-3">
        <div class="card-body">
            <asp:Label ID="Result" runat="server" Visible="false" role="status" />
            <asp:Label runat="server" AssociatedControlID="Department" CssClass="form-label" Text="Department" />
            <asp:DropDownList ID="Department" runat="server" DataTextField="Name" DataValueField="DepartmentId" CssClass="form-select mb-3" />
            <asp:Label runat="server" AssociatedControlID="NameInput" CssClass="form-label" Text="Designation name" />
            <asp:TextBox ID="NameInput" runat="server" MaxLength="150" CssClass="form-control mb-3" />
            <asp:Button ID="SaveButton" runat="server" Text="Add Designation" CssClass="btn btn-primary" OnClick="Save_Click" />
            <asp:Button ID="CancelEdit" runat="server" Text="Cancel" Visible="false" CssClass="btn btn-light" OnClick="Cancel_Click" />
        </div>
    </div>
    <div class="card table-responsive">
        <table class="table mb-0">
            <thead><tr><th scope="col">Name</th><th scope="col">Department</th><th scope="col">Status</th><th scope="col">Actions</th></tr></thead>
            <tbody>
                <asp:Repeater ID="Rows" OnItemCommand="Rows_Command" runat="server">
                    <ItemTemplate><tr><td><%#: Eval("Name") %></td><td><%#: Eval("Department") %></td><td><%#: Eval("Status") %></td>
                        <td class="text-nowrap">
                            <asp:Button runat="server" Text="Edit" CssClass="btn btn-sm btn-outline-primary"
                                CommandName="Edit" CommandArgument='<%# Eval("DesignationId") %>' />
                            <asp:Button runat="server" Text="Delete" CssClass="btn btn-sm btn-outline-danger"
                                CommandName="Delete" CommandArgument='<%# Eval("DesignationId") %>'
                                OnClientClick="return confirm('Delete this designation?');" />
                        </td>
                    </tr></ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>
</asp:Content>
