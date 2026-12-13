<%@ Page Title="Leave Allocation"
    Language="C#"
    MasterPageFile="~/Manager.Master"
    AutoEventWireup="true"
    CodeBehind="LeaveAllocation.aspx.cs"
    Inherits="HRMS_Main.Controller.LeaveAllocation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" />

    <style>
        .department-table-wrap {
            width: 100%;
            overflow-x: auto;
        }

        #departmentLeaveTable {
            width: 100% !important;
            border-collapse: collapse;
            font-size: 13.5px;
            border: none !important;
        }

        #departmentLeaveTable thead th {
            background-color: #e5e7eb !important;
            color: #202c4b !important;
            font-weight: 600;
            white-space: nowrap;
            padding: 13px 14px;
            border-top: none !important;
            border-left: none !important;
            border-right: none !important;
            border-bottom: 1px solid #d1d5db !important;
        }

        #departmentLeaveTable tbody td {
            color: #4b5563;
            padding: 13px 14px;
            vertical-align: middle;
            border-top: none !important;
            border-left: none !important;
            border-right: none !important;
            border-bottom: 1px solid #f1f5f9 !important;
            background-color: #ffffff;
        }

        #departmentLeaveTable tbody tr:hover td {
            background-color: #f9fafb;
        }

        /* Status Badge with White Dot (• Active / • Inactive) */
        .leave-status {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            padding: 4px 10px;
            border-radius: 5px;
            font-size: 11.5px;
            font-weight: 600;
            color: #ffffff !important;
            white-space: nowrap;
            line-height: 1.2;
        }

        .leave-status::before {
            content: "";
            display: inline-block;
            width: 5px;
            height: 5px;
            border-radius: 50%;
            background-color: #ffffff;
        }

        .leave-status.active {
            background-color: #03c95a;
        }

        .leave-status.inactive {
            background-color: #e70d0d;
        }

        /* Action Icons (Edit & Delete) */
        .action-icons-wrap {
            display: inline-flex;
            align-items: center;
            gap: 8px;
        }

        .edit-icon-button,
        .delete-icon-button {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            background: transparent;
            border: none;
            color: #4b5563;
            font-size: 16px;
            padding: 4px 6px;
            text-decoration: none;
            cursor: pointer;
            transition: color 0.2s ease;
        }

        .edit-icon-button:hover {
            color: #f26522;
        }

        .delete-icon-button:hover {
            color: #e70d0d;
        }

        /* DataTables Layout (Show Entries, Search, Info, Pagination) */
        #departmentLeaveTable_wrapper {
            width: 100%;
        }

        #departmentLeaveTable_wrapper .dt-buttons {
            display: none !important;
        }

        #departmentLeaveTable_wrapper .dataTables_length {
            float: left;
            margin-bottom: 16px;
            color: #4b5563;
            font-size: 13.5px;
        }

        #departmentLeaveTable_wrapper .dataTables_length label {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            margin-bottom: 0;
            font-weight: 400;
        }

        #departmentLeaveTable_wrapper .dataTables_length select {
            height: 32px;
            border: 1px solid #d1d5db;
            border-radius: 5px;
            padding: 2px 8px;
            color: #374151;
            background-color: #fff;
            outline: none;
        }

        #departmentLeaveTable_wrapper .dataTables_filter {
            float: right;
            margin-bottom: 16px;
            color: #4b5563;
            font-size: 13.5px;
        }

        #departmentLeaveTable_wrapper .dataTables_filter label {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            margin-bottom: 0;
            font-weight: 400;
        }

        #departmentLeaveTable_wrapper .dataTables_filter input {
            height: 34px;
            width: 195px;
            border: 1px solid #d1d5db;
            border-radius: 5px;
            padding: 4px 10px;
            margin-left: 0;
            outline: none;
        }

        #departmentLeaveTable_wrapper .dataTables_filter input:focus {
            border-color: #f26522;
        }

        #departmentLeaveTable_wrapper .dataTables_info {
            float: left;
            padding-top: 16px;
            font-size: 13px;
            color: #6b7280;
        }

        #departmentLeaveTable_wrapper .dataTables_paginate {
            float: right;
            padding-top: 12px;
            font-size: 13px;
        }

        #departmentLeaveTable_wrapper .dataTables_paginate .paginate_button {
            border: 1px solid transparent !important;
            border-radius: 5px !important;
            padding: 5px 11px !important;
            margin: 0 2px !important;
            color: #6b7280 !important;
            background: transparent !important;
        }

        #departmentLeaveTable_wrapper .dataTables_paginate .paginate_button.current,
        #departmentLeaveTable_wrapper .dataTables_paginate .paginate_button.current:hover {
            border: 1px solid #d1d5db !important;
            background: #f9fafb !important;
            color: #111827 !important;
            font-weight: 500;
        }

        #departmentLeaveTable_wrapper .dataTables_paginate .paginate_button:hover:not(.disabled):not(.current) {
            border: 1px solid #e5e7eb !important;
            background: #f3f4f6 !important;
            color: #111827 !important;
        }

        #departmentLeaveTable_wrapper .dataTables_paginate .paginate_button.disabled {
            color: #9ca3af !important;
            cursor: default;
        }

        @media (max-width: 768px) {
            .department-table-wrap {
                overflow-x: auto;
            }

            #departmentLeaveTable {
                min-width: 650px;
            }
        }
    </style>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />

    <!-- Breadcrumb -->
    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">

        <div class="my-auto mb-2">
            <h2 class="mb-1">Leaves</h2>
            <nav>
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">
                        <a href="javascript:void(0);">
                            <i class="ti ti-smart-home"></i>
                        </a>
                    </li>
                    <li class="breadcrumb-item">Admin</li>
                    <li class="breadcrumb-item active" aria-current="page">
                        Department Leave Allocation
                    </li>
                </ol>
            </nav>
        </div>

        <!-- Export Dropdown -->
        <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
            <div class="mb-2">
                <div class="dropdown">
                    <a href="javascript:void(0);"
                       class="dropdown-toggle btn btn-white d-inline-flex align-items-center"
                       data-bs-toggle="dropdown">
                        <i class="ti ti-file-export me-1"></i>
                        Export
                    </a>
                    <ul class="dropdown-menu dropdown-menu-end p-3">
                        <li>
                            <a href="javascript:void(0);"
                               class="dropdown-item rounded-1"
                               id="exportPdf">
                                <i class="ti ti-file-type-pdf me-1"></i>
                                Export as PDF
                            </a>
                        </li>
                        <li>
                            <a href="javascript:void(0);"
                               class="dropdown-item rounded-1"
                               id="exportExcel">
                                <i class="ti ti-file-type-xls me-1"></i>
                                Export as Excel
                            </a>
                        </li>
                    </ul>
                </div>
            </div>
        </div>

    </div>
    <!-- /Breadcrumb -->

    <!-- Message -->
    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-info">
        <asp:Label ID="lblMessage" runat="server"></asp:Label>
    </asp:Panel>

    <!-- Department Leave Details Card -->
    <div class="card">

        <div class="card-header">
            <h5 class="mb-0">Department Leave Details</h5>
        </div>

        <div class="card-body">
            <div class="department-table-wrap">

                <table class="table mt-1 mb-0" id="departmentLeaveTable">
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
                        <asp:Repeater
                            ID="rptDepartmentLeave"
                            runat="server"
                            OnItemCommand="rptDepartmentLeave_ItemCommand"
                            OnItemDataBound="rptDepartmentLeave_ItemDataBound">

                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <%# Eval("DepartmentName") %>
                                    </td>

                                    <td>
                                        <%# Eval("LeaveType") %>
                                    </td>

                                    <td>
                                        <%# Eval("LeavesCount") %>
                                    </td>

                                    <td>
                                        <asp:Label
                                            ID="lblStatus"
                                            runat="server"
                                            Text='<%# Eval("Status") %>'>
                                        </asp:Label>
                                    </td>

                                    <td>
                                        <div class="action-icons-wrap">
                                            <a href="javascript:void(0);"
                                               class="edit-icon-button"
                                               title="Edit"
                                               data-id='<%# Eval("DepartmentLeavesId") %>'
                                               data-dept='<%# Eval("DepartmentName") %>'
                                               data-leavetype='<%# Eval("LeaveType") %>'
                                               data-count='<%# Eval("LeavesCount") %>'
                                               data-status='<%# Eval("Status") %>'>
                                                <i class="ti ti-edit"></i>
                                            </a>

                                            <asp:LinkButton
                                                ID="btnDelete"
                                                runat="server"
                                                CssClass="delete-icon-button"
                                                ToolTip="Delete"
                                                CommandName="DeleteDepartmentLeave"
                                                CommandArgument='<%# Eval("DepartmentLeavesId") %>'
                                                CausesValidation="false"
                                                OnClientClick="return confirm('Are you sure you want to delete this leave allocation?');">
                                                <i class="ti ti-trash"></i>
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
    <!-- /Department Leave Details Card -->

    <!-- Edit Department Leave Modal -->
    <div class="modal fade" id="editLeaveModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Edit Department Leave Allocation</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>

                <div class="modal-body pb-0">
                    <asp:HiddenField ID="hfEditDepartmentLeavesId" runat="server" />

                    <div class="mb-3">
                        <label class="form-label">Department Name</label>
                        <asp:TextBox ID="txtEditDepartmentName" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Leave Type</label>
                        <asp:TextBox ID="txtEditLeaveType" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">No. of Leaves <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtEditLeavesCount" runat="server" CssClass="form-control" TextMode="Number" min="0"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Status</label>
                        <asp:DropDownList ID="ddlEditStatus" runat="server" CssClass="form-select">
                            <asp:ListItem Text="Active" Value="Active" />
                            <asp:ListItem Text="Inactive" Value="Inactive" />
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-light me-2" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button
                        ID="btnUpdateLeave"
                        runat="server"
                        Text="Save Changes"
                        CssClass="btn btn-primary"
                        CausesValidation="false"
                        OnClick="btnUpdateLeave_Click" />
                </div>
            </div>
        </div>
    </div>
    <!-- /Edit Department Leave Modal -->

    <!-- Footer -->
    <div class="footer d-sm-flex align-items-center justify-content-between border-top bg-white p-3">
        <p class="mb-0">2014 - 2025 &copy; SmartHR.</p>
        <p>
            Designed &amp; Developed By
            <a href="javascript:void(0);" class="text-primary">Dreams</a>
        </p>
    </div>

    <!-- DataTables Scripts (defer ensures they load strictly AFTER Manager.Master's jQuery) -->
    <script defer src="https://cdn.datatables.net/1.13.5/js/jquery.dataTables.min.js"></script>
    <script defer src="https://cdn.datatables.net/buttons/2.3.6/js/dataTables.buttons.min.js"></script>
    <script defer src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>
    <script defer src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/pdfmake.min.js"></script>
    <script defer src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/vfs_fonts.js"></script>
    <script defer src="https://cdn.datatables.net/buttons/2.3.6/js/buttons.html5.min.js"></script>

    <!-- Initialize DataTable & Edit Modal -->
    <script type="text/javascript">
        // @ts-nocheck
        document.addEventListener('DOMContentLoaded', function () {
            if (typeof window.jQuery === 'undefined' || !jQuery.fn.DataTable) {
                return;
            }

            var $ = window.jQuery;

            var table = $('#departmentLeaveTable').DataTable({
                autoWidth: false,
                pageLength: 10,
                lengthMenu: [
                    [5, 10, 25, -1],
                    [5, 10, 25, "All"]
                ],
                order: [],
                language: {
                    search: "Search:",
                    lengthMenu: "Show _MENU_ entries",
                    info: "Showing _START_ to _END_ of _TOTAL_ entries",
                    infoEmpty: "Showing 0 to 0 of 0 entries",
                    paginate: {
                        previous: "Previous",
                        next: "Next"
                    }
                },
                columnDefs: [
                    {
                        orderable: false,
                        targets: [4]
                    }
                ],
                dom: 'lBfrtip',
                buttons: [
                    {
                        extend: 'pdfHtml5',
                        text: 'Export PDF',
                        className: 'd-none',
                        title: 'Department Leave Details',
                        exportOptions: {
                            columns: [0, 1, 2, 3]
                        }
                    },
                    {
                        extend: 'excelHtml5',
                        text: 'Export Excel',
                        className: 'd-none',
                        title: 'Department Leave Details',
                        exportOptions: {
                            columns: [0, 1, 2, 3]
                        }
                    }
                ]
            });

            // PDF Export
            $('#exportPdf').on('click', function () {
                table.button('.buttons-pdf').trigger();
            });

            // Excel Export
            $('#exportExcel').on('click', function () {
                table.button('.buttons-excel').trigger();
            });

            // Open Edit Modal & Populate Fields
            $(document).on('click', '.edit-icon-button', function () {
                var id = $(this).attr('data-id') || '';
                var dept = $(this).attr('data-dept') || '';
                var leaveType = $(this).attr('data-leavetype') || '';
                var count = $(this).attr('data-count') || '0';
                var status = ($(this).attr('data-status') || 'Active').trim();

                $('#<%= hfEditDepartmentLeavesId.ClientID %>').val(id);
                $('#<%= txtEditDepartmentName.ClientID %>').val(dept);
                $('#<%= txtEditLeaveType.ClientID %>').val(leaveType);
                $('#<%= txtEditLeavesCount.ClientID %>').val(count);
                $('#<%= ddlEditStatus.ClientID %>').val(status);

                var modalEl = document.getElementById('editLeaveModal');
                if (modalEl && typeof bootstrap !== 'undefined') {
                    var modal = bootstrap.Modal.getOrCreateInstance(modalEl);
                    modal.show();
                }
            });
        });
</script>

</asp:Content>