<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AddTask.aspx.cs" Inherits="HRMS_Main.AddTask" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <div class="card">
    <div class="card-body">
        <h4 class="mb-3">Add New Task</h4>

        <asp:Label ID="lblError" runat="server"
            CssClass="alert alert-danger d-block" Visible="false" />

        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtTitle"
                CssClass="form-label" Text="Title" />
            <asp:TextBox ID="txtTitle" runat="server"
                CssClass="form-control" MaxLength="255" />
        </div>

        <div class="row">
            <div class="col-md-6 mb-3">
                <asp:Label runat="server" AssociatedControlID="txtDeadline"
                    CssClass="form-label" Text="Due Date" />
                <asp:TextBox ID="txtDeadline" runat="server"
                    CssClass="form-control" TextMode="Date" />
            </div>

            <div class="col-md-6 mb-3">
                <asp:Label runat="server" AssociatedControlID="ddlProject"
                    CssClass="form-label" Text="Project" />
                <asp:DropDownList ID="ddlProject" runat="server"
                    CssClass="form-select" />
            </div>

            <div class="col-md-6 mb-3">
                <asp:Label runat="server" AssociatedControlID="ddlStatus"
                    CssClass="form-label" Text="Status" />
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                    <asp:ListItem Value="">Select status</asp:ListItem>
                    <asp:ListItem Value="Inprogress">In Progress</asp:ListItem>
                    <asp:ListItem Value="Completed">Completed</asp:ListItem>
                    <asp:ListItem Value="Pending">Pending</asp:ListItem>
                    <asp:ListItem Value="Onhold">On Hold</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="col-md-6 mb-3">
                <asp:Label runat="server" AssociatedControlID="ddlPriority"
                    CssClass="form-label" Text="Priority" />
                <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-select">
                    <asp:ListItem Value="">Select priority</asp:ListItem>
                    <asp:ListItem>High</asp:ListItem>
                    <asp:ListItem>Medium</asp:ListItem>
                    <asp:ListItem>Low</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtDescription"
                CssClass="form-label" Text="Description" />
            <asp:TextBox ID="txtDescription" runat="server"
                CssClass="form-control" TextMode="MultiLine" Rows="3" />
        </div>

        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="fuAttachment"
                CssClass="form-label" Text="Upload Attachment" />
            <asp:FileUpload ID="fuAttachment" runat="server" CssClass="form-control" />
        </div>

        <div class="d-flex justify-content-end gap-2">
            <a href="Tasks.aspx" class="btn btn-outline-secondary">Cancel</a>
            <asp:Button ID="btnSave" runat="server" Text="Add New Task"
                CssClass="btn text-white" Style="background-color: #f26522"
                OnClick="SaveTask_Click" />
        </div>
    </div>
</div>
</asp:Content>
