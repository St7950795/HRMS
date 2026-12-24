<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="ProjectGrid.aspx.cs" Inherits="HRMS_Main.ProjectGrid" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <style>
     body { background-color: #f8f9fa; color: #6b7280; }
     #mainForm { padding: 24px 28px; }
     .project-grid h2, .project-grid h5, .project-grid h6 { color: #202c4b; }
     .project-grid .card { border-color: #e5e7eb; }
     .project-grid .btn-primary {
         --bs-btn-bg: #f26522;
         --bs-btn-border-color: #f26522;
         --bs-btn-hover-bg: #d95117;
         --bs-btn-hover-border-color: #d95117;
     }
 </style>

</asp:Content>

 
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <div class="project-grid">
    <div class="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">
        <div>
            <h2 class="mb-1">Projects</h2>
            <div>Employee / Projects Grid</div>
        </div>

        <div class="d-flex gap-2">
            <div class="btn-group" role="group" aria-label="Project views">
                <a href="Projects.aspx" class="btn btn-light border" aria-label="List view">
                    <span aria-hidden="true">☰</span>
                </a>
                <a href="ProjectGrid.aspx" class="btn btn-primary"
                   aria-label="Grid view" aria-current="page">
                    <span aria-hidden="true">▦</span>
                </a>
            </div>
            <a href="AddProject.aspx" class="btn btn-primary">Add Project</a>
        </div>
    </div>

    <div class="card shadow-sm mb-4">
        <div class="card-body">
            <h5 class="mb-0">Project Grid</h5>
        </div>
    </div>

    <div class="row row-cols-1 row-cols-md-2 row-cols-xl-4 g-4">
        <asp:Repeater ID="rptProjectCards" runat="server">
    <ItemTemplate>
        <div class="col">
            <article class="card h-100 shadow-sm">
                <div class="card-body p-4">
                    <h6 class="fw-semibold mb-2"><%#: Eval("ProjectName") %></h6>

                    <p class="mb-3 pb-3 border-bottom"><%#: Eval("Description") %></p>

                    <div class="d-flex justify-content-between gap-3 mb-3 pb-3 border-bottom">
                        <div>
                            <div><%#: Eval("ManagerName") %></div>
                            <small>Project Leader</small>
                        </div>
                        <div>
                            <small>Deadline</small>
                            <div><%#: Eval("EndDate", "{0:dd-MM-yyyy}") %></div>
                        </div>
                    </div>

                    <div class="d-flex justify-content-between align-items-center">

    <small>
        Tasks: <%#: Eval("CompletedTasks") %> /
        <%#: Eval("TotalTasks") %>
    </small>

    <div class="d-flex align-items-center">
        <asp:Repeater ID="rptGridMemberPhotos" runat="server"
            DataSource='<%# Eval("MemberPhotos") %>'>

            <ItemTemplate>
                <asp:Image runat="server"
                    ImageUrl='<%# ResolveUrl(Convert.ToString(Eval("PhotoUrl"))) %>'
                    AlternateText='<%# Eval("EmployeeName") %>'
                    ToolTip='<%# Eval("EmployeeName") %>'
                    Width="30px"
                    Height="30px"
                    Style="border-radius:50%; object-fit:cover;
                           border:2px solid white; margin-left:-8px;" />
            </ItemTemplate>

        </asp:Repeater>
    </div>

</div>'
                    <div class="mt-2">
                        <small class="d-block text-muted mb-1">Team Members</small>
                        <asp:Repeater ID="rptGridMembers" runat="server"
                            DataSource='<%# Eval("MemberPhotos") %>'>
                            <ItemTemplate>
                                <span class="badge bg-light text-dark me-1 mb-1">
                                    <%#: Eval("EmployeeName") %>
                                </span>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </article>
        </div>
    </ItemTemplate>
</asp:Repeater>
    </div>
</div>
</asp:Content>
