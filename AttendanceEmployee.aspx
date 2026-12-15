<%@ Page Title="Employee Attendance" Language="C#" MasterPageFile="~/Employee.Master" AutoEventWireup="true" CodeBehind="AttendanceEmployee.aspx.cs" Inherits="HRMS_Main.Controller.AttendanceEmployee" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Employee Attendance
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.8/css/jquery.dataTables.min.css" />
    <style>
        #attendance-sheet { scroll-margin-top: 90px; }
        .emp-att-wrapper {
            width: 100%;
            max-width: 100%;
            padding: 8px 4px;
            box-sizing: border-box;
        }

        .emp-att-top {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 12px;
            margin-bottom: 20px;
        }

        .emp-att-title {
            font-size: 24px;
            font-weight: 700;
            color: #253047;
            margin: 0 0 4px 0;
        }

        .emp-att-breadcrumb {
            display: flex;
            align-items: center;
            gap: 6px;
            font-size: 13px;
            color: #64748b;
            margin: 0;
        }

        .emp-card {
            background: #ffffff;
            border: 1px solid #e5e7eb;
            border-radius: 8px;
            box-shadow: 0 1px 4px rgba(0, 0, 0, 0.04);
        }

        .emp-avatar-ring {
            width: 118px;
            height: 118px;
            border-radius: 50%;
            border: 4px solid #08bf78;
            padding: 4px;
            margin: 0 auto 14px auto;
            display: flex;
            align-items: center;
            justify-content: center;
            overflow: hidden;
            background: #f8fafc;
        }

        .emp-avatar-ring img {
            width: 100%;
            height: 100%;
            border-radius: 50%;
            object-fit: cover;
        }

        .emp-prod-badge {
            background-color: #f36b21;
            color: #ffffff;
            font-size: 12px;
            font-weight: 600;
            padding: 5px 12px;
            border-radius: 6px;
            display: inline-block;
            margin-bottom: 12px;
        }

        .emp-punch-btn {
            background-color: #f36b21 !important;
            border-color: #f36b21 !important;
            color: #ffffff !important;
            font-weight: 600;
            padding: 9px 14px;
            border-radius: 6px;
        }

        .emp-punch-btn:hover {
            background-color: #db5a14 !important;
            border-color: #db5a14 !important;
        }

        .emp-stat-icon {
            width: 34px;
            height: 34px;
            border-radius: 6px;
            color: #ffffff;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            margin-bottom: 10px;
            font-size: 16px;
        }

        .emp-trend-badge {
            width: 18px;
            height: 18px;
            border-radius: 50%;
            color: #ffffff;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-size: 11px;
            margin-right: 6px;
        }

        .emp-filter-bar {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .emp-filter-control {
            height: 36px;
            font-size: 13px;
            border: 1px solid #dfe3e8;
            border-radius: 6px;
            padding: 0 10px;
            background-color: #ffffff;
            color: #253047;
        }

        .dataTables_wrapper .dataTables_length {
            margin-bottom: 14px;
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
            margin-bottom: 14px;
            font-size: 13px;
            color: #64748b;
        }

        .dataTables_wrapper .dataTables_filter input {
            border: 1px solid #dfe3e8;
            border-radius: 5px;
            padding: 5px 10px;
            margin-left: 8px;
            min-width: 190px;
            outline: none;
        }

        .dataTables_wrapper .dataTables_filter input:focus {
            border-color: #f36b21;
        }

        #empAttendanceTable {
            width: 100% !important;
            border-collapse: collapse !important;
        }

        #empAttendanceTable thead th {
            background-color: #e5e7eb;
            color: #111827;
            font-weight: 700;
            font-size: 13px;
            padding: 12px 14px;
            border-bottom: 1px solid #d1d5db;
        }

        #empAttendanceTable tbody td {
            padding: 12px 14px;
            border-bottom: 1px solid #e5e7eb;
            font-size: 13px;
            color: #334155;
            vertical-align: middle;
        }

        table.dataTable.display tbody tr > .sorting_1,
        table.dataTable.display tbody tr.odd > .sorting_1,
        table.dataTable.display tbody tr.even > .sorting_1 {
            background-color: transparent !important;
            box-shadow: none !important;
        }

        #empAttendanceTable tbody tr:hover,
        #empAttendanceTable tbody tr:hover > td {
            background-color: #f8fafc !important;
        }

        .dataTables_wrapper .dataTables_paginate .paginate_button.current,
        .dataTables_wrapper .dataTables_paginate .paginate_button.current:hover {
            background: #f36b21 !important;
            color: #ffffff !important;
            border: 1px solid #f36b21 !important;
            border-radius: 5px !important;
        }

        .emp-pill-present {
            background-color: #08bf78;
            color: #ffffff;
            font-size: 11px;
            font-weight: 600;
            padding: 4px 10px;
            border-radius: 5px;
            display: inline-flex;
            align-items: center;
            gap: 5px;
        }

        .emp-pill-absent {
            background-color: #e60012;
            color: #ffffff;
            font-size: 11px;
            font-weight: 600;
            padding: 4px 10px;
            border-radius: 5px;
            display: inline-flex;
            align-items: center;
            gap: 5px;
        }

        .emp-pill-half {
            background-color: #f59e0b;
            color: #ffffff;
            font-size: 11px;
            font-weight: 600;
            padding: 4px 10px;
            border-radius: 5px;
            display: inline-flex;
            align-items: center;
            gap: 5px;
        }

        .emp-dot {
            width: 5px;
            height: 5px;
            border-radius: 50%;
            background-color: #ffffff;
            display: inline-block;
        }

        .emp-prod-pill-ok {
            background-color: #08bf78;
            color: #ffffff;
            font-size: 11px;
            font-weight: 600;
            padding: 4px 9px;
            border-radius: 5px;
            display: inline-flex;
            align-items: center;
            gap: 4px;
        }

        .emp-prod-pill-low {
            background-color: #e60012;
            color: #ffffff;
            font-size: 11px;
            font-weight: 600;
            padding: 4px 9px;
            border-radius: 5px;
            display: inline-flex;
            align-items: center;
            gap: 4px;
        }
    </style>

    <div class="emp-att-wrapper">

        <!-- Alert Message -->
        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show mb-3" role="alert">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
        </asp:Panel>

        <!-- Top Header & Actions -->
        <div class="emp-att-top">
            <div>
                <h2 class="emp-att-title">Employee Attendance</h2>
                <div class="emp-att-breadcrumb">
                    <i class="ti ti-smart-home"></i>
                    <span>/</span>
                    <span>Employee</span>
                    <span>/</span>
                    <span class="text-dark fw-medium">Employee Attendance</span>
                </div>
            </div>

            <div class="d-flex align-items-center flex-wrap gap-2">
                <div class="dropdown">
                    <button class="btn btn-white border dropdown-toggle d-inline-flex align-items-center" type="button" data-bs-toggle="dropdown" aria-expanded="false">
                        <i class="ti ti-file-export me-1"></i>Export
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

                <button type="button" class="btn btn-primary d-inline-flex align-items-center" style="background-color:#f36b21;border-color:#f36b21;" data-bs-toggle="modal" data-bs-target="#attendance_report">
                    <i class="ti ti-file-analytics me-2"></i>Report
                </button>
            </div>
        </div>

        <!-- Summary & Punch Section -->
        <div class="row g-3 mb-4">
            <div class="col-xl-3 col-lg-4">
                <div class="emp-card h-100 p-4 text-center d-flex flex-column justify-content-between">
                    <div>
                        <div class="text-muted fw-medium mb-1">
                            Good Morning, <asp:Label ID="lblEmployeeName" runat="server" Text="Employee"></asp:Label>
                        </div>
                        <h5 class="fw-bold text-dark mb-3">
                            <asp:Label ID="lblCurrentDateTime" runat="server"></asp:Label>
                        </h5>

                        <div class="emp-avatar-ring">
                            <img src="assets/varun/img/profiles/avatar-27.jpg" alt="Employee" onerror="this.style.display='none';" />
                        </div>

                        <div class="emp-prod-badge">
                            Production : <asp:Label ID="lblCardProduction" runat="server" Text="0.00 hrs"></asp:Label>
                        </div>

                        <div class="fw-medium text-dark mb-3 small">
                            <i class="ti ti-fingerprint text-primary me-1"></i>
                            <asp:Label ID="lblPunchStatusText" runat="server" Text="Not Checked In"></asp:Label>
                        </div>
                    </div>

                    <asp:Button ID="btnPunchAction" runat="server" Text="Check-In" CssClass="btn emp-punch-btn w-100" OnClick="btnPunchAction_Click" formnovalidate="formnovalidate" />
                </div>
            </div>

            <div class="col-xl-9 col-lg-8">
                <div class="row g-3 mb-3">
                    <div class="col-xl-3 col-md-6">
                        <div class="emp-card p-3 h-100">
                            <div class="border-bottom pb-2 mb-2">
                                <span class="emp-stat-icon" style="background-color:#f36b21;"><i class="ti ti-clock-stop"></i></span>
                                <h3 class="fw-bold mb-1">
                                    <asp:Label ID="lblTodayHours" runat="server" Text="0"></asp:Label>
                                    <span class="fs-6 text-muted fw-normal">/ <asp:Label ID="lblTargetDaily" runat="server" Text="9"></asp:Label></span>
                                </h3>
                                <div class="text-muted small fw-medium">Total Hours Today</div>
                            </div>
                            <div class="small d-flex align-items-center">
                                <span class="emp-trend-badge bg-success"><i class="ti ti-arrow-up"></i></span>
                                <span>Today</span>
                            </div>
                        </div>
                    </div>

                    <div class="col-xl-3 col-md-6">
                        <div class="emp-card p-3 h-100">
                            <div class="border-bottom pb-2 mb-2">
                                <span class="emp-stat-icon bg-dark"><i class="ti ti-clock-up"></i></span>
                                <h3 class="fw-bold mb-1">
                                    <asp:Label ID="lblWeekHours" runat="server" Text="0"></asp:Label>
                                    <span class="fs-6 text-muted fw-normal">/ <asp:Label ID="lblTargetWeekly" runat="server" Text="40"></asp:Label></span>
                                </h3>
                                <div class="text-muted small fw-medium">Total Hours Week</div>
                            </div>
                            <div class="small d-flex align-items-center">
                                <span class="emp-trend-badge bg-success"><i class="ti ti-arrow-up"></i></span>
                                <span>Last Week</span>
                            </div>
                        </div>
                    </div>

                    <div class="col-xl-3 col-md-6">
                        <div class="emp-card p-3 h-100">
                            <div class="border-bottom pb-2 mb-2">
                                <span class="emp-stat-icon bg-info"><i class="ti ti-calendar-up"></i></span>
                                <h3 class="fw-bold mb-1">
                                    <asp:Label ID="lblMonthHours" runat="server" Text="0"></asp:Label>
                                    <span class="fs-6 text-muted fw-normal">/ <asp:Label ID="lblTargetMonthly" runat="server" Text="160"></asp:Label></span>
                                </h3>
                                <div class="text-muted small fw-medium">Total Hours Month</div>
                            </div>
                            <div class="small d-flex align-items-center">
                                <span class="emp-trend-badge bg-danger"><i class="ti ti-arrow-down"></i></span>
                                <span>Last Month</span>
                            </div>
                        </div>
                    </div>

                    <div class="col-xl-3 col-md-6">
                        <div class="emp-card p-3 h-100">
                            <div class="border-bottom pb-2 mb-2">
                                <span class="emp-stat-icon" style="background-color:#ec4899;"><i class="ti ti-calendar-star"></i></span>
                                <h3 class="fw-bold mb-1">
                                    <asp:Label ID="lblMonthOvertime" runat="server" Text="0"></asp:Label>
                                    <span class="fs-6 text-muted fw-normal">/ <asp:Label ID="lblTargetOvertime" runat="server" Text="28"></asp:Label></span>
                                </h3>
                                <div class="text-muted small fw-medium">Overtime this Month</div>
                            </div>
                            <div class="small d-flex align-items-center">
                                <span class="emp-trend-badge bg-danger"><i class="ti ti-arrow-down"></i></span>
                                <span>Last Month</span>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="emp-card p-4">
                    <div class="row g-3 mb-3">
                        <div class="col-sm-6 col-xl-3">
                            <div class="text-muted small mb-1"><i class="ti ti-point-filled text-dark me-1"></i>Total Working hours</div>
                            <h4 class="fw-bold mb-0"><asp:Label ID="lblWorkingHours" runat="server" Text="0h 0m"></asp:Label></h4>
                        </div>
                        <div class="col-sm-6 col-xl-3">
                            <div class="text-muted small mb-1"><i class="ti ti-point-filled text-success me-1"></i>Productive Hours</div>
                            <h4 class="fw-bold mb-0"><asp:Label ID="lblProductiveHours" runat="server" Text="0h 0m"></asp:Label></h4>
                        </div>
                        <div class="col-sm-6 col-xl-3">
                            <div class="text-muted small mb-1"><i class="ti ti-point-filled text-warning me-1"></i>Break hours</div>
                            <h4 class="fw-bold mb-0"><asp:Label ID="lblBreakHours" runat="server" Text="0h 0m"></asp:Label></h4>
                        </div>
                        <div class="col-sm-6 col-xl-3">
                            <div class="text-muted small mb-1"><i class="ti ti-point-filled text-info me-1"></i>Overtime</div>
                            <h4 class="fw-bold mb-0"><asp:Label ID="lblOvertimeHours" runat="server" Text="0h 0m"></asp:Label></h4>
                        </div>
                    </div>

                    <div class="progress bg-light mb-2" style="height: 22px;">
                        <div class="progress-bar bg-success rounded me-1" role="progressbar" style="width: 35%;"></div>
                        <div class="progress-bar bg-warning rounded me-1" role="progressbar" style="width: 10%;"></div>
                        <div class="progress-bar bg-success rounded me-1" role="progressbar" style="width: 25%;"></div>
                        <div class="progress-bar bg-info rounded" role="progressbar" style="width: 10%;"></div>
                    </div>

                    <div class="d-flex align-items-center justify-content-between flex-wrap gap-1 text-muted" style="font-size:10px;">
                        <span>06:00</span><span>07:00</span><span>08:00</span><span>09:00</span><span>10:00</span><span>11:00</span>
                        <span>12:00</span><span>01:00</span><span>02:00</span><span>03:00</span><span>04:00</span><span>05:00</span>
                        <span>06:00</span><span>07:00</span><span>08:00</span><span>09:00</span><span>10:00</span><span>11:00</span>
                    </div>
                </div>
            </div>
        </div>

        <section id="attendance-sheet" class="emp-card" aria-labelledby="attendance-sheet-heading">
            <div class="p-3 border-bottom d-flex align-items-center justify-content-between flex-wrap gap-3">
                <h3 id="attendance-sheet-heading" class="h5 fw-bold mb-0 text-dark">My Attendance Sheet</h3>

                <div class="emp-filter-bar">
                    <asp:TextBox ID="txtStartDate" runat="server" TextMode="Date" CssClass="emp-filter-control" AutoPostBack="true" OnTextChanged="FilterChanged" ToolTip="Start Date"></asp:TextBox>
                    <asp:TextBox ID="txtEndDate" runat="server" TextMode="Date" CssClass="emp-filter-control" AutoPostBack="true" OnTextChanged="FilterChanged" ToolTip="End Date"></asp:TextBox>

                    <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="emp-filter-control" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                        <asp:ListItem Value="All" Text="Select Status"></asp:ListItem>
                        <asp:ListItem Value="Present" Text="Present"></asp:ListItem>
                        <asp:ListItem Value="Absent" Text="Absent"></asp:ListItem>
                        <asp:ListItem Value="Half Day" Text="Half Day"></asp:ListItem>
                    </asp:DropDownList>

                    <asp:DropDownList ID="ddlSortBy" runat="server" CssClass="emp-filter-control" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                        <asp:ListItem Value="DESC" Text="Recently Added"></asp:ListItem>
                        <asp:ListItem Value="ASC" Text="Date: Oldest First"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>

            <div class="p-3 table-responsive">
                <% if (rptEmployeeAttendance.Items.Count == 0) { %>
                    <p class="mb-0 text-muted" role="status">No attendance records match the selected filters.</p>
                <% } else { %>
                <table id="empAttendanceTable" class="display table table-hover mb-0" aria-labelledby="attendance-sheet-heading">
                    <thead>
                        <tr>
                            <th>Date</th>
                            <th>Check In</th>
                            <th>Status</th>
                            <th>Check Out</th>
                            <th>Break</th>
                            <th>Late</th>
                            <th>Overtime</th>
                            <th>Production Hours</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptEmployeeAttendance" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Convert.ToDateTime(Eval("Date")).ToString("yyyy-MM-dd") %></td>
                                    <td><%# Eval("CheckIn") == null ? "-" : Convert.ToDateTime(Eval("CheckIn")).ToString("hh:mm tt") %></td>
                                    <td>
                                        <span class='<%# GetStatusBadgeClass(Convert.ToString(Eval("Status"))) %>'>
                                            <span class="emp-dot"></span>
                                            <%#: Eval("Status") %>
                                        </span>
                                    </td>
                                    <td><%# Eval("CheckOut") == null ? "-" : Convert.ToDateTime(Eval("CheckOut")).ToString("hh:mm tt") %></td>
                                    <td><%# string.Format("{0:0.00} hrs", Eval("BreakHours")) %></td>
                                    <td><%# string.Format("{0} min", Eval("Late")) %></td>
                                    <td><%# GetOvertimeText(Convert.ToDecimal(Eval("ProductionHours"))) %></td>
                                    <td>
                                        <span class='<%# Convert.ToDecimal(Eval("ProductionHours")) >= 8m ? "emp-prod-pill-ok" : "emp-prod-pill-low" %>'>
                                            <i class="ti ti-clock-hour-11"></i>
                                            <%# string.Format("{0:0.00} Hrs", Eval("ProductionHours")) %>
                                        </span>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <% } %>
            </div>
        </section>

    </div>

    <!-- Attendance Report Modal -->
    <div class="modal fade" id="attendance_report" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Today's Attendance Summary</h4>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="row g-3">
                        <div class="col-sm-3">
                            <div class="text-muted small">Date</div>
                            <div class="fw-semibold"><asp:Label ID="lblModalDate" runat="server"></asp:Label></div>
                        </div>
                        <div class="col-sm-3">
                            <div class="text-muted small">Punch In</div>
                            <div class="fw-semibold"><asp:Label ID="lblModalCheckIn" runat="server" Text="-"></asp:Label></div>
                        </div>
                        <div class="col-sm-3">
                            <div class="text-muted small">Punch Out</div>
                            <div class="fw-semibold"><asp:Label ID="lblModalCheckOut" runat="server" Text="-"></asp:Label></div>
                        </div>
                        <div class="col-sm-3">
                            <div class="text-muted small">Status</div>
                            <div class="fw-semibold"><asp:Label ID="lblModalStatus" runat="server" Text="Not Checked In"></asp:Label></div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
// @ts-nocheck
function attLoadScriptDynamic(src, callback) {
    var s = document.createElement("script");
    s.src = src;
    s.onload = callback;
    document.body.appendChild(s);
}

function initAttEmployeeDataTable() {
    if (!window.jQuery || !window.jQuery.fn.DataTable) return;
    var $ = window.jQuery;

    if ($.fn.DataTable.isDataTable("#empAttendanceTable")) {
        $("#empAttendanceTable").DataTable().destroy();
    }

    $("#empAttendanceTable").DataTable({
        pageLength: 10,
        lengthMenu: [5, 10, 25, 50],
        searching: true,
        ordering: true,
        order: [],
        paging: true,
        info: true,
        language: {
            lengthMenu: "Row _MENU_ Entries",
            search: "Search:",
            emptyTable: "No attendance records found"
        }
    });
}

function bootAttEmployeePage() {
    var startTable = function () {
        if (!document.getElementById("empAttendanceTable")) return;
        if (!window.jQuery.fn.DataTable) {
            attLoadScriptDynamic("https://cdn.datatables.net/1.13.8/js/jquery.dataTables.min.js", initAttEmployeeDataTable);
        } else {
            initAttEmployeeDataTable();
        }
    };

    var ensureBootstrap = function () {
        if (typeof window.bootstrap === "undefined") {
            attLoadScriptDynamic("https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js", startTable);
        } else {
            startTable();
        }
    };

    if (typeof window.jQuery === "undefined") {
        attLoadScriptDynamic("https://code.jquery.com/jquery-3.7.1.min.js", ensureBootstrap);
    } else {
        ensureBootstrap();
    }
}

window.addEventListener("load", bootAttEmployeePage);
</script>
</asp:Content>
