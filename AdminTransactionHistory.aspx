<%@ Page Title="Employee Salary Transaction History" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminTransactionHistory.aspx.cs" Inherits="HRMS_Main.Controller.AdminTransactionHistory" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" />

    <style>
        .th-page-title {
            font-size: 20px;
            font-weight: 600;
            color: #111827;
            margin-bottom: 4px;
        }

        .th-breadcrumb {
            font-size: 12px;
            color: #6b7280;
            display: flex;
            align-items: center;
            gap: 6px;
        }

        .th-export-btn {
            background-color: #ffffff;
            border: 1px solid #d1d5db;
            color: #374151;
            font-size: 13px;
            font-weight: 500;
            height: 36px;
            padding: 0 12px;
            border-radius: 6px;
            display: inline-flex;
            align-items: center;
            gap: 6px;
        }

        .th-export-btn:hover {
            background-color: #f9fafb;
            color: #111827;
        }

        .th-filter-select {
            height: 36px;
            font-size: 13px;
            color: #374151;
            border: 1px solid #d1d5db;
            border-radius: 6px;
            background-color: #ffffff;
            padding: 0 28px 0 10px;
            width: auto;
            min-width: 128px;
        }

        .th-btn-orange {
            background-color: #f26522 !important;
            border-color: #f26522 !important;
            color: #ffffff !important;
            font-size: 13px;
            font-weight: 500;
            height: 36px;
            padding: 0 14px;
            border-radius: 6px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
        }

        .th-btn-orange:hover {
            background-color: #d95314 !important;
            border-color: #d95314 !important;
            color: #ffffff !important;
        }

        .th-emp-cell {
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .th-avatar {
            width: 34px;
            height: 34px;
            border-radius: 50%;
            object-fit: cover;
            border: 1px solid #e5e7eb;
            flex-shrink: 0;
        }

        .th-emp-name {
            font-size: 13px;
            font-weight: 500;
            color: #111827;
            line-height: 1.25;
            display: block;
        }

        .th-emp-role {
            font-size: 11px;
            color: #6b7280;
            line-height: 1.25;
            display: block;
        }

        .th-action-group {
            display: inline-flex;
            align-items: center;
            gap: 8px;
        }

        .th-icon-btn {
            background: transparent;
            border: 0;
            padding: 2px 4px;
            color: #374151;
            cursor: pointer;
            font-size: 15px;
            line-height: 1;
        }

        .th-icon-btn:hover {
            color: #f26522;
        }

        .th-icon-btn.th-del:hover {
            color: #dc2626;
        }

        #transactionHistoryDt_wrapper .dataTables_length {
            float: left;
            margin-bottom: 12px;
            font-size: 13px;
            color: #374151;
        }

        #transactionHistoryDt_wrapper .dataTables_filter {
            float: right;
            margin-bottom: 12px;
            font-size: 13px;
            color: #374151;
        }

        #transactionHistoryDt_wrapper .dataTables_filter input {
            height: 34px;
            border: 1px solid #d1d5db;
            border-radius: 5px;
            padding: 4px 10px;
            margin-left: 6px;
        }

        #transactionHistoryDt_wrapper .dataTables_length select {
            min-width: 66px;
            height: 32px;
            border: 1px solid #d1d5db;
            border-radius: 5px;
            padding: 3px 24px 3px 8px;
            margin: 0 6px;
        }
    </style>
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/admin-list-layout.css") %>" />

    <div class="admin-list-page">
        <div>

            <!-- Page Title + Breadcrumb + Export Dropdown -->
            <div class="d-flex flex-wrap gy-2 justify-content-between align-items-center my-3">
                <div>
                    <h4 class="th-page-title">Transaction History</h4>
                    <div class="th-breadcrumb">
                        <i class="ti ti-home fs-14"></i>
                        <span>/</span>
                        <span>HR</span>
                        <span>/</span>
                        <span>Employee Salary</span>
                    </div>
                </div>

                <div class="dropdown">
                    <button type="button" class="th-export-btn dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">
                        <i class="ti ti-file-export fs-15"></i>
                        <span>Export</span>
                    </button>
                    <ul class="dropdown-menu dropdown-menu-end p-2">
                        <li>
                            <asp:LinkButton ID="btnExportCsv" runat="server" CssClass="dropdown-item rounded-1" OnClick="btnExportCsv_Click">
                                Export as CSV / Excel
                            </asp:LinkButton>
                        </li>
                    </ul>
                </div>
            </div>

            <!-- Alert Message -->
            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-info mb-3">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </asp:Panel>

            <!-- Hidden Delete Trigger + PayslipId Holder (No delete link) -->
            <asp:HiddenField ID="hfDeletePayslipId" runat="server" />
            <asp:Button ID="btnDeletePayslip" runat="server"
                Style="display:none;"
                OnClick="btnDeletePayslip_Click" />

            <!-- Payslip List Card -->
            <div class="card">
                <div class="card-header d-flex justify-content-between align-items-center flex-wrap gap-2">
                    <h5 class="mb-0">Payslip List</h5>

                    <div class="d-flex justify-content-end align-items-center flex-wrap gap-2">
                        <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-select th-filter-select">
                            <asp:ListItem Text="Select Month" Value="" />
                            <asp:ListItem Text="January" Value="January" />
                            <asp:ListItem Text="February" Value="February" />
                            <asp:ListItem Text="March" Value="March" />
                            <asp:ListItem Text="April" Value="April" />
                            <asp:ListItem Text="May" Value="May" />
                            <asp:ListItem Text="June" Value="June" />
                            <asp:ListItem Text="July" Value="July" />
                            <asp:ListItem Text="August" Value="August" />
                            <asp:ListItem Text="September" Value="September" />
                            <asp:ListItem Text="October" Value="October" />
                            <asp:ListItem Text="November" Value="November" />
                            <asp:ListItem Text="December" Value="December" />
                        </asp:DropDownList>

                        <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-select th-filter-select">
                            <asp:ListItem Text="Select Year" Value="" />
                            <asp:ListItem Text="2024" Value="2024" />
                            <asp:ListItem Text="2025" Value="2025" />
                            <asp:ListItem Text="2026" Value="2026" />
                            <asp:ListItem Text="2027" Value="2027" />
                        </asp:DropDownList>

                        <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-select th-filter-select">
                        </asp:DropDownList>

                        <asp:DropDownList ID="ddlDesignation" runat="server" CssClass="form-select th-filter-select">
                        </asp:DropDownList>

                        <button type="button" id="btnApplyFilters" class="btn th-btn-orange">Apply Filters</button>
                    </div>
                </div>

                <div class="card-body p-3">
                    <div class="table-responsive">
                        <table class="table" id="transactionHistoryDt" style="width:100%">
                            <thead class="thead-light">
                                <tr>
                                    <th>Emp ID</th>
                                    <th>Employee</th>
                                    <th>Email</th>
                                    <th>Phone</th>
                                    <th>Department</th>
                                    <th>Generated On</th>
                                    <th>Month / Year</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTransactionHistory" runat="server">
                                    <ItemTemplate>
                                        <tr data-month='<%# Eval("Month") %>'
                                            data-year='<%# Eval("Year") %>'
                                            data-dept='<%# Eval("DepartmentName") %>'
                                            data-desig='<%# Eval("DesignationName") %>'>
                                            <td><%# Eval("UserId") %></td>
                                            <td>
                                                <div class="th-emp-cell">
                                                    <img src='<%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("ProfilePicture"))) || Convert.ToString(Eval("ProfilePicture")).Contains("avatar-01.jpg")
                                                        ? ResolveUrl("~/assets/varun/img/profiles/avatar-01.jpg")
                                                        : ResolveUrl("~/Content/uploads/" + System.IO.Path.GetFileName(Convert.ToString(Eval("ProfilePicture")))) %>'
                                                         onerror="this.onerror=null;this.src='<%= ResolveUrl("~/assets/varun/img/profiles/avatar-01.jpg") %>';"
                                                         alt="Profile"
                                                         class="th-avatar" />
                                                    <div>
                                                        <span class="th-emp-name"><%# Eval("EmployeeName") %></span>
                                                        <span class="th-emp-role"><%# Eval("DesignationName") %></span>
                                                    </div>
                                                </div>
                                            </td>
                                            <td><%# Eval("Email") %></td>
                                            <td><%# Eval("PhoneNumber") %></td>
                                            <td><%# Eval("DepartmentName") %></td>
                                            <td><%# Convert.ToDateTime(Eval("GeneratedDate")).ToString("dd-MM-yyyy") %></td>
                                            <td><%# Eval("MonthYearDisplay") %></td>
                                            <td>
                                                <div class="th-action-group">
                                                    <button type="button"
                                                        class="th-icon-btn"
                                                        title="View Payslip"
                                                        data-emp='<%# Eval("EmployeeName") %>'
                                                        data-desig='<%# Eval("DesignationName") %>'
                                                        data-dept='<%# Eval("DepartmentName") %>'
                                                        data-monthyear='<%# Eval("MonthYearDisplay") %>'
                                                        data-total='<%# Eval("TotalSalary", "{0:0.00}") %>'
                                                        data-net='<%# Eval("NetSalary", "{0:0.00}") %>'
                                                        onclick="openViewPayslipModal(this);">
                                                        <i class="ti ti-eye"></i>
                                                    </button>

                                                    <button type="button"
                                                        class="th-icon-btn"
                                                        title="Download Payslip"
                                                        data-emp='<%# Eval("EmployeeName") %>'
                                                        data-monthyear='<%# Eval("MonthYearDisplay") %>'
                                                        data-total='<%# Eval("TotalSalary", "{0:0.00}") %>'
                                                        data-net='<%# Eval("NetSalary", "{0:0.00}") %>'
                                                        onclick="downloadPayslipSummary(this);">
                                                        <i class="ti ti-download"></i>
                                                    </button>

                                                    <button type="button"
                                                        class="th-icon-btn th-del"
                                                        title="Delete Payslip"
                                                        data-payslipid='<%# Eval("PayslipId") %>'
                                                        onclick="triggerPayslipDelete(this);">
                                                        <i class="ti ti-trash"></i>
                                                    </button>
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

        </div>
    </div>

    <!-- View Payslip Modal -->
    <div class="modal fade" id="viewPayslipModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Payslip Details</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <p class="mb-2"><strong>Employee:</strong> <span id="vpEmpName"></span></p>
                    <p class="mb-2"><strong>Designation:</strong> <span id="vpDesigName"></span></p>
                    <p class="mb-2"><strong>Department:</strong> <span id="vpDeptName"></span></p>
                    <p class="mb-2"><strong>Month / Year:</strong> <span id="vpMonthYear"></span></p>
                    <p class="mb-2"><strong>Total Salary:</strong> $<span id="vpTotalSal"></span></p>
                    <p class="mb-0"><strong>Net Salary:</strong> $<span id="vpNetSal"></span></p>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        // @ts-nocheck
        function openViewPayslipModal(btn) {
            document.getElementById('vpEmpName').innerText = btn.getAttribute('data-emp') || '';
            document.getElementById('vpDesigName').innerText = btn.getAttribute('data-desig') || '';
            document.getElementById('vpDeptName').innerText = btn.getAttribute('data-dept') || '';
            document.getElementById('vpMonthYear').innerText = btn.getAttribute('data-monthyear') || '';
            document.getElementById('vpTotalSal').innerText = btn.getAttribute('data-total') || '0.00';
            document.getElementById('vpNetSal').innerText = btn.getAttribute('data-net') || '0.00';

            var el = document.getElementById('viewPayslipModal');
            if (window.bootstrap && window.bootstrap.Modal) {
                window.bootstrap.Modal.getOrCreateInstance(el).show();
            } else if (window.jQuery) {
                window.jQuery('#viewPayslipModal').modal('show');
            }
        }

        function downloadPayslipSummary(btn) {
            var emp = btn.getAttribute('data-emp') || 'Employee';
            var my = btn.getAttribute('data-monthyear') || '';
            var total = btn.getAttribute('data-total') || '0.00';
            var net = btn.getAttribute('data-net') || '0.00';

            var content =
                "Employee: " + emp + "\n" +
                "Month / Year: " + my + "\n" +
                "Total Salary: $" + total + "\n" +
                "Net Salary: $" + net + "\n";

            var blob = new Blob([content], { type: "text/plain;charset=utf-8;" });
            var url = URL.createObjectURL(blob);
            var a = document.createElement("a");
            a.href = url;
            a.download = "Payslip_" + emp.replace(/\s+/g, "_") + ".txt";
            document.body.appendChild(a);
            a.click();
            document.body.removeChild(a);
            URL.revokeObjectURL(url);
        }

        function triggerPayslipDelete(btn) {
            var id = btn.getAttribute('data-payslipid');
            if (!id) {
                return;
            }
            if (!confirm('Are you sure you want to delete this payslip record?')) {
                return;
            }
            document.getElementById('<%= hfDeletePayslipId.ClientID %>').value = id;
            document.getElementById('<%= btnDeletePayslip.ClientID %>').click();
        }

        window.addEventListener("load", function () {
            function initThDt() {
                var $ = window.jQuery;
                if (!$ || !$.fn || !$.fn.DataTable) {
                    return;
                }

                // Destroy Select2 if theme initialized it on filter dropdowns
                $(".th-filter-select").each(function () {
                    if ($(this).hasClass("select2-hidden-accessible")) {
                        $(this).select2("destroy");
                    }
                });

                if ($.fn.DataTable.isDataTable("#transactionHistoryDt")) {
                    $("#transactionHistoryDt").DataTable().destroy();
                }

                var selMonth = "";
                var selYear = "";
                var selDept = "";
                var selDesig = "";

                $.fn.dataTable.ext.search.push(function (settings, data, dataIndex) {
                    if (settings.nTable.id !== "transactionHistoryDt") {
                        return true;
                    }

                    var tr = settings.aoData[dataIndex].nTr;
                    if (!tr) {
                        return true;
                    }

                    var rMonth = (tr.getAttribute("data-month") || "").trim().toLowerCase();
                    var rYear = (tr.getAttribute("data-year") || "").trim();
                    var rDept = (tr.getAttribute("data-dept") || "").trim().toLowerCase();
                    var rDesig = (tr.getAttribute("data-desig") || "").trim().toLowerCase();

                    if (selMonth && rMonth !== selMonth.toLowerCase()) {
                        return false;
                    }
                    if (selYear && rYear !== selYear) {
                        return false;
                    }
                    if (selDept && rDept !== selDept.toLowerCase()) {
                        return false;
                    }
                    if (selDesig && rDesig !== selDesig.toLowerCase()) {
                        return false;
                    }

                    return true;
                });

                var table = $("#transactionHistoryDt").DataTable({
                    scrollX: true,
                    pageLength: 10,
                    order: [],
                    language: {
                        lengthMenu: "Show _MENU_ entries per page"
                    },
                    columnDefs: [
                        { orderable: false, targets: [7] }
                    ]
                });

                $("#btnApplyFilters").off("click").on("click", function () {
                    selMonth = $("#<%= ddlMonth.ClientID %>").val() || "";
                    selYear = $("#<%= ddlYear.ClientID %>").val() || "";
                    selDept = $("#<%= ddlDepartment.ClientID %>").val() || "";
                    selDesig = $("#<%= ddlDesignation.ClientID %>").val() || "";
                    table.draw();
                });
            }

            if (window.jQuery && window.jQuery.fn && window.jQuery.fn.DataTable) {
                initThDt();
            } else {
                var s = document.createElement("script");
                s.src = "https://cdn.datatables.net/1.13.5/js/jquery.dataTables.min.js";
                s.onload = initThDt;
                document.body.appendChild(s);
            }
        });
</script>
</asp:Content>