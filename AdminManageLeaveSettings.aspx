<%@ Page Title="Manage Leave Settings" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminManageLeaveSettings.aspx.cs" Inherits="HRMS_Main.Controller.AdminManageLeaveSettings" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />

    <style>
        .leave-setting-switch:checked {
            background-color: #f26522 !important;
            border-color: #f26522 !important;
        }

        .leave-setting-switch {
            cursor: pointer;
        }
    </style>

    <div class="page-wrapper">
        <div class="content">

            <h2 class="mb-4">Manage Leave Settings</h2>

            <asp:Label ID="lblSuccess" runat="server"
                CssClass="alert alert-success d-block"
                Visible="false">
            </asp:Label> <a class="ms-2" href="<%: ResolveUrl("~/AdminDepartmentLeaveDetails.aspx") %>">View Department Leave Details</a>

            <asp:Label ID="lblError" runat="server"
                CssClass="alert alert-danger d-block"
                Visible="false">
            </asp:Label>

            <div class="row">

                <asp:Repeater ID="rptLeaveSettings" runat="server" OnItemCommand="rptLeaveSettings_ItemCommand">
                    <ItemTemplate>

                        <div class="col-xl-4 col-md-6">

                            <div class="card">

                                <div class="card-body d-flex align-items-center justify-content-between">

                                    <div class="d-flex align-items-center">

                                        <div class="form-check form-check-md form-switch me-1">

                                            <input type="checkbox"
                                                class="form-check-input leave-setting-switch"
                                                <%# Eval("Status").ToString().Equals("Active", StringComparison.OrdinalIgnoreCase) ? "checked" : "" %>
                                                onchange="this.nextElementSibling.click();" />

                                            <asp:LinkButton ID="btnToggleStatus" runat="server"
                                                CommandName="ToggleStatus"
                                                CommandArgument='<%# Eval("LeaveTypeId") %>'
                                                Style="display: none;">
                                            </asp:LinkButton>

                                        </div>

                                        <h6 class="d-flex align-items-center mb-0">
                                            <%# Eval("LeaveType") %>
                                        </h6>

                                    </div>

                                    <div class="d-flex align-items-center">

                                        <a href="javascript:void(0);"
                                           class="text-decoration-underline me-2"
                                           data-bs-toggle="modal"
                                           data-bs-target="#add_custom_policy"
                                           onclick="openCustomPolicyModal('<%# Eval("LeaveTypeId") %>', '<%# Eval("LeaveType").ToString().Replace("'", "\\'") %>');">
                                            Custom Policy
                                        </a>

                                        <a href="javascript:void(0);"
                                           data-bs-toggle="modal"
                                           data-bs-target="#leave_settings"
                                           onclick="openLeaveSettingsModal('<%# Eval("LeaveTypeId") %>', '<%# Eval("LeaveType").ToString().Replace("'", "\\'") %>', '<%# Eval("Status") %>');">
                                            <i class="ti ti-settings"></i>
                                        </a>

                                    </div>

                                </div>

                            </div>

                        </div>

                    </ItemTemplate>
                </asp:Repeater>

            </div>

        </div>
    </div>

    <!-- Custom Policy Modal -->
    <div class="modal fade" id="add_custom_policy" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Add Custom Policy</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body">
                    <asp:HiddenField ID="hfPolicyLeaveTypeId" runat="server" />

                    <div class="mb-3">
                        <label class="form-label">Leave Type</label>
                        <asp:TextBox ID="txtPolicyLeaveTypeName" runat="server"
                            CssClass="form-control"
                            ReadOnly="true" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Select Department</label>
                        <asp:DropDownList ID="ddlPolicyDepartment" runat="server"
                            CssClass="form-control">
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Number of Days</label>
                        <asp:TextBox ID="txtPolicyLeavesCount" runat="server"
                            TextMode="Number"
                            CssClass="form-control"
                            placeholder="Enter number of leaves" />
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-light me-2" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnSaveCustomPolicy" runat="server"
                        Text="Save Policy"
                        CssClass="btn btn-primary"
                        OnClick="btnSaveCustomPolicy_Click" />
                </div>
            </div>
        </div>
    </div>
    <!-- /Custom Policy Modal -->

    <!-- Leave Settings Edit Modal -->
    <div class="modal fade" id="leave_settings" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Leave Settings</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body">
                    <asp:HiddenField ID="hfEditLeaveTypeId" runat="server" />

                    <div class="mb-3">
                        <label class="form-label">Leave Type Name</label>
                        <asp:TextBox ID="txtEditLeaveType" runat="server"
                            CssClass="form-control"
                            placeholder="Enter Leave Type" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Status</label>
                        <asp:DropDownList ID="ddlEditStatus" runat="server"
                            CssClass="form-control">
                            <asp:ListItem Text="Active" Value="Active" />
                            <asp:ListItem Text="Inactive" Value="Inactive" />
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-light me-2" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnSaveSettings" runat="server"
                        Text="Save Changes"
                        CssClass="btn btn-primary"
                        OnClick="btnSaveSettings_Click" />
                </div>
            </div>
        </div>
    </div>
    <!-- /Leave Settings Edit Modal -->

    <script type="text/javascript">
        // @ts-nocheck
        function openCustomPolicyModal(leaveTypeId, leaveTypeName) {
            document.getElementById('<%= hfPolicyLeaveTypeId.ClientID %>').value = leaveTypeId;
            document.getElementById('<%= txtPolicyLeaveTypeName.ClientID %>').value = leaveTypeName;
            document.getElementById('<%= txtPolicyLeavesCount.ClientID %>').value = '';
        }

        function openLeaveSettingsModal(leaveTypeId, leaveTypeName, status) {
            document.getElementById('<%= hfEditLeaveTypeId.ClientID %>').value = leaveTypeId;
            document.getElementById('<%= txtEditLeaveType.ClientID %>').value = leaveTypeName;
    document.getElementById('<%= ddlEditStatus.ClientID %>').value = status;
}
</script>

</asp:Content>