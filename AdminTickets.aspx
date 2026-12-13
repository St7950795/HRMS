<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminTickets.aspx.cs" Inherits="HRMS_Main.AdminTickets" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .tk-stat { background:#fff; border:1px solid #E5E7EB; border-radius:10px; padding:20px 22px; height:100%; display:flex; justify-content:space-between; align-items:flex-end; box-shadow:0 1px 3px rgba(0,0,0,0.05); }
        .tk-stat-icon { width:48px; height:48px; border-radius:50%; margin-bottom:16px; }
        .tk-stat-label { color:#6B7280; font-size:14px; margin-bottom:4px; }
        .tk-stat-number { font-size:26px; font-weight:700; margin:0; color:#1F2937; }
        .tk-bars { display:flex; align-items:flex-end; gap:4px; height:80px; }
        .tk-bars span { width:7px; border-radius:2px; display:block; }

        .tk-filter-card { background:#fff; border:1px solid #E5E7EB; border-radius:10px; padding:20px 24px; box-shadow:0 1px 3px rgba(0,0,0,0.05); }
        .tk-filter-group { display:flex; flex-wrap:wrap; gap:12px; }
        .tk-filter-group label { display:block; color:#6B7280; font-size:14px; margin-bottom:4px; }
        .tk-filter-group select { min-width:130px; }

        .tk-card { background:#fff; border:1px solid #E5E7EB; border-radius:10px; margin-bottom:16px; box-shadow:0 1px 3px rgba(0,0,0,0.05); }
        .tk-card-head { padding:16px 22px; border-bottom:1px solid #E5E7EB; display:flex; justify-content:space-between; align-items:center; }
        .tk-card-title { color:#1E88FF; font-size:18px; font-weight:500; text-decoration:none; }
        .tk-card-body { padding:18px 22px; }
        .tk-chip { background:#1E88FF; color:#fff; font-weight:600; font-size:12px; border-radius:20px; padding:5px 16px; display:inline-block; margin-bottom:14px; }
        .tk-subject { font-size:17px; font-weight:700; color:#1F2937; margin-right:8px; }
        .tk-status { border:1px solid #1F2937; border-radius:4px; font-size:12px; font-weight:600; padding:2px 8px; vertical-align:middle; }
        .tk-priority { font-size:12px; font-weight:600; border-radius:4px; padding:4px 10px; color:#fff; }
        .tk-High { background:#EF4444; }
        .tk-Medium { background:#F5B400; }
        .tk-Low { background:#10B981; }
        .tk-info { display:flex; flex-wrap:wrap; justify-content:space-between; gap:8px; color:#6B7280; margin-top:10px; font-size:15px; }

        .tk-side-box { background:#fff; border:1px solid #E5E7EB; border-radius:10px; padding:18px 22px; box-shadow:0 1px 3px rgba(0,0,0,0.05); }
        .tk-side-row { display:flex; justify-content:space-between; align-items:center; padding:8px 0; color:#1F2937; }
        .tk-side-count { background:#1F2937; color:#fff; border-radius:50%; width:24px; height:24px; font-size:12px; font-weight:600; display:inline-flex; align-items:center; justify-content:center; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <asp:PlaceHolder ID="FmStatus" runat="server" />

    <!-- Page title, breadcrumb and button -->
    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
        <div class="my-auto mb-2">
            <h2 class="mb-1">Tickets</h2>
            <nav>
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">
                        <a href="admin.aspx"><i class="ti ti-smart-home"></i></a>
                    </li>
                    <li class="breadcrumb-item">Employee</li>
                    <li class="breadcrumb-item active" aria-current="page">Tickets</li>
                </ol>
            </nav>
        </div>
        <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
            <div class="mb-2">
                <a href="javascript:void(0);" class="btn btn-primary d-flex align-items-center"
                    data-bs-toggle="modal" data-bs-target="#modalTicket">
                    <i class="ti ti-circle-plus me-2"></i>Add New Ticket
                </a>
            </div>
            <div class="head-icons ms-2">
                <a href="javascript:void(0);" id="collapse-header">
                    <i class="ti ti-chevrons-up"></i>
                </a>
            </div>
        </div>
    </div>

    <div class="row g-3 mb-4">
        <div class="col-xl-3 col-md-6">
            <div class="tk-stat">
                <div>
                    <div class="tk-stat-icon" style="background:#FDECE6; border:1px dashed #F4A58A;"></div>
                    <div class="tk-stat-label">Total Tickets</div>
                    <p class="tk-stat-number"><asp:Label ID="lblTotal" runat="server" Text="0"></asp:Label></p>
                </div>
                <div class="tk-bars">
                    <span style="height:70%; background:#3B9EF5;"></span><span style="height:45%; background:#3B9EF5;"></span>
                    <span style="height:90%; background:#3B9EF5;"></span><span style="height:55%; background:#3B9EF5;"></span>
                    <span style="height:80%; background:#3B9EF5;"></span><span style="height:100%; background:#3B9EF5;"></span>
                </div>
            </div>
        </div>
        <div class="col-xl-3 col-md-6">
            <div class="tk-stat">
                <div>
                    <div class="tk-stat-icon" style="background:#FFF3CD; border:1px solid #FFC107;"></div>
                    <div class="tk-stat-label">In Progress Tickets</div>
                    <p class="tk-stat-number"><asp:Label ID="lblInProgress" runat="server" Text="0"></asp:Label></p>
                </div>
                <div class="tk-bars">
                    <span style="height:50%; background:#FFB347;"></span><span style="height:75%; background:#FFB347;"></span>
                    <span style="height:40%; background:#FFB347;"></span><span style="height:95%; background:#FFB347;"></span>
                    <span style="height:60%; background:#FFB347;"></span><span style="height:85%; background:#FFB347;"></span>
                </div>
            </div>
        </div>
        <div class="col-xl-3 col-md-6">
            <div class="tk-stat">
                <div>
                    <div class="tk-stat-icon" style="background:#F8D7DA; border:1px solid #EF4444;"></div>
                    <div class="tk-stat-label">High Priority Tickets</div>
                    <p class="tk-stat-number"><asp:Label ID="lblHigh" runat="server" Text="0"></asp:Label></p>
                </div>
                <div class="tk-bars">
                    <span style="height:80%; background:#F4728B;"></span><span style="height:50%; background:#F4728B;"></span>
                    <span style="height:90%; background:#F4728B;"></span><span style="height:45%; background:#F4728B;"></span>
                    <span style="height:100%; background:#F4728B;"></span><span style="height:65%; background:#F4728B;"></span>
                </div>
            </div>
        </div>
        <div class="col-xl-3 col-md-6">
            <div class="tk-stat">
                <div>
                    <div class="tk-stat-icon" style="background:#D1FAE5; border:1px dashed #34D399;"></div>
                    <div class="tk-stat-label">Low Priority Tickets</div>
                    <p class="tk-stat-number"><asp:Label ID="lblLow" runat="server" Text="0"></asp:Label></p>
                </div>
                <div class="tk-bars">
                    <span style="height:60%; background:#4DD0C4;"></span><span style="height:90%; background:#4DD0C4;"></span>
                    <span style="height:45%; background:#4DD0C4;"></span><span style="height:75%; background:#4DD0C4;"></span>
                    <span style="height:100%; background:#4DD0C4;"></span><span style="height:55%; background:#4DD0C4;"></span>
                </div>
            </div>
        </div>
    </div>

    
    <div class="tk-filter-card d-flex flex-wrap align-items-center justify-content-between gap-3 mb-4">
        <h5 class="mb-0">Ticket List</h5>
        <div class="tk-filter-group">
            <div>
                <label>Priority:</label>
                <select id="ddlPriorityFilter" class="form-select" onchange="filterTickets()">
                    <option value="">All</option>
                    <option value="High">High</option>
                    <option value="Medium">Medium</option>
                    <option value="Low">Low</option>
                </select>
            </div>
            <div>
                <label>Status:</label>
                <select id="ddlStatusFilter" class="form-select" onchange="filterTickets()">
                    <option value="">All</option>
                    <option value="Open">Open</option>
                    <option value="Assigned">Assigned</option>
                    <option value="In Progress">In Progress</option>
                    <option value="Resolved">Resolved</option>
                    <option value="Closed">Closed</option>
                    <option value="Reopened">Reopened</option>
                </select>
            </div>
            <div>
                <label>Sort by:</label>
                <select id="ddlSortFilter" class="form-select" onchange="filterTickets()">
                    <option value="new">Newest First</option>
                    <option value="old">Oldest First</option>
                </select>
            </div>
        </div>
    </div>

   
    <div class="row">
        <div class="col-xl-9 col-lg-8">
            <div id="ticketContainer">
                <asp:Repeater ID="rptTickets" runat="server">
                    <ItemTemplate>
                        <div class="tk-card" data-id='<%#: Eval("TicketId") %>'
                            data-priority='<%#: Eval("Priority") %>' data-status='<%#: Eval("Status") %>'>
                            <div class="tk-card-head">
                                <a class="tk-card-title" href='AdminTicketDetails.aspx?id=<%#: Eval("TicketId") %>'><%#: Eval("Subject") %></a>
                                <span class='tk-priority tk-<%#: Eval("Priority") %>'>&bull; <%#: Eval("Priority") %></span>
                            </div>
                            <div class="tk-card-body">
                                <span class="tk-chip"><%#: Eval("TicketNo") %></span>
                                <div>
                                    <span class="tk-subject">Raised by <%#: Eval("RaisedByName") %></span>
                                    <span class="tk-status">&bull; <%#: Eval("Status") %></span>
                                </div>
                                <div class="tk-info">
                                    <span>Assigned to <%#: Eval("AssignedToName") %></span>
                                    <span>Assigned by <%#: Eval("AssignedByName") %></span>
                                    <span><%#: Eval("UpdatedText") %></span>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <asp:Label ID="lblEmpty" runat="server" Visible="false" CssClass="text-muted"
                Text="No tickets found"></asp:Label>
        </div>

        <div class="col-xl-3 col-lg-4">
            <div class="tk-side-box">
                <h6 class="mb-2">Status Summary</h6>
                <asp:Repeater ID="rptStatus" runat="server">
                    <ItemTemplate>
                        <div class="tk-side-row">
                            <span><%#: Eval("Key") %></span>
                            <span class="tk-side-count"><%#: Eval("Value") %></span>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>

   
    <div class="modal fade" id="modalTicket" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Raise Ticket</h4>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">

                    <div class="mb-3">
                        <label class="form-label">Ticket No</label>
                       <asp:TextBox ID="txtTicketNo" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Raised By</label>
                        <asp:DropDownList ID="ddlRaisedBy" runat="server" CssClass="form-select"
                            AppendDataBoundItems="true" required="required">
                            <asp:ListItem Value="">Select Employee</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Subject</label>
                        <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control"
                            MaxLength="200" required="required"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Description</label>
                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control"
                            TextMode="MultiLine" Rows="3" required="required"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Priority</label>
                        <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-select" required="required">
                            <asp:ListItem Value="">Select Priority</asp:ListItem>
                            <asp:ListItem Value="Low">Low</asp:ListItem>
                            <asp:ListItem Value="Medium">Medium</asp:ListItem>
                            <asp:ListItem Value="High">High</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Attachment (optional)</label>
                        <asp:FileUpload ID="fuAttachment" runat="server" CssClass="form-control" />
                        <small class="text-muted">jpg, png, pdf, doc, docx, xls, xlsx - max 5 MB</small>
                    </div>

                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnSubmitTicket" runat="server" Text="Submit Ticket" CssClass="btn btn-primary"
                        formnovalidate="formnovalidate" OnClientClick="return validateModal('modalTicket');"
                        OnClick="btnSubmitTicket_Click" />
                </div>
            </div>
        </div>
    </div>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
    <script>

function validateModal(modalId) {
    var fields = document.getElementById(modalId).querySelectorAll('input, select, textarea');
    for (var i = 0; i < fields.length; i++) {
        if (!fields[i].checkValidity()) {
            fields[i].reportValidity();
            return false;
        }
    }
    return true;
}

function filterTickets() {
    var priority = document.getElementById('ddlPriorityFilter').value;
    var status = document.getElementById('ddlStatusFilter').value;
    var sort = document.getElementById('ddlSortFilter').value;

    var container = document.getElementById('ticketContainer');
    var cards = Array.prototype.slice.call(container.getElementsByClassName('tk-card'));

  
    cards.sort(function (a, b) {
        var idA = parseInt(a.getAttribute('data-id'));
        var idB = parseInt(b.getAttribute('data-id'));
        if (sort == 'new') { return idB - idA; }
        return idA - idB;
    });

    for (var i = 0; i < cards.length; i++) {
        container.appendChild(cards[i]);

        var show = true;
        if (priority != '' && cards[i].getAttribute('data-priority') != priority) { show = false; }
        if (status != '' && cards[i].getAttribute('data-status') != status) { show = false; }

        cards[i].style.display = show ? 'block' : 'none';
    }
}
</script>
</asp:Content>