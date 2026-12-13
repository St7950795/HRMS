<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="Addtrainingtype.aspx.cs" Inherits="HRMS_Main.Addtrainingtype" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script src="https://code.jquery.com/jquery-3.2.1.slim.min.js" integrity="sha384-KJ3o2DKtIkvYIK3UENzmM7KCkRr/rE9/Qpg6aAZGJwFDMVNA/GpGFF93hXpG5KkN" crossorigin="anonymous"></script>

    <link href="https://cdn.datatables.net/v/dt/dt-3.1.6/datatables.min.css" rel="stylesheet">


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

    <div class="d-flex justify-content-between align-items-center mb-3">
        <h4>Training Type Details</h4>

        <button type="button" class="btn btn-primary"
            data-bs-toggle="modal" data-bs-target="#trainingTypeModal">
            Add Training Type +
       
        </button>
    </div>

    <div class="card">
        <div class="card-body">

            <div class="table-responsive">
                <table id="trainingtypetable" class="table table-bordered table-striped">

                    <thead>
                        <tr>
                            <th>ID</th>
                            <th>Training Type</th>
                            <th>Description</th>
                            <th>Status</th>
                            <th>Action</th>
                        </tr>
                    </thead>

                    <tbody>
                        <asp:Repeater ID="Repeater1" runat="server"  OnItemCommand="Repeater1_ItemCommand">
                            <ItemTemplate>
                                <tr>
                                    <td><%#: Eval("trainingtypeid") %></td>
                                    <td><%#: Eval("trainingtype") %></td>
                                    <td><%#: Eval("description") %></td>
                                    <td>
                                        <span class='<%#: Eval("status").ToString() == "Active" ? "status-badge active" : "status-badge inactive" %>'>
                                            <span class="status-dot"></span>
                                            <%#: Eval("status") %></span></td>
                                    </td>
                                                <td>
                <asp:LinkButton ID="btnDelete" runat="server"
                    CommandName="DeleteTrainingtype"
                    CommandArgument='<%#: Eval("trainingtypeid") %>'
                    CssClass="btn btn-sm btn-danger">
    Delete
</asp:LinkButton>
            </td>
                               
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>

                </table>
            </div>

        </div>
    </div>

    <!-- Add Training Type Modal -->
    <div class="modal fade" id="trainingTypeModal" tabindex="-1"
        aria-labelledby="trainingTypeModalLabel" aria-hidden="true">

        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">

                <div class="modal-header">
                    <h5 class="modal-title" id="trainingTypeModalLabel">Add Training Type
                    </h5>

                    <button type="button" class="btn-close"
                        data-bs-dismiss="modal" aria-label="Close">
                    </button>
                </div>

                <div class="modal-body">

                    <div class="mb-3">
                        <label class="form-label">Training Type</label>
                        <asp:TextBox ID="TextBox1" runat="server"
                            CssClass="form-control"
                            placeholder="Enter training type">
                        </asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Description</label>
                        <asp:TextBox ID="TextBox2" runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine" Rows="3"
                            placeholder="Enter description">
                        </asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Status</label>
                        <asp:DropDownList ID="DropDownList1" runat="server"
                            CssClass="form-select">
                            <asp:ListItem>Active</asp:ListItem>
                            <asp:ListItem>Inactive</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary"
                        data-bs-dismiss="modal">
                        Close
                   
                    </button>

                    <asp:Button ID="Button1" runat="server"
                        Text="Add"
                        CssClass="btn btn-primary"
                        OnClick="Button1_Click" />
                </div>

            </div>
        </div>
    </div>

    <script>
const table = new DataTable('#trainingtypetable', {

});
</script>

</asp:Content>









