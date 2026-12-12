<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AddTaskBoard.aspx.cs" Inherits="HRMS_Main.AddTaskBoard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

  


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />

    <h2 class="mb-4">Add New Board</h2>

<div class="card">
    <div class="card-body">
        <asp:Label ID="lblMessage" runat="server"
            CssClass="text-danger d-block mb-3" role="alert" />

        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="ddlProject"
                CssClass="form-label" Text="Project Name" />
            <asp:DropDownList ID="ddlProject" runat="server"
                CssClass="form-select" AutoPostBack="true"
                OnSelectedIndexChanged="ddlProject_SelectedIndexChanged" />
        </div>

        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="ddlTask"
                CssClass="form-label" Text="Task Name" />
            <asp:DropDownList ID="ddlTask" runat="server"
                CssClass="form-select" />
        </div>

        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtPercentage"
                CssClass="form-label" Text="Percentage" />
            <asp:TextBox ID="txtPercentage" runat="server"
                CssClass="form-control" TextMode="Number"
                min="0" max="100" step="1" />
        </div>

        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtDueDate"
                CssClass="form-label" Text="Due Date" />
            <asp:TextBox ID="txtDueDate" runat="server"
                CssClass="form-control" TextMode="Date" />
        </div>

        <asp:Button ID="btnSave" runat="server" Text="Save"
            CssClass="btn btn-primary" OnClick="btnSave_Click" />

        <asp:HyperLink runat="server" NavigateUrl="TaskBoard.aspx"
            CssClass="btn btn-outline-secondary" Text="Cancel" />
    </div>
</div>
</asp:Content>
