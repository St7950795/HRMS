<%@ Page Title="Add Leave Type" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminAddLeaveType.aspx.cs" Inherits="HRMS_Main.Controller.AdminAddLeaveType" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" />

    <style>
        .add-leave-inline-box {
            margin-bottom: 18px;
        }

        .add-leave-inline-box label {
            display: block;
            font-size: 13px;
            font-weight: 500;
            color: #374151;
            margin-bottom: 6px;
        }

        .add-leave-input {
            width: 100%;
            height: 40px;
            border: 1px solid #d1d5db;
            border-radius: 5px;
            padding: 6px 12px;
            background-color: #ffffff;
            color: #111827;
        }

        .btn-orange-submit {
            background-color: #f26522;
            border-color: #f26522;
            color: #ffffff;
            font-weight: 500;
            padding: 7px 16px;
            border-radius: 5px;
            margin-top: 10px;
        }

        .btn-orange-submit:hover {
            background-color: #d95314;
            border-color: #d95314;
            color: #ffffff;
        }

        .leave-status-badge {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            padding: 4px 10px;
            border-radius: 5px;
            font-size: 12px;
            font-weight: 600;
            color: #ffffff;
            background-color: #03c95a;
        }

        .leave-status-badge.inactive {
            background-color: #e70d0d;
        }

        .leave-status-badge::before {
            content: "";
            width: 6px;
            height: 6px;
            border-radius: 50%;
            background-color: #ffffff;
        }

        .btn-delete-icon {
            background: transparent;
            border: none;
            color: #4b5563;
            padding: 4px 6px;
            cursor: pointer;
        }

        .btn-delete-icon:hover {
            color: #dc2626;
        }

        #leaveTypeTable_wrapper .dataTables_length {
            float: left;
            margin-bottom: 15px;
        }

        #leaveTypeTable_wrapper .dataTables_filter {
            float: right;
            margin-bottom: 15px;
        }

        #leaveTypeTable_wrapper .dataTables_filter input {
            height: 36px;
            width: 210px;
            border: 1px solid #d1d5db;
            border-radius: 5px;
            padding: 5px 10px;
            margin-left: 8px;
        }

        #leaveTypeTable_wrapper .dataTables_length select {
            min-width: 68px;
            height: 34px;
            border: 1px solid #d1d5db;
            border-radius: 5px;
            padding: 4px 26px 4px 10px;
            margin: 0 6px;
        }

        #leaveTypeTable_wrapper .dataTables_info {
            padding-top: 14px;
            color: #6b7280;
            font-size: 13px;
        }

        #leaveTypeTable_wrapper .dataTables_paginate {
            padding-top: 12px;
        }
    </style>

    <!-- Page Wrapper -->
    <div class="page-wrapper">
        <div class="content">

            <!-- Breadcrumb -->
            <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
                <div class="my-auto mb-2">
                    <h2 class="mb-1">Leaves</h2>
                    <nav>
                        <ol class="breadcrumb mb-0">
                            <li class="breadcrumb-item">
                                <a href="<%: DashboardUrl %>">
                                    <i class="ti ti-smart-home"></i>
                                </a>
                            </li>
                            <li class="breadcrumb-item">Admin</li>
                            <li class="breadcrumb-item active" aria-current="page">Add LeaveType</li>
                        </ol>
                    </nav>
                </div>

                <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
                    <div class="mb-2">
                        <button type="button" id="addLeaveButton"
                            class="btn btn-primary d-flex align-items-center">
                            <i class="ti ti-circle-plus me-2"></i>
                            Add Leave Type
                        </button>
                    </div>

                    <div class="ms-2 head-icons">
                        <a href="javascript:void(0);" data-bs-toggle="tooltip"
                            data-bs-placement="top" title="Collapse" id="collapse-header">
                            <i class="ti ti-chevrons-up"></i>
                        </a>
                    </div>
                </div>
            </div>
            <!-- /Breadcrumb -->

            <!-- Message Panel -->
            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-info mb-3">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </asp:Panel>

            <!-- Add Leave Type Form -->
            <div id="leaveTypeForm" style="display: none;" class="add-leave-inline-box">
                <label for="<%= txtLeaveType.ClientID %>">Leave Type</label>
                <asp:TextBox ID="txtLeaveType" runat="server"
                    CssClass="add-leave-input"
                    placeholder="Enter Leave Type" />
                <asp:Button ID="btnSubmit" runat="server"
                    Text="Submit"
                    CssClass="btn btn-orange-submit"
                    OnClick="btnSubmit_Click" />
            </div>

            <!-- Leave Type List -->
            <div class="card">
                <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">
                    <h5 class="mb-0">LeaveType List</h5>
                </div>

                <div class="card-body">
                    <div class="custom-datatable-filter table-responsive">
                        <table class="table" id="leaveTypeTable">
                            <thead class="thead-light">
                                <tr>
                                    <th>Leave Type</th>
                                    <th>Status</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptLeaveTypes" runat="server" OnItemCommand="rptLeaveTypes_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("LeaveType") %></td>
                                            <td>
                                                <span class='<%# Eval("Status").ToString().Equals("Active", StringComparison.OrdinalIgnoreCase) ? "leave-status-badge" : "leave-status-badge inactive" %>'>
                                                    <%# Eval("Status") %>
                                                </span>
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="btnDelete" runat="server"
                                                    CssClass="btn-delete-icon"
                                                    ToolTip="Delete"
                                                    CommandName="DeleteLeaveType"
                                                    CommandArgument='<%# Eval("LeaveTypeId") %>'
                                                    OnClientClick="return confirm('Are you sure you want to delete this leave type?');">
                                                    <i class="ti ti-trash fs-16"></i>
                                                </asp:LinkButton>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
            <!-- /Leave Type List -->

        </div>
    </div>
    <!-- /Page Wrapper -->

    <script type="text/javascript">
        // @ts-nocheck
        window.addEventListener("load", function () {
            function initLeaveTypePage() {
                var $ = window.jQuery;

                $("#addLeaveButton").off("click").on("click", function () {
                    $("#leaveTypeForm").toggle();
                    $("#<%= txtLeaveType.ClientID %>").focus();
                });

                if ($.fn && $.fn.DataTable) {
                    if ($.fn.DataTable.isDataTable("#leaveTypeTable")) {
                        $("#leaveTypeTable").DataTable().destroy();
                    }

                    $("#leaveTypeTable").DataTable({
                        pageLength: 10,
                        lengthMenu: [
                            [5, 10, 25, -1],
                            [5, 10, 25, "All"]
                        ],
                        columnDefs: [
                            { orderable: false, targets: [2] }
                        ],
                        dom: 'lfrtip',
                        language: {
                            search: "Search:",
                            lengthMenu: "Show _MENU_ entries per page",
                            paginate: {
                                first: "First",
                                last: "Last",
                                next: "Next",
                                previous: "Previous"
                            }
                        }
                    });
                }
            }

            function loadDataTablesAndInit() {
                if (window.jQuery && window.jQuery.fn && window.jQuery.fn.DataTable) {
                    initLeaveTypePage();
                } else {
                    var dtScript = document.createElement("script");
                    dtScript.src = "https://cdn.datatables.net/1.13.5/js/jquery.dataTables.min.js";
                    dtScript.onload = initLeaveTypePage;
                    document.body.appendChild(dtScript);
                }
            }

            if (typeof window.jQuery === "undefined") {
                var jqScript = document.createElement("script");
                jqScript.src = '<%= ResolveUrl("~/assets/varun/js/jquery-3.7.1.min.js") %>';
                jqScript.onload = loadDataTablesAndInit;
                document.body.appendChild(jqScript);
            } else {
                loadDataTablesAndInit();
            }
        });
</script>
</asp:Content>
