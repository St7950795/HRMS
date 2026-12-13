<%@ Page Title="Admin Timesheet Management" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminTimesheet.aspx.cs" Inherits="HRMS_Main.Controller.AdminTimesheetManage" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" />

    <style>
        .ts-filters-row {
            display: flex !important;
            flex-direction: row !important;
            flex-wrap: nowrap !important;
            align-items: center !important;
            gap: 10px !important;
        }

        .ts-filter-input {
            width: 195px !important;
            min-width: 195px !important;
            max-width: 195px !important;
            height: 38px !important;
            border: 1px solid #e5e7eb;
            border-radius: 6px;
            font-size: 13px;
            color: #374151;
            background-color: #ffffff;
            display: inline-block !important;
        }

        .ts-filter-select {
            width: 145px !important;
            min-width: 145px !important;
            max-width: 145px !important;
            height: 38px !important;
            border: 1px solid #e5e7eb;
            border-radius: 6px;
            font-size: 13px;
            color: #374151;
            background-color: #ffffff;
            display: inline-block !important;
        }

        .ts-project-select {
            width: 130px !important;
            min-width: 130px !important;
            max-width: 130px !important;
        }

        .ts-emp-wrap {
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .ts-emp-avatar {
            width: 34px;
            height: 34px;
            border-radius: 50%;
            object-fit: cover;
            border: 1px solid #e5e7eb;
        }

        .ts-status-badge {
            display: inline-block;
            padding: 4px 10px;
            border-radius: 5px;
            font-size: 11px;
            font-weight: 600;
            color: #ffffff;
            white-space: nowrap;
        }

        .ts-status-badge.approved {
            background-color: #03c95a;
        }

        .ts-status-badge.rejected {
            background-color: #e70d0d;
        }

        .ts-status-badge.pending {
            background-color: #f59e0b;
        }

        #adminTimesheetTable_wrapper .dt-buttons,
        #adminTimesheetTable_wrapper .dataTables_filter,
        #adminTimesheetTable_wrapper .dataTables_info {
            display: none !important;
        }

        #adminTimesheetTable_wrapper .dataTables_length {
            float: left;
            margin-bottom: 15px;
        }

        #adminTimesheetTable_wrapper .dataTables_length select {
            min-width: 68px;
            height: 34px;
            border: 1px solid #d1d5db;
            border-radius: 5px;
            padding: 4px 26px 4px 10px;
            margin: 0 6px;
        }

        #adminTimesheetTable_wrapper .dataTables_paginate {
            float: right;
            padding-top: 14px;
        }

        @media (max-width: 768px) {
            .ts-filters-row {
                flex-wrap: wrap !important;
            }
        }
    </style>

    <div class="page-wrapper">
        <div class="content">

            <!-- Header & Export -->
            <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
                <div class="my-auto mb-2">
                    <h2 class="mb-1">Admin Timesheet Management</h2>
                </div>

                <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
                    <div class="dropdown">
                        <button type="button" class="dropdown-toggle btn btn-white d-inline-flex align-items-center" data-bs-toggle="dropdown">
                            <i class="ti ti-file-export me-1"></i>Export
                        </button>

                        <ul class="dropdown-menu dropdown-menu-end p-3">
                            <li>
                                <button type="button" class="dropdown-item rounded-1" id="exportPdfBtn">
                                    <i class="ti ti-file-type-pdf me-1"></i>Export as PDF
                                </button>
                            </li>
                            <li>
                                <button type="button" class="dropdown-item rounded-1" id="exportExcelBtn">
                                    <i class="ti ti-file-type-xls me-1"></i>Export as Excel
                                </button>
                            </li>
                        </ul>
                    </div>
                </div>
            </div>

            <!-- Alert Message -->
            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-info mb-3">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </asp:Panel>

            <!-- Bulk Approve / Reject Buttons -->
            <asp:Panel ID="pnlBulkActions" runat="server">
                <div class="d-flex justify-content-between mb-3">
                    <div>
                        <asp:HiddenField ID="hfSelectedTimesheetIds" runat="server" />

                        <asp:Button ID="btnApproveSelected" runat="server"
                            Text="Approve Selected"
                            CssClass="btn btn-success me-2"
                            OnClientClick="return prepareBulkTimesheets('approve');"
                            OnClick="btnApproveSelected_Click" />

                        <asp:Button ID="btnRejectSelected" runat="server"
                            Text="Reject Selected"
                            CssClass="btn btn-danger"
                            OnClientClick="return prepareBulkTimesheets('reject');"
                            OnClick="btnRejectSelected_Click" />
                    </div>
                </div>
            </asp:Panel>

            <!-- Timesheet Card -->
            <div class="card">

                <div class="card-header d-flex align-items-center justify-content-between flex-wrap gap-2">
                    <h5 class="mb-0">Timesheet</h5>

                    <div class="ts-filters-row">

                        <input type="text"
                               class="form-control ts-filter-input"
                               id="adminSearchInput"
                               placeholder="Search by Project Name" />

                        <asp:DropDownList ID="ddlStatus" runat="server"
                            CssClass="form-select ts-filter-select">
                            <asp:ListItem Text="All Status" Value="" />
                            <asp:ListItem Text="Pending Approval" Value="Pending Approval" />
                            <asp:ListItem Text="Approved" Value="Approved" />
                            <asp:ListItem Text="Rejected" Value="Rejected" />
                        </asp:DropDownList>

                        <asp:DropDownList ID="ddlProjects" runat="server"
                            CssClass="form-select ts-filter-select ts-project-select">
                        </asp:DropDownList>

                    </div>
                </div>

                <div class="card-body p-3">

                    <div class="table-responsive">

                        <table id="adminTimesheetTable" class="table">
                            <thead class="thead-light">
                                <tr>
                                    <th style="width: 40px;">
                                        <input type="checkbox" id="adminSelectAll" />
                                    </th>
                                    <th>Employee</th>
                                    <th>Created At</th>
                                    <th>Project</th>
                                    <th>Worked Hours</th>
                                    <th>Status</th>
                                </tr>
                            </thead>

                            <tbody>
                                <asp:Repeater ID="rptTimesheets" runat="server" OnItemDataBound="rptTimesheets_ItemDataBound">
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <input type="checkbox"
                                                       class="ts-row-checkbox"
                                                       value='<%# Eval("TimesheetId") %>' />
                                            </td>
                                            <td>
                                                <div class="ts-emp-wrap">
                                                    <img src='<%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("EmployeeImage"))) || Convert.ToString(Eval("EmployeeImage")).Contains("avatar-01.jpg")
                                                        ? ResolveUrl("~/assets/varun/img/profiles/avatar-01.jpg")
                                                        : ResolveUrl("~/Content/uploads/" + System.IO.Path.GetFileName(Convert.ToString(Eval("EmployeeImage")))) %>'
                                                         onerror="this.onerror=null;this.src='<%= ResolveUrl("~/assets/varun/img/profiles/avatar-01.jpg") %>';"
                                                         alt="User Image"
                                                         class="ts-emp-avatar" />
                                                    <span class="fw-medium text-dark"><%# Eval("EmployeeName") %></span>
                                                </div>
                                            </td>
                                            <td data-order='<%# Eval("CreatedAt", "{0:yyyy-MM-dd}") %>'>
                                                <%# Eval("CreatedAt", "{0:dd-MM-yyyy}") %>
                                            </td>
                                            <td><%# Eval("ProjectName") %></td>
                                            <td><%# Eval("WorkHours") %></td>
                                            <td>
                                                <asp:Label ID="lblStatus" runat="server"
                                                    Text='<%# Eval("Status") %>'>
                                                </asp:Label>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>

                    </div>
                </div>
            </div>

        </div>
    </div>

    <script type="text/javascript">
        // @ts-nocheck
        function prepareBulkTimesheets(actionType) {
            var checkedBoxes = document.querySelectorAll('.ts-row-checkbox:checked');
            if (!checkedBoxes || checkedBoxes.length === 0) {
                alert('Please select at least one timesheet.');
                return false;
            }

            var ids = [];
            for (var i = 0; i < checkedBoxes.length; i++) {
                ids.push(checkedBoxes[i].value);
            }

            document.getElementById('<%= hfSelectedTimesheetIds.ClientID %>').value = ids.join(',');

            var confirmMsg = actionType === 'approve'
                ? 'Are you sure you want to approve the selected timesheet(s)?'
                : 'Are you sure you want to reject the selected timesheet(s)?';

            return confirm(confirmMsg);
        }

        window.addEventListener("load", function () {
            function loadScript(src, callback) {
                var s = document.createElement("script");
                s.src = src;
                s.onload = callback;
                document.body.appendChild(s);
            }

            function initAdminTimesheetTable() {
                var $ = window.jQuery;
                if (!$ || !$.fn || !$.fn.DataTable) {
                    return;
                }

                if ($.fn.DataTable.isDataTable("#adminTimesheetTable")) {
                    $("#adminTimesheetTable").DataTable().destroy();
                }

                var table = $("#adminTimesheetTable").DataTable({
                    pageLength: 5,
                    lengthMenu: [
                        [5, 10, 25, 50, -1],
                        [5, 10, 25, 50, "All"]
                    ],
                    order: [],
                    columnDefs: [
                        { orderable: false, targets: [0] }
                    ],
                    dom: 'lBfrtip',
                    buttons: [
                        {
                            extend: 'pdfHtml5',
                            text: 'Export as PDF',
                            className: 'd-none',
                            title: 'Admin Timesheet Report',
                            exportOptions: {
                                columns: [1, 2, 3, 4, 5]
                            }
                        },
                        {
                            extend: 'excelHtml5',
                            text: 'Export as Excel',
                            className: 'd-none',
                            title: 'Admin Timesheet Report',
                            exportOptions: {
                                columns: [1, 2, 3, 4, 5]
                            }
                        }
                    ],
                    language: {
                        lengthMenu: "Show _MENU_ entries",
                        emptyTable: "No timesheet records found.",
                        paginate: {
                            first: "«",
                            last: "»",
                            next: "»",
                            previous: "«"
                        }
                    }
                });

                // Bulk Select / Unselect All
                $("#adminSelectAll").off("change").on("change", function () {
                    var isChecked = $(this).is(":checked");
                    $("#adminTimesheetTable tbody .ts-row-checkbox").prop("checked", isChecked);
                });

                // Sync Select All checkbox when individual row checkbox changes
                $(document).off("change", ".ts-row-checkbox").on("change", ".ts-row-checkbox", function () {
                    var totalVisible = $("#adminTimesheetTable tbody .ts-row-checkbox").length;
                    var totalChecked = $("#adminTimesheetTable tbody .ts-row-checkbox:checked").length;
                    $("#adminSelectAll").prop("checked", totalVisible > 0 && totalVisible === totalChecked);
                });

                table.on("draw", function () {
                    var totalVisible = $("#adminTimesheetTable tbody .ts-row-checkbox").length;
                    var totalChecked = $("#adminTimesheetTable tbody .ts-row-checkbox:checked").length;
                    $("#adminSelectAll").prop("checked", totalVisible > 0 && totalVisible === totalChecked);
                });

                // Search by Project Name (Column 3)
                $("#adminSearchInput").off("keyup input").on("keyup input", function () {
                    table.column(3).search($(this).val()).draw();
                });

                // Status Filter Dropdown (Column 5)
                $("#<%= ddlStatus.ClientID %>").off("change").on("change", function () {
                    var val = $(this).val();
                    if (val === "") {
                        table.column(5).search("").draw();
                    } else {
                        table.column(5).search('^' + $.fn.dataTable.util.escapeRegex(val) + '$', true, false).draw();
                    }
                });

                // Project Filter Dropdown (Column 3)
                $("#<%= ddlProjects.ClientID %>").off("change").on("change", function () {
                    var projName = $(this).find("option:selected").text();
                    if ($(this).val() === "" || projName === "Projects") {
                        table.column(3).search("").draw();
                    } else {
                        table.column(3).search('^' + $.fn.dataTable.util.escapeRegex(projName) + '$', true, false).draw();
                    }
                });

                // Export PDF & Excel
                $("#exportPdfBtn").off("click").on("click", function () {
                    table.button(".buttons-pdf").trigger();
                });

                $("#exportExcelBtn").off("click").on("click", function () {
                    table.button(".buttons-excel").trigger();
                });
            }

            function loadExportPlugins() {
                loadScript("https://cdn.datatables.net/buttons/2.3.6/js/dataTables.buttons.min.js", function () {
                    loadScript("https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js", function () {
                        loadScript("https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/pdfmake.min.js", function () {
                            loadScript("https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/vfs_fonts.js", function () {
                                loadScript("https://cdn.datatables.net/buttons/2.3.6/js/buttons.html5.min.js", initAdminTimesheetTable);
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