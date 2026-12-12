<%@ Page Title="" Language="C#" MasterPageFile="~/Employee.Master" AutoEventWireup="true" CodeBehind="EmployeeViewMyLeaveRequests.aspx.cs" Inherits="HRMS_Main.Controller.EmployeeViewMyLeaveRequests" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
   Employee | Department Leave Details  
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <!-- DataTables CSS -->
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.8/css/jquery.dataTables.min.css" />

    <style>
        .dept-leave-wrapper {
            padding: 8px 4px;
        }

        /* Header & Breadcrumb */
        .dept-top-bar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 24px;
            flex-wrap: wrap;
            gap: 12px;
        }

        .dept-page-title {
            font-size: 24px;
            font-weight: 700;
            color: #253047;
            margin: 0 0 4px 0;
        }

        .dept-breadcrumb {
            display: flex;
            align-items: center;
            gap: 6px;
            font-size: 13px;
            color: #64748b;
            margin: 0;
        }

        /* Export Button */
        .btn-export-white {
            background-color: #ffffff !important;
            border: 1px solid #dfe3e8 !important;
            color: #253047 !important;
            font-weight: 500;
            font-size: 13px;
            padding: 8px 15px;
            border-radius: 6px;
            display: inline-flex;
            align-items: center;
            gap: 7px;
            box-shadow: 0 1px 2px rgba(0, 0, 0, 0.03);
        }

        .btn-export-white:hover {
            background-color: #f8fafc !important;
            border-color: #cbd5e1 !important;
        }

        /* Table Card */
        .dept-table-card {
            background: #ffffff;
            border: 1px solid #e5e7eb;
            border-radius: 8px;
            box-shadow: 0 1px 4px rgba(0, 0, 0, 0.04);
        }

        .dept-table-header {
            padding: 16px 20px;
            border-bottom: 1px solid #e5e7eb;
            font-size: 16px;
            font-weight: 700;
            color: #253047;
        }

        .dept-table-body {
            padding: 20px;
        }

        /* DataTable Controls Styling */
        .dataTables_wrapper .dataTables_length {
            margin-bottom: 16px;
            font-size: 13px;
            color: #64748b;
        }

        .dataTables_wrapper .dataTables_length select {
            border: 1px solid #dfe3e8;
            border-radius: 5px;
            padding: 4px 10px;
            margin: 0 6px;
            background-color: #ffffff;
            color: #253047;
            outline: none;
        }

        .dataTables_wrapper .dataTables_filter {
            margin-bottom: 16px;
            font-size: 13px;
            color: #64748b;
        }

        .dataTables_wrapper .dataTables_filter input {
            border: 1px solid #dfe3e8;
            border-radius: 5px;
            padding: 5px 10px;
            margin-left: 8px;
            outline: none;
            min-width: 190px;
        }

        .dataTables_wrapper .dataTables_filter input:focus {
            border-color: #f36b21;
        }

        #deptLeaveTable {
            width: 100% !important;
            border-collapse: collapse !important;
        }

        #deptLeaveTable thead th {
            background-color: #e5e7eb;
            color: #111827;
            font-weight: 700;
            font-size: 13px;
            padding: 12px 14px;
            border-bottom: 1px solid #d1d5db;
        }

        #deptLeaveTable tbody td {
            padding: 13px 14px;
            border-bottom: 1px solid #e5e7eb;
            font-size: 13px;
            color: #334155;
            vertical-align: middle;
        }

        /* Fix DataTables .sorting_1 dark column/first-row highlight */
        table.dataTable.display tbody tr > .sorting_1,
        table.dataTable.display tbody tr.odd > .sorting_1,
        table.dataTable.display tbody tr.even > .sorting_1,
        table.dataTable.stripe tbody tr.odd > .sorting_1,
        table.dataTable.stripe tbody tr.even > .sorting_1 {
            background-color: transparent !important;
            box-shadow: none !important;
        }

        #deptLeaveTable tbody tr:hover,
        #deptLeaveTable tbody tr:hover > td,
        table.dataTable.display tbody tr:hover > .sorting_1 {
            background-color: #f8fafc !important;
        }

        .dataTables_wrapper .dataTables_info {
            font-size: 13px;
            color: #64748b;
            padding-top: 14px;
        }

        .dataTables_wrapper .dataTables_paginate {
            padding-top: 10px;
        }

        .dataTables_wrapper .dataTables_paginate .paginate_button.current,
        .dataTables_wrapper .dataTables_paginate .paginate_button.current:hover {
            background: #f36b21 !important;
            color: #ffffff !important;
            border: 1px solid #f36b21 !important;
            border-radius: 5px !important;
        }

        .dataTables_wrapper .dataTables_paginate .paginate_button:hover {
            background: #fff7f0 !important;
            color: #f36b21 !important;
            border: 1px solid #f36b21 !important;
            border-radius: 5px !important;
        }

        /* Status Pill Badge */
        .dept-status-badge {
            display: inline-flex;
            align-items: center;
            gap: 5px;
            padding: 4px 10px;
            border-radius: 5px;
            font-size: 11px;
            font-weight: 600;
            color: #ffffff;
            line-height: 1.2;
        }

        .dept-status-dot {
            width: 5px;
            height: 5px;
            border-radius: 50%;
            background-color: #ffffff;
            display: inline-block;
        }

        .status-active {
            background-color: #08bf78;
        }

        .status-inactive {
            background-color: #e60012;
        }

        /* Action Delete Icon Button */
        .btn-action-delete {
            color: #64748b;
            background: transparent;
            border: none;
            padding: 4px 6px;
            font-size: 16px;
            cursor: pointer;
            transition: color 0.2s ease;
            text-decoration: none;
        }

        .btn-action-delete:hover {
            color: #e60012;
        }

        @media (max-width: 650px) {
            .dept-table-body {
                overflow-x: auto;
            }
        }
    </style>

    <div class="dept-leave-wrapper">

        <!-- Alert Message -->
        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show mb-3" role="alert">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
        </asp:Panel>

        <!-- Page Heading, Breadcrumb & Top-Right Export Dropdown -->
        <div class="dept-top-bar">
            <div>
                <h2 class="dept-page-title">Leaves</h2>
                <div class="dept-breadcrumb">
                    <i class="ti ti-smart-home"></i>
                    <span>/</span>
                    <span>Admin</span>
                    <span>/</span>
                    <span class="text-dark fw-medium">Department Leave Allocation</span>
                </div>
            </div>

            <div class="dropdown">
                <button class="btn btn-export-white dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">
                    <i class="ti ti-file-export"></i>
                    <span>Export</span>
                </button>
                <ul class="dropdown-menu dropdown-menu-end">
                    <li>
                        <asp:LinkButton ID="lnkExportExcel" runat="server" CssClass="dropdown-item" OnClick="lnkExportExcel_Click">
                            <i class="ti ti-file-spreadsheet me-2"></i>Export as Excel (.xls)
                        </asp:LinkButton>
                    </li>
                    <li>
                        <asp:LinkButton ID="lnkExportCsv" runat="server" CssClass="dropdown-item" OnClick="lnkExportCsv_Click">
                            <i class="ti ti-file-text me-2"></i>Export as CSV (.csv)
                        </asp:LinkButton>
                    </li>
                </ul>
            </div>
        </div>

        <!-- Department Leave Details Table Card -->
        <div class="dept-table-card">
            <div class="dept-table-header">
                Department Leave Details
            </div>

            <div class="dept-table-body">
                <table id="deptLeaveTable" class="display table table-hover mb-0">
                    <thead>
                        <tr>
                            <th>Department Name</th>
                            <th>Leave Type</th>
                            <th>No. of Leaves</th>
                            <th>Status</th>
                            <th>Action</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptDepartmentLeaves" runat="server" OnItemCommand="rptDepartmentLeaves_ItemCommand">
                            <ItemTemplate>
                                <tr>
                                    <td><%#: Eval("DepartmentName") %></td>
                                    <td><%#: Eval("LeaveType") %></td>
                                    <td><%#: Eval("LeavesCount") %></td>
                                    <td>
                                        <span class='dept-status-badge <%# string.Equals(Convert.ToString(Eval("Status")), "Active", StringComparison.OrdinalIgnoreCase) ? "status-active" : "status-inactive" %>'>
                                            <span class="dept-status-dot"></span>
                                            <%#: Eval("Status") %>
                                        </span>
                                    </td>
                                    <td>
                                        <asp:LinkButton ID="lnkDelete" runat="server"
                                            CommandName="DeleteLeave"
                                            CommandArgument='<%# Eval("DepartmentLeavesId") %>'
                                            CssClass="btn-action-delete"
                                            ToolTip="Delete"
                                            OnClientClick="return confirm('Are you sure you want to delete this leave allocation?');">
                                            <i class="ti ti-trash"></i>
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

    <script type="text/javascript">
// @ts-nocheck
function loadScriptDynamic(src, callback) {
    var s = document.createElement("script");
    s.src = src;
    s.onload = callback;
    document.body.appendChild(s);
}

function initDeptLeaveDataTable() {
    if (!window.jQuery || !window.jQuery.fn.DataTable) return;

    var $ = window.jQuery;
    if ($.fn.DataTable.isDataTable("#deptLeaveTable")) {
        $("#deptLeaveTable").DataTable().destroy();
    }

    $("#deptLeaveTable").DataTable({
        pageLength: 10,
        lengthMenu: [5, 10, 25, 50],
        searching: true,
        ordering: true,
        paging: true,
        info: true,
        columnDefs: [
            { orderable: false, targets: [4] }
        ],
        language: {
            lengthMenu: "Show _MENU_ entries",
            search: "Search:",
            emptyTable: "No department leave details found"
        }
    });
}

function bootDeptLeavePage() {
    var startTable = function () {
        if (!window.jQuery.fn.DataTable) {
            loadScriptDynamic("https://cdn.datatables.net/1.13.8/js/jquery.dataTables.min.js", function () {
                initDeptLeaveDataTable();
            });
        } else {
            initDeptLeaveDataTable();
        }
    };

    var ensureBootstrap = function () {
        if (typeof window.bootstrap === "undefined") {
            loadScriptDynamic("https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js", startTable);
        } else {
            startTable();
        }
    };

    if (typeof window.jQuery === "undefined") {
        loadScriptDynamic("https://code.jquery.com/jquery-3.7.1.min.js", ensureBootstrap);
    } else {
        ensureBootstrap();
    }
}

window.addEventListener("load", bootDeptLeavePage);
</script>
</asp:Content>