<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Projects.aspx.cs"
    Inherits="HRMS_Main.WebForms.Projects"
    MasterPageFile="~/Admin.Master"
    Title="Projects" %>

<asp:Content ID="ProjectsHead" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet"
          href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" />

    <style>
        body {
            background-color: #f8f9fa;
            color: #6b7280;
        }

        #mainForm {
            padding: 24px 28px;
        }

        .page-breadcrumb h2,
        .card-header h5,
        #attendanceTable td h6 {
            color: #202c4b;
        }

        .card,
        .card-header {
            background-color: #fff;
            border-color: #e5e7eb;
        }

        .page-breadcrumb .btn-primary {
            --bs-btn-bg: #f26522;
            --bs-btn-border-color: #f26522;
            --bs-btn-hover-bg: #d95117;
            --bs-btn-hover-border-color: #d95117;
            --bs-btn-active-bg: #d95117;
            --bs-btn-active-border-color: #d95117;
            --bs-btn-focus-shadow-rgb: 242, 101, 34;
        }

        .page-breadcrumb .btn-white {
            color: #111827;
            background-color: #fff;
            border-color: #e5e7eb;
        }

        .page-breadcrumb .icon-list .btn.active {
            color: #fff;
            background-color: #f26522;
            border-color: #f26522;
        }

        #attendanceTable thead th {
            color: #111827;
            background-color: #e5e7eb;
            border-bottom-color: #111827;
        }

        #attendanceTable tbody td {
            color: #6b7280;
            background-color: #fff;
            border-color: #e5e7eb;
        }

        .project-member-photos {
            display: inline-flex;
            align-items: center;
        }

        .project-member-photo {
            width: 28px;
            height: 28px;
            border: 2px solid white;
            border-radius: 50%;
            object-fit: cover;
        }

            .project-member-photo + .project-member-photo {
                margin-left: -9px;
            }
    </style>
</asp:Content>  

<asp:Content ID="ProjectsBody" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
        <div class="my-auto mb-2">
            <h2 class="mb-1">Projects</h2>
            <nav aria-label="Breadcrumb">
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">
                        <i class="ti ti-smart-home" aria-hidden="true"></i>
                    </li>
                    <li class="breadcrumb-item">Employee</li>
                    <li class="breadcrumb-item active" aria-current="page">Projects List</li>
                </ol>
            </nav>
        </div>

        <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
            <div class="d-flex align-items-center border bg-white rounded p-1 me-3 mb-2 icon-list">
                <a href="Projects.aspx" class="btn btn-icon btn-sm active me-1"
                   aria-label="List view" aria-current="page">
                    <i class="ti ti-list-tree" aria-hidden="true"></i>
                </a>
                <a href="ProjectGrid.aspx" class="btn btn-icon btn-sm" aria-label="Grid view">
                <span aria-hidden="true">▦</span>
                </a>
            </div>

            <div class="dropdown me-2 mb-2">
                <button type="button"
                        class="dropdown-toggle btn btn-white d-inline-flex align-items-center"
                        data-bs-toggle="dropdown" aria-expanded="false">
                    <i class="ti ti-file-export me-1" aria-hidden="true"></i>Export
                </button>
                <ul class="dropdown-menu dropdown-menu-end p-3">
                    <li>
                        <button type="button" id="exportPdf" class="dropdown-item rounded-1">
                            <i class="ti ti-file-type-pdf me-1" aria-hidden="true"></i>Export as PDF
                        </button>
                    </li>
                    <li>
                        <button type="button" id="exportExcel" class="dropdown-item rounded-1">
                            <i class="ti ti-file-type-xls me-1" aria-hidden="true"></i>Export as Excel
                        </button>
                    </li>
                </ul>
            </div>

            <div class="mb-2">
                <a href="AddProject.aspx" class="btn btn-primary d-flex align-items-center">
                    <i class="ti ti-circle-plus me-2" aria-hidden="true"></i>Add Project
                </a>
            </div>
        </div>
    </div>

    <div class="card">
        <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">
            <h5 class="mb-0">Project List</h5>

            <div class="d-flex align-items-center gap-3">
                <select id="statusFilter" class="form-select w-auto" aria-label="Status filter" disabled>
                    <option>All</option>
                </select>

                <div class="d-flex align-items-center">
                    <label for="sortBy" class="me-2 mb-0">Sort By:</label>
                    <select id="sortBy" class="form-select w-auto">
                        <option value="asc">Ascending</option>
                        <option value="desc">Descending</option>
                    </select>
                </div>
            </div>
        </div>
            <div class="card-body">
    <asp:Label ID="lblProjectActionError" runat="server"
        CssClass="text-danger" role="alert" />

    <div class="table-responsive">
        <table class="table" id="attendanceTable">
            <thead class="thead-light">
                <tr>
                    <th>Project Id</th>
                    <th>Project Name</th>
                    <th>Team Members</th>
                    <th>Deadline</th>
                    <th>Priority</th>
                    <th>Status</th>
                    <th>Action</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptProjects" runat="server"
                    OnItemCommand="rptProjects_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td><%#: Eval("ProjectId") %></td>
                            <td>
                                <h6 class="fw-medium mb-0"><%#: Eval("ProjectName") %></h6>
                            </td>
                            <td>
                                <span class="project-member-photos">
                                    <asp:Repeater ID="rptMemberPhotos" runat="server"
                                        DataSource='<%# Eval("MemberPhotos") %>'>

                                        <ItemTemplate>
                                            <asp:Image runat="server"
                                                ImageUrl='<%# ResolveUrl(Convert.ToString(Eval("PhotoUrl"))) %>'
                                                AlternateText='<%# Eval("EmployeeName") %>'
                                                ToolTip='<%# Eval("EmployeeName") %>'
                                                CssClass="project-member-photo"
                                                Width="30px"
                                                Height="30px"
                                                Style="border-radius: 50%; object-fit: cover; border: 2px solid white;" />
                                        </ItemTemplate>

</asp:Repeater>
                                </span>
                            </td>
                            <td><%#: Eval("EndDate", "{0:dd-MM-yyyy}") %></td>
                            <td><%#: Eval("Priority") %></td>
                            <td>
                                <span class='<%# string.Equals(Eval("Status") as string, "Active",
                                    System.StringComparison.OrdinalIgnoreCase)
                                    ? "badge text-bg-success"
                                    : "badge text-bg-secondary" %>'>
                                    <%#: Eval("Status") %>
                                </span>
                            </td>
                            <td class="text-nowrap">
                                <a class="btn btn-sm btn-outline-secondary"
                                   href='<%#: Eval("ProjectId", "AddProject.aspx?id={0}") %>'>
                                    Edit
                                </a>

                                <asp:LinkButton ID="lnkDeleteProject" runat="server"
                                    CssClass="btn btn-sm btn-outline-danger"
                                    CommandName="DeleteProject"
                                    CommandArgument='<%# Eval("ProjectId") %>'
                                    CausesValidation="false"
                                    OnClientClick="if (!confirm('Delete this project?')) return false;">
                                    Delete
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

    <script defer src="https://cdn.datatables.net/1.13.5/js/jquery.dataTables.min.js"></script>
    <script defer src="https://cdn.datatables.net/buttons/2.3.6/js/dataTables.buttons.min.js"></script>
    <script defer src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.10.1/jszip.min.js"></script>
    <script defer src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/pdfmake.min.js"></script>
    <script defer src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/vfs_fonts.js"></script>
    <script defer src="https://cdn.datatables.net/buttons/2.3.6/js/buttons.html5.min.js"></script>

    <script>
document.addEventListener('DOMContentLoaded', function () {
    var $ = Reflect.get(window, 'jQuery');

    var table = $('#attendanceTable').DataTable({
        pageLength: 10,
        lengthMenu: [[5, 10, 25, -1], [5, 10, 25, 'All']],
        dom: 'lfrtip',
        order: [[0, 'asc']],
        columnDefs: [
            { targets: [2, 3, 4, 5, 6], orderable: false, searchable: false }
        ],
        language: {
            search: 'Search:',
            lengthMenu: 'Show _MENU_ entries per page',
            emptyTable: 'No projects found.'
        },
        buttons: [
            {
                extend: 'pdfHtml5',
                name: 'projectPdf',
                title: 'Project List',
                exportOptions: { columns: [0, 1] }
            },
            {
                extend: 'excelHtml5',
                name: 'projectExcel',
                title: 'Project List',
                exportOptions: { columns: [0, 1] }
            }
        ]
    });

    $('#exportPdf').on('click', function () {
        table.button('projectPdf:name').trigger();
    });

    $('#exportExcel').on('click', function () {
        table.button('projectExcel:name').trigger();
    });

    $('#sortBy').on('change', function () {
        table.order([[0, $('#sortBy').val()]]).draw();
    });
});
    </script>
</asp:Content>
