<%@ Page Title="Department Leave Details" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminDepartmentLeaveDetails.aspx.cs" Inherits="HRMS_Main.Controller.AdminDepartmentLeaveDetails" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" />

    <style>
        .dept-leave-status {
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

        .dept-leave-status::before {
            content: "";
            width: 6px;
            height: 6px;
            border-radius: 50%;
            background-color: #ffffff;
        }

        .dept-leave-status.inactive {
            background-color: #e70d0d;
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

        #leaveTypeTable_wrapper .dt-buttons {
            display: none !important;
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
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/admin-list-layout.css") %>" />

    <div class="admin-list-page">
        <div>

            <!-- Breadcrumb and Export -->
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
                            <li class="breadcrumb-item active" aria-current="page">
                                Department Leave Allocation
                            </li>
                        </ol>
                    </nav>
                </div>

                <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
                    <div class="me-2 mb-2">
                        <div class="dropdown">
                            <a href="javascript:void(0);"
                               class="dropdown-toggle btn btn-white d-inline-flex align-items-center"
                               data-bs-toggle="dropdown">
                                <i class="ti ti-file-export me-1"></i>Export
                            </a>

                            <ul class="dropdown-menu dropdown-menu-end p-3">
                                <li>
                                    <a href="javascript:void(0);"
                                       class="dropdown-item rounded-1"
                                       id="exportPdf">
                                        <i class="ti ti-file-type-pdf me-1"></i>Export as PDF
                                    </a>
                                </li>

                                <li>
                                    <a href="javascript:void(0);"
                                       class="dropdown-item rounded-1"
                                       id="exportExcel">
                                        <i class="ti ti-file-type-xls me-1"></i>Export as Excel
                                    </a>
                                </li>
                            </ul>
                        </div>
                    </div>

                    <div class="head-icons ms-2">
                        <a href="javascript:void(0);"
                           data-bs-toggle="tooltip"
                           data-bs-placement="top"
                           data-bs-original-title="Collapse"
                           id="collapse-header">
                            <i class="ti ti-chevrons-up"></i>
                        </a>
                    </div>
                </div>
            </div>

            <!-- Message Panel -->
            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-info mb-3">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </asp:Panel>

            <!-- Department Leave Details Table -->
            <div class="card">

                <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">
                    <h5 class="mb-0">Department Leave Details</h5>
                </div>

                <div class="card-body">
                    <div class="custom-datatable-filter table-responsive">
                        <table class="table" id="leaveTypeTable" style="width:100%">

                            <thead class="thead-light">
                                <tr>
                                    <th>Department Name</th>
                                    <th>Leave Type</th>
                                    <th>No. of Leaves</th>
                                    <th>Status</th>
                                    <th>Action</th>
                                </tr>
                            </thead>

                            <tbody>
                                <asp:Repeater ID="rptDepartmentLeaves" runat="server"
                                    OnItemCommand="rptDepartmentLeaves_ItemCommand"
                                    OnItemDataBound="rptDepartmentLeaves_ItemDataBound">
                                    <ItemTemplate>
                                        <tr>
                                            <td><%#: Eval("DepartmentName") %></td>
                                            <td><%#: Eval("LeaveType") %></td>
                                            <td><%# Eval("LeavesCount") %></td>
                                            <td>
                                                <asp:Label ID="lblStatus" runat="server"
                                                    Text='<%# Eval("Status") %>'>
                                                </asp:Label>
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="btnDelete" runat="server"
                                                    CssClass="btn-delete-icon"
                                                    ToolTip="Delete"
                                                    CommandName="DeleteDepartmentLeave"
                                                    CommandArgument='<%# Eval("DepartmentLeavesId") %>'
                                                    OnClientClick="return confirm('Are you sure you want to delete this department leave record?');">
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

        </div>
    </div>

    <script type="text/javascript">
        // @ts-nocheck
        window.addEventListener("load", function () {
            function loadScript(src, callback) {
                var s = document.createElement("script");
                s.src = src;
                s.onload = callback;
                document.body.appendChild(s);
            }

            function initDepartmentLeaveTable() {
                var $ = window.jQuery;
                if (!$ || !$.fn || !$.fn.DataTable) {
                    return;
                }

                if ($.fn.DataTable.isDataTable("#leaveTypeTable")) {
                    $("#leaveTypeTable").DataTable().destroy();
                }

                var table = $("#leaveTypeTable").DataTable({
                    scrollX: true,
                    order: [],
                    pageLength: 10,
                    lengthMenu: [
                        [5, 10, 25, -1],
                        [5, 10, 25, "All"]
                    ],
                    columnDefs: [
                        { orderable: false, targets: [4] }
                    ],
                    dom: 'lBfrtip',
                    buttons: [
                        {
                            extend: 'pdfHtml5',
                            text: 'Export as PDF',
                            className: 'd-none',
                            title: 'Department Leave Details',
                            exportOptions: {
                                columns: [0, 1, 2, 3]
                            }
                        },
                        {
                            extend: 'excelHtml5',
                            text: 'Export as Excel',
                            className: 'd-none',
                            title: 'Department Leave Details',
                            exportOptions: {
                                columns: [0, 1, 2, 3]
                            }
                        }
                    ],
                    language: {
                        search: "Search:",
                        lengthMenu: "Show _MENU_ entries",
                        emptyTable: "No leave records found.",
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
            }

            function loadExportPlugins() {
                loadScript("https://cdn.datatables.net/buttons/2.3.6/js/dataTables.buttons.min.js", function () {
                    loadScript("https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js", function () {
                        loadScript("https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/pdfmake.min.js", function () {
                            loadScript("https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/vfs_fonts.js", function () {
                                loadScript("https://cdn.datatables.net/buttons/2.3.6/js/buttons.html5.min.js", initDepartmentLeaveTable);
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
