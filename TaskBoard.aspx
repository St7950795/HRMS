<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="TaskBoard.aspx.cs" Inherits="HRMS_Main.TaskBoard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />

     <div class="d-flex align-items-center justify-content-between gap-2 mb-4">
    <h2 class="mb-0">Task Board</h2>

    <asp:HyperLink ID="lnkAddNewBoard" runat="server"
        NavigateUrl="AddTaskBoard.aspx"
        CssClass="btn btn-primary text-nowrap"
        Text="+ Add New Board" />
</div>

<asp:Repeater ID="rptProjects" runat="server">
    <ItemTemplate>
        <section class="card mb-4">
            <div class="card-header">
                <h3 class="h5 mb-1"><%#: Eval("ProjectName") %></h3>
                <small>
                    Total <%#: Eval("Total") %> |
                    Pending <%#: Eval("Pending") %> |
                    Completed <%#: Eval("Completed") %>
                </small>
            </div>

         <div class="card-body task-board-project">
    <div class="d-flex align-items-center gap-2 mb-3">
        <strong>Priority</strong>

        <div class="btn-group bg-light border rounded p-1"
             role="group" aria-label="Filter tasks by priority">
            <button type="button" class="btn btn-sm bg-white shadow-sm"
                    data-priority="All" aria-pressed="true">All</button>
            <button type="button" class="btn btn-sm"
                    data-priority="High" aria-pressed="false">High</button>
            <button type="button" class="btn btn-sm"
                    data-priority="Medium" aria-pressed="false">Medium</button>
            <button type="button" class="btn btn-sm"
                    data-priority="Low" aria-pressed="false">Low</button>
        </div>
    </div>

    <div class="row g-3">
                    <asp:Repeater runat="server"
                        DataSource='<%# Eval("Columns") %>'>
                        <ItemTemplate>
                            <div class="col-12 col-md-6 col-xl-3">
                                <h4 class="h6 bg-light rounded text-center p-3">
                                    <%#: Eval("Name") %>
                                </h4>

                  <asp:Repeater runat="server" DataSource='<%# Eval("Tasks") %>'>
                <ItemTemplate>
                    <article class="card shadow-sm mb-3"
         data-task-priority='<%#: Eval("Priority") %>'>
                        <div class="card-body">
                            <small><%#: Eval("Priority") %></small>
                            <h5 class="h6 mt-1"><%#: Eval("Title") %></h5>

                            <div class="progress mb-2"
                                 role="progressbar"
                                 aria-label="Task progress"
                                 aria-valuemin="0"
                                 aria-valuemax="100"
                                 aria-valuenow='<%# Eval("Percentage") %>'>
                                <div class="progress-bar bg-warning"
                                     style='width: <%# Eval("Percentage") %>%;'>
                                </div>
                            </div>

                            <small><%#: Eval("Percentage") %>%</small>
                            <div>
                                <small>Due <%#: Eval("BoardDueDate", "{0:dd MMM yyyy}") %></small>
                            </div>
                        </div>
                    </article>
                </ItemTemplate>
            </asp:Repeater>

         
            <asp:HyperLink runat="server"
                NavigateUrl="AddTask.aspx"
                CssClass="btn btn-light w-100 mt-2"
                Style="border: 1px dashed #d6dbe1; background: white;"
                Text="+ New Task" />

            <asp:Panel runat="server"
                Visible='<%# Convert.ToInt32(Eval("Tasks.Count")) == 0 %>'
                CssClass="text-center text-muted mt-1">
                No tasks
            </asp:Panel>
        </div>
    </ItemTemplate>
</asp:Repeater>
                </div>
            </div>
        </section>
    </ItemTemplate>
</asp:Repeater>
    <script>
    document.addEventListener("click", function (event) {
        const button = event.target.closest(".task-board-project button[data-priority]");
        if (!button) return;

        const project = button.closest(".task-board-project");
        const priority = button.dataset.priority.toLowerCase();

        project.querySelectorAll("button[data-priority]").forEach(function (option) {
            const selected = option === button;
            option.classList.toggle("bg-white", selected);
            option.classList.toggle("shadow-sm", selected);
            option.setAttribute("aria-pressed", String(selected));
        });

        project.querySelectorAll("article[data-task-priority]").forEach(function (card) {
            const cardPriority = card.dataset.taskPriority.trim().toLowerCase();
            const matches = priority === "all" || cardPriority === priority;
            card.classList.toggle("d-none", !matches);
        });
    });
</script>
</asp:Content>
