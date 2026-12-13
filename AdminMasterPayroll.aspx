<%@ Page Title="Master Payroll" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminMasterPayroll.aspx.cs" Inherits="HRMS_Main.Controller.AdminMasterPayroll" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" />

    <style>
        .mp-switch-bar {
            display: inline-flex;
            gap: 10px;
            align-items: center;
            position: relative;
        }

        .mp-dd-wrap {
            position: relative;
            display: inline-block;
        }

        .mp-tab-btn {
            height: 38px;
            padding: 6px 14px;
            border-radius: 6px;
            font-size: 13px;
            font-weight: 500;
            display: inline-flex;
            align-items: center;
            gap: 6px;
            background-color: #ffffff;
            color: #1f2937;
            border: 1px solid #d1d5db;
            cursor: pointer;
        }

        .mp-tab-btn.mp-active {
            background-color: #215a62 !important;
            color: #ffffff !important;
            border-color: #215a62 !important;
        }

        .mp-dd-list {
            display: none;
            position: absolute;
            top: calc(100% + 4px);
            left: 0;
            min-width: 170px;
            background-color: #ffffff;
            border: 1px solid #e5e7eb;
            border-radius: 6px;
            padding: 6px;
            box-shadow: 0 8px 20px rgba(0, 0, 0, 0.12);
            z-index: 9999;
        }

        .mp-dd-list.mp-open {
            display: block !important;
        }

        .mp-dd-list .dropdown-item {
            display: block;
            width: 100%;
            padding: 7px 12px;
            font-size: 13px;
            color: #1f2937;
            text-align: left;
            background: transparent;
            border: 0;
            border-radius: 4px;
            text-decoration: none;
            cursor: pointer;
        }

        .mp-dd-list .dropdown-item:hover {
            background-color: #f3f4f6;
            color: #f26522;
        }

        .mp-btn-orange {
            background-color: #f26522 !important;
            border-color: #f26522 !important;
            color: #ffffff !important;
            font-weight: 500;
            height: 38px;
            padding: 6px 14px;
            border-radius: 6px;
        }

        .mp-btn-orange:hover {
            background-color: #d95314 !important;
            border-color: #d95314 !important;
            color: #ffffff !important;
        }

        .mp-action-btn {
            background: transparent;
            border: none;
            color: #4b5563;
            padding: 3px 5px;
            cursor: pointer;
        }

        .mp-action-btn:hover {
            color: #f26522;
        }

        #masterPayrollDt_wrapper .dataTables_length {
            float: left;
            margin-bottom: 12px;
        }

        #masterPayrollDt_wrapper .dataTables_filter {
            float: right;
            margin-bottom: 12px;
        }

        #masterPayrollDt_wrapper .dataTables_filter input {
            height: 34px;
            border: 1px solid #d1d5db;
            border-radius: 5px;
            padding: 4px 10px;
            margin-left: 6px;
        }

        #masterPayrollDt_wrapper .dataTables_length select {
            min-width: 66px;
            height: 32px;
            border: 1px solid #d1d5db;
            border-radius: 5px;
            padding: 3px 24px 3px 8px;
            margin: 0 6px;
        }
    </style>

    <div class="page-wrapper">
        <div class="content">

            <!-- Top Switch Dropdowns + Dynamic Right CTA Button -->
            <div class="d-flex flex-wrap gy-2 justify-content-between align-items-center my-3">
                <div class="mp-switch-bar">
                    <div class="mp-dd-wrap">
                        <button type="button" id="btnEarningGroup"
                            runat="server"
                            class="dropdown-toggle mp-tab-btn mp-active"
                            onclick="toggleMasterDd(event, 'menuEarningGroup');">
                            Earning
                        </button>
                        <div id="menuEarningGroup" class="mp-dd-list">
                            <asp:LinkButton ID="btnSwitchEarningType" runat="server"
                                CssClass="dropdown-item"
                                CommandName="EarningType"
                                OnCommand="SwitchMode_Command">Earning type</asp:LinkButton>
                            <asp:LinkButton ID="btnSwitchEarning" runat="server"
                                CssClass="dropdown-item"
                                CommandName="Earning"
                                OnCommand="SwitchMode_Command">Earning</asp:LinkButton>
                        </div>
                    </div>

                    <div class="mp-dd-wrap">
                        <button type="button" id="btnDeductionGroup"
                            runat="server"
                            class="dropdown-toggle mp-tab-btn"
                            onclick="toggleMasterDd(event, 'menuDeductionGroup');">
                            Deduction
                        </button>
                        <div id="menuDeductionGroup" class="mp-dd-list">
                            <asp:LinkButton ID="btnSwitchDeductionType" runat="server"
                                CssClass="dropdown-item"
                                CommandName="DeductionType"
                                OnCommand="SwitchMode_Command">Deduction type</asp:LinkButton>
                            <asp:LinkButton ID="btnSwitchDeduction" runat="server"
                                CssClass="dropdown-item"
                                CommandName="Deduction"
                                OnCommand="SwitchMode_Command">Deduction</asp:LinkButton>
                        </div>
                    </div>
                </div>

                <div class="mb-2">
                    <button type="button" class="btn mp-btn-orange d-flex align-items-center" onclick="openAddModalByMode();">
                        <i class="ti ti-circle-plus me-2"></i>
                        <asp:Label ID="lblTopAddText" runat="server" Text="Add Earning Type"></asp:Label>
                    </button>
                </div>
            </div>

            <!-- Message -->
            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-info mb-3">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </asp:Panel>

            <!-- Unified Table (Repeater inside DataTable) -->
            <div class="card">
                <div class="card-body p-3">
                    <div class="table-responsive">
                        <table class="table" id="masterPayrollDt">
                            <thead class="thead-light">
                                <asp:PlaceHolder ID="phTypeHeaders" runat="server">
                                    <tr>
                                        <th>Id</th>
                                        <th><asp:Label ID="lblTypeColHeader" runat="server" Text="Earning Type Name"></asp:Label></th>
                                        <th>Action</th>
                                    </tr>
                                </asp:PlaceHolder>
                                <asp:PlaceHolder ID="phRuleHeaders" runat="server" Visible="false">
                                    <tr>
                                        <th>Id</th>
                                        <th><asp:Label ID="lblRuleNameHeader" runat="server" Text="Earning"></asp:Label></th>
                                        <th><asp:Label ID="lblRulePctHeader" runat="server" Text="Earning Percentage"></asp:Label></th>
                                        <th>Department</th>
                                        <th>Designation</th>
                                        <th>Action</th>
                                    </tr>
                                </asp:PlaceHolder>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptMasterPayroll" runat="server" OnItemCommand="rptMasterPayroll_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("Id") %></td>
                                            <td><%# Eval("Name") %></td>
                                            <%# IsRuleMode() ? "<td>" + Eval("PercentageText") + "</td><td>" + Eval("DepartmentName") + "</td><td>" + Eval("DesignationName") + "</td>" : "" %>
                                            <td>
                                                <button type="button" class="mp-action-btn" title="Edit"
                                                    data-id='<%# Eval("Id") %>'
                                                    data-typeid='<%# Eval("TypeId") %>'
                                                    data-name='<%# Eval("Name") %>'
                                                    data-pct='<%# Eval("PercentageText") %>'
                                                    data-deptid='<%# Eval("DepartmentId") %>'
                                                    data-desigid='<%# Eval("DesignationId") %>'
                                                    onclick="openEditModalByMode(this);">
                                                    <i class="ti ti-edit fs-16"></i>
                                                </button>

                                                <asp:LinkButton ID="btnDelete" runat="server"
                                                    CssClass="mp-action-btn"
                                                    ToolTip="Delete"
                                                    CommandName="DeleteItem"
                                                    CommandArgument='<%# Eval("Id") %>'
                                                    OnClientClick="return confirm('Are you sure you want to delete this record?');">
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

    <!-- 1. Add Type Modal -->
    <div class="modal fade" id="addTypeModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title"><asp:Label ID="lblAddTypeModalTitle" runat="server" Text="Add Earning Type"></asp:Label></h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body pb-0">
                    <div class="mb-3">
                        <label class="form-label"><asp:Label ID="lblAddTypeFieldLabel" runat="server" Text="Earning Name"></asp:Label></label>
                        <asp:TextBox ID="txtAddTypeName" runat="server" CssClass="form-control" placeholder="Enter Name" />
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnSaveAddType" runat="server" Text="Add Earning Type" CssClass="btn mp-btn-orange" OnClick="btnSaveAddType_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- 2. Edit Type Modal -->
    <div class="modal fade" id="editTypeModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title"><asp:Label ID="lblEditTypeModalTitle" runat="server" Text="Edit Earning Type"></asp:Label></h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body pb-0">
                    <asp:HiddenField ID="hfEditTypeId" runat="server" />
                    <div class="mb-3">
                        <label class="form-label"><asp:Label ID="lblEditTypeFieldLabel" runat="server" Text="Earning Name"></asp:Label></label>
                        <asp:TextBox ID="txtEditTypeName" runat="server" CssClass="form-control" />
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnSaveEditType" runat="server" Text="Edit Earning Type" CssClass="btn mp-btn-orange" OnClick="btnSaveEditType_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- 3. Add Rule Modal -->
    <div class="modal fade" id="addRuleModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title"><asp:Label ID="lblAddRuleModalTitle" runat="server" Text="Add Earning"></asp:Label></h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body pb-0">
                    <div class="mb-3">
                        <label class="form-label"><asp:Label ID="lblAddRuleNameLabel" runat="server" Text="Earning Name"></asp:Label></label>
                        <asp:DropDownList ID="ddlAddRuleType" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>
                    <div class="mb-3">
                        <label class="form-label"><asp:Label ID="lblAddRulePctLabel" runat="server" Text="Earning Percentage"></asp:Label></label>
                        <asp:TextBox ID="txtAddRulePct" runat="server" CssClass="form-control" placeholder="Enter percentage" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label">Department</label>
                        <asp:DropDownList ID="ddlAddRuleDept" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>
                    <div class="mb-3">
                        <label class="form-label">Designation</label>
                        <asp:DropDownList ID="ddlAddRuleDesig" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnSaveAddRule" runat="server" Text="Add Earning Type" CssClass="btn mp-btn-orange" OnClick="btnSaveAddRule_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- 4. Edit Rule Modal -->
    <div class="modal fade" id="editRuleModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title"><asp:Label ID="lblEditRuleModalTitle" runat="server" Text="Edit Earning"></asp:Label></h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body pb-0">
                    <asp:HiddenField ID="hfEditRuleId" runat="server" />
                    <asp:HiddenField ID="hfEditRuleDesigId" runat="server" />
                    <div class="mb-3">
                        <label class="form-label"><asp:Label ID="lblEditRuleNameLabel" runat="server" Text="Earning Name"></asp:Label></label>
                        <asp:DropDownList ID="ddlEditRuleType" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>
                    <div class="mb-3">
                        <label class="form-label"><asp:Label ID="lblEditRulePctLabel" runat="server" Text="Earning Percentage"></asp:Label></label>
                        <asp:TextBox ID="txtEditRulePct" runat="server" CssClass="form-control" placeholder="Enter percentage" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label">Department</label>
                        <asp:DropDownList ID="ddlEditRuleDept" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>
                    <div class="mb-3">
                        <label class="form-label">Designation</label>
                        <asp:DropDownList ID="ddlEditRuleDesig" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnSaveEditRule" runat="server" Text="Edit Earning Type" CssClass="btn mp-btn-orange" OnClick="btnSaveEditRule_Click" />
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
// @ts-nocheck
var currentMasterMode = '<%= CurrentMode %>';

        function toggleMasterDd(e, menuId) {
            if (e) {
                e.preventDefault();
                e.stopPropagation();
            }
            var targetMenu = document.getElementById(menuId);
            var allMenus = document.querySelectorAll('.mp-dd-list');
            for (var i = 0; i < allMenus.length; i++) {
                if (allMenus[i].id !== menuId) {
                    allMenus[i].classList.remove('mp-open');
                }
            }
            if (targetMenu) {
                targetMenu.classList.toggle('mp-open');
            }
        }

        document.addEventListener('click', function (e) {
            if (!e.target.closest('.mp-dd-wrap')) {
                var allMenus = document.querySelectorAll('.mp-dd-list');
                for (var i = 0; i < allMenus.length; i++) {
                    allMenus[i].classList.remove('mp-open');
                }
            }
        });

        function showBsModal(id) {
            var el = document.getElementById(id);
            if (window.bootstrap && window.bootstrap.Modal) {
                window.bootstrap.Modal.getOrCreateInstance(el).show();
            } else if (window.jQuery) {
                window.jQuery("#" + id).modal("show");
            }
        }

        function openAddModalByMode() {
            if (currentMasterMode === 'Earning' || currentMasterMode === 'Deduction') {
                document.getElementById('<%= txtAddRulePct.ClientID %>').value = '';
                showBsModal('addRuleModal');
            } else {
                document.getElementById('<%= txtAddTypeName.ClientID %>').value = '';
                showBsModal('addTypeModal');
            }
        }

        function openEditModalByMode(btn) {
            if (currentMasterMode === 'Earning' || currentMasterMode === 'Deduction') {
                document.getElementById('<%= hfEditRuleId.ClientID %>').value = btn.getAttribute('data-id');
                document.getElementById('<%= ddlEditRuleType.ClientID %>').value = btn.getAttribute('data-typeid');
                document.getElementById('<%= txtEditRulePct.ClientID %>').value = btn.getAttribute('data-pct');
                document.getElementById('<%= ddlEditRuleDept.ClientID %>').value = btn.getAttribute('data-deptid');
                document.getElementById('<%= hfEditRuleDesigId.ClientID %>').value = btn.getAttribute('data-desigid');

                var desigDdl = document.getElementById('<%= ddlEditRuleDesig.ClientID %>');
                var targetDesig = btn.getAttribute('data-desigid');
                if (desigDdl && targetDesig) {
                    for (var i = 0; i < desigDdl.options.length; i++) {
                        if (desigDdl.options[i].value === targetDesig) {
                            desigDdl.selectedIndex = i;
                            break;
                        }
                    }
                }
                showBsModal('editRuleModal');
            } else {
                document.getElementById('<%= hfEditTypeId.ClientID %>').value = btn.getAttribute('data-id');
                document.getElementById('<%= txtEditTypeName.ClientID %>').value = btn.getAttribute('data-name');
                showBsModal('editTypeModal');
            }
        }

        window.addEventListener("load", function () {
            function initDt() {
                var $ = window.jQuery;
                if ($ && $.fn && $.fn.DataTable) {
                    if ($.fn.DataTable.isDataTable("#masterPayrollDt")) {
                        $("#masterPayrollDt").DataTable().destroy();
                    }
                    var actionColIndex = (currentMasterMode === 'Earning' || currentMasterMode === 'Deduction') ? 5 : 2;
                    $("#masterPayrollDt").DataTable({
                        pageLength: 10,
                        order: [[0, "desc"]],
                        columnDefs: [{ orderable: false, targets: [actionColIndex] }]
                    });
                }
            }
            if (window.jQuery && window.jQuery.fn && window.jQuery.fn.DataTable) {
                initDt();
            } else {
                var s = document.createElement("script");
                s.src = "https://cdn.datatables.net/1.13.5/js/jquery.dataTables.min.js";
                s.onload = initDt;
                document.body.appendChild(s);
            }
        });
    </script>
</asp:Content>