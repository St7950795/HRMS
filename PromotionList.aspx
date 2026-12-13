<%@ Page Title="Promotion" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="PromotionList.aspx.cs" Inherits="HRMS_Main.PromotionList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        
        .filter-btn {
            background-color: #fff;
            border: 1px solid #E5E7EB;
            color: #1F2937;
            padding: 8px 14px;
            border-radius: 6px;
        }

        .filter-btn:hover {
            background-color: #fff !important;
            color: var(--primary, #FF6F28) !important;
            border-color: #E5E7EB !important;
        }

        .filter-btn.show,
        .filter-btn:active {
            background-color: var(--primary, #FF6F28) !important;
            border-color: var(--primary, #FF6F28) !important;
            color: #fff !important;
        }

       
        .filter-menu {
            min-width: 190px;
            padding: 12px;
            border: 1px solid #E5E7EB;
            border-radius: 8px;
            box-shadow: 0 4px 16px rgba(0, 0, 0, 0.08);
        }

        .filter-menu .dropdown-item {
            padding: 10px 14px;
            border-radius: 6px;
            color: #1F2937;
            font-weight: 500;
            background-color: transparent;
        }

        .filter-menu .dropdown-item:focus,
        .filter-menu .dropdown-item:active {
            background-color: transparent;
            color: #1F2937;
        }

        .filter-menu .dropdown-item:hover {
            background-color: #FFEFE8;
            color: var(--primary, #FF6F28);
        }

        
        .dt-top,
        .dt-bottom {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            padding: 16px 24px;
        }

        .dataTables_wrapper .dataTables_length,
        .dataTables_wrapper .dataTables_filter,
        .dataTables_wrapper .dataTables_info,
        .dataTables_wrapper .dataTables_paginate {
            float: none !important;
            margin: 0 !important;
            padding: 0 !important;
        }

        .dataTables_length label,
        .dataTables_filter label {
            display: flex;
            align-items: center;
            margin: 0;
        }

        .dataTables_length select {
            border: 1px solid #E5E7EB;
            border-radius: 6px;
            padding: 6px 10px;
            margin: 0 8px;
        }

        .dataTables_filter input {
            border: 1px solid #E5E7EB;
            border-radius: 6px;
            padding: 8px 14px;
            width: 240px;
            margin-left: 0 !important;
        }

        /* ---------- Table ---------- */
        #tblPromotion {
            width: 100% !important;
            margin: 0 !important;
        }

       
        #tblPromotion th,
        #tblPromotion td {
            border-left: 0 !important;
            border-right: 1px solid #E1E4E8 !important;
        }

       
        #tblPromotion th:last-child,
        #tblPromotion td:last-child {
            border-right: 0 !important;
        }

        
        #tblPromotion thead th {
            border-bottom: 2px solid #1F2937 !important;
            cursor: pointer;
        }

        
        #tblPromotion tbody tr:last-child td {
            border-bottom: 2px solid #9CA3AF !important;
        }

       
        #tblPromotion thead th.sorting::after,
        #tblPromotion thead th.sorting_asc::after,
        #tblPromotion thead th.sorting_desc::after {
            float: right;
            font-size: 14px;
            color: #9CA3AF;
        }

        #tblPromotion thead th.sorting::after {
            content: "\21C5";
        }

        #tblPromotion thead th.sorting_asc::after {
            content: "\2191";
            color: var(--primary, #FF6F28);
        }

        #tblPromotion thead th.sorting_desc::after {
            content: "\2193";
            color: var(--primary, #FF6F28);
        }

        
        .dataTables_wrapper .dataTables_paginate {
            display: flex !important;
            align-items: center;
        }
        
.dataTables_wrapper .dataTables_paginate .paginate_button.previous,
.dataTables_wrapper .dataTables_paginate .paginate_button.next {
    width: auto !important;
    min-width: auto !important;
    padding: 0 12px !important;
    border-radius: 6px !important;
    white-space: nowrap;
}

        .dataTables_wrapper .dataTables_paginate span {
            display: flex;
            align-items: center;
        }

        .dataTables_wrapper .dataTables_paginate .paginate_button {
            display: inline-flex !important;
            align-items: center;
            justify-content: center;
            width: 32px;
            height: 32px;
            min-width: 32px;
            margin: 0 3px !important;
            padding: 0 !important;
            border: 0 !important;
            border-radius: 50% !important;
            background: transparent !important;
            box-shadow: none !important;
            color: #6B7280 !important;
            line-height: 1 !important;
            cursor: pointer;
        }

        .dataTables_wrapper .dataTables_paginate .paginate_button:hover {
            background: #FFEFE8 !important;
            color: var(--primary, #FF6F28) !important;
        }

        .dataTables_wrapper .dataTables_paginate .paginate_button.current,
        .dataTables_wrapper .dataTables_paginate .paginate_button.current:hover {
            background: var(--primary, #FF6F28) !important;
            color: #fff !important;
        }

        .dataTables_wrapper .dataTables_paginate .paginate_button.disabled,
        .dataTables_wrapper .dataTables_paginate .paginate_button.disabled:hover {
            background: transparent !important;
            color: #9CA3AF !important;
            cursor: default;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <asp:PlaceHolder ID="FmStatus" runat="server" />

    
    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
        <div class="my-auto mb-2">
            <h2 class="mb-1">Promotion</h2>
        </div>
        <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
            <a href="javascript:void(0);" onclick="openAddModal();" class="btn btn-primary d-flex align-items-center">
                <i class="ti ti-circle-plus me-2"></i>Add Promotion
            </a>
        </div>
    </div>

    <div class="card">
        <div class="card-header d-flex align-items-center justify-content-between flex-wrap">
            <h5>Promotion List</h5>

            <div class="d-flex align-items-center">

                
                <div class="dropdown me-2">
                    <a href="javascript:void(0);" class="btn filter-btn dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">
                        <span id="sortText">Sort By: Ascending</span>
                    </a>
                    <ul class="dropdown-menu dropdown-menu-end filter-menu">
                        <li><a href="javascript:void(0);" class="dropdown-item sort-item" data-value="asc">Ascending</a></li>
                        <li><a href="javascript:void(0);" class="dropdown-item sort-item" data-value="desc">Descending</a></li>
                    </ul>
                </div>

               
                <div class="dropdown">
                    <a href="javascript:void(0);" class="btn filter-btn dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">
                        <span id="filterText">Filter By Date : All Records</span>
                    </a>
                    <ul class="dropdown-menu dropdown-menu-end filter-menu">
                        <li><a href="javascript:void(0);" class="dropdown-item filter-item" data-value="today">Today</a></li>
                        <li><a href="javascript:void(0);" class="dropdown-item filter-item" data-value="tomorrow">Tomorrow</a></li>
                        <li><a href="javascript:void(0);" class="dropdown-item filter-item" data-value="week">Last 7 Days</a></li>
                        <li><a href="javascript:void(0);" class="dropdown-item filter-item" data-value="month">Last Month</a></li>
                        <li><a href="javascript:void(0);" class="dropdown-item filter-item" data-value="all">All Records</a></li>
                    </ul>
                </div>

            </div>
        </div>

        <div class="card-body p-0">
            <table id="tblPromotion" class="table">
                <thead class="thead-light">
                    <tr>
                        <th>Employee Name</th>
                        <th>Designation From</th>
                        <th>Designation To</th>
                        <th>Promotion Date</th>
                        <th>Action</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptPromotions" runat="server" OnItemCommand="rptPromotions_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <div class="d-flex align-items-center">
                                        <span class="avatar avatar-md me-2">
                                            <img src='<%#: GetImage(Eval("UserId")) %>' class="img-fluid rounded-circle" alt="img" />
                                        </span>
                                        <%#: Eval("EmployeeName") %>
                                    </div>
                                </td>
                                <td><%#: Eval("DesignationFrom") %></td>
                                <td><%#: Eval("DesignationTo") %></td>
                                <td><%#: Eval("PromotionDate", "{0:yyyy-MM-dd}") %></td>
                                <td>
                                    <asp:LinkButton ID="btnEdit" runat="server" CssClass="me-2"
                                        CommandName="Edit"
                                        CommandArgument='<%#: Eval("PromotionId") %>'>
                                        <i class="ti ti-edit"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnDelete" runat="server"
                                        CommandName="Delete"
                                        CommandArgument='<%#: Eval("PromotionId") %>'
                                        OnClientClick="return confirm('Are you sure you want to delete this promotion?');">
                                        <i class="ti ti-trash"></i>
                                    </asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>

    
    <div class="modal fade" id="promotionModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="modalTitle">Add Promotion</h4>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>

                <div class="modal-body">

                    <asp:HiddenField ID="hfPromotionId" runat="server" />

                    <div class="mb-3">
                        <label class="form-label">Employee</label>
                        <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="form-select" required="required" AppendDataBoundItems="true">
                            <asp:ListItem Text="Select Employee" Value="" />
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Designation From</label>
                        <asp:DropDownList ID="ddlDesignationFrom" runat="server" CssClass="form-select" required="required" AppendDataBoundItems="true">
                            <asp:ListItem Text="Select Designation" Value="" />
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Designation To</label>
                        <asp:DropDownList ID="ddlDesignationTo" runat="server" CssClass="form-select" required="required" AppendDataBoundItems="true">
                            <asp:ListItem Text="Select Designation" Value="" />
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Promotion Date</label>
                        <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date" required="required"></asp:TextBox>
                    </div>

                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />

                </div>
            </div>
        </div>
    </div>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
    <script src="https://cdn.datatables.net/1.13.8/js/jquery.dataTables.min.js"></script>

    <script>
        
        function openAddModal() {
            document.getElementById('<%= hfPromotionId.ClientID %>').value = '';
            document.getElementById('<%= ddlEmployee.ClientID %>').selectedIndex = 0;
            document.getElementById('<%= ddlDesignationFrom.ClientID %>').selectedIndex = 0;
            document.getElementById('<%= ddlDesignationTo.ClientID %>').selectedIndex = 0;
            document.getElementById('<%= txtDate.ClientID %>').value = '';
            document.getElementById('modalTitle').innerText = 'Add Promotion';
            document.getElementById('<%= btnSubmit.ClientID %>').value = 'Submit';


    bootstrap.Modal.getOrCreateInstance(document.getElementById('promotionModal')).show();
}


$(window).on('load', function () {

    
    if ($.fn.DataTable.isDataTable('#tblPromotion')) {
        $('#tblPromotion').DataTable().destroy();
    }

    
    var table = $('#tblPromotion').DataTable({
        dom: '<"dt-top"lf>t<"dt-bottom"ip>',
        language: {
            lengthMenu: 'Show_MENU_entries',
            search: '',
            searchPlaceholder: 'Search',
            info: 'Showing _START_ - _END_ of _TOTAL_ entries',
            infoFiltered: '',
            paginate: {
                previous: 'Previous ',
                next: ' Next'
            }
        }
    });

    
    $('.dataTables_filter input').on('keydown', function (e) {
        if (e.key == 'Enter') {
            e.preventDefault();
        }
    });

    var selectedFilter = 'all';   

    $('.sort-item').on('click', function () {
        var value = $(this).data('value');
        $('#sortText').text('Sort By: ' + $(this).text());

        
        table.order([3, value]).draw();
    });

    
    $('.filter-item').on('click', function () {
        selectedFilter = $(this).data('value');
        $('#filterText').text('Filter By Date : ' + $(this).text());
        table.draw();
    });

    
    $.fn.dataTable.ext.search.push(function (settings, data) {
        if (selectedFilter == 'all') {
            return true;
        }

        
        var parts = data[3].split('-');
        var rowDate = new Date(parts[0], parts[1] - 1, parts[2]);

        var today = new Date();
        today.setHours(0, 0, 0, 0);

        
        var days = Math.round((today - rowDate) / (1000 * 60 * 60 * 24));

        if (selectedFilter == 'today') {
            return days == 0;
        }
        if (selectedFilter == 'tomorrow') {
            return days == -1;
        }
        if (selectedFilter == 'week') {
            return days >= 0 && days <= 6;
        }
        if (selectedFilter == 'month') {
            var lastMonth = new Date(today.getFullYear(), today.getMonth() - 1, 1);
            return rowDate.getMonth() == lastMonth.getMonth() && rowDate.getFullYear() == lastMonth.getFullYear();
        }
        return true;
    });
});
    </script>
</asp:Content>