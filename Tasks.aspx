<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="Tasks.aspx.cs" Inherits="HRMS_Main.Tasks" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
    .tasks-page { color: #172b4d; }
    .tasks-header, .tasks-filters, .tasks-summary-row, .tasks-project-heading {
        display: flex;
        align-items: center;
        gap: .75rem;
    }
    .tasks-header, .tasks-summary-row { justify-content: space-between; }
    .tasks-header, .tasks-filters { margin-bottom: 1rem; flex-wrap: wrap; }
    .tasks-filters { justify-content: space-between; max-width: 1000px; }
    .tasks-priorities {
        display: inline-flex;
        gap: .25rem;
        padding: .25rem;
        border: 1px solid #dee2e6;
        border-radius: .35rem;
    }
    .tasks-priorities .active {
        background: #fff;
        box-shadow: 0 1px 4px #172b4d20;
    }
    .tasks-add { background: #f26522; color: #fff; }
    .tasks-add:hover, .tasks-add:focus { background: #d94e12; color: #fff; }
    .tasks-panel {
        height: calc(100vh - 190px);
        min-height: 320px;
        overflow-y: auto;
        scrollbar-gutter: stable;
    }
    .tasks-card {
        background: #fff;
        border: 1px solid #dee2e6;
        border-radius: .35rem;
        padding: 1.25rem;
        margin-bottom: 1rem;
        box-shadow: 0 2px 4px #172b4d0d;
    }
    .tasks-project-heading {
        padding-bottom: 1rem;
        margin-bottom: 1rem;
        border-bottom: 1px solid #dee2e6;
    }
    .tasks-logo { width: 55px; height: 55px; object-fit: contain; }
    .tasks-metrics {
        display: grid;
        grid-template-columns: 1fr 1fr;
        gap: .75rem;
    }
    .tasks-inset { background: #f5f6f8; padding: .75rem; border-radius: .25rem; }
    .tasks-progress { height: 5px; background: #e6eaf1; margin: .4rem 0; }
    .tasks-progress .progress-bar { background: #1683ff; }
    .tasks-star { color: #ffb400; }
    .tasks-summary-row { flex-wrap: wrap; }
    .tasks-total { background: #087f9c; color: #fff; }
    .tasks-completed { background: #ffd9e8; color: #8b2350; }
    @media (max-width: 991.98px) {
        .tasks-panel { height: auto; max-height: 65vh; min-height: 0; }
    }
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
     <div class="tasks-page container-fluid">
    <div class="tasks-header">
        <div>
            <h2 class="mb-1">Tasks</h2>
            <div class="text-muted">Employee / Tasks</div>
        </div>

        <asp:HyperLink ID="lnkAddTask" runat="server"
            NavigateUrl="AddTask.aspx"
            CssClass="btn tasks-add"
            Text="+ Add Task" />
    </div>

    <div class="tasks-filters">
        <div>
            <strong class="me-2">Priority</strong>
            <div class="tasks-priorities">
         <asp:Button ID="btnAll" runat="server" Text="All"
             CommandArgument="All" OnCommand="Priority_Command" CausesValidation="false" />

         <asp:Button ID="btnHigh" runat="server" Text="High"
             CommandArgument="High" OnCommand="Priority_Command" CausesValidation="false" />

         <asp:Button ID="btnMedium" runat="server" Text="Medium"
             CommandArgument="Medium" OnCommand="Priority_Command" CausesValidation="false" />

         <asp:Button ID="btnLow" runat="server" Text="Low"
             CommandArgument="Low" OnCommand="Priority_Command" CausesValidation="false" />
            </div>
        </div>

        <asp:TextBox ID="txtDueDate" runat="server" TextMode="Date"
            CssClass="form-control w-auto" aria-label="Project due date"
            AutoPostBack="true" OnTextChanged="DueDate_Changed" />
    </div>

    <asp:Panel ID="pnlEmpty" runat="server" CssClass="alert alert-light border"
        Visible="false">
        No active projects match these filters.
    </asp:Panel>

    <div class="row">
        <section class="col-lg-4 tasks-panel" aria-label="Project cards" tabindex="0">
            <asp:Repeater ID="rptProjects" runat="server">
                <ItemTemplate>
                    <article class="tasks-card">
                        <div class="tasks-project-heading">
                            <asp:Image runat="server" CssClass="tasks-logo"
                                AlternateText=""
                                Visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("LogoPath"))) %>'
                                ImageUrl='<%# ProjectLogoUrl(Eval("LogoPath")) %>' />
                            <div>
                                <h6 class="mb-1"><%#: Eval("ProjectName") %></h6>
                                <div class="text-muted">
                                    <%#: Eval("TotalTasks") %> tasks
                                    &bull; <%#: Eval("CompletedTasks") %> Completed
                                </div>
                            </div>
                        </div>

                        <div class="tasks-metrics mb-3">
                            <div>
                                <div class="text-muted">Deadline</div>
                                Due on: <%#: Eval("Deadline", "{0:dd MMM yyyy}") %>
                            </div>
                            <div>
                                <div class="text-muted">Value</div>
                                $<%#: Eval("ProjectValue", "{0:0.##}") %>
                            </div>
                        </div>

                        <div class="tasks-inset tasks-metrics">
                            <div>Total <%#: Eval("TotalHours", "{0:0.##}") %> Hrs</div>
                            <div>
                                <small><%#: Eval("CompletionPercentage", "{0:0.##}") %>% Completed</small>
                                <div class="progress tasks-progress">
                                    <div class="progress-bar"
                                        style='width: <%#: ProgressWidth(Eval("CompletionPercentage")) %>%'></div>
                                </div>
                            </div>
                        </div>
                    </article>
                </ItemTemplate>
            </asp:Repeater>
        </section>
         <section class="col-lg-8 tasks-panel" aria-label="Task progress" tabindex="0">
    <asp:Repeater ID="rptProgress" runat="server">
        <ItemTemplate>
            <article class="tasks-card">
                <h5 class="mb-3"><%#: Eval("ProjectName") %></h5>

                <div class="tasks-inset" style="font-size: 14px; font-weight: 700;">
                    Task Done <%#: Eval("CompletedTasks") %>/<%#: Eval("TotalTasks") %>
                </div>
            </article>

            <div class="tasks-card tasks-summary-row">
                <div>
                    <span class="tasks-star" aria-hidden="true">&#9733;</span>
                    <strong class="mx-1"><%#: Eval("ProjectName") %></strong>
                    <span class="badge rounded-pill bg-light text-dark">
                        <%#: Eval("Deadline", "{0:dd MMM yyyy}") %>
                    </span>
                </div>

                <div>
                    <span class="badge tasks-total">
                        <%#: Eval("TotalTasks") %> tasks
                    </span>
                    <span class="badge tasks-completed">
                        <span aria-hidden="true">&bull;</span>
                        <span class="visually-hidden">Completed:</span>
                        <%#: Eval("CompletedTasks") %>
                    </span>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</section>
          
    </div>
</div>
    

</asp:Content>
