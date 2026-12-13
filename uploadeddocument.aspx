<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="uploadeddocument.aspx.cs" Inherits="HRMS_Main.uploadeddocument" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

    <link href="https://cdn.datatables.net/v/dt/dt-3.1.6/datatables.min.css" rel="stylesheet">


    <script src="https://cdn.datatables.net/v/dt/dt-3.1.6/datatables.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <asp:PlaceHolder ID="FmStatus" runat="server" />


    <div class="card">

        <div class="card-header">
            <h4>Uploaded Document List</h4>
        </div>

        <div class="card-body">

            <table class="table table-bordered" id="doc1">

                <thead>
                    <tr>
                        <th>Document ID</th>
                        <th>Document Name</th>
                        <th>User ID</th>
                        <th>Action</th>
                    </tr>
                </thead>

                <tbody>

                    <asp:Repeater ID="rptDocuments" runat="server" OnItemCommand="rptDocuments_ItemCommand">

                        <ItemTemplate>

                            <tr>
                                <td>
                                    <%#: Eval("DocumentId") %>
                                </td>

                                <td>
                                    <%#: Eval("DocumentType") %>
                                </td>

                                <td>
                                    <%#: Eval("UserId") %>
                                </td>

                                <td>
                                    <asp:LinkButton ID="btnView" runat="server"
                                        CommandName="ViewDocument"
                                        CommandArgument='<%#: Eval("DocumentId") %>'
                                        CssClass="btn btn-sm btn-info" Text="Preview" />
                                    <asp:LinkButton ID="btnDownload" runat="server"
                                        CommandName="DownloadDocument"
                                        CommandArgument='<%#: Eval("DocumentId") %>'
                                        CssClass="btn btn-sm btn-success"
                                        ToolTip="Download">
                    <i class="fa fa-download"></i>
                </asp:LinkButton>

                                    <asp:LinkButton ID="btnDelete" runat="server"
                                        CommandName="DeleteDocument"
                                        CommandArgument='<%#: Eval("DocumentId") %>'
                                        CssClass="btn btn-sm btn-danger"
                                        OnClientClick="return confirm('Are you sure you want to delete this document?');"
                                        ToolTip="Delete">
                    <i class="fa fa-trash"></i>
                </asp:LinkButton>
                                </td>
                            </tr>

                        </ItemTemplate>

                    </asp:Repeater>

                </tbody>

            </table>

        </div>

    </div>

    <script>
const table = new DataTable('#doc1', {

});
</script>

</asp:Content>
