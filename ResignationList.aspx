<%@ Page Title="Resignation" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="ResignationList.aspx.cs" Inherits="HRMS_Main.ResignationList" %>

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

        
.dataTables_wrapper .dataTables_paginate .paginate_button.previous,
.dataTables_wrapper .dataTables_paginate .paginate_button.next {
    width: auto !important;
    min-width: 85px !important;
    padding: 6px 12px !important;
    white-space: nowrap !important;
    border-radius: 6px !important;
    text-align: center;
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

        
        #tblResignation {
            width: 100% !important;
            margin: 0 !important;
        }

       
        #tblResignation th,
        #tblResignation td {
            border-left: 0 !important;
            border-right: 1px solid #E1E4E8 !important;
        }

       
        #tblResignation th:last-child,
        #tblResignation td:last-child {
            border-right: 0 !important;
        }

        
        #tblResignation thead th {
            border-bottom: 2px solid #1F2937 !important;
            cursor: pointer;
        }

        
        #tblResignation tbody tr:last-child td {
            border-bottom: 2px solid #9CA3AF !important;
        }

       
        #tblResignation thead th.sorting::after,
        #tblResignation thead th.sorting_asc::after,
        #tblResignation thead th.sorting_desc::after {
            float: right;
            font-size: 14px;
            color: #9CA3AF;
        }

        #tblResignation thead th.sorting::after {
            content: "\21C5";
        }

        #tblResignation thead th.sorting_asc::after {
            content: "\2191";
            color: var(--primary, #FF6F28);
        }

        #tblResignation thead th.sorting_desc::after {
            content: "\2193";
            color: var(--primary, #FF6F28);
        }

        
        .dataTables_wrapper .dataTables_paginate {
            display: flex !important;
            align-items: center;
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
            <h2 class="mb-1">Resignation</h2>
            <nav>
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">
                        <a href="admin.aspx"><i class="ti ti-smart-home"></i></a>
                    </li>
                    <li class="breadcrumb-item">Performance</li>
                    <li class="breadcrumb-item active" aria-current="page">Resignation</li>
                </ol>
            </nav>
        </div>
        <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
            <div class="mb-2">
                <a href="AddResignation.aspx" class="btn btn-primary d-flex align-items-center">
                    <i class="ti ti-circle-plus me-2"></i>Add Resignation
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
            <h5>Resignation List</h5>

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
                    <a href="javascript:void(0);" class="btn filter-btn dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">
                        Filter By Date : <span id="filterText">Select Range</span>
                    </a>
                    <ul class="dropdown-menu dropdown-menu-end filter-menu">
                        <li><a href="javascript:void(0);" class="dropdown-item filter-item" data-value="today">Today</a></li>
                        <li><a href="javascript:void(0);" class="dropdown-item filter-item" data-value="week">Last Week</a></li>
                        <li><a href="javascript:void(0);" class="dropdown-item filter-item" data-value="month">Last Month</a></li>
                        <li><a href="javascript:void(0);" class="dropdown-item filter-item" data-value="year">Last Year</a></li>
                        <li><a href="javascript:void(0);" class="dropdown-item filter-item" data-value="all">All</a></li>
                    </ul>
                </div>

            </div>
        </div>

        <div class="card-body p-0">
            <table id="tblResignation" class="table">
                <thead class="thead-light">
                    <tr>
                        <th>Resigning Employee</th>
                        <th>Department</th>
                        <th>Reason</th>
                        <th>Notice Date</th>
                        <th>Resignation Date</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptResignations" runat="server" OnItemCommand="rptResignations_ItemCommand">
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
                                <td><%#: Eval("DepartmentName") %></td>
                                <td><%#: Eval("Reason") %></td>
                                <td><%#: Eval("NoticeDate", "{0:yyyy-MM-dd}") %></td>
                                <td><%#: Eval("ResignDate", "{0:yyyy-MM-dd}") %></td>
                                <td>
                                    <asp:LinkButton ID="btnEdit" runat="server" CssClass="me-2"
                                        CommandName="Edit"
                                        CommandArgument='<%#: Eval("ResignationId") %>'>
                                        <i class="ti ti-edit"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnDelete" runat="server"
                                        CommandName="Delete"
                                        CommandArgument='<%#: Eval("ResignationId") %>'
                                        OnClientClick="return confirm('Are you sure you want to delete this resignation?');">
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

   
    <div class="modal fade" id="resignationModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title">Edit Resignation</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>

                <div class="modal-body">

                    <asp:HiddenField ID="hfResignationId" runat="server" />

                    <div class="mb-3">
                        <label class="form-label">Resigning Employee</label>
                        <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="form-control" required="required" AppendDataBoundItems="true">
                            <asp:ListItem Text="Select Employee" Value="" />
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Notice Date</label>
                        <asp:TextBox ID="txtNoticeDate" runat="server" CssClass="form-control" TextMode="Date" required="required"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Resignation Date</label>
                        <asp:TextBox ID="txtResignDate" runat="server" CssClass="form-control" TextMode="Date" required="required"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Reason</label>
                        <asp:TextBox ID="txtReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="500" required="required"></asp:TextBox>
                    </div>

                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                </div>

            </div>
        </div>
    </div>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
    <script src="https://cdn.datatables.net/1.13.8/js/jquery.dataTables.min.js"></script>

    <script>
        
        function setMinResignDate() {
            var notice = document.getElementById('<%= txtNoticeDate.ClientID %>').value;
            document.getElementById('<%= txtResignDate.ClientID %>').min = notice;
        }

       
        $(window).on('load', function () {

            document.getElementById('<%= txtNoticeDate.ClientID %>').addEventListener('change', setMinResignDate);

            
            if ($.fn.DataTable.isDataTable('#tblResignation')) {
                $('#tblResignation').DataTable().destroy();
            }

           
            var table = $('#tblResignation').DataTable({
                dom: '<"dt-top"lf>t<"dt-bottom"ip>',
                language: {
                    lengthMenu: 'Show_MENU_entries',
                    search: '',
                    searchPlaceholder: 'Search',
                    info: 'Showing _START_ - _END_ of _TOTAL_ entries',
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
                table.order([4, value]).draw();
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

                
                var parts = data[4].split('-');
                var rowDate = new Date(parts[0], parts[1] - 1, parts[2]);

                var today = new Date();
                today.setHours(0, 0, 0, 0);

                
                var days = Math.round((today - rowDate) / (1000 * 60 * 60 * 24));

                if (selectedFilter == 'today') {
                    return days == 0;
                }
                if (selectedFilter == 'week') {
                    return days >= 0 && days <= 6;
                }
                if (selectedFilter == 'month') {
                   
                    var lastMonth = new Date(today.getFullYear(), today.getMonth() - 1, 1);
                    return rowDate.getMonth() == lastMonth.getMonth() && rowDate.getFullYear() == lastMonth.getFullYear();
                }
                if (selectedFilter == 'year') {
                    
                    return rowDate.getFullYear() == today.getFullYear() - 1;
                }
                return true;
            });

        });
    </script>
</asp:Content>