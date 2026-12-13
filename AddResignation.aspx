<%@ Page Title="Add Resignation" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AddResignation.aspx.cs" Inherits="HRMS_Main.AddResignation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <asp:PlaceHolder ID="FmStatus" runat="server" />

    <div class="card">
        <div class="card-header">
            <h4>Add Resignation</h4>
        </div>

        <div class="card-body">

            <div class="mb-3">
                <label class="form-label">Resigning Employee</label>
                <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="form-control" required="required" AppendDataBoundItems="true">
                    <asp:ListItem Text="Select Employee" Value="" />
                </asp:DropDownList>
            </div>

            <div class="mb-3">
                <label class="form-label">Notice Date</label>
                <asp:TextBox ID="txtNoticeDate" runat="server" CssClass="form-control" TextMode="Date" required="required"></asp:TextBox>
            </div>

            <div class="mb-3">
                <label class="form-label">Resignation Date</label>
                <asp:TextBox ID="txtResignDate" runat="server" CssClass="form-control" TextMode="Date" required="required"></asp:TextBox>
            </div>

            <div class="mb-3">
                <label class="form-label">Reason</label>
                <asp:TextBox ID="txtReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="500" required="required"></asp:TextBox>
            </div>

            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />

        </div>
    </div>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
    <script>

$(window).on('load', function () {
    document.getElementById('<%= txtNoticeDate.ClientID %>').addEventListener('change', function () {
                document.getElementById('<%= txtResignDate.ClientID %>').min = this.value;
            });
        });
    </script>
</asp:Content>