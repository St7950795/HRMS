<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminFileUpload.aspx.cs" Inherits="HRMS_Main.AdminFileUpload" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <asp:PlaceHolder ID="FmStatus" runat="server" />

     <div class="content">

        <div class="page-breadcrumb mb-3">
            <h2 class="mb-1">Admin FileUpload</h2>
        </div>

        <div class="card">

            <div class="card-header">
                <h4 class="mb-0">Admin FileUpload</h4>
            </div>

            <div class="card-body" style="padding:40px;">

                <!-- User Email -->
                <div class="mb-3">

                    <label class="form-label">User</label>

                    <asp:DropDownList ID="DropDownList1"
                        runat="server"
                        CssClass="form-select">
                    </asp:DropDownList>

                </div>

                <!-- Document Type and File Upload -->
                <div class="row align-items-end">

                    <div class="col-md-5 mb-3">

                        <label class="form-label">Document Type</label>

                        <asp:DropDownList ID="DropDownList2"
                            runat="server"
                            CssClass="form-select">

                            <asp:ListItem Text="Select Document Type" Value="" />
                            <asp:ListItem Text="Appointment Letter" Value="Appointment Letter" />
                            <asp:ListItem Text="Confirmation Letter" Value="Confirmation Letter" />

                        </asp:DropDownList>

                    </div>

                    <div class="col-md-6 mb-3">

                        <label class="form-label">Upload File</label>

                        <asp:FileUpload ID="FileUpload1"
                            runat="server"
                            CssClass="form-control" />

                    </div>

                  
                </div>

                <!-- Save Button -->
                <div class="mt-2">

                    <asp:Button ID="btnSave"
                        runat="server"
                        Text="Save"
                        CssClass="btn btn-warning"
                        OnClick="btnSave_Click" />

                </div>

                <!-- Message -->
                <div class="mt-3">

                    <asp:Label ID="lblMessage"
                        runat="server"
                        ForeColor="Green">
                    </asp:Label>

                </div>

            </div>

        </div>

    </div>

</asp:Content>
