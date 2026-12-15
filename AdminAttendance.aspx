<%@ Page Title="Attendance Admin" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminAttendance.aspx.cs" Inherits="HRMS_Main.Controller.AdminAttendance" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" />

    <style>
        .att-filter-control {
            min-width: 145px;
            height: 38px;
            border: 1px solid #e5e7eb;
            border-radius: 6px;
            font-size: 13px;
            color: #374151;
            background-color: #ffffff;
        }

        .att-status-badge {
            display: inline-flex;
            align-items: center;
            gap: 5px;
            padding: 4px 10px;
            border-radius: 5px;
            font-size: 11px;
            font-weight: 600;
            color: #ffffff;
            white-space: nowrap;
        }

        .att-status-badge::before {
            content: "";
            width: 5px;
            height: 5px;
            border-radius: 50%;
            background-color: #ffffff;
        }

        .att-status-badge.present {
            background-color: #03c95a;
        }

        .att-status-badge.absent {
            background-color: #e70d0d;
        }

        .att-status-badge.halfday {
            background-color: #f59e0b;
        }

        .prod-hours-badge {
            display: inline-flex;
            align-items: center;
            gap: 5px;
            padding: 4px 10px;
            border-radius: 5px;
            font-size: 11px;
            font-weight: 600;
            color: #ffffff;
            background-color: #e70d0d;
        }

        .prod-hours-badge.good {
            background-color: #03c95a;
        }

        .prod-hours-badge::before {
            content: "";
            width: 5px;
            height: 5px;
            border-radius: 50%;
            background-color: #ffffff;
        }

        .emp-cell-wrap {
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .emp-cell-avatar {
            width: 34px;
            height: 34px;
            border-radius: 50%;
            object-fit: cover;
        }

        .btn-edit-modal {
            background: transparent;
            border: 1px solid #e5e7eb;
            border-radius: 5px;
            color: #374151;
            padding: 4px 8px;
            cursor: pointer;
        }

        .btn-edit-modal:hover {
            background-color: #f26522;
            border-color: #f26522;
            color: #ffffff;
        }

        .btn-orange-save {
            background-color: #f26522;
            border-color: #f26522;
            color: #ffffff;
            font-weight: 500;
        }

        .btn-orange-save:hover {
            background-color: #d95314;
            border-color: #d95314;
            color: #ffffff;
        }

        .admin-attendance-page,
        .admin-attendance-page .card-body,
        #attendanceTable_wrapper {
            min-width: 0;
            max-width: 100%;
        }

        .admin-attendance-page .dataTables_scrollBody {
            overflow-x: auto;
        }

        #attendanceTable_wrapper .dt-buttons {
            display: none !important;
        }

        #attendanceTable_wrapper .dataTables_length {
            float: left;
            margin-bottom: 15px;
        }

        #attendanceTable_wrapper .dataTables_filter {
            float: right;
            margin-bottom: 15px;
        }

        #attendanceTable_wrapper .dataTables_filter input {
            height: 36px;
            width: 210px;
            border: 1px solid #d1d5db;
            border-radius: 5px;
            padding: 5px 10px;
            margin-left: 8px;
        }

        #attendanceTable_wrapper .dataTables_length select {
            min-width: 68px;
            height: 34px;
            border: 1px solid #d1d5db;
            border-radius: 5px;
            padding: 4px 26px 4px 10px;
            margin: 0 6px;
        }

        #attendanceTable_wrapper .dataTables_info {
            padding-top: 14px;
            color: #6b7280;
            font-size: 13px;
        }

        #attendanceTable_wrapper .dataTables_paginate {
            padding-top: 12px;
        }
    </style>

    <!-- Page Wrapper -->
    <div class="admin-attendance-page">
        <div>

            <!-- Breadcrumb -->
            <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
                <div class="my-auto mb-2">
                    <h2 class="mb-1">Attendance Admin</h2>
                    <nav>
                        <ol class="breadcrumb mb-0">
                            <li class="breadcrumb-item">
                                <a href="<%: DashboardUrl %>">
                                    <i class="ti ti-smart-home"></i>
                                </a>
                            </li>
                            <li class="breadcrumb-item">Employee</li>
                            <li class="breadcrumb-item active" aria-current="page">
                                Attendance Admin
                            </li>
                        </ol>
                    </nav>
                </div>

                <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">

                    <!-- Export Dropdown -->
                    <div class="me-2 mb-2">
                        <div class="dropdown">
                            <button class="btn btn-white dropdown-toggle d-inline-flex align-items-center"
                                type="button" id="exportDropdown"
                                data-bs-toggle="dropdown" aria-expanded="false">
                                <i class="ti ti-file-export me-1"></i> Export
                            </button>

                            <ul class="dropdown-menu dropdown-menu-end p-3"
                                aria-labelledby="exportDropdown">
                                <li>
                                    <button type="button" class="dropdown-item rounded-1" id="exportPdf">
                                        <i class="ti ti-file-type-pdf me-1"></i>
                                        Export as PDF
                                    </button>
                                </li>
                                <li>
                                    <button type="button" class="dropdown-item rounded-1" id="exportExcel">
                                        <i class="ti ti-file-type-xls me-1"></i>
                                        Export as Excel
                                    </button>
                                </li>
                            </ul>
                        </div>
                    </div>

                    <!-- Dashboard attendance -->
                    <div class="mb-2">
                        <a href="<%: DashboardUrl %>#attendance" class="btn btn-primary d-flex align-items-center">
                            <i class="ti ti-file-analytics me-2"></i>Dashboard Attendance
                        </a>
                    </div>

                    <!-- Collapse Button -->
                    <div class="ms-2 head-icons">
                        <a href="javascript:void(0);" data-bs-toggle="tooltip"
                            data-bs-placement="top" title="Collapse" id="collapse-header">
                            <i class="ti ti-chevrons-up"></i>
                        </a>
                    </div>

                </div>
            </div>
            <!-- /Breadcrumb -->

            <!-- Alert Message -->
            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-success mb-3">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </asp:Panel>

            <!-- Attendance Details Today -->
            <div class="card border-0">
                <div class="card-body">

                    <div class="row align-items-center mb-4">

                        <div class="col-md-5">
                            <div class="mb-3 mb-md-0">
                                <h4 class="mb-1">Attendance Details Today</h4>
                                <p class="mb-0">
                                    Data from the <asp:Label ID="lblTotalEmployees" runat="server" Text="0"></asp:Label> total no of employees
                                </p>
                            </div>
                        </div>

                        <div class="col-md-7">
                            <div class="d-flex align-items-center justify-content-md-end">
                                <h6 class="mb-0">Total Absentees Today</h6>

                                <div class="avatar-list-stacked avatar-group-sm ms-4">
                                    <asp:Repeater ID="rptAbsentAvatars" runat="server">
                                        <ItemTemplate>
                                            <span class="avatar avatar-rounded" title='<%# Eval("EmployeeName") %>'>
                                                <img class="border border-white" src='<%# Eval("ProfilePicture") %>' alt="img" />
                                            </span>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                        </div>

                    </div>

                    <!-- Attendance Summary -->
                    <div class="border rounded">
                        <div class="row gx-0">

                            <!-- Present -->
                            <div class="col-md col-sm-4 border-end">
                                <div class="p-3">
                                    <span class="fw-medium mb-1 d-block">Present</span>
                                    <div class="d-flex align-items-center justify-content-between">
                                        <h5 class="mb-0"><asp:Label ID="lblPresentCount" runat="server" Text="0"></asp:Label></h5>
                                        <span class="badge badge-success d-inline-flex align-items-center">
                                            <i class="ti ti-arrow-wave-right-down me-1"></i>+1%
                                        </span>
                                    </div>
                                </div>
                            </div>

                            <!-- Late Login -->
                            <div class="col-md col-sm-4 border-end">
                                <div class="p-3">
                                    <span class="fw-medium mb-1 d-block">Late Login</span>
                                    <div class="d-flex align-items-center justify-content-between">
                                        <h5 class="mb-0"><asp:Label ID="lblLateCount" runat="server" Text="0"></asp:Label></h5>
                                        <span class="badge badge-danger d-inline-flex align-items-center">
                                            <i class="ti ti-arrow-wave-right-down me-1"></i>-1%
                                        </span>
                                    </div>
                                </div>
                            </div>

                            <!-- Uninformed -->
                            <div class="col-md col-sm-4 border-end">
                                <div class="p-3">
                                    <span class="fw-medium mb-1 d-block">Uninformed</span>
                                    <div class="d-flex align-items-center justify-content-between">
                                        <h5 class="mb-0"><asp:Label ID="lblUninformedCount" runat="server" Text="0"></asp:Label></h5>
                                        <span class="badge badge-danger d-inline-flex align-items-center">
                                            <i class="ti ti-arrow-wave-right-down me-1"></i>-12%
                                        </span>
                                    </div>
                                </div>
                            </div>

                            <!-- Permission / Half Day -->
                            <div class="col-md col-sm-4 border-end">
                                <div class="p-3">
                                    <span class="fw-medium mb-1 d-block">Permission</span>
                                    <div class="d-flex align-items-center justify-content-between">
                                        <h5 class="mb-0"><asp:Label ID="lblHalfDayCount" runat="server" Text="0"></asp:Label></h5>
                                        <span class="badge badge-success d-inline-flex align-items-center">
                                            <i class="ti ti-arrow-wave-right-down me-1"></i>+1%
                                        </span>
                                    </div>
                                </div>
                            </div>

                            <!-- Absent -->
                            <div class="col-md col-sm-4">
                                <div class="p-3">
                                    <span class="fw-medium mb-1 d-block">Absent</span>
                                    <div class="d-flex align-items-center justify-content-between">
                                        <h5 class="mb-0"><asp:Label ID="lblAbsentCount" runat="server" Text="0"></asp:Label></h5>
                                        <span class="badge badge-danger d-inline-flex align-items-center">
                                            <i class="ti ti-arrow-wave-right-down me-1"></i>-19%
                                        </span>
                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>
                    <!-- /Attendance Summary -->

                </div>
            </div>
            <!-- /Attendance Details Today -->

            <!-- Admin Attendance Table -->
            <div class="card">

                <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">

                    <h5 class="mb-0">Admin Attendance</h5>

                    <div class="d-flex my-xl-auto right-content align-items-center flex-wrap row-gap-2">

                        <!-- Start Date -->
                        <div class="me-2">
                            <label for="startDate" class="form-label mb-1 small">Start Date:</label>
                            <input type="date" class="form-control att-filter-control" id="startDate" />
                        </div>

                        <!-- End Date -->
                        <div class="me-2">
                            <label for="endDate" class="form-label mb-1 small">End Date:</label>
                            <input type="date" class="form-control att-filter-control" id="endDate" />
                        </div>

                        <!-- Department Filter -->
                        <div class="me-2">
                            <label class="form-label mb-1 small d-block">&nbsp;</label>
                            <asp:DropDownList ID="ddlDepartment" runat="server"
                                CssClass="form-select att-filter-control">
                            </asp:DropDownList>
                        </div>

                        <!-- Status Filter -->
                        <div class="me-2">
                            <label class="form-label mb-1 small d-block">&nbsp;</label>
                            <select class="form-select att-filter-control" id="statusFilter">
                                <option value="">All</option>
                                <option value="Present">Present</option>
                                <option value="Absent">Absent</option>
                                <option value="Half Day">Half Day</option>
                            </select>
                        </div>

                        <!-- Sort Filter -->
                        <div>
                            <label class="form-label mb-1 small d-block">&nbsp;</label>
                            <select class="form-select att-filter-control" id="sortFilter">
                                <option value="recent">Recently Added</option>
                                <option value="asc">Ascending</option>
                                <option value="desc">Descending</option>
                                <option value="lastMonth">Last Month</option>
                                <option value="last7Days">Last 7 Days</option>
                            </select>
                        </div>

                    </div>

                </div>

                <div class="card-body">

                    <!-- Attendance Table (Repeater inside DataTable) -->
                    <div class="custom-datatable-filter table-responsive">

                        <table class="table" id="attendanceTable" style="width:100%">

                            <thead class="thead-light">
                                <tr>
                                    <th>AId</th>
                                    <th>Date</th>
                                    <th>Employee</th>
                                    <th>Status</th>
                                    <th>Check In</th>
                                    <th>Check Out</th>
                                    <th>Break</th>
                                    <th>Late</th>
                                    <th>Production Hours</th>
                                    <th>Action</th>
                                </tr>
                            </thead>

                            <tbody>
                                <asp:Repeater ID="rptAttendance" runat="server" OnItemDataBound="rptAttendance_ItemDataBound">
                                    <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("AttendanceId") %></td>
                                            <td><%# Eval("Date", "{0:yyyy-MM-dd}") %></td>
                                            <td>
                                                <div class="emp-cell-wrap">
                                                    <img src='<%# Eval("ProfilePicture") %>' alt="img" class="emp-cell-avatar" />
                                                    <div>
                                                        <h6 class="fw-medium mb-0"><%# Eval("EmployeeName") %></h6>
                                                        <small class="text-muted"><%# Eval("DepartmentName") %></small>
                                                    </div>
                                                </div>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblStatus" runat="server"
                                                    Text='<%# Eval("Status") %>'>
                                                </asp:Label>
                                            </td>
                                            <td><%# Eval("CheckIn") == null ? "" : Convert.ToDateTime(Eval("CheckIn")).ToString("hh:mm tt") %></td>
                                            <td><%# Eval("CheckOut") == null ? "" : Convert.ToDateTime(Eval("CheckOut")).ToString("hh:mm tt") %></td>
                                            <td><%# string.Format("{0:0.00} hrs", Eval("BreakHours")) %></td>
                                            <td><%# string.Format("{0} min", Eval("Late")) %></td>
                                            <td>
                                                <span class='<%# Convert.ToDecimal(Eval("ProductionHours")) >= 5 ? "prod-hours-badge good" : "prod-hours-badge" %>'>
                                                    <%# string.Format("{0:0.00}", Eval("ProductionHours")) %>
                                                </span>
                                            </td>
                                            <td>
                                                <button type="button"
                                                    class="btn-edit-modal"
                                                    title="Edit Attendance"
                                                    data-id='<%# Eval("AttendanceId") %>'
                                                    data-emp='<%# Eval("EmployeeName") %>'
                                                    data-date='<%# Eval("Date", "{0:yyyy-MM-dd}") %>'
                                                    data-checkin='<%# Eval("CheckIn") == null ? "" : Convert.ToDateTime(Eval("CheckIn")).ToString("HH:mm") %>'
                                                    data-checkout='<%# Eval("CheckOut") == null ? "" : Convert.ToDateTime(Eval("CheckOut")).ToString("HH:mm") %>'
                                                    data-break='<%# string.Format("{0:0.00}", Eval("BreakHours")) %>'
                                                    data-late='<%# Eval("Late") %>'
                                                    data-prod='<%# string.Format("{0:0.00}", Eval("ProductionHours")) %>'
                                                    data-status='<%# Eval("Status") %>'
                                                    onclick="openEditAttendanceModal(this);">
                                                    <i class="ti ti-edit"></i>
                                                </button>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>

                        </table>

                    </div>
                    <!-- /Attendance Table -->

                </div>

            </div>
            <!-- /Admin Attendance Table -->

        </div>
    </div>
    <!-- /Page Wrapper -->

    <!-- Edit Attendance Modal (Same Page) -->
    <div class="modal fade" id="editAttendanceModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title">Edit Attendance - <span id="modalEmployeeName" class="text-primary"></span></h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>

                <div class="modal-body">
                    <asp:HiddenField ID="hfAttendanceId" runat="server" />

                    <div class="row">
                        <div class="col-md-6 mb-3">
                            <label class="form-label">Date</label>
                            <asp:TextBox ID="txtEditDate" runat="server" TextMode="Date" CssClass="form-control" />
                        </div>

                        <div class="col-md-6 mb-3">
                            <label class="form-label">Status</label>
                            <asp:DropDownList ID="ddlEditStatus" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Present" Value="Present" />
                                <asp:ListItem Text="Absent" Value="Absent" />
                                <asp:ListItem Text="Half Day" Value="Half Day" />
                            </asp:DropDownList>
                        </div>

                        <div class="col-md-6 mb-3">
                            <label class="form-label">Check In</label>
                            <asp:TextBox ID="txtEditCheckIn" runat="server" TextMode="Time" CssClass="form-control" />
                        </div>

                        <div class="col-md-6 mb-3">
                            <label class="form-label">Check Out</label>
                            <asp:TextBox ID="txtEditCheckOut" runat="server" TextMode="Time" CssClass="form-control" />
                        </div>

                        <div class="col-md-4 mb-3">
                            <label class="form-label">Break (hrs)</label>
                            <asp:TextBox ID="txtEditBreak" runat="server" CssClass="form-control" placeholder="0.00" />
                        </div>

                        <div class="col-md-4 mb-3">
                            <label class="form-label">Late (min)</label>
                            <asp:TextBox ID="txtEditLate" runat="server" TextMode="Number" CssClass="form-control" placeholder="0" />
                        </div>

                        <div class="col-md-4 mb-3">
                            <label class="form-label">Production Hours</label>
                            <asp:TextBox ID="txtEditProductionHours" runat="server" CssClass="form-control" placeholder="0.00" />
                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-light me-2" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnUpdate" runat="server"
                        Text="Save Changes"
                        CssClass="btn btn-orange-save"
                        OnClick="btnUpdate_Click" />
                </div>

            </div>
        </div>
    </div>
    <!-- /Edit Attendance Modal -->

    <script type="text/javascript">
        // @ts-nocheck
        function openEditAttendanceModal(btn) {
            document.getElementById('modalEmployeeName').innerText = btn.getAttribute('data-emp') || '';
            document.getElementById('<%= hfAttendanceId.ClientID %>').value = btn.getAttribute('data-id') || '';
            document.getElementById('<%= txtEditDate.ClientID %>').value = btn.getAttribute('data-date') || '';
            document.getElementById('<%= txtEditCheckIn.ClientID %>').value = btn.getAttribute('data-checkin') || '';
            document.getElementById('<%= txtEditCheckOut.ClientID %>').value = btn.getAttribute('data-checkout') || '';
            document.getElementById('<%= txtEditBreak.ClientID %>').value = btn.getAttribute('data-break') || '0.00';
            document.getElementById('<%= txtEditLate.ClientID %>').value = btn.getAttribute('data-late') || '0';
            document.getElementById('<%= txtEditProductionHours.ClientID %>').value = btn.getAttribute('data-prod') || '0.00';

            var statusVal = btn.getAttribute('data-status') || 'Absent';
            var ddl = document.getElementById('<%= ddlEditStatus.ClientID %>');
            if (ddl) {
                ddl.value = statusVal;
            }

            var modalEl = document.getElementById('editAttendanceModal');
            if (window.bootstrap && window.bootstrap.Modal) {
                var modal = window.bootstrap.Modal.getOrCreateInstance(modalEl);
                modal.show();
            } else if (window.jQuery) {
                window.jQuery('#editAttendanceModal').modal('show');
            }
        }

        window.addEventListener("load", function () {
            function loadScript(src, callback) {
                var s = document.createElement("script");
                s.src = src;
                s.onload = callback;
                document.body.appendChild(s);
            }

            function initAdminAttendanceTable() {
                var $ = window.jQuery;
                if (!$ || !$.fn || !$.fn.DataTable) {
                    return;
                }

                if ($.fn.DataTable.isDataTable("#attendanceTable")) {
                    $("#attendanceTable").DataTable().destroy();
                }

                var selectedQuickPeriod = "";

                // Custom Date Range + Quick Period Filter
                $.fn.dataTable.ext.search.push(function (settings, data) {
                    if (settings.nTable.id !== "attendanceTable") {
                        return true;
                    }

                    var rowDateStr = data[1];
                    if (!rowDateStr) {
                        return true;
                    }

                    var parts = rowDateStr.split("-");
                    if (parts.length !== 3) {
                        return true;
                    }

                    var rowDate = new Date(
                        parseInt(parts[0], 10),
                        parseInt(parts[1], 10) - 1,
                        parseInt(parts[2], 10)
                    );
                    rowDate.setHours(0, 0, 0, 0);

                    var startVal = $("#startDate").val();
                    var endVal = $("#endDate").val();

                    if (startVal) {
                        var sp = startVal.split("-");
                        var sDate = new Date(parseInt(sp[0], 10), parseInt(sp[1], 10) - 1, parseInt(sp[2], 10));
                        sDate.setHours(0, 0, 0, 0);
                        if (rowDate < sDate) {
                            return false;
                        }
                    }

                    if (endVal) {
                        var ep = endVal.split("-");
                        var eDate = new Date(parseInt(ep[0], 10), parseInt(ep[1], 10) - 1, parseInt(ep[2], 10));
                        eDate.setHours(0, 0, 0, 0);
                        if (rowDate > eDate) {
                            return false;
                        }
                    }

                    if (selectedQuickPeriod === "last7Days") {
                        var today7 = new Date();
                        today7.setHours(0, 0, 0, 0);
                        var sevenAgo = new Date(today7);
                        sevenAgo.setDate(today7.getDate() - 7);
                        return rowDate >= sevenAgo && rowDate <= today7;
                    }

                    if (selectedQuickPeriod === "lastMonth") {
                        var todayM = new Date();
                        var firstLastMonth = new Date(todayM.getFullYear(), todayM.getMonth() - 1, 1);
                        var lastLastMonth = new Date(todayM.getFullYear(), todayM.getMonth(), 0);
                        return rowDate >= firstLastMonth && rowDate <= lastLastMonth;
                    }

                    return true;
                });

                var table = $("#attendanceTable").DataTable({
                    scrollX: true,
                    pageLength: 10,
                    lengthMenu: [
                        [10, 25, 50, 100, -1],
                        [10, 25, 50, 100, "All"]
                    ],
                    order: [[0, "desc"]],
                    columnDefs: [
                        { orderable: false, targets: [9] }
                    ],
                    dom: 'lBfrtip',
                    buttons: [
                        {
                            extend: 'pdfHtml5',
                            text: 'Export as PDF',
                            className: 'd-none',
                            title: 'Admin Attendance Report',
                            exportOptions: {
                                columns: [0, 1, 2, 3, 4, 5, 6, 7, 8]
                            }
                        },
                        {
                            extend: 'excelHtml5',
                            text: 'Export as Excel',
                            className: 'd-none',
                            title: 'Admin Attendance Report',
                            exportOptions: {
                                columns: [0, 1, 2, 3, 4, 5, 6, 7, 8]
                            }
                        }
                    ],
                    language: {
                        search: "Search:",
                        lengthMenu: "Rows _MENU_ Entries",
                        emptyTable: "No attendance records found.",
                        paginate: {
                            first: "First",
                            last: "Last",
                            next: "Next",
                            previous: "Previous"
                        }
                    }
                });

                $("#exportPdf").off("click").on("click", function () {
                    table.button(".buttons-pdf").trigger();
                });

                $("#exportExcel").off("click").on("click", function () {
                    table.button(".buttons-excel").trigger();
                });

                $("#startDate, #endDate").off("change").on("change", function () {
                    table.draw();
                });

                $("#<%= ddlDepartment.ClientID %>").off("change").on("change", function () {
                    var deptName = $(this).find("option:selected").text();
                    if ($(this).val() === "" || deptName === "All Departments") {
                        table.column(2).search("").draw();
                    } else {
                        table.column(2).search(deptName, false, false).draw();
                    }
                });

                $("#statusFilter").off("change").on("change", function () {
                    var statusVal = $(this).val();
                    if (statusVal === "") {
                        table.column(3).search("").draw();
                    } else {
                        table.column(3).search(statusVal, false, false).draw();
                    }
                });

                $("#sortFilter").off("change").on("change", function () {
                    var sortVal = $(this).val();
                    selectedQuickPeriod = "";

                    if (sortVal === "asc") {
                        table.order([1, "asc"]).draw();
                    } else if (sortVal === "desc") {
                        table.order([1, "desc"]).draw();
                    } else if (sortVal === "recent") {
                        table.order([0, "desc"]).draw();
                    } else if (sortVal === "lastMonth" || sortVal === "last7Days") {
                        selectedQuickPeriod = sortVal;
                        table.order([1, "desc"]).draw();
                    }
                });
            }

            function loadExportPlugins() {
                loadScript("https://cdn.datatables.net/buttons/2.3.6/js/dataTables.buttons.min.js", function () {
                    loadScript("https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js", function () {
                        loadScript("https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/pdfmake.min.js", function () {
                            loadScript("https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/vfs_fonts.js", function () {
                                loadScript("https://cdn.datatables.net/buttons/2.3.6/js/buttons.html5.min.js", initAdminAttendanceTable);
                            });
                        });
                    });
                });
            }

            function ensureDataTables() {
                if (window.jQuery && window.jQuery.fn && window.jQuery.fn.DataTable) {
                    loadExportPlugins();
                } else {
                    loadScript("https://cdn.datatables.net/1.13.5/js/jquery.dataTables.min.js", loadExportPlugins);
                }
            }

            if (typeof window.jQuery === "undefined") {
                loadScript('<%= ResolveUrl("~/assets/varun/js/jquery-3.7.1.min.js") %>', ensureDataTables);
            } else {
                ensureDataTables();
            }
        });
</script>

</asp:Content>
