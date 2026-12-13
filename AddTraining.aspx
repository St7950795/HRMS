<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AddTraining.aspx.cs" Inherits="HRMS_Main.AddTraining" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">


    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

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


    <h1>Training</h1>

    <div class="text-end mb-3">

        <button type="button" class="btn btn-primary"
            data-bs-toggle="modal"
            data-bs-target="#trainingModal">
            Add Training
       
        </button>

    </div>

    <asp:Repeater ID="Repeater1" runat="server" OnItemCommand="Repeater1_ItemCommand">

        <HeaderTemplate>
            <table class="table table-bordered" id="mytable">
                <thead>
                    <tr>
                        <th>Training ID</th>
                        <th>Trainer</th>
                        <th>Training Type</th>
                      
                        <th>Training Cost</th>
                        <th>Description</th>
                        <th>Status</th>
                        <th>Start Date</th>
                        <th>End Date</th>
                        <th>Action</th>
                    </tr>
                </thead>
                <tbody>
        </HeaderTemplate>

        <ItemTemplate>
            <tr>
                <td><%#: Eval("trainingid") %></td>
                <td>

                    <%#: Eval("fname") %>

 </div>
                </td>
                <td><%#: Eval("trainingtype") %></td>
              
                </td>
                <td><%#: Eval("trainingcost") %></td>
                <td><%#: Eval("description") %></td>
                <td>
                    <span class='<%#: Eval("status").ToString() == "Active" ? "status-badge active" : "status-badge inactive" %>'>
                        <span class="status-dot"></span>
                        <%#: Eval("status") %>
</span></td>
                </td>
                <td><%#: Eval("startDate") %></td>
                <td><%#: Eval("EndDate") %></td>
                <td>
                    <a class="btn btn-sm btn-primary" aria-label="Edit training"
                       href='<%#: ResolveUrl(Eval("trainingid", "~/EditTraining.aspx?id={0}")) %>'>
                        <i class="bi bi-pencil-square" aria-hidden="true"></i>
                    </a>
                    <asp:LinkButton ID="btnDelete" runat="server"
    CommandName="DeleteTraining"
    CommandArgument='<%#: Eval("trainingid") %>'
    CausesValidation="false"
    CssClass="btn btn-sm btn-danger"
    OnClientClick="return confirm('Are you sure you want to delete this training?');">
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



    <div class="modal fade" id="trainingModal" tabindex="-1">

        <div class="modal-dialog modal-lg">

            <div class="modal-content">

                <div class="modal-header">
                    <h5 class="modal-title">Add Training</h5>

                    <button type="button" class="btn-close"
                        data-bs-dismiss="modal">
                    </button>
                </div>

                <div class="modal-body">


                    <asp:HiddenField ID="HiddenField1" runat="server" />
                    <div class="row mb-3">
                        <label class="col-lg-3 form-label">Trainer</label>
                        <div class="col-lg-9">
                            <asp:DropDownList ID="DropDownList4"
                                runat="server" CssClass="form-control">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-lg-3 form-label">Training Type</label>
                        <div class="col-lg-9">
                            <asp:DropDownList ID="DropDownList1"
                                runat="server" CssClass="form-control">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-lg-3 form-label">Role</label>
                        <div class="col-lg-9">
                            <asp:DropDownList ID="DropDownList2"
                                runat="server" CssClass="form-control">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-lg-3 form-label">Training Cost</label>
                        <div class="col-lg-9">
                            <asp:TextBox ID="TextBox2"
                                runat="server" CssClass="form-control">
                            </asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-lg-3 form-label">Description</label>
                        <div class="col-lg-9">
                            <asp:TextBox ID="TextBox3"
                                runat="server" CssClass="form-control">
                            </asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-lg-3 form-label">Status</label>
                        <div class="col-lg-9">
                            <asp:DropDownList ID="DropDownList3"
                                runat="server" CssClass="form-control">
                                <asp:ListItem>Active</asp:ListItem>
                                <asp:ListItem>Inactive</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-lg-3 form-label">Start Date</label>
                        <div class="col-lg-9">
                            <asp:TextBox ID="TextBox4"
                                runat="server" TextMode="Date"
                                CssClass="form-control">
                            </asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-lg-3 form-label">End Date</label>
                        <div class="col-lg-9">
                            <asp:TextBox ID="TextBox5"
                                runat="server" TextMode="Date"
                                CssClass="form-control">
                            </asp:TextBox>
                        </div>
                    </div>



                </div>

                <div class="modal-footer">

                    <button type="button"
                        class="btn btn-secondary"
                        data-bs-dismiss="modal">
                        Close
                   
                    </button>

                    <asp:Button ID="Button1" runat="server"
                        Text="Add Training"
                        CssClass="btn btn-primary"
                        OnClick="Button1_Click" />

                </div>

            </div>
        </div>
    </div>

    <script>
const table = new DataTable('#mytable', {

});
</script>

</asp:Content>





