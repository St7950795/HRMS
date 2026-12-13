<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="Eventlist.aspx.cs" Inherits="HRMS_Main.Eventlist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://cdn.datatables.net/v/dt/dt-3.1.6/datatables.min.css" rel="stylesheet" />
    <script src="https://cdn.datatables.net/v/dt/dt-3.1.6/datatables.min.js"></script>

    <style>
    .status-badge {
        display: inline-flex;
        align-items: center;
        gap: 6px;
        padding: 5px 13px;
        border-radius: 6px;
        color: white;
        font-size: 13px;
        font-weight: 600;
    }

    .status-badge.active {
        background-color: #04bf70;
    }

    .status-badge.inactive {
        background-color: #dc3545;
    }

    .status-dot {
        width: 7px;
        height: 7px;
        background-color: white;
        border-radius: 50%;
    }
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <asp:PlaceHolder ID="FmStatus" runat="server" />

    <div class="card">
        <div class="card-header">
            <h4>Events Details</h4>
        </div>

        <div class="card-body">

            <asp:Repeater ID="Repeater1" runat="server"
                OnItemCommand="Repeater1_ItemCommand">

                <HeaderTemplate>
                    <table class="table table-bordered table-hover" id="eventlist">
                        <thead>
                            <tr style="background-color: #e5e6eb;">
                                <th>ID</th>
                                <th>Title</th>
                                <th>Status</th>
                                <th>Date</th>
                                <th>Action</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>

                <ItemTemplate>
                    <tr>
                        <td><%#: Eval("Eventid") %></td>
                        <td><%#: Eval("Eventtitle") %></td>
                        <td><span class='<%#: Eval("status").ToString() == "Active" ? "status-badge active" : "status-badge inactive" %>'>
                            <span class="status-dot"></span>
                            <%#: Eval("status") %>
    </span></td>
                        <td><%#: Eval("date") %></td>
                        <td>
                            <asp:LinkButton ID="btnDelete" runat="server"
                                CommandName="DeleteEvent"
                                CommandArgument='<%#: Eval("Eventid") %>'
                                CssClass="btn btn-sm btn-danger">
                                Delete
                            </asp:LinkButton>
                        </td>
                    </tr>
                </ItemTemplate>

                <FooterTemplate>
                    </tbody>
                    </table>
               
                </FooterTemplate>

            </asp:Repeater>

        </div>
    </div>

    <script>
$(document).ready(function () {
    $('#eventlist').DataTable();
});
</script>

</asp:Content>
