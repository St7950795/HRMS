<%@ Page Title="" Language="C#" MasterPageFile="~/Manager.Master" AutoEventWireup="true" CodeBehind="ViewLeaveRequests.aspx.cs" Inherits="HRMS_Main.Controller.ViewLeaveRequests" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" />
    <style>
        .leave-table-wrap {
            width: 100%;
            overflow-x: visible;
        }

        #leaveRequestsTable {
            width: 100% !important;
            border-collapse: collapse;
            font-size: 13px;
        }

        #leaveRequestsTable th,
        #leaveRequestsTable td {
            vertical-align: middle;
            padding: 10px 6px;
            word-wrap: break-word;
            overflow-wrap: break-word;
        }

        #leaveRequestsTable thead th {
            background-color: #f8f9fa;
            color: #202c4b;
            font-weight: 600;
            white-space: normal;
            line-height: 1.3;
        }

        #leaveRequestsTable thead th.sorting,
        #leaveRequestsTable thead th.sorting_asc,
        #leaveRequestsTable thead th.sorting_desc {
            padding-right: 18px !important;
        }

        #leaveRequestsTable tbody td {
            color: #6b7280;
        }

        #leaveRequestsTable .btn {
            white-space: nowrap;
        }

        .leave-filter {
            min-width: 145px;
            height: 45px;
            border: 1px solid #e5e7eb;
            border-radius: 6px;
            color: #6b7280;
            background-color: #fff;
        }

        .leave-status {
            display: inline-flex;
            align-items: center;
            gap: 5px;
            padding: 5px 10px;
            border-radius: 5px;
            font-size: 12px;
            font-weight: 600;
            white-space: nowrap;
        }

        .leave-status::before {
            content: "";
            display: inline-block;
            width: 5px;
            height: 5px;
            border-radius: 50%;
            background-color: #fff;
        }

        .leave-status i {
            margin-right: 4px;
        }

        .leave-status.approved {
            color: #fff;
            background: #03c95a;
        }

        .leave-status.rejected {
            color: #fff;
            background: #e70d0d;
        }

        .leave-status.pending {
            color: #fff;
            background: #f59e0b;
        }

        .leave-action {
            display: inline-flex;
            gap: 5px;
        }

        .leave-action .btn {
            padding: 5px 8px;
            font-size: 12px;
            border-radius: 5px;
        }

        #leaveRequestsTable_wrapper {
            width: 100%;
        }

        #leaveRequestsTable_wrapper .dt-buttons {
            display: none !important;
        }

        #leaveRequestsTable_wrapper .dataTables_length {
            float: left;
            margin-bottom: 15px;
        }

        #leaveRequestsTable_wrapper .dataTables_filter {
            float: right;
            text-align: right;
            margin-bottom: 15px;
        }

        #leaveRequestsTable_wrapper .dataTables_length label,
        #leaveRequestsTable_wrapper .dataTables_filter label {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            margin-bottom: 0;
            white-space: nowrap;
        }

        #leaveRequestsTable_wrapper .dataTables_filter input {
            height: 35px;
            width: 200px;
            border: 1px solid #ddd;
            border-radius: 5px;
            padding: 5px 10px;
            margin-left: 0;
        }

        #leaveRequestsTable_wrapper .dataTables_length select {
            height: 32px;
            border: 1px solid #ddd;
            border-radius: 5px;
            padding: 3px 8px;
        }

        #leaveRequestsTable_wrapper .dataTables_info {
            padding-top: 15px;
        }

        #leaveRequestsTable_wrapper .dataTables_paginate {
            padding-top: 10px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />

    <div id="global-loader" style="display: none;">
        <div class="page-loader"></div>
    </div>

    <!-- Breadcrumb -->
    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
        <div class="my-auto mb-2">
            <h2 class="mb-1">Leave Requests</h2>
            <nav>
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">
                        <a href="index.html"><i class="ti ti-smart-home"></i></a>
                    </li>
                    <li class="breadcrumb-item">Manager</li>
                    <li class="breadcrumb-item active" aria-current="page">View Leave Requests</li>
                </ol>
            </nav>
        </div>

        <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
            <div class="me-2 mb-2">
                <div class="dropdown">
                    <a href="javascript:void(0);" class="dropdown-toggle btn btn-white d-inline-flex align-items-center" data-bs-toggle="dropdown">
                        <i class="ti ti-file-export me-1"></i>Export
                    </a>
                    <ul class="dropdown-menu dropdown-menu-end p-3">
                        <li>
                            <a href="javascript:void(0);" class="dropdown-item rounded-1" id="exportPdf">
                                <i class="ti ti-file-type-pdf me-1"></i>Export as PDF
                            </a>
                        </li>
                        <li>
                            <a href="javascript:void(0);" class="dropdown-item rounded-1" id="exportExcel">
                                <i class="ti ti-file-type-xls me-1"></i>Export as Excel
                            </a>
                        </li>
                    </ul>
                </div>
            </div>

            <div class="head-icons ms-2">
                <a href="javascript:void(0);" class="" data-bs-toggle="tooltip" data-bs-placement="top" data-bs-original-title="Collapse" id="collapse-header">
                    <i class="ti ti-chevrons-up"></i>
                </a>
            </div>
        </div>
    </div>
    <!-- /Breadcrumb -->

    <!-- Messages -->
    <asp:Panel ID="pnlMessage" runat="server" Visible="false">
        <asp:Label ID="lblMessage" runat="server"></asp:Label>
    </asp:Panel>

    <!-- Leaves list -->
    <div class="card">

        <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-1">

            <div class="d-flex">
                <h5 class="me-2">Leave List</h5>
            </div>

            <!-- Leave Type Filter -->
            <div class="dropdown me-3">
                <asp:DropDownList
                    ID="ddlLeaveType"
                    runat="server"
                    CssClass="form-select leave-filter">
                </asp:DropDownList>
            </div>

            <!-- Date Filter -->
            <div class="dropdown">
                <select id="startDateSortBy" class="form-select leave-filter">
                    <option value="">Filters</option>
                    <option value="last7days">Last 7 Days</option>
                    <option value="lastMonth">Last Month</option>
                    <option value="today">Today</option>
                    <option value="thisYear">This Year</option>
                    <option value="yesterday">Yesterday</option>
                </select>
            </div>

            <!-- Sort Filter -->
            <div class="dropdown">
                <asp:DropDownList
                    ID="ddlSort"
                    runat="server"
                    CssClass="form-select leave-filter">
                    <asp:ListItem Text="Ascending" Value="ascending" />
                    <asp:ListItem Text="Descending" Value="descending" />
                    <asp:ListItem Text="Recently Added" Value="today" />
                </asp:DropDownList>
            </div>

            <asp:TextBox ID="txtSearch" runat="server" Style="display:none;"></asp:TextBox>

        </div>

        <div class="card-body">

            <div class="leave-table-wrap">

                <table class="table table-bordered mt-4" id="leaveRequestsTable">

                    <thead>
                        <tr>
                            <th>Leave ID</th>
                            <th>Leave Type</th>
                            <th>Employees</th>
                            <th>Approved By</th>
                            <th>Start Date</th>
                            <th>End Date</th>
                            <th>Reason</th>
                            <th>No of Days</th>
                            <th>Status</th>
                            <th>Action</th>
                        </tr>
                    </thead>

                    <tbody>

                        <asp:Repeater
                            ID="rptLeaveRequests"
                            runat="server"
                            OnItemCommand="rptLeaveRequests_ItemCommand"
                            OnItemDataBound="rptLeaveRequests_ItemDataBound">

                            <ItemTemplate>

                                <tr>

                                    <td>
                                        <%# Eval("LeaveRequestId") %>
                                    </td>

                                    <td>
                                        <%# Eval("LeaveType") %>
                                    </td>

                                    <td>
                                        <%# Eval("EmployeeName") %>
                                    </td>

                                    <td>
                                        <%# Eval("ApprovedBy") %>
                                    </td>

                                    <td data-order='<%# Eval("StartDate", "{0:yyyy-MM-dd}") %>'>
                                        <%# Eval("StartDate", "{0:dd-MM-yyyy}") %>
                                    </td>

                                    <td data-order='<%# Eval("EndDate", "{0:yyyy-MM-dd}") %>'>
                                        <%# Eval("EndDate", "{0:dd-MM-yyyy}") %>
                                    </td>

                                    <td>
                                        <%# Eval("Reason") %>
                                    </td>

                                    <td>
                                        <%# Eval("NumberOfDays") %>
                                    </td>

                                    <td>
                                        <asp:Label
                                            ID="lblStatus"
                                            runat="server"
                                            Text='<%# Eval("Status") %>'>
                                        </asp:Label>
                                    </td>

                                    <td>
                                        <div class="leave-action">

                                            <asp:LinkButton
                                                ID="btnApprove"
                                                runat="server"
                                                CssClass="btn btn-sm btn-success"
                                                CommandName="ApproveLeave"
                                                CommandArgument='<%# Eval("LeaveRequestId") %>'
                                                OnClientClick="return confirm('Are you sure you want to approve this leave request?');">
                                                Approve
                                            </asp:LinkButton>

                                            <asp:LinkButton
                                                ID="btnReject"
                                                runat="server"
                                                CssClass="btn btn-sm btn-danger"
                                                CommandName="RejectLeave"
                                                CommandArgument='<%# Eval("LeaveRequestId") %>'
                                                OnClientClick="return confirm('Are you sure you want to reject this leave request?');">
                                                Reject
                                            </asp:LinkButton>

                                        </div>
                                    </td>

                                </tr>

                            </ItemTemplate>

                        </asp:Repeater>

                    </tbody>

                </table>

            </div>

        </div>
    </div>
    <!-- /Leaves list -->

    <div class="footer d-sm-flex align-items-center justify-content-between border-top bg-white p-3">
        <p class="mb-0">2014 - 2025 &copy; SmartHR.</p>
        <p>Designed &amp; Developed By <a href="javascript:void(0);" class="text-primary">Dreams</a></p>
    </div>


    <!-- Add Leaves -->
    <div class="modal fade" id="add_leaves">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title">Add Leave</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>

                <div>
                    <div class="modal-body pb-0">
                        <div class="row">

                            <div class="col-md-12">
                                <div class="mb-3">
                                    <label class="form-label">Employee Name</label>
                                    <select class="select">
                                        <option>Select</option>
                                        <option>Anthony Lewis</option>
                                        <option>Brian Villalobos</option>
                                        <option>Harvey Smith</option>
                                    </select>
                                </div>
                            </div>

                            <div class="col-md-12">
                                <div class="mb-3">
                                    <label class="form-label">Leave Type</label>
                                    <select class="select">
                                        <option>Select</option>
                                        <option>Medical Leave</option>
                                        <option>Casual Leave</option>
                                        <option>Annual Leave</option>
                                    </select>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="mb-3">
                                    <label class="form-label">From</label>
                                    <div class="input-icon-end position-relative">
                                        <input type="text" class="form-control datetimepicker" placeholder="dd/mm/yyyy">
                                        <span class="input-icon-addon">
                                            <i class="ti ti-calendar text-gray-7"></i>
                                        </span>
                                    </div>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="mb-3">
                                    <label class="form-label">To</label>
                                    <div class="input-icon-end position-relative">
                                        <input type="text" class="form-control datetimepicker" placeholder="dd/mm/yyyy">
                                        <span class="input-icon-addon">
                                            <i class="ti ti-calendar text-gray-7"></i>
                                        </span>
                                    </div>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="mb-3">
                                    <div class="input-icon-end position-relative">
                                        <input type="text" class="form-control datetimepicker" placeholder="dd/mm/yyyy" disabled>
                                        <span class="input-icon-addon">
                                            <i class="ti ti-calendar text-gray-7"></i>
                                        </span>
                                    </div>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="mb-3">
                                    <select class="select">
                                        <option>Select</option>
                                        <option>Full DAy</option>
                                        <option>First Half</option>
                                        <option>Second Half</option>
                                    </select>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="mb-3">
                                    <label class="form-label">No of Days</label>
                                    <input type="text" class="form-control" disabled>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="mb-3">
                                    <label class="form-label">Remaining Days</label>
                                    <input type="text" class="form-control" value="8" disabled>
                                </div>
                            </div>

                            <div class="col-md-12">
                                <div class="mb-3">
                                    <label class="form-label">Reason</label>
                                    <textarea class="form-control" rows="3"></textarea>
                                </div>
                            </div>

                        </div>
                    </div>

                    <div class="modal-footer">
                        <button type="button" class="btn btn-light me-2" data-bs-dismiss="modal">Cancel</button>
                        <button type="button" class="btn btn-primary">Add Leave</button>
                    </div>
                </div>

            </div>
        </div>
    </div>
    <!-- /Add Leaves -->


    <!-- Edit Leaves -->
    <div class="modal fade" id="edit_leaves">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title">Edit Leave</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>

                <div>
                    <div class="modal-body pb-0">
                        <div class="row">

                            <div class="col-md-12">
                                <div class="mb-3">
                                    <label class="form-label">Employee Name</label>
                                    <select class="select">
                                        <option selected>Anthony Lewis</option>
                                        <option>Brian Villalobos</option>
                                        <option>Harvey Smith</option>
                                    </select>
                                </div>
                            </div>

                            <div class="col-md-12">
                                <div class="mb-3">
                                    <label class="form-label">Leave Type</label>
                                    <select class="select">
                                        <option selected>Medical Leave</option>
                                        <option>Casual Leave</option>
                                        <option>Annual Leave</option>
                                    </select>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="mb-3">
                                    <label class="form-label">From</label>
                                    <div class="input-icon-end position-relative">
                                        <input type="text" class="form-control datetimepicker" value="14 Jan 24" placeholder="dd/mm/yyyy">
                                        <span class="input-icon-addon">
                                            <i class="ti ti-calendar text-gray-7"></i>
                                        </span>
                                    </div>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="mb-3">
                                    <label class="form-label">To</label>
                                    <div class="input-icon-end position-relative">
                                        <input type="text" class="form-control datetimepicker" value="15/01/24" placeholder="dd/mm/yyyy">
                                        <span class="input-icon-addon">
                                            <i class="ti ti-calendar text-gray-7"></i>
                                        </span>
                                    </div>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="mb-3">
                                    <div class="input-icon-end position-relative">
                                        <input type="text" class="form-control datetimepicker" value="15/01/24" disabled>
                                        <span class="input-icon-addon">
                                            <i class="ti ti-calendar text-gray-7"></i>
                                        </span>
                                    </div>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="mb-3">
                                    <select class="select">
                                        <option>Select</option>
                                        <option>Full DAy</option>
                                        <option selected>First Half</option>
                                        <option>Second Half</option>
                                    </select>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="mb-3">
                                    <label class="form-label">No of Days</label>
                                    <input type="text" class="form-control" value="01" disabled>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="mb-3">
                                    <label class="form-label">Remaining Days</label>
                                    <input type="text" class="form-control" value="07" disabled>
                                </div>
                            </div>

                            <div class="col-md-12">
                                <div class="d-flex align-items-center mb-3">

                                    <div class="form-check me-2">
                                        <input class="form-check-input" type="radio" name="leave1" value="option4" id="leave6">
                                        <label class="form-check-label" for="leave6">Full Day</label>
                                    </div>

                                    <div class="form-check me-2">
                                        <input class="form-check-input" type="radio" name="leave1" value="option5" id="leave5">
                                        <label class="form-check-label" for="leave5">First Half</label>
                                    </div>

                                    <div class="form-check me-2">
                                        <input class="form-check-input" type="radio" name="leave1" value="option6" id="leave4">
                                        <label class="form-check-label" for="leave4">Second Half</label>
                                    </div>

                                </div>
                            </div>

                            <div class="col-md-12">
                                <div class="mb-3">
                                    <label class="form-label">Reason</label>
                                    <textarea class="form-control" rows="3"> Going to Hospital </textarea>
                                </div>
                            </div>

                        </div>
                    </div>

                    <div class="modal-footer">
                        <button type="button" class="btn btn-light me-2" data-bs-dismiss="modal">Cancel</button>
                        <button type="button" class="btn btn-primary">Save Changes</button>
                    </div>
                </div>

            </div>
        </div>
    </div>
    <!-- /Edit Leaves -->


    <!-- Delete Modal -->
    <div class="modal fade" id="delete_modal">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-body text-center">

                    <span class="avatar avatar-xl bg-transparent-danger text-danger mb-3">
                        <i class="ti ti-trash-x fs-36"></i>
                    </span>

                    <h4 class="mb-1">Confirm Delete</h4>
                    <p class="mb-3">You want to delete all the marked items, this cant be undone once you delete.</p>

                    <div class="d-flex justify-content-center">
                        <a href="javascript:void(0);" class="btn btn-light me-3" data-bs-dismiss="modal">Cancel</a>
                        <a href="leaves.html" class="btn btn-danger">Yes, Delete</a>
                    </div>

                </div>
            </div>
        </div>
    </div>
    <!-- /Delete Modal -->


    <!-- Datatable JS -->
    <script defer src='<%= ResolveUrl("~/html/template/assets/js/jquery.dataTables.min.js") %>'></script>
    <script defer src='<%= ResolveUrl("~/html/template/assets/js/dataTables.bootstrap5.min.js") %>'></script>

    <!-- DataTables Export JS -->
    <script defer src="https://cdn.datatables.net/buttons/2.3.6/js/dataTables.buttons.min.js"></script>
    <script defer src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>
    <script defer src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/pdfmake.min.js"></script>
    <script defer src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/vfs_fonts.js"></script>
    <script defer src="https://cdn.datatables.net/buttons/2.3.6/js/buttons.html5.min.js"></script>


    <!-- Leave Requests DataTable -->
    <script>
        // @ts-nocheck
        document.addEventListener('DOMContentLoaded', function () {
            if (typeof window.jQuery === 'undefined' || !jQuery.fn.DataTable) {
                return;
            }

            var $ = window.jQuery;

            var table = $('#leaveRequestsTable').DataTable({
                autoWidth: false,
                pageLength: 10,
                lengthMenu: [[5, 10, 25, -1], [5, 10, 25, "All"]],
                order: [],
                columnDefs: [
                    { orderable: false, targets: [9] }
                ],
                dom: 'lBfrtip',
                buttons: [
                    {
                        extend: 'pdfHtml5',
                        text: 'Export as PDF',
                        className: 'd-none',
                        title: 'Leave Request Details'
                    },
                    {
                        extend: 'excelHtml5',
                        text: 'Export as Excel',
                        className: 'd-none',
                        title: 'Leave Request Details'
                    }
                ]
            });

            // Export PDF
            $('#exportPdf').click(function () {
                table.button('.buttons-pdf').trigger();
            });

            // Export Excel
            $('#exportExcel').click(function () {
                table.button('.buttons-excel').trigger();
            });

            // Leave Type Filter
            $('#<%= ddlLeaveType.ClientID %>').on('change', function () {
                var filterValue = $(this).find('option:selected').text();

                if ($(this).val() === "0" || filterValue === "All Leave Types") {
                    table.column(1).search('').draw();
                } else {
                    table.column(1).search('^' + $.fn.dataTable.util.escapeRegex(filterValue) + '$', true, false).draw();
                }
            });



            // Date Filter
            var selectedDateFilter = '';

            $.fn.dataTable.ext.search.push(function (settings, data) {

                if (settings.nTable.id !== 'leaveRequestsTable') {
                    return true;
                }

                if (!selectedDateFilter) {
                    return true;
                }

                var dateText = data[4];
                var parts = dateText.split('-');

                if (parts.length !== 3) {
                    return true;
                }

                var startDate = new Date(
                    parseInt(parts[2], 10),
                    parseInt(parts[1], 10) - 1,
                    parseInt(parts[0], 10)
                );

                startDate.setHours(0, 0, 0, 0);

                var today = new Date();
                today.setHours(0, 0, 0, 0);

                var sevenDaysAgo = new Date(today);
                sevenDaysAgo.setDate(today.getDate() - 7);

                var firstDayLastMonth = new Date(
                    today.getFullYear(), today.getMonth() - 1, 1
                );

                var lastDayLastMonth = new Date(
                    today.getFullYear(), today.getMonth(), 0
                );

                var yesterday = new Date(today);
                yesterday.setDate(today.getDate() - 1);

                switch (selectedDateFilter) {
                    case 'last7days':
                        return startDate >= sevenDaysAgo && startDate <= today;

                    case 'lastMonth':
                        return startDate >= firstDayLastMonth &&
                            startDate <= lastDayLastMonth;

                    case 'today':
                        return startDate.getTime() === today.getTime();

                    case 'thisYear':
                        return startDate.getFullYear() === today.getFullYear();

                    case 'yesterday':
                        return startDate.getTime() === yesterday.getTime();

                    default:
                        return true;
                }
            });

            $('#startDateSortBy').on('change', function () {
                selectedDateFilter = $(this).val();
                table.draw();
            });

            // Sort by Start Date
            $('#<%= ddlSort.ClientID %>').on('change', function () {

                var sortBy = $(this).val();

                if (sortBy === 'ascending') {
                    table.order([4, 'asc']).draw();
                }
                else if (sortBy === 'descending') {
                    table.order([4, 'desc']).draw();
                }
                else if (sortBy === 'today') {
                    table.order([0, 'desc']).draw();
                }
            });

        });
</script>

</asp:Content>