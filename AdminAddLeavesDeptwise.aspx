<%@ Page Title="Allocate Leave Deptwise" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminAddLeavesDeptwise.aspx.cs" Inherits="HRMS_Main.Controller.AdminAddLeavesDeptwise" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />

    <div class="page-wrapper">
        <div class="content">

            <div class="card p-4">

                <h3 class="text-start mb-4">Allocate Leave Deptwise</h3>

                <asp:Label ID="lblSuccess" runat="server"
                    CssClass="alert alert-success d-block"
                    Visible="false">
                </asp:Label> <a class="ms-2" href="<%: ResolveUrl("~/AdminDepartmentLeaveDetails.aspx") %>">View Department Leave Details</a>

                <asp:Label ID="lblError" runat="server"
                    CssClass="alert alert-danger d-block"
                    Visible="false">
                </asp:Label>

                <div class="mb-3">
                    <label for="<%= DepartmentId.ClientID %>">Select Department</label>

                    <asp:DropDownList ID="DepartmentId" runat="server"
                        CssClass="form-control">
                        <asp:ListItem Text="Select Department" Value="" />
                    </asp:DropDownList>
                </div>

                <div class="mb-3">
                    <label for="<%= LeaveTypeId.ClientID %>">Select Leave Type</label>

                    <asp:DropDownList ID="LeaveTypeId" runat="server"
                        CssClass="form-control">
                        <asp:ListItem Text="Select Leave Type" Value="" />
                    </asp:DropDownList>
                </div>

                <div class="mb-3">
                    <label for="<%= LeavesCount.ClientID %>">Number of Leaves Allocated</label>

                    <asp:TextBox ID="LeavesCount" runat="server"
                        TextMode="Number"
                        CssClass="form-control"
                        placeholder="Enter number of leaves">
                    </asp:TextBox>
                </div>

                <div style="display: flex; justify-content: flex-start; width: 100%;">
                    <asp:Button ID="btnAllocateLeave" runat="server"
                        Text="Allocate Leave"
                        CssClass="btn btn-primary"
                        Style="width: 140px !important; min-width: 140px !important; max-width: 140px !important; display: inline-block !important; flex: 0 0 140px !important;"
                        OnClick="btnAllocateLeave_Click" />
                </div>

            </div>

        </div>
    </div>

</asp:Content>