<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="Eventtype.aspx.cs" Inherits="HRMS_Main.Eventtype" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script src="https://code.jquery.com/jquery-3.2.1.slim.min.js" integrity="sha384-KJ3o2DKtIkvYIK3UENzmM7KCkRr/rE9/Qpg6aAZGJwFDMVNA/GpGFF93hXpG5KkN" crossorigin="anonymous"></script>
    <link href="https://cdn.datatables.net/v/dt/dt-3.1.6/datatables.min.css" rel="stylesheet">
    <script src="https://cdn.datatables.net/v/dt/dt-3.1.6/datatables.min.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <asp:PlaceHolder ID="FmStatus" runat="server" />

    <h1>Holidays</h1>


    <div class="row">
        <div class="col-xl-6 d-flex">
            <div class="card flex-fill">
                <div class="card-header">
                    <h5 class="card-title">Add Event Type</h5>
                </div>
                <div class="card-body">
                    
                        <div class="row mb-3">
                            <label class="col-lg-3 form-label">Event Type Name </label>
                            <div class="col-lg-9">
                                <asp:TextBox ID="TextBox1" class="form-control" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row mb-3">
                            <label class="col-lg-3 form-label">Color</label>
                            <div class="col-lg-9">
                                <asp:TextBox ID="TextBox2" class="form-control" runat="server" TextMode="Color"></asp:TextBox>

                            </div>
                        </div>

                        <div class="text-end">
                            <asp:Button ID="Button1" runat="server" class="btn btn-primary" OnClick="Button1_Click" Text="Add" />

                        </div>
                    
                </div>
            </div>
        </div>
        <div class="col-xl-6 d-flex">
            <div class="card flex-fill">
                <div class="card-header">
                    <h5 class="card-title">Existing Event Type </h5>
                </div>
                <div class="card-body">
                    <%--db data--%>
                    <asp:GridView ID="GridView1" runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table table-bordered"
                        OnRowCommand="GridView1_RowCommand">

                        <Columns>

                            <asp:TemplateField HeaderText="Event Type Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblName" runat="server"
                                        Text='<%#: Eval("Eventtypename") %>'>
                </asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Color">
                                <ItemTemplate>
                                    <asp:Label ID="lblColor" runat="server"
                                        Text='<%#: Eval("Eventcolor") %>'>
                </asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Sample">
                                <ItemTemplate>
                                    <div style='<%#: "background-color:" + EventColor(Eval("Eventcolor")) + "; width:38px; height:38px; border-radius:5px;" %>'>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:Button ID="Button3" runat="server"
                                        Text="Delete"
                                        CssClass="btn btn-danger"
                                        CommandName="DeleteEvent"
                                        CommandArgument='<%#: Eval("Eventypeid") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>


                   
                </div>
            </div>
        </div>
    </div>

   
</asp:Content>
