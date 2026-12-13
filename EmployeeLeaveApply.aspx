<%@ Page Title="" Language="C#" MasterPageFile="~/Employee.Master" AutoEventWireup="true" CodeBehind="EmployeeLeaveApply.aspx.cs" Inherits="HRMS_Main.Controller.EmployeeLeaveApply" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Employee | SmartHR
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <!-- DataTables CSS -->
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.8/css/jquery.dataTables.min.css" />

    <style>
        .leave-wrapper {
            padding: 8px 4px;
        }

        /* Header & Breadcrumb */
        .leave-top-bar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 24px;
            flex-wrap: wrap;
            gap: 12px;
        }

        .leave-page-title {
            font-size: 24px;
            font-weight: 700;
            color: #253047;
            margin: 0 0 4px 0;
        }

        .leave-breadcrumb {
            display: flex;
            align-items: center;
            gap: 6px;
            font-size: 13px;
            color: #64748b;
            margin: 0;
        }

        .btn-orange-primary {
            background-color: #f36b21 !important;
            border-color: #f36b21 !important;
            color: #ffffff !important;
            font-weight: 600;
            font-size: 13px;
            padding: 9px 18px;
            border-radius: 6px;
            display: inline-flex;
            align-items: center;
            gap: 6px;
            cursor: pointer;
            transition: all 0.2s ease;
        }

        .btn-orange-primary:hover {
            background-color: #dc5b16 !important;
            border-color: #dc5b16 !important;
            color: #ffffff !important;
        }

        .btn-back-slate {
            background-color: #467b89 !important;
            border-color: #467b89 !important;
            color: #ffffff !important;
            font-weight: 600;
            font-size: 13px;
            padding: 9px 18px;
            border-radius: 6px;
        }

        .btn-back-slate:hover {
            background-color: #386571 !important;
            border-color: #386571 !important;
            color: #ffffff !important;
        }

        /* Summary Cards */
        .leave-cards-row {
            display: flex;
            flex-wrap: wrap;
            gap: 22px;
            margin-bottom: 28px;
        }

        .leave-summary-card {
            width: 310px;
            min-height: 108px;
            background: #ffffff;
            border: 1px solid #e5e7eb;
            border-radius: 8px;
            padding: 20px;
            position: relative;
            overflow: hidden;
            box-shadow: 0 1px 4px rgba(0, 0, 0, 0.04);
        }

        .leave-summary-card::before {
            content: "";
            position: absolute;
            right: 26px;
            top: -18px;
            width: 110px;
            height: 110px;
            background: #eff6ff;
            border-radius: 50%;
            z-index: 0;
        }

        .leave-card-label {
            font-size: 14px;
            color: #64748b;
            font-weight: 500;
            position: relative;
            z-index: 1;
        }

        .leave-card-count {
            font-size: 20px;
            font-weight: 700;
            color: #253047;
            margin: 4px 0 6px 0;
            position: relative;
            z-index: 1;
        }

        .leave-remaining-pill {
            display: inline-block;
            background: #dbeafe;
            color: #2580d8;
            font-size: 11px;
            font-weight: 600;
            padding: 4px 8px;
            border-radius: 4px;
            position: relative;
            z-index: 1;
        }

        .leave-card-icon-circle {
            position: absolute;
            right: -6px;
            top: -10px;
            width: 88px;
            height: 88px;
            background: #2184ee;
            border-radius: 50%;
            color: #ffffff;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 26px;
            z-index: 1;
        }

        /* Table Card */
        .leave-table-card {
            background: #ffffff;
            border: 1px solid #e5e7eb;
            border-radius: 8px;
            box-shadow: 0 1px 4px rgba(0, 0, 0, 0.04);
        }

        .leave-table-header {
            padding: 16px 20px;
            border-bottom: 1px solid #e5e7eb;
            font-size: 16px;
            font-weight: 700;
            color: #253047;
        }

        .leave-table-body {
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
        }

        .dataTables_wrapper .dataTables_filter input:focus {
            border-color: #f36b21;
        }

        #leaveTable {
            width: 100% !important;
            border-collapse: collapse !important;
        }

        #leaveTable thead th {
            background-color: #e5e7eb;
            color: #111827;
            font-weight: 700;
            font-size: 13px;
            padding: 12px 14px;
            border-bottom: 1px solid #d1d5db;
        }

        #leaveTable tbody td {
            padding: 12px 14px;
            border-bottom: 1px solid #e5e7eb;
            font-size: 13px;
            color: #334155;
            vertical-align: middle;
        }

        #leaveTable tbody tr:hover {
            background-color: #f8fafc;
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

        /* Status Pill Badges */
        .leave-status-badge {
            display: inline-flex;
            align-items: center;
            gap: 5px;
            padding: 4px 10px;
            border-radius: 5px;
            font-size: 11px;
            font-weight: 600;
            color: #ffffff;
        }

        .leave-status-dot {
            width: 5px;
            height: 5px;
            border-radius: 50%;
            background-color: #ffffff;
            display: inline-block;
        }

        .status-approved {
            background-color: #08bf78;
        }

        .status-rejected {
            background-color: #e60012;
        }

        .status-pending {
            background-color: #f59e0b;
        }

        .status-default {
            background-color: #64748b;
        }

        /* Bootstrap Modal Custom Match */
        #applyLeaveModal .modal-content {
            border: none;
            border-radius: 8px;
            box-shadow: 0 12px 35px rgba(15, 23, 42, 0.22);
        }

        #applyLeaveModal .modal-header {
            padding: 16px 22px;
            border-bottom: 1px solid #e5e7eb;
        }

        #applyLeaveModal .modal-title {
            font-size: 17px;
            font-weight: 700;
            color: #253047;
        }

        #applyLeaveModal .modal-body {
            padding: 22px;
        }

        #applyLeaveModal .form-label {
            font-size: 13px;
            font-weight: 500;
            color: #64748b;
            margin-bottom: 6px;
        }

        #applyLeaveModal .form-control,
        #applyLeaveModal .form-select {
            font-size: 13px;
            border: 1px solid #dfe3e8;
            border-radius: 5px;
            min-height: 40px;
            color: #253047;
        }

        #applyLeaveModal .form-control:focus,
        #applyLeaveModal .form-select:focus {
            border-color: #2184ee;
            box-shadow: none;
        }

        @media (max-width: 650px) {
            .leave-summary-card {
                width: 100%;
            }

            .leave-table-body {
                overflow-x: auto;
            }
        }
    </style>

    <div class="leave-wrapper">

        <!-- Page Success / Info Alert -->
        <asp:Panel ID="pnlPageAlert" runat="server" Visible="false" CssClass="alert alert-success alert-dismissible fade show mb-3" role="alert">
            <asp:Label ID="lblPageMessage" runat="server"></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
        </asp:Panel>

        <!-- Page Header & Top-Right Apply Button -->
        <div class="leave-top-bar">
            <div>
                <h2 class="leave-page-title">Leave Requests</h2>
                <div class="leave-breadcrumb">
                    <i class="ti ti-smart-home"></i>
                    <span>/</span>
                    <span>Employee</span>
                    <span>/</span>
                    <span class="text-dark fw-medium">Leave Requests</span>
                </div>
            </div>

            <button type="button" class="btn btn-orange-primary" onclick="openApplyLeaveModal()">
                <i class="ti ti-circle-plus fs-16"></i>
                <span>Apply Leave</span>
            </button>
        </div>

        <!-- Leave Balance Summary Cards (Repeater) -->
        <div class="leave-cards-row">
            <asp:Repeater ID="rptLeaveSummary" runat="server">
                <ItemTemplate>
                    <div class="leave-summary-card">
                        <div class="leave-card-label">
                            <%#: Eval("LeaveType") %>
                        </div>
                        <div class="leave-card-count">
                            <%#: Eval("TotalLeaves") %>
                        </div>
                        <span class="leave-remaining-pill">
                            Remaining Leaves : <%#: Eval("RemainingLeaves") %>
                        </span>
                        <div class="leave-card-icon-circle">
                            <i class="ti ti-calendar-event"></i>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <!-- Leave Requests Table Card (Repeater + DataTable) -->
        <div class="leave-table-card">
            <div class="leave-table-header">
                My Leave Requests
            </div>

            <div class="leave-table-body">
                <table id="leaveTable" class="display table table-hover mb-0">
                    <thead>
                        <tr>
                            <th>Leave ID</th>
                            <th>Leave Type</th>
                            <th>Start Date</th>
                            <th>End Date</th>
                            <th>Reason</th>
                            <th>No of Days</th>
                            <th>Status</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptLeaveRequests" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%#: Eval("LeaveRequestId") %></td>
                                    <td><%#: Eval("LeaveType") %></td>
                                    <td><%#: Convert.ToDateTime(Eval("StartDate")).ToString("dd-MM-yyyy") %></td>
                                    <td><%#: Convert.ToDateTime(Eval("EndDate")).ToString("dd-MM-yyyy") %></td>
                                    <td><%#: Eval("Reason") %></td>
                                    <td><%#: Eval("NumberOfDays") %></td>
                                    <td>
                                        <span class='<%# GetStatusClass(Eval("Status")) %>'>
                                            <span class="leave-status-dot"></span>
                                            <%#: Eval("Status") %>
                                        </span>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
        </div>

    </div>

    <!-- BOOTSTRAP 5 MODAL: APPLY LEAVE -->
    <div class="modal fade" id="applyLeaveModal" tabindex="-1" aria-labelledby="applyLeaveModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h5 class="modal-title" id="applyLeaveModalLabel">Apply Leave</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>

                <div class="modal-body">
                    <!-- Validation / Error Alert Inside Modal -->
                    <asp:Panel ID="pnlModalAlert" runat="server" Visible="false" CssClass="alert alert-danger py-2 px-3 mb-3" role="alert">
                        <asp:Label ID="lblModalMessage" runat="server" CssClass="fw-semibold fs-13"></asp:Label>
                    </asp:Panel>

                    <!-- Row 1: Leave Type (Left) & End Date (Right) -->
                    <div class="row">
                        <div class="col-md-6 mb-3">
                            <label class="form-label">Leave Type</label>
                            <div class="input-group">
                                <asp:DropDownList ID="ddlLeaveType" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="Select Leave Type" Value="" />
                                </asp:DropDownList>
                                <span class="input-group-text bg-white">
                                    <i class="ti ti-calendar-event text-muted"></i>
                                </span>
                            </div>
                        </div>

                        <div class="col-md-6 mb-3">
                            <label class="form-label">End Date</label>
                            <asp:TextBox ID="txtEndDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>

                    <!-- Row 2: Start Date (Left) & Reason (Right) -->
                    <div class="row">
                        <div class="col-md-6 mb-3">
                            <label class="form-label">Start Date</label>
                            <asp:TextBox ID="txtStartDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>

                        <div class="col-md-6 mb-3">
                            <label class="form-label">Reason</label>
                            <asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>

                    <!-- Action Buttons (Apply & Back to List) -->
                    <div class="d-flex align-items-center gap-2 mt-2">
                        <asp:Button ID="btnApply" runat="server" Text="Apply"
                            CssClass="btn btn-orange-primary"
                            CausesValidation="false"
                            OnClick="btnApply_Click" />

                        <button type="button" class="btn btn-back-slate" data-bs-dismiss="modal">
                            Back to List
                        </button>
                    </div>
                </div>

            </div>
        </div>
    </div>

    <script type="text/javascript">
// @ts-nocheck
var pendingOpenModal = false;

function loadExternalScript(src, callback) {
    var script = document.createElement("script");
    script.src = src;
    script.onload = callback;
    document.body.appendChild(script);
}

function openApplyLeaveModal() {
    var modalEl = document.getElementById("applyLeaveModal");
    if (!modalEl) return;

    if (typeof window.bootstrap !== "undefined" && window.bootstrap.Modal) {
        var modalInstance = window.bootstrap.Modal.getOrCreateInstance(modalEl);
        modalInstance.show();
        pendingOpenModal = false;
    } else {
        pendingOpenModal = true;
    }
}

function initializeLeaveTable() {
    if (!window.jQuery || !window.jQuery.fn.DataTable) return;

    var $ = window.jQuery;
    if ($.fn.DataTable.isDataTable("#leaveTable")) {
        $("#leaveTable").DataTable().destroy();
    }

    $("#leaveTable").DataTable({
        pageLength: 5,
        lengthMenu: [5, 10, 25, 50],
        searching: true,
        ordering: true,
        paging: true,
        info: true,
        order: [[0, "desc"]],
        language: {
            lengthMenu: "Row Per Page _MENU_ Entries",
            search: "Search:",
            emptyTable: "No leave requests found"
        }
    });
}

function setupLeavePage() {
    var initTableStep = function () {
        if (!window.jQuery.fn.DataTable) {
            loadExternalScript("https://cdn.datatables.net/1.13.8/js/jquery.dataTables.min.js", function () {
                initializeLeaveTable();
            });
        } else {
            initializeLeaveTable();
        }
    };

    var initBootstrapStep = function () {
        if (typeof window.bootstrap === "undefined") {
            loadExternalScript("https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js", function () {
                if (pendingOpenModal) openApplyLeaveModal();
                initTableStep();
            });
        } else {
            if (pendingOpenModal) openApplyLeaveModal();
            initTableStep();
        }
    };

    if (typeof window.jQuery === "undefined") {
        loadExternalScript("https://code.jquery.com/jquery-3.7.1.min.js", initBootstrapStep);
    } else {
        initBootstrapStep();
    }
}

window.addEventListener("load", setupLeavePage);
</script>
</asp:Content>