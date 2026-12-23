<%@ Page Title="" Language="C#" MasterPageFile="~/Manager.Master" AutoEventWireup="true" CodeBehind="ManagerTimesheet.aspx.cs" Inherits="HRMS_Main.Controller.ManagerTimesheet" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" />
    <style>
        .timesheet-table-wrap {
            width: 100%;
            overflow-x: auto;
        }

        #adminTimesheetTable {
            width: 100% !important;
            border-collapse: collapse;
            font-size: 13px;
        }

        #adminTimesheetTable th,
        #adminTimesheetTable td {
            vertical-align: middle;
            padding: 12px 10px;
            word-wrap: break-word;
            overflow-wrap: break-word;
        }

        #adminTimesheetTable thead th {
            background-color: #f8f9fa;
            color: #202c4b;
            font-weight: 600;
            white-space: nowrap;
            line-height: 1.3;
            border-bottom: 1px solid #e5e7eb;
        }

        #adminTimesheetTable tbody td {
            color: #6b7280;
            border-bottom: 1px solid #f1f5f9;
        }

        .timesheet-filter {
            min-width: 165px;
            height: 40px;
            border: 1px solid #e5e7eb;
            border-radius: 6px;
            color: #6b7280;
            background-color: #fff;
            font-size: 13px;
        }

        .timesheet-search-input {
            min-width: 210px;
            height: 40px;
            border: 1px solid #e5e7eb;
            border-radius: 6px;
            color: #374151;
            background-color: #fff;
            font-size: 13px;
            padding: 6px 12px;
        }

        .timesheet-status {
            display: inline-flex;
            align-items: center;
            padding: 4px 10px;
            border-radius: 5px;
            font-size: 12px;
            font-weight: 600;
            white-space: nowrap;
        }

        .timesheet-status.approved {
            color: #fff;
            background: #03c95a;
        }

        .timesheet-status.rejected {
            color: #fff;
            background: #e70d0d;
        }

        .timesheet-status.pending {
            color: #fff;
            background: #f59e0b;
        }

        .bulk-action-bar {
            display: flex;
            align-items: center;
            gap: 10px;
            margin-bottom: 16px;
        }

        .bulk-action-bar .btn {
            font-size: 13px;
            font-weight: 500;
            padding: 8px 16px;
            border-radius: 6px;
        }

        .emp-avatar-wrap {
            width: 36px;
            height: 36px;
            min-width: 36px;
            border-radius: 50%;
            overflow: hidden;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            background-color: #eef2ff;
            border: 1px solid #e5e7eb;
            text-decoration: none;
        }

        .emp-avatar-wrap img {
            width: 100%;
            height: 100%;
            object-fit: cover;
            border-radius: 50%;
            display: block;
        }

        .emp-avatar-initials {
            display: none;
            width: 100%;
            height: 100%;
            align-items: center;
            justify-content: center;
            font-size: 12px;
            font-weight: 600;
            color: #f26522;
            background-color: #fff3ed;
            border-radius: 50%;
            text-transform: uppercase;
        }

        #adminTimesheetTable_wrapper {
            width: 100%;
        }

        #adminTimesheetTable_wrapper .dt-buttons {
            display: none !important;
        }

        #adminTimesheetTable_wrapper .dataTables_length {
            float: left;
            margin-bottom: 15px;
            color: #6b7280;
            font-size: 13px;
        }

        #adminTimesheetTable_wrapper .dataTables_length label {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            margin-bottom: 0;
            white-space: nowrap;
        }

        #adminTimesheetTable_wrapper .dataTables_length select {
            height: 32px;
            border: 1px solid #ddd;
            border-radius: 5px;
            padding: 3px 8px;
        }

        #adminTimesheetTable_wrapper .dataTables_info {
            padding-top: 15px;
            font-size: 13px;
            color: #6b7280;
        }

        #adminTimesheetTable_wrapper .dataTables_paginate {
            padding-top: 12px;
        }

        #adminTimesheetTable_wrapper .dataTables_paginate .paginate_button.current,
        #adminTimesheetTable_wrapper .dataTables_paginate .paginate_button.current:hover {
            background: #f26522 !important;
            border-color: #f26522 !important;
            color: #fff !important;
            border-radius: 6px;
        }

        #adminTimesheetTable_wrapper .dataTables_paginate .paginate_button {
            border-radius: 6px !important;
            padding: 4px 10px !important;
            margin: 0 2px !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />

    <!-- Page Header / Breadcrumb -->
    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
        <div class="my-auto mb-2">
            <h2 class="mb-1">Manager Timesheet Management</h2>
            <nav>
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">
                        <a href="#"><i class="ti ti-smart-home"></i></a>
                    </li>
                    <li class="breadcrumb-item">Manager</li>
                    <li class="breadcrumb-item active" aria-current="page">Manager Timesheet Management</li>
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
                <a href="javascript:void(0);" data-bs-toggle="tooltip" data-bs-placement="top" data-bs-original-title="Collapse" id="collapse-header">
                    <i class="ti ti-chevrons-up"></i>
                </a>
            </div>
        </div>
    </div>
    <!-- /Page Header / Breadcrumb -->

    <!-- Messages -->
    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="mb-3">
        <asp:Label ID="lblMessage" runat="server"></asp:Label>
    </asp:Panel>

    <!-- Bulk Action Buttons -->
    <div class="bulk-action-bar">
        <asp:Button
            ID="btnApproveSelected"
            runat="server"
            Text="Approve Selected"
            CssClass="btn btn-success"
            OnClick="btnApproveSelected_Click"
            OnClientClick="return confirmBulkAction('approve');" />

        <asp:Button
            ID="btnRejectSelected"
            runat="server"
            Text="Reject Selected"
            CssClass="btn btn-danger"
            OnClick="btnRejectSelected_Click"
            OnClientClick="return confirmBulkAction('reject');" />
    </div>
    <!-- /Bulk Action Buttons -->

    <!-- Timesheet Card -->
    <div class="card">

        <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-2">
            <div class="d-flex align-items-center">
                <h5 class="mb-0">Timesheet</h5>
            </div>

            <div class="d-flex align-items-center flex-wrap gap-2">
                <!-- Search by Employee or Project Name -->
                <div>
                    <input type="text" id="txtProjectSearch" class="form-control timesheet-search-input" placeholder="Search Employee or Project" />
                </div>

                <!-- Status Filter -->
                <div>
                    <asp:DropDownList
                        ID="ddlStatus"
                        runat="server"
                        CssClass="form-select timesheet-filter">
                        <asp:ListItem Text="All Status" Value="" />
                        <asp:ListItem Text="Approved" Value="Approved" />
                        <asp:ListItem Text="Rejected" Value="Rejected" />
                        <asp:ListItem Text="Pending" Value="Pending" />
                    </asp:DropDownList>
                </div>

                <!-- Projects Filter -->
                <div>
                    <asp:DropDownList
                        ID="ddlProjects"
                        runat="server"
                        CssClass="form-select timesheet-filter">
                        <asp:ListItem Text="Projects" Value="" />
                    </asp:DropDownList>
                </div>
            </div>
        </div>

        <div class="card-body">
            <div class="timesheet-table-wrap">

                <table class="table mt-2" id="adminTimesheetTable">
                    <thead>
                        <tr>
                            <th style="width: 40px;">
                                <div class="form-check form-check-md">
                                    <input class="form-check-input" type="checkbox" id="chkSelectAll" />
                                </div>
                            </th>
                            <th>Employee</th>
                            <th>Created At</th>
                            <th>Project</th>
                            <th>Worked Hours</th>
                            <th>Status</th>
                        </tr>
                    </thead>

                    <tbody>
                        <asp:Repeater
                            ID="rptTimesheets"
                            runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <asp:HiddenField ID="hfTimesheetId" runat="server" Value='<%# Eval("TimesheetId") %>' />
                                        <div class="form-check form-check-md">
                                            <asp:CheckBox ID="chkSelect" runat="server" CssClass="row-checkbox" />
                                        </div>
                                    </td>

                                    <td>
                                        <div class="d-flex align-items-center file-name-icon">
                                            <a href="javascript:void(0);" class="emp-avatar-wrap">
                                                <img
                                                    src='<%# GetEmployeeImageUrl(Eval("EmployeeImage")) %>'
                                                    data-fallback-src='<%# ResolveUrl("~/assets/varun/img/users/user-32.jpg") %>'
                                                    onerror="handleAvatarError(this);"
                                                    alt='<%# Eval("EmployeeName") %>' />
                                                <span class="emp-avatar-initials"><%# GetEmployeeInitials(Eval("EmployeeName")) %></span>
                                            </a>
                                            <div class="ms-2">
                                                <h6 class="fw-medium mb-0">
                                                    <a href="javascript:void(0);"><%# Eval("EmployeeName") %></a>
                                                </h6>
                                            </div>
                                        </div>
                                    </td>

                                    <td data-order='<%# Eval("CreatedAt", "{0:yyyy-MM-dd}") %>'>
                                        <%# Eval("CreatedAt", "{0:dd-MM-yyyy}") %>
                                    </td>

                                    <td>
                                        <%# Eval("ProjectName") %>
                                    </td>

                                    <td>
                                        <%# Eval("WorkHours") %>
                                    </td>

                                    <td>
                                        <span class='timesheet-status <%# (Eval("Status") ?? "pending").ToString().Trim().ToLower() %>'>
                                            <%# Eval("Status") %>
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
    <!-- /Timesheet Card -->

    <!-- Footer -->
    <div class="footer d-sm-flex align-items-center justify-content-between border-top bg-white p-3">
        <p class="mb-0">2014 - 2025 &copy; Pulse360.</p>
        <p>Designed &amp; Developed By <a href="javascript:void(0);" class="text-primary">Dreams</a></p>
    </div>

    <!-- Datatable JS (defer ensures loading strictly AFTER Manager.Master's jQuery) -->
    <script defer src='<%= ResolveUrl("~/html/template/assets/js/jquery.dataTables.min.js") %>'></script>
    <script defer src='<%= ResolveUrl("~/html/template/assets/js/dataTables.bootstrap5.min.js") %>'></script>

    <!-- DataTables Export JS -->
    <script defer src="https://cdn.datatables.net/buttons/2.3.6/js/dataTables.buttons.min.js"></script>
    <script defer src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>
    <script defer src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/pdfmake.min.js"></script>
    <script defer src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/vfs_fonts.js"></script>
    <script defer src="https://cdn.datatables.net/buttons/2.3.6/js/buttons.html5.min.js"></script>

    <!-- Admin Timesheet DataTable & Bulk Checkbox Script -->
    <script type="text/javascript">
        // @ts-nocheck
        function handleAvatarError(img) {
            var fallbackSrc = img.getAttribute('data-fallback-src');
            if (fallbackSrc && !img.getAttribute('data-tried-fallback')) {
                img.setAttribute('data-tried-fallback', 'true');
                img.src = fallbackSrc;
                return;
            }
            img.style.display = 'none';
            if (img.nextElementSibling) {
                img.nextElementSibling.style.display = 'flex';
            }
        }

        function confirmBulkAction(actionType) {
            var checkedCount = document.querySelectorAll('#adminTimesheetTable tbody input[type="checkbox"]:checked').length;
            if (checkedCount === 0) {
                alert('Please select at least one timesheet.');
                return false;
            }
            return confirm('Are you sure you want to ' + actionType + ' the selected timesheets?');
        }

        document.addEventListener('DOMContentLoaded', function () {
            if (typeof window.jQuery === 'undefined' || !jQuery.fn.DataTable) {
                return;
            }

            var $ = window.jQuery;

            // Apply Bootstrap form-check-input class to ASP.NET generated checkbox inputs
            $('.row-checkbox input[type="checkbox"]').addClass('form-check-input');

            var table = $('#adminTimesheetTable').DataTable({
                retrieve: true,
                autoWidth: false,
                pageLength: 5,
                lengthMenu: [[5, 10, 25, 50, -1], [5, 10, 25, 50, "All"]],
                order: [],
                columnDefs: [
                    { orderable: false, searchable: false, targets: [0] }
                ],
                dom: 'lBrtip',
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
                ]
            });

            function syncSelectAllCheckbox() {
                var $currentRows = $(table.rows({ page: 'current' }).nodes());
                var $checkboxes = $currentRows.find('input[type="checkbox"]');
                var total = $checkboxes.length;
                var checked = $checkboxes.filter(':checked').length;
                $('#chkSelectAll').prop('checked', total > 0 && total === checked);
            }

            // Export PDF
            $('#exportPdf').on('click', function () {
                table.button('.buttons-pdf').trigger();
            });

            // Export Excel
            $('#exportExcel').on('click', function () {
                table.button('.buttons-excel').trigger();
            });

            // Prevent Enter key in Search Box from submitting ASP.NET WebForms
            $(document).on('keydown', '#txtProjectSearch', function (e) {
                if (e.key === 'Enter' || e.keyCode === 13) {
                    e.preventDefault();
                    return false;
                }
            });

            // Search across Employee, Project & Table Columns
            $(document).on('input keyup search change', '#txtProjectSearch', function () {
                var searchVal = $.trim($(this).val());
                table.search(searchVal).draw();
            });

            // Status Filter (Column 5)
            $('#<%= ddlStatus.ClientID %>').on('change', function () {
                var selectedStatus = $(this).val();
                if (!selectedStatus) {
                    table.column(5).search('').draw();
                } else {
                    table.column(5).search('^' + $.fn.dataTable.util.escapeRegex(selectedStatus) + '$', true, false).draw();
                }
            });

            // Projects Dropdown Filter (Column 3)
            $('#<%= ddlProjects.ClientID %>').on('change', function () {
                var selectedVal = $(this).val();
                var selectedProject = $(this).find('option:selected').text();
                if (!selectedVal || selectedProject === "Projects" || selectedProject === "All Projects") {
                    table.column(3).search('').draw();
                } else {
                    table.column(3).search('^' + $.fn.dataTable.util.escapeRegex(selectedProject) + '$', true, false).draw();
                }
            });

            // Select All Checkboxes on Current Visible Page (Delegated)
            $(document).on('change', '#chkSelectAll', function () {
                var isChecked = $(this).is(':checked');
                var $currentRows = $(table.rows({ page: 'current' }).nodes());
                $currentRows.find('input[type="checkbox"]').addClass('form-check-input').prop('checked', isChecked);
            });

            // Sync Select All Checkbox when individual row checkboxes change (Delegated)
            $(document).on('change', '#adminTimesheetTable tbody input[type="checkbox"]', function () {
                syncSelectAllCheckbox();
            });

            // Re-apply checkbox class & sync Select All on page change / search / filter draw
            table.on('draw', function () {
                $('.row-checkbox input[type="checkbox"]').addClass('form-check-input');
                syncSelectAllCheckbox();
            });
        });
</script>

</asp:Content>