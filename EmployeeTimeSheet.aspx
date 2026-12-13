<%@ Page Title="" Language="C#" MasterPageFile="~/Employee.Master" AutoEventWireup="true" CodeBehind="EmployeeTimeSheet.aspx.cs" Inherits="HRMS_Main.Controller.EmployeeTimeSheet" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Employee Timesheet
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.8/css/jquery.dataTables.min.css" />

    <style>
        .ts-page-wrapper {
            width: 100%;
            max-width: 100%;
            padding: 8px 4px;
            box-sizing: border-box;
        }

        .ts-top-bar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 12px;
            margin-bottom: 18px;
        }

        .ts-page-title {
            font-size: 24px;
            font-weight: 700;
            color: #253047;
            margin: 0;
        }

        .btn-ts-primary {
            background-color: #f36b21 !important;
            border-color: #f36b21 !important;
            color: #ffffff !important;
            font-weight: 600;
            padding: 8px 16px;
            border-radius: 6px;
        }

        .btn-ts-primary:hover {
            background-color: #db5a14 !important;
            border-color: #db5a14 !important;
        }

        .ts-filter-btn.active-period {
            background-color: #f36b21 !important;
            border-color: #f36b21 !important;
            color: #ffffff !important;
        }

        .ts-card {
            background: #ffffff;
            border: 1px solid #e5e7eb;
            border-radius: 8px;
            box-shadow: 0 1px 4px rgba(0, 0, 0, 0.04);
        }

        .ts-card-header {
            padding: 16px 20px;
            border-bottom: 1px solid #e5e7eb;
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: nowrap;
            gap: 14px;
        }

        .ts-header-controls {
            display: flex;
            align-items: center;
            flex-wrap: nowrap;
            gap: 10px;
            flex-shrink: 0;
        }

        .ts-search-input {
            width: 210px !important;
            min-width: 160px !important;
            height: 36px;
            font-size: 13px;
            border: 1px solid #dfe3e8;
            border-radius: 6px;
            padding: 4px 10px;
        }

        .ts-sort-select {
            width: 135px !important;
            min-width: 125px !important;
            height: 36px;
            font-size: 13px;
            border: 1px solid #dfe3e8;
            border-radius: 6px;
            padding: 4px 10px;
            white-space: nowrap;
        }

        @media (max-width: 768px) {
            .ts-card-header {
                flex-wrap: wrap;
            }
            .ts-header-controls {
                flex-wrap: wrap;
                width: 100%;
            }
            .ts-search-input {
                flex: 1 1 160px;
                width: auto !important;
            }
        }

        .ts-card-body {
            padding: 18px 20px;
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

        #timesheetTable {
            width: 100% !important;
            border-collapse: collapse !important;
        }

        #timesheetTable thead th {
            background-color: #e5e7eb;
            color: #111827;
            font-weight: 700;
            font-size: 13px;
            padding: 12px 14px;
            border-bottom: 1px solid #d1d5db;
        }

        #timesheetTable tbody td {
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

        #timesheetTable tbody tr:hover,
        #timesheetTable tbody tr:hover > td {
            background-color: #f8fafc !important;
        }

        .dataTables_wrapper .dataTables_paginate .paginate_button.current,
        .dataTables_wrapper .dataTables_paginate .paginate_button.current:hover {
            background: #f36b21 !important;
            color: #ffffff !important;
            border: 1px solid #f36b21 !important;
            border-radius: 5px !important;
        }

        .ts-badge {
            display: inline-flex;
            align-items: center;
            gap: 5px;
            padding: 4px 10px;
            border-radius: 5px;
            font-size: 11px;
            font-weight: 600;
            color: #ffffff;
        }

        .ts-dot {
            width: 5px;
            height: 5px;
            border-radius: 50%;
            background-color: #ffffff;
            display: inline-block;
        }

        .ts-status-approved {
            background-color: #08bf78;
        }

        .ts-status-rejected {
            background-color: #e60012;
        }

        .ts-status-pending {
            background-color: #f59e0b;
        }

        .ts-status-draft {
            background-color: #64748b;
        }

        .ts-emp-avatar {
            width: 28px;
            height: 28px;
            border-radius: 50%;
            background-color: #fff3eb;
            color: #f36b21;
            font-weight: 700;
            font-size: 11px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            margin-right: 8px;
        }
    </style>

    <div class="ts-page-wrapper">

        <!-- Alert Message -->
        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show mb-3" role="alert">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
        </asp:Panel>

        <!-- Page Header -->
        <div class="ts-top-bar">
            <div>
                <h2 class="ts-page-title">Timesheets</h2>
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

                <button type="button" class="btn btn-ts-primary" data-bs-toggle="modal" data-bs-target="#addTimesheetModal">
                    Add Timesheet
                </button>
            </div>
        </div>

        <!-- Period Filter Buttons (No Page Reload) & Send For Approval -->
        <div class="d-flex align-items-center flex-wrap gap-2 mb-3">
            <button type="button" id="btnPeriodAll" class="btn btn-outline-secondary ts-filter-btn active-period" onclick="tsSelectPeriod('All', this);">All</button>
            <button type="button" id="btnPeriodWeekly" class="btn btn-outline-secondary ts-filter-btn" onclick="tsSelectPeriod('Weekly', this);">Weekly</button>
            <button type="button" id="btnPeriodMonthly" class="btn btn-outline-secondary ts-filter-btn" onclick="tsSelectPeriod('Monthly', this);">Monthly</button>

            <asp:HiddenField ID="hfSelectedPeriod" runat="server" Value="All" />
            <asp:HiddenField ID="hfSelectedIds" runat="server" />

            <asp:LinkButton ID="lnkSendForApproval" runat="server" CssClass="btn btn-outline-primary" OnClick="lnkSendForApproval_Click" OnClientClick="return collectSelectedTimesheetIds();">
                Send for Approval
            </asp:LinkButton>
        </div>

        <!-- Timesheet Card -->
        <div class="ts-card">
            <div class="ts-card-header">
                <h5 class="fw-bold mb-0 text-dark">Timesheet</h5>

                <div class="ts-header-controls">
                    <asp:TextBox ID="txtSearchProject" runat="server" CssClass="form-control ts-search-input" placeholder="Search by project Name" onkeyup="tsLiveFilterProject(this.value)"></asp:TextBox>

                    <asp:DropDownList ID="ddlSortBy" runat="server" CssClass="form-select ts-sort-select" AutoPostBack="true" OnSelectedIndexChanged="FilterOrSortChanged">
                        <asp:ListItem Value="" Text="Sort By"></asp:ListItem>
                        <asp:ListItem Value="ASC" Text="Ascending"></asp:ListItem>
                        <asp:ListItem Value="DESC" Text="Descending"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>

            <div class="ts-card-body">
                <table id="timesheetTable" class="display table table-hover mb-0">
                    <thead>
                        <tr>
                            <th style="width:36px;">
                                <input type="checkbox" id="selectAllTimesheets" />
                            </th>
                            <th>Employee</th>
                            <th>Project</th>
                            <th>Date</th>
                            <th>Worked Hours</th>
                            <th>Status</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptTimesheets" runat="server">
                            <ItemTemplate>
                                <tr data-date='<%# Convert.ToDateTime(Eval("CreatedAt")).ToString("yyyy-MM-dd") %>'>
                                    <td>
                                        <input type="checkbox" class="ts-row-checkbox" value='<%# Eval("TimesheetId") %>' />
                                    </td>
                                    <td>
                                        <span class="ts-emp-avatar"><%# GetInitials(Convert.ToString(Eval("EmployeeName"))) %></span>
                                        <%#: Eval("EmployeeName") %>
                                    </td>
                                    <td><%#: Eval("ProjectName") %></td>
                                    <td><%# Convert.ToDateTime(Eval("CreatedAt")).ToString("dd/MM/yyyy") %></td>
                                    <td><%# string.Format("{0:0.##}", Eval("WorkHours")) %></td>
                                    <td>
                                        <span class='<%# GetStatusBadgeClass(Convert.ToString(Eval("Status"))) %>'>
                                            <span class="ts-dot"></span>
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

    <!-- Add Timesheet Modal -->
    <div class="modal fade" id="addTimesheetModal" tabindex="-1" aria-labelledby="addTimesheetModalLabel" aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="addTimesheetModalLabel">Add Today's Work</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="mb-3">
                        <label class="form-label">Project</label>
                        <asp:DropDownList ID="ddlProject" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Date</label>
                        <asp:TextBox ID="txtWorkDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Hours</label>
                        <asp:TextBox ID="txtWorkHours" runat="server" TextMode="Number" step="0.5" min="0.5" max="24" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                    <asp:Button ID="btnSaveTimesheet" runat="server" Text="Add" CssClass="btn btn-ts-primary" OnClick="btnSaveTimesheet_Click" />
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
// @ts-nocheck
var tsTableInstance = null;
var tsCurrentPeriod = "All";

function tsLoadScriptDynamic(src, callback) {
    var s = document.createElement("script");
    s.src = src;
    s.onload = callback;
    document.body.appendChild(s);
}

function tsAutoHideAlert() {
    var alertEl = document.getElementById("<%= pnlMessage.ClientID %>");
    if (!alertEl) return;

    setTimeout(function () {
        alertEl.style.transition = "opacity 0.4s ease";
        alertEl.style.opacity = "0";
        setTimeout(function () {
            alertEl.style.display = "none";
        }, 400);
    }, 5000);
}

function bindTimesheetCheckboxes() {
    var $ = window.jQuery;
    if (!$) return;

    $("#selectAllTimesheets").off("change").on("change", function () {
        var checked = $(this).is(":checked");
        $(".ts-row-checkbox").prop("checked", checked);
    });
}

function tsLiveFilterProject(val) {
    if (tsTableInstance) {
        tsTableInstance.column(2).search(val || "").draw();
    }
}

function tsSelectPeriod(period, btnEl) {
    tsCurrentPeriod = period || "All";

    var hf = document.getElementById("<%= hfSelectedPeriod.ClientID %>");
    if (hf) {
        hf.value = tsCurrentPeriod;
    }

    var btns = document.querySelectorAll(".ts-filter-btn");
    for (var i = 0; i < btns.length; i++) {
        btns[i].classList.remove("active-period");
    }
    if (btnEl) {
        btnEl.classList.add("active-period");
    }

    if (tsTableInstance) {
        tsTableInstance.draw();
    }
}

function collectSelectedTimesheetIds() {
    var ids = [];
    var checkboxes = document.querySelectorAll(".ts-row-checkbox:checked");
    for (var i = 0; i < checkboxes.length; i++) {
        ids.push(checkboxes[i].value);
    }

    if (ids.length === 0) {
        alert("Please select at least one timesheet.");
        return false;
    }

    var hf = document.getElementById("<%= hfSelectedIds.ClientID %>");
    if (hf) {
        hf.value = ids.join(",");
    }
    return true;
}

function initTsDataTable() {
    if (!window.jQuery || !window.jQuery.fn.DataTable) return;
    var $ = window.jQuery;

    if ($.fn.DataTable.isDataTable("#timesheetTable")) {
        $("#timesheetTable").DataTable().destroy();
    }

    var periodFilterRegistered = false;
    for (var f = 0; f < $.fn.dataTable.ext.search.length; f++) {
        if ($.fn.dataTable.ext.search[f]._tsPeriodFilter) {
            periodFilterRegistered = true;
            break;
        }
    }

    if (!periodFilterRegistered) {
        var periodFn = function (settings, data, dataIndex) {
            if (!settings.nTable || settings.nTable.id !== "timesheetTable") {
                return true;
            }
            if (!tsCurrentPeriod || tsCurrentPeriod === "All") {
                return true;
            }

            var tr = settings.aoData[dataIndex] ? settings.aoData[dataIndex].nTr : null;
            var dateStr = tr ? tr.getAttribute("data-date") : "";
            if (!dateStr) return true;

            var parts = dateStr.split("-");
            if (parts.length !== 3) return true;

            var rowDate = new Date(parseInt(parts[0], 10), parseInt(parts[1], 10) - 1, parseInt(parts[2], 10));
            rowDate.setHours(0, 0, 0, 0);

            var now = new Date();
            now.setHours(0, 0, 0, 0);

            if (tsCurrentPeriod === "Weekly") {
                var weekAgo = new Date(now);
                weekAgo.setDate(now.getDate() - 7);
                return rowDate >= weekAgo && rowDate <= now;
            }

            if (tsCurrentPeriod === "Monthly") {
                var monthAgo = new Date(now);
                monthAgo.setDate(now.getDate() - 30);
                return rowDate >= monthAgo && rowDate <= now;
            }

            return true;
        };
        periodFn._tsPeriodFilter = true;
        $.fn.dataTable.ext.search.push(periodFn);
    }

    tsTableInstance = $("#timesheetTable").DataTable({
        pageLength: 5,
        lengthMenu: [5, 10, 25, 50],
        searching: true,
        dom: "lrtip",
        ordering: true,
        order: [],
        paging: true,
        info: true,
        columnDefs: [
            { orderable: false, targets: [0] }
        ],
        language: {
            lengthMenu: "Show _MENU_ entries",
            emptyTable: "No timesheet records found"
        }
    });

    var projInput = document.getElementById("<%= txtSearchProject.ClientID %>");
    if (projInput && projInput.value) {
        tsTableInstance.column(2).search(projInput.value).draw();
    }

    bindTimesheetCheckboxes();
}

function bootTsPage() {
    tsAutoHideAlert();

    var startTable = function () {
        if (!window.jQuery.fn.DataTable) {
            tsLoadScriptDynamic("https://cdn.datatables.net/1.13.8/js/jquery.dataTables.min.js", initTsDataTable);
        } else {
            initTsDataTable();
        }
    };

    var ensureBootstrap = function () {
        if (typeof window.bootstrap === "undefined") {
            tsLoadScriptDynamic("https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js", startTable);
        } else {
            startTable();
        }
    };

    if (typeof window.jQuery === "undefined") {
        tsLoadScriptDynamic("https://code.jquery.com/jquery-3.7.1.min.js", ensureBootstrap);
    } else {
        ensureBootstrap();
    }
}

window.addEventListener("load", bootTsPage);
</script>
</asp:Content>