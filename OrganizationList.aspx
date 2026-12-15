<%@ Page Title="Organisation List" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="OrganizationList.aspx.cs" Inherits="HRMS_Main.OrganizationList" %>
<asp:Content ID="OrganizationContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="page-breadcrumb mb-3">
        <h2 class="mb-1">Organisation List</h2>
    </div>
    <div class="card">
        <div class="table-responsive">
            <table class="table mb-0">
                <thead>
                    <tr><th scope="col">Organisation</th><th scope="col">Description</th><th scope="col">Address</th><th scope="col">Phone</th><th scope="col">Email</th></tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="OrganizationRows" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td><%#: Eval("OrganizationName") %></td>
                                <td><%#: Eval("OrganizationDescription") %></td>
                                <td><%#: Eval("OrganizationAddress") %></td>
                                <td><%#: Eval("OrganizationPhone") %></td>
                                <td><%#: Eval("OrganizationEmail") %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:PlaceHolder ID="EmptyOrganizations" runat="server" Visible="false">
                        <tr><td colspan="5">No organisations found.</td></tr>
                    </asp:PlaceHolder>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
