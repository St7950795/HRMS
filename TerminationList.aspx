<%@ Page Title="Termination" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="TerminationList.aspx.cs" Inherits="HRMS_Main.TerminationList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        
        .filter-btn {
            background-color: #fff;
            border: 1px solid #E5E7EB;
            color: #1F2937;
            padding: 8px 14px;
            border-radius: 6px;
        }

        
        .filter-btn-light {
            color: #6B7280;
        }

       
        .filter-prefix {
            display: none;
        }

        .filter-btn.show .filter-prefix {
            display: inline;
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

        
        .dt-top {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            padding: 24px 0 16px 0;
        }

        .dt-bottom {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            padding: 16px 0;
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

        
        #tblTermination {
            width: 100% !important;
            margin: 0 !important;
            background-color: #fff;
        }

        
        #tblTermination th,
        #tblTermination td {
            border-left: 0 !important;
            border-right: 1px solid #E1E4E8 !important;
        }

       
        #tblTermination th:last-child,
        #tblTermination td:last-child {
            border-right: 0 !important;
        }

      
        #tblTermination thead th {
            border-bottom: 2px solid #1F2937 !important;
            cursor: pointer;
        }

       
        #tblTermination tbody tr:last-child td {
            border-bottom: 2px solid #9CA3AF !important;
        }

       
        #tblTermination thead th.sorting::after,
        #tblTermination thead th.sorting_asc::after,
        #tblTermination thead th.sorting_desc::after {
            float: right;
            font-size: 14px;
            color: #9CA3AF;
        }

        #tblTermination thead th.sorting::after {
            content: "\21C5";
        }

        #tblTermination thead th.sorting_asc::after {
            content: "\2191";
            color: var(--primary, #FF6F28);
        }

        #tblTermination thead th.sorting_desc::after {
            content: "\2193";
            color: var(--primary, #FF6F28);
        }

        
        #tblTermination_wrapper .dataTables_paginate {
            display: flex !important;
            align-items: center;
        }

        #tblTermination_wrapper .dataTables_paginate span {
            display: flex;
            align-items: center;
        }

        
        #tblTermination_wrapper .dataTables_paginate .paginate_button {
            display: inline-flex !important;
            align-items: center;
            justify-content: center;
            width: 32px;
            height: 32px;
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

       
        #tblTermination_wrapper .dataTables_paginate .paginate_button.previous,
        #tblTermination_wrapper .dataTables_paginate .paginate_button.next {
            width: auto;
            padding: 0 12px !important;
            border-radius: 6px !important;
        }

        
        #tblTermination_wrapper .dataTables_paginate .paginate_button:hover {
            background: #FFEFE8 !important;
            color: var(--primary, #FF6F28) !important;
            border: 0 !important;
        }

       
        #tblTermination_wrapper .dataTables_paginate .paginate_button.current,
        #tblTermination_wrapper .dataTables_paginate .paginate_button.current:hover,
        #tblTermination_wrapper .dataTables_paginate .paginate_button.current:focus {
            background: var(--primary, #FF6F28) !important;
            color: #fff !important;
            border: 0 !important;
        }

        
        #tblTermination_wrapper .dataTables_paginate .paginate_button.disabled,
        #tblTermination_wrapper .dataTables_paginate .paginate_button.disabled:hover {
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
            <h2 class="mb-1">Termination</h2>
            <nav>
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">
                        <a href="admin.aspx"><i class="ti ti-smart-home"></i></a>
                    </li>
                    <li class="breadcrumb-item">Performance</li>
                    <li class="breadcrumb-item active" aria-current="page">Termination</li>
                </ol>
            </nav>
        </div>
        <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
            <div class="mb-2">
                <a href="javascript:void(0);" onclick="openAddModal();" class="btn btn-primary d-flex align-items-center">
                    <i class="ti ti-circle-plus me-2"></i>Add Termination
                </a>
            </div>
            <div class="head-icons ms-2">
                <a href="javascript:void(0);" id="collapse-header">
                    <i class="ti ti-chevrons-up"></i>
                </a>
            </div>
        </div>
    </div>

    
    <div class="card">
        <div class="card-header d-flex align-items-center justify-content-between flex-wrap">
            <h5>Termination List</h5>

            <div class="d-flex align-items-center">

               
                <div class="dropdown me-2">
                    <a href="javascript:void(0);" class="btn filter-btn dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">
                        <span id="sortText">Sort By: Ascending/Descending</span>
                    </a>
                    <ul class="dropdown-menu dropdown-menu-end filter-menu">
                        <li><a href="javascript:void(0);" class="dropdown-item sort-item" data-value="asc">Ascending</a></li>
                        <li><a href="javascript:void(0);" class="dropdown-item sort-item" data-value="desc">Descending</a></li>
                    </ul>
                </div>

                
                <div class="dropdown">
                    <a href="javascript:void(0);" class="btn filter-btn filter-btn-light dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">
                        <span class="filter-prefix">Filter By Date : </span><span id="filterText">All Records</span>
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
    </div>

    
    <table id="tblTermination" class="table">
        <thead class="thead-light">
            <tr>
                <th>Employee Name</th>
                <th>Termination Type</th>
                <th>Notice Date</th>
                <th>Resign Date</th>
                <th>Reason</th>
                <th>Action</th>
            </tr>
        </thead>
        <tbody>
            <asp:Repeater ID="rptTerminations" runat="server" OnItemCommand="rptTerminations_ItemCommand">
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
                        <td><%#: Eval("TerminationType") %></td>
                        <td><%#: Eval("NoticeDate", "{0:yyyy-MM-dd}") %></td>
                        <td><%#: Eval("ResignDate", "{0:yyyy-MM-dd}") %></td>
                        <td><%#: Eval("Reason") %></td>
                        <td>
                            <asp:LinkButton ID="btnEdit" runat="server" CssClass="me-1"
                                CommandName="Edit"
                                CommandArgument='<%#: Eval("TerminationId") %>'>
                                <i class="ti ti-edit"></i>
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnDelete" runat="server"
                                CommandName="Delete"
                                CommandArgument='<%#: Eval("TerminationId") %>'
                                OnClientClick="return confirm('Are you sure you want to delete this termination?');">
                                <i class="ti ti-trash"></i>
                            </asp:LinkButton>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </tbody>
    </table>

    
    <div class="modal fade" id="terminationModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="modalTitle">Add Termination</h4>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>

                <div class="modal-body">

                    <asp:HiddenField ID="hfTerminationId" runat="server" />

                    <div class="mb-3">
                        <label class="form-label">Employee</label>
                        <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="form-select" required="required" AppendDataBoundItems="true">
                            <asp:ListItem Text="Select Employee" Value="" />
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Termination Type</label>
                        <asp:DropDownList ID="ddlType" runat="server" CssClass="form-select" required="required">
                            <asp:ListItem Text="Select Termination Type" Value="" />
                            <asp:ListItem Text="Lack of Skills" Value="Lack of Skills" />
                            <asp:ListItem Text="Retirement" Value="Retirement" />
                            <asp:ListItem Text="Insubordination" Value="Insubordination" />
                            <asp:ListItem Text="Misconduct" Value="Misconduct" />
                            <asp:ListItem Text="Poor Performance" Value="Poor Performance" />
                            <asp:ListItem Text="Redundancy" Value="Redundancy" />
                            <asp:ListItem Text="Absenteeism" Value="Absenteeism" />
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Notice Date</label>
                        <asp:TextBox ID="txtNoticeDate" runat="server" CssClass="form-control" TextMode="Date" required="required"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Resign Date</label>
                        <asp:TextBox ID="txtResignDate" runat="server" CssClass="form-control" TextMode="Date" required="required"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Reason</label>
                        <asp:TextBox ID="txtReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="500" required="required"></asp:TextBox>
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

        function setMinTerminationDate() {
            var noticeDate = document.getElementById('<%= txtNoticeDate.ClientID %>').value;
            var terminationDate = document.getElementById('<%= txtResignDate.ClientID %>');

            terminationDate.min = noticeDate;

            if (noticeDate != "" && terminationDate.value != "" &&
                terminationDate.value < noticeDate) {
                terminationDate.value = "";
            }
        }

       
        function openAddModal() {
            document.getElementById('<%= hfTerminationId.ClientID %>').value = '';
            document.getElementById('<%= ddlEmployee.ClientID %>').selectedIndex = 0;
            document.getElementById('<%= ddlType.ClientID %>').selectedIndex = 0;
            document.getElementById('<%= txtNoticeDate.ClientID %>').value = '';
            document.getElementById('<%= txtResignDate.ClientID %>').value = '';
            document.getElementById('<%= txtReason.ClientID %>').value = '';
            setMinTerminationDate();
            document.getElementById('modalTitle').innerText = 'Add Termination';
            document.getElementById('<%= btnSubmit.ClientID %>').value = 'Submit';

            bootstrap.Modal.getOrCreateInstance(document.getElementById('terminationModal')).show();
}


$(window).on('load', function () {

    document.getElementById('<%= txtNoticeDate.ClientID %>')
        .addEventListener('change', setMinTerminationDate);

    setMinTerminationDate();

    
    if ($.fn.DataTable.isDataTable('#tblTermination')) {
        $('#tblTermination').DataTable().destroy();
    }

  
    var table = $('#tblTermination').DataTable({
        dom: '<"dt-top"lf>t<"dt-bottom"ip>',
        language: {
            lengthMenu: 'Show _MENU_ entries',
            search: 'Search:',
            info: 'Showing _START_ to _END_ of _TOTAL_ entries',
            infoFiltered: '',
            paginate: {
                previous: 'Previous',
                next: 'Next'
            }
        }
    });

   
    $('.dataTables_filter input').on('keydown', function (e) {
        if (e.key == 'Enter') {
            e.preventDefault();
        }
    });

    
    $('.sort-item').on('click', function () {
        var value = $(this).data('value');
        $('#sortText').text('Sort By: ' + $(this).text());
        table.order([3, value]).draw();
    });

   
    var selectedFilter = 'all';   
    $('.filter-item').on('click', function () {
        selectedFilter = $(this).data('value');

        $('#filterText').text($(this).text());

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