<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="EditTraining.aspx.cs" Inherits="HRMS_Main.EditTraining" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <asp:PlaceHolder ID="FmStatus" runat="server" />

     <h2>Edit Training</h2>

    <asp:HiddenField ID="HiddenField1" runat="server" />

    <div class="mb-3">
        <label>Trainer</label>
        <asp:DropDownList ID="DropDownList4" runat="server" CssClass="form-control">
        </asp:DropDownList>
    </div>

    <div class="mb-3">
        <label>Training Type</label>
        <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
        </asp:DropDownList>
    </div>

    <div class="mb-3">
        <label>Role</label>
        <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control">
        </asp:DropDownList>
    </div>

    <div class="mb-3">
        <label>Training Cost</label>
        <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control"></asp:TextBox>
    </div>

    <div class="mb-3">
        <label>Description</label>
        <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control"></asp:TextBox>
    </div>

    <div class="mb-3">
        <label>Status</label>
        <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control">
            <asp:ListItem>Active</asp:ListItem>
            <asp:ListItem>Inactive</asp:ListItem>
        </asp:DropDownList>
    </div>

    <div class="mb-3">
        <label>Start Date</label>
        <asp:TextBox ID="TextBox4" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
    </div>

    <div class="mb-3">
        <label>End Date</label>
        <asp:TextBox ID="TextBox5" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
    </div>

    <asp:Button ID="Button1" runat="server"
        Text="Update Training"
        CssClass="btn btn-primary"
        OnClick="Button1_Click" />
</asp:Content>
