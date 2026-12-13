<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="Trainers.aspx.cs" Inherits="HRMS_Main.Trainers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://code.jquery.com/jquery-3.2.1.slim.min.js" integrity="sha384-KJ3o2DKtIkvYIK3UENzmM7KCkRr/rE9/Qpg6aAZGJwFDMVNA/GpGFF93hXpG5KkN" crossorigin="anonymous"></script>
    <link href="https://cdn.datatables.net/v/dt/dt-3.1.6/datatables.min.css" rel="stylesheet">
    <script src="https://cdn.datatables.net/v/dt/dt-3.1.6/datatables.min.js"></script>


    <link rel="stylesheet"
    href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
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
    <%--<h1>This is a Trainer page</h1>--%>

    <h2>Trainer Details</h2>


    <div class="text-end mb-3">
        <button type="button" class="btn btn-primary"
            data-bs-toggle="modal"
            data-bs-target="#trainerModal">
            Add Trainer
       
        </button>
    </div>



    <asp:Repeater ID="Repeater1" runat="server" OnItemCommand="Repeater1_ItemCommand">

        <HeaderTemplate>
            <table class="table table-bordered" id="trainertable">
                <thead>
                    <tr>


                        <th>Trainer ID</th>
                        <th>Name</th>
                        <th>Last Name</th>
                        <th>Phone</th>
                       
                        <th>Email</th>
                        <th>Description</th>
                        <th>Status</th>
                        <th>Action</th>
                    </tr>
                </thead>
                <tbody>
        </HeaderTemplate>

        <ItemTemplate>
            <tr>
                <td><%#: Eval("trainerid") %></td>
                <td>

                    <div style="display: flex; align-items: center; gap: 10px;">

                        <img src='<%#: TrainerPhotoUrl(Eval("image"), Eval("trainerid")) %>'
                            width="35"
                            height="35"
                            style="border-radius: 50%; object-fit: cover;" />

                        <span><%#: Eval("fname") %></span>

                    </div>

                </td>
                <%--<td><%#: Eval("fname") %></td>--%>
                <td><%#: Eval("lname") %></td>
                <td><%#: Eval("phone") %></td>
               
                <td><%#: Eval("email") %></td>
                <td><%#: Eval("description") %></td>
                <td>
                    <span class='<%#: Eval("status").ToString() == "Active" ? "status-badge active" : "status-badge inactive" %>'>
                    <span class="status-dot"></span>
                    <%#: Eval("status") %>
                    </span></td>

                <td>

 <asp:LinkButton ID="btnEdit" runat="server"
    CommandName="EditTrainer"
    CommandArgument='<%#: Eval("trainerid") %>'
    CausesValidation="false"
    CssClass="btn btn-sm btn-primary">
    <i class="bi bi-pencil-square"></i>
</asp:LinkButton>
                    <asp:LinkButton ID="btnDelete" runat="server"
    CommandName="DeleteTrainer"
    CommandArgument='<%#: Eval("trainerid") %>'
    CausesValidation="false"
    CssClass="btn btn-sm btn-danger"
    OnClientClick="return confirm('Are you sure you want to delete this trainer?');">
    <i class="bi bi-trash"></i>
</asp:LinkButton>
                </td>
            </tr>
        </ItemTemplate>

        <FooterTemplate>
            </tbody>
            </table>
       
        </FooterTemplate>

    </asp:Repeater>


    <!-- Add Trainer Modal -->

    <div class="modal fade" id="trainerModal" tabindex="-1">

        <div class="modal-dialog modal-lg">

            <div class="modal-content">

                <div class="modal-header">
                    <h5 class="modal-title">Add Trainer</h5>

                    <button type="button" class="btn-close"
                        data-bs-dismiss="modal">
                    </button>
                </div>

                <div class="modal-body">

                    <div class="row mb-3">
                        <label class="col-lg-3 form-label">First Name</label>
                        <div class="col-lg-9">
                            <asp:TextBox ID="TextBox1"
                                runat="server"
                                CssClass="form-control">
                            </asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-lg-3 form-label">Last Name</label>
                        <div class="col-lg-9">
                            <asp:TextBox ID="TextBox2"
                                runat="server"
                                CssClass="form-control">
                            </asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-lg-3 form-label">Phone</label>
                        <div class="col-lg-9">
                            <asp:TextBox ID="TextBox3"
                                runat="server"
                                CssClass="form-control">
                            </asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-lg-3 form-label">Upload Image</label>
                        <div class="col-lg-9">
                            <asp:FileUpload ID="FileUpload1"
                                runat="server"
                                CssClass="form-control"></asp:FileUpload>
                        </div>
                    </div>

                   

                    <div class="row mb-3">
                        <label class="col-lg-3 form-label">Email</label>
                        <div class="col-lg-9">
                            <asp:TextBox ID="TextBox5"
                                runat="server"
                                TextMode="Email"
                                CssClass="form-control">
                            </asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-lg-3 form-label">Description</label>
                        <div class="col-lg-9">
                            <asp:TextBox ID="TextBox6"
                                runat="server"
                                CssClass="form-control">
                            </asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-lg-3 form-label">Status</label>
                        <div class="col-lg-9">
                            <asp:DropDownList ID="DropDownList1"
                                runat="server"
                                CssClass="form-control">
                                <asp:ListItem>Active</asp:ListItem>
                                <asp:ListItem>Inactive</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                </div>

                <div class="modal-footer">

                    <button type="button"
                        class="btn btn-secondary"
                        data-bs-dismiss="modal">
                        Close
                   
                    </button>

                    <asp:Button ID="Button1"
                        runat="server"
                        Text="Add Trainer"
                        CssClass="btn btn-primary"
                        OnClick="Unnamed9_Click" />

                </div>

            </div>
        </div>
    </div>


    <!-- Edit Trainer Modal -->

<div class="modal fade" id="editTrainerModal" tabindex="-1">

    <div class="modal-dialog modal-lg">

        <div class="modal-content">

            <div class="modal-header">
                <h5 class="modal-title">Edit Trainer</h5>

                <button type="button" class="btn-close"
                    data-bs-dismiss="modal">
                </button>
            </div>

            <div class="modal-body">

                <asp:HiddenField ID="HiddenField1" runat="server" />

                <div class="row mb-3">
                    <label class="col-lg-3 form-label">First Name</label>
                    <div class="col-lg-9">
                        <asp:TextBox ID="txtEditFirstName"
                            runat="server" CssClass="form-control">
                        </asp:TextBox>
                    </div>
                </div>

                <div class="row mb-3">
                    <label class="col-lg-3 form-label">Last Name</label>
                    <div class="col-lg-9">
                        <asp:TextBox ID="txtEditLastName"
                            runat="server" CssClass="form-control">
                        </asp:TextBox>
                    </div>
                </div>

                <div class="row mb-3">
                    <label class="col-lg-3 form-label">Phone</label>
                    <div class="col-lg-9">
                        <asp:TextBox ID="txtEditPhone"
                            runat="server" CssClass="form-control">
                        </asp:TextBox>
                    </div>
                </div>

                <div class="row mb-3">
                    <label class="col-lg-3 form-label">Email</label>
                    <div class="col-lg-9">
                        <asp:TextBox ID="txtEditEmail"
                            runat="server" TextMode="Email"
                            CssClass="form-control">
                        </asp:TextBox>
                    </div>
                </div>

                <div class="row mb-3">
                    <label class="col-lg-3 form-label">Description</label>
                    <div class="col-lg-9">
                        <asp:TextBox ID="txtEditDescription"
                            runat="server" CssClass="form-control">
                        </asp:TextBox>
                    </div>
                </div>

                <div class="row mb-3">
                    <label class="col-lg-3 form-label">Status</label>
                    <div class="col-lg-9">
                        <asp:DropDownList ID="ddlEditStatus"
                            runat="server" CssClass="form-control">
                            <asp:ListItem>Active</asp:ListItem>
                            <asp:ListItem>Inactive</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="row mb-3">
                    <label class="col-lg-3 form-label">Upload Image</label>
                    <div class="col-lg-9">
                        <asp:FileUpload ID="fuEditImage"
                            runat="server" CssClass="form-control" />

                        <asp:HiddenField ID="HiddenImage"
                            runat="server" />
                    </div>
                </div>

            </div>

            <div class="modal-footer">

                <button type="button"
                    class="btn btn-secondary"
                    
                    data-bs-dismiss="modal">
                    Close
                </button>

                <asp:Button ID="btnUpdateTrainer"
                    runat="server"
                    Text="Update Trainer"
                    CssClass="btn btn-primary"
                    OnClick="btnUpdateTrainer_Click" />

            </div>

        </div>
    </div>
</div>


<script>
const table = new DataTable('#trainertable', {

});
</script>





</asp:Content>


