<%@ Page Title="Employee Salary List" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminEmployeeSalaryList.aspx.cs" Inherits="HRMS_Main.Controller.AdminEmployeeSalaryList" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" />

    <style>
        .esl-btn-orange {
            background-color: #f26522 !important;
            border-color: #f26522 !important;
            color: #ffffff !important;
            font-weight: 500;
            height: 38px;
            padding: 6px 14px;
            border-radius: 6px;
        }

        .esl-btn-orange:hover {
            background-color: #d95314 !important;
            border-color: #d95314 !important;
            color: #ffffff !important;
        }

        .esl-filter-control {
            height: 36px;
            font-size: 13px;
            border: 1px solid #d1d5db;
            border-radius: 6px;
            color: #374151;
            background-color: #ffffff;
        }

        .esl-range-input {
            width: 175px;
        }

        .esl-sort-select {
            width: 145px;
        }

        .esl-emp-wrap {
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .esl-avatar {
            width: 34px;
            height: 34px;
            border-radius: 50%;
            object-fit: cover;
            border: 1px solid #e5e7eb;
        }

        .esl-pdf-btn {
            background: transparent;
            border: 0;
            color: #111827;
            font-size: 13px;
            padding: 0;
            cursor: pointer;
            text-decoration: none;
        }

        .esl-pdf-btn:hover {
            color: #f26522;
            text-decoration: underline;
        }

        .esl-delete-btn {
            background: transparent;
            border: 0;
            color: #4b5563;
            padding: 4px 6px;
            cursor: pointer;
        }

        .esl-delete-btn:hover {
            color: #dc2626;
        }

        #employeeSalaryDt_wrapper .dataTables_length {
            float: left;
            margin-bottom: 12px;
        }

        #employeeSalaryDt_wrapper .dataTables_filter {
            float: right;
            margin-bottom: 12px;
        }

        #employeeSalaryDt_wrapper .dataTables_filter input {
            height: 34px;
            border: 1px solid #d1d5db;
            border-radius: 5px;
            padding: 4px 10px;
            margin-left: 6px;
        }

        #employeeSalaryDt_wrapper .dataTables_length select {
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

            <!-- Top Action Button -->
            <div class="d-flex flex-wrap gy-2 justify-content-between align-items-center my-3">
                <div></div>
                <div class="mb-2">
                    <asp:HiddenField ID="hfSelectedUserIds" runat="server" />
                    <asp:Button ID="btnGeneratePayslips" runat="server"
                        Text="Generate Payslips for Selected Employees"
                        CssClass="btn esl-btn-orange"
                        OnClientClick="return prepareSelectedEmployees();"
                        OnClick="btnGeneratePayslips_Click" />
                </div>
            </div>

            <!-- Alert Message -->
            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-info mb-3">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </asp:Panel>

            <!-- Hidden Delete Trigger + SalaryId Holder (No delete link) -->
            <asp:HiddenField ID="hfDeleteSalaryId" runat="server" />
            <asp:Button ID="btnDeleteSalary" runat="server"
                Style="display:none;"
                OnClick="btnDeleteSalary_Click" />

            <!-- Employee Salary List Card -->
            <div class="card">
                <div class="card-header d-flex justify-content-between align-items-center flex-wrap gap-2">
                    <h5 class="mb-0">Employee Salary List</h5>

                    <div class="d-flex justify-content-end align-items-center flex-wrap gap-2">
                        <input type="text"
                               id="txtDateRange"
                               placeholder="dd/mm/yyyy - dd/mm/yyyy"
                               class="form-control esl-filter-control esl-range-input" />

                        <select id="ddlSortBy" class="form-select esl-filter-control esl-sort-select">
                            <option value="Recently Added" selected="selected">Recently Added</option>
                            <option value="Ascending">Ascending</option>
                            <option value="Descending">Descending</option>
                            <option value="Last Month">Last Month</option>
                            <option value="Last 7 Days">Last 7 Days</option>
                        </select>

                        <button type="button" id="btnApplyFilter" class="btn esl-btn-orange">Filter</button>
                    </div>
                </div>

                <div class="card-body p-3">
                    <div class="table-responsive">
                        <table class="table" id="employeeSalaryDt" style="width:100%">
                            <thead class="thead-light">
                                <tr>
                                    <th style="width: 36px;">
                                        <input type="checkbox" id="selectAllEmployees" />
                                    </th>
                                    <th>Emp ID</th>
                                    <th>Name</th>
                                    <th>Email</th>
                                    <th>Phone</th>
                                    <th>Joining Date</th>
                                    <th>Salary</th>
                                    <th>Payslip PDF</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptEmployeeSalaries" runat="server" OnItemCommand="rptEmployeeSalaries_ItemCommand">
                                    <ItemTemplate>
                                        <tr data-initial-order='<%# Container.ItemIndex %>'>
                                            <td>
                                                <input type="checkbox"
                                                       class="employeeRowCheckbox"
                                                       value='<%# Eval("UserId") %>' />
                                            </td>
                                            <td><%# Eval("EmployeeCode") %></td>
                                            <td data-empname='<%# Eval("EmployeeName") %>'>
                                                <div class="esl-emp-wrap">
                                                    <img src='<%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("ProfilePicture"))) || Convert.ToString(Eval("ProfilePicture")).Contains("avatar-01.jpg")
                                                        ? ResolveUrl("~/assets/varun/img/profiles/avatar-01.jpg")
                                                        : ResolveUrl("~/Content/uploads/" + System.IO.Path.GetFileName(Convert.ToString(Eval("ProfilePicture")))) %>'
                                                         onerror="this.onerror=null;this.src='<%= ResolveUrl("~/assets/varun/img/profiles/avatar-01.jpg") %>';"
                                                         alt="Profile"
                                                         class="esl-avatar" />
                                                    <span class="fw-medium text-dark"><%# Eval("EmployeeName") %></span>
                                                </div>
                                            </td>
                                            <td><%# Eval("Email") %></td>
                                            <td><%# Eval("PhoneNumber") %></td>
                                            <td data-order='<%# Eval("DateOfJoining", "{0:yyyy-MM-dd}") %>'>
                                                <%# Eval("DateOfJoining") == null ? "01 Jan 0001" : Convert.ToDateTime(Eval("DateOfJoining")).ToString("dd MMM yyyy") %>
                                            </td>
                                            <td>$<%# Eval("TotalSalary", "{0:0.##}") %></td>
                                            <td>
                                                <asp:LinkButton ID="lnkGeneratePdf" runat="server"
                                                    CssClass="esl-pdf-btn"
                                                    CommandName="SinglePayslip"
                                                    CommandArgument='<%# Eval("UserId") %>'>
                                                    Payslip PDF
                                                </asp:LinkButton>
                                            </td>
                                            <td>
                                                <button type="button"
                                                    class="esl-delete-btn"
                                                    title="Delete Salary"
                                                    data-salaryid='<%# Eval("SalaryId") %>'
                                                    onclick="triggerSalaryDelete(this);">
                                                    <i class="ti ti-trash fs-16"></i>
                                                </button>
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
        function prepareSelectedEmployees() {
            var boxes = document.querySelectorAll('.employeeRowCheckbox:checked');
            if (!boxes || boxes.length === 0) {
                alert('Please select at least one employee.');
                return false;
            }

            var ids = [];
            for (var i = 0; i < boxes.length; i++) {
                ids.push(boxes[i].value);
            }

            document.getElementById('<%= hfSelectedUserIds.ClientID %>').value = ids.join(',');
            return true;
        }

        function triggerSalaryDelete(btn) {
            var salaryId = btn.getAttribute('data-salaryid');
            if (!salaryId) {
                return;
            }

            if (!confirm('Are you sure you want to delete this employee salary?')) {
                return;
            }

            document.getElementById('<%= hfDeleteSalaryId.ClientID %>').value = salaryId;
    document.getElementById('<%= btnDeleteSalary.ClientID %>').click();
}

function parseDdMmYyyy(str) {
    if (!str) {
        return null;
    }
    var parts = str.trim().split('/');
    if (parts.length !== 3) {
        return null;
    }
    var d = new Date(parseInt(parts[2], 10), parseInt(parts[1], 10) - 1, parseInt(parts[0], 10));
    d.setHours(0, 0, 0, 0);
    return isNaN(d.getTime()) ? null : d;
}

window.addEventListener("load", function () {
    function initSalaryListDt() {
        var $ = window.jQuery;
        if (!$ || !$.fn || !$.fn.DataTable) {
            return;
        }

        if ($.fn.DataTable.isDataTable("#employeeSalaryDt")) {
            $("#employeeSalaryDt").DataTable().destroy();
        }

        var activeQuickFilter = "Recently Added";
        var activeStartDate = null;
        var activeEndDate = null;

        $.fn.dataTable.ext.search.push(function (settings, data, dataIndex) {
            if (settings.nTable.id !== "employeeSalaryDt") {
                return true;
            }

            var tr = settings.aoData[dataIndex].nTr;
            var orderAttr = tr && tr.cells[5] ? tr.cells[5].getAttribute('data-order') : '';
            if (!orderAttr) {
                return true;
            }

            var p = orderAttr.split('-');
            if (p.length !== 3) {
                return true;
            }

            var rowDate = new Date(parseInt(p[0], 10), parseInt(p[1], 10) - 1, parseInt(p[2], 10));
            rowDate.setHours(0, 0, 0, 0);

            if (activeStartDate && rowDate < activeStartDate) {
                return false;
            }

            if (activeEndDate && rowDate > activeEndDate) {
                return false;
            }

            if (activeQuickFilter === "Last 7 Days") {
                var now7 = new Date();
                now7.setHours(0, 0, 0, 0);
                var d7 = new Date(now7);
                d7.setDate(now7.getDate() - 7);
                return rowDate >= d7 && rowDate <= now7;
            }

            if (activeQuickFilter === "Last Month") {
                var nowM = new Date();
                var startLastMonth = new Date(nowM.getFullYear(), nowM.getMonth() - 1, 1);
                var endLastMonth = new Date(nowM.getFullYear(), nowM.getMonth(), 0);
                return rowDate >= startLastMonth && rowDate <= endLastMonth;
            }

            return true;
        });

        var table = $("#employeeSalaryDt").DataTable({
                    scrollX: true,
            pageLength: 10,
            order: [],
            columnDefs: [
                { orderable: false, targets: [0, 7, 8] }
            ]
        });

        function sortRowsByMode(mode) {
            var tbody = $("#employeeSalaryDt tbody")[0];
            if (!tbody) {
                return;
            }

            var rows = Array.prototype.slice.call(tbody.querySelectorAll("tr"));

            rows.sort(function (trA, trB) {
                var nameA = ((trA.cells[2] && trA.cells[2].getAttribute("data-empname")) || "").trim().toLowerCase();
                var nameB = ((trB.cells[2] && trB.cells[2].getAttribute("data-empname")) || "").trim().toLowerCase();
                var idxA = parseInt(trA.getAttribute("data-initial-order") || "0", 10);
                var idxB = parseInt(trB.getAttribute("data-initial-order") || "0", 10);

                if (mode === "Ascending") {
                    return nameA.localeCompare(nameB);
                }
                if (mode === "Descending") {
                    return nameB.localeCompare(nameA);
                }
                return idxA - idxB;
            });

            for (var i = 0; i < rows.length; i++) {
                tbody.appendChild(rows[i]);
            }
        }

        $("#selectAllEmployees").off("change").on("change", function () {
            var checked = $(this).is(":checked");
            $("#employeeSalaryDt tbody .employeeRowCheckbox").prop("checked", checked);
        });

        $(document).off("change", ".employeeRowCheckbox").on("change", ".employeeRowCheckbox", function () {
            var total = $("#employeeSalaryDt tbody .employeeRowCheckbox").length;
            var checkedCount = $("#employeeSalaryDt tbody .employeeRowCheckbox:checked").length;
            $("#selectAllEmployees").prop("checked", total > 0 && total === checkedCount);
        });

        function applySortAndDateFilter() {
            var rangeText = $("#txtDateRange").val().trim();
            activeStartDate = null;
            activeEndDate = null;

            if (rangeText.indexOf('-') > -1) {
                var splitRange = rangeText.split('-');
                activeStartDate = parseDdMmYyyy(splitRange[0]);
                activeEndDate = parseDdMmYyyy(splitRange[1]);
            }

            var sortVal = $("#ddlSortBy").val();
            if (sortVal === "Last 7 Days" || sortVal === "Last Month") {
                activeQuickFilter = sortVal;
            } else {
                activeQuickFilter = "Recently Added";
            }

            table.draw();
            sortRowsByMode(sortVal);
        }

        $("#ddlSortBy").off("change").on("change", applySortAndDateFilter);
        $("#btnApplyFilter").off("click").on("click", applySortAndDateFilter);
    }

    if (window.jQuery && window.jQuery.fn && window.jQuery.fn.DataTable) {
        initSalaryListDt();
    } else {
        var s = document.createElement("script");
        s.src = "https://cdn.datatables.net/1.13.5/js/jquery.dataTables.min.js";
        s.onload = initSalaryListDt;
        document.body.appendChild(s);
    }
});
</script>
</asp:Content>