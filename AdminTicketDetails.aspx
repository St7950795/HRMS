<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminTicketDetails.aspx.cs" Inherits="HRMS_Main.AdminTicketDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .tk-card { background:#fff; border:1px solid #E5E7EB; border-radius:10px; margin-bottom:20px; box-shadow:0 1px 3px rgba(0,0,0,0.05); }
        .tk-card-head { padding:16px 22px; border-bottom:1px solid #E5E7EB; display:flex; justify-content:space-between; align-items:center; }
        .tk-card-title { color:#1E88FF; font-size:18px; font-weight:500; }
        .tk-card-body { padding:18px 22px; }
        .tk-chip { background:#1E88FF; color:#fff; font-weight:600; font-size:12px; border-radius:20px; padding:5px 16px; display:inline-block; margin-bottom:12px; }
        .tk-subject { font-size:17px; font-weight:700; color:#1F2937; margin-right:8px; }
        .tk-status { border:1px solid #1F2937; border-radius:4px; font-size:12px; font-weight:600; padding:2px 8px; vertical-align:middle; }
        .tk-priority { font-size:12px; font-weight:600; border-radius:4px; padding:4px 10px; color:#fff; }
        .tk-High { background:#EF4444; }
        .tk-Medium { background:#F5B400; }
        .tk-Low { background:#10B981; }
        .tk-info { display:flex; flex-wrap:wrap; gap:24px; color:#6B7280; margin-top:10px; font-size:15px; }
        .tk-description { border-top:1px solid #E5E7EB; margin-top:16px; padding-top:14px; color:#374151; white-space:pre-wrap; }
        .tk-dates { display:flex; flex-wrap:wrap; gap:28px; margin-top:14px; font-size:14px; color:#6B7280; }
        .tk-dates b { color:#1F2937; display:block; }
        .tk-comment { border-top:1px solid #E5E7EB; padding:12px 0; }
        .tk-comment:first-child { border-top:0; }
        .tk-comment-name { font-weight:700; color:#1F2937; }
        .tk-comment-date { color:#9CA3AF; font-size:13px; }
        .btn-green { background:#22C55E; border-color:#22C55E; color:#fff; }
        .btn-green:hover { background:#16A34A; border-color:#16A34A; color:#fff; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <asp:PlaceHolder ID="FmStatus" runat="server" />


  
    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
        <div class="my-auto mb-2">
            <h2 class="mb-1">Ticket Details</h2>
            <nav>
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">
                        <a href="admin.aspx"><i class="ti ti-smart-home"></i></a>
                    </li>
                    <li class="breadcrumb-item">Tickets</li>
                    <li class="breadcrumb-item active" aria-current="page">Ticket Details</li>
                </ol>
            </nav>
        </div>
        <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
            <div class="mb-2">
                <a href="AdminTickets.aspx" class="btn btn-primary d-flex align-items-center">
                    <i class="ti ti-arrow-left me-2"></i>Back to Tickets
                </a>
            </div>
        </div>
    </div>

   
    <div class="tk-card">
        <div class="tk-card-head">
            <span class="tk-card-title"><asp:Label ID="lblSubject" runat="server"></asp:Label></span>
            <asp:Label ID="lblPriority" runat="server" CssClass="tk-priority"></asp:Label>
        </div>
        <div class="tk-card-body">
            <span class="tk-chip"><asp:Label ID="lblTicketNo" runat="server"></asp:Label></span>
            <div>
                <span class="tk-subject">Raised by <asp:Label ID="lblRaisedBy" runat="server"></asp:Label></span>
                <span class="tk-status">&bull; <asp:Label ID="lblStatus" runat="server"></asp:Label></span>
            </div>
            <div class="tk-info">
                <span>Assigned to <asp:Label ID="lblAssignedTo" runat="server"></asp:Label></span>
                <span>Assigned by <asp:Label ID="lblAssignedBy" runat="server"></asp:Label></span>
                <span><asp:Label ID="lblUpdated" runat="server"></asp:Label></span>
                <span>Comments (<asp:Label ID="lblCommentCount" runat="server"></asp:Label>)</span>
            </div>

            <div class="tk-description"><asp:Label ID="lblDescription" runat="server"></asp:Label></div>

            <div class="tk-dates">
                <div>Created Date<b><asp:Label ID="lblCreated" runat="server"></asp:Label></b></div>
                <div>Assigned Date<b><asp:Label ID="lblAssignedDate" runat="server"></asp:Label></b></div>
                <div>Started Date<b><asp:Label ID="lblStartedDate" runat="server"></asp:Label></b></div>
                <div>Resolved Date<b><asp:Label ID="lblResolvedDate" runat="server"></asp:Label></b></div>
                <div>Closed Date<b><asp:Label ID="lblClosedDate" runat="server"></asp:Label></b></div>
            </div>
        </div>
    </div>

   
    <asp:Panel ID="pnlAssign" runat="server" Visible="false">
        <div class="tk-card" id="boxAssign">
            <div class="tk-card-head"><span class="tk-card-title">Assign Ticket</span></div>
            <div class="tk-card-body">
                <div class="mb-3">
                    <label class="form-label">Assign To</label>
                    <asp:DropDownList ID="ddlAssignTo" runat="server" CssClass="form-select"
                        AppendDataBoundItems="true" required="required">
                        <asp:ListItem Value="">Select Employee</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="mb-3">
                    <label class="form-label">Assignment Comment</label>
                    <asp:TextBox ID="txtAssignComment" runat="server" CssClass="form-control"
                        TextMode="MultiLine" Rows="2" placeholder="Please check and update."></asp:TextBox>
                </div>
                <asp:Button ID="btnAssign" runat="server" Text="Assign Ticket" CssClass="btn btn-primary"
                    formnovalidate="formnovalidate" OnClientClick="return validateBox('boxAssign');"
                    OnClick="btnAssign_Click" />
            </div>
        </div>
    </asp:Panel>

    
    <asp:Panel ID="pnlStart" runat="server" Visible="false">
        <div class="tk-card">
            <div class="tk-card-head"><span class="tk-card-title">Start Work</span></div>
            <div class="tk-card-body">
                <p class="text-muted">The assigned employee starts working on this ticket. The status becomes In Progress.</p>
                <asp:Button ID="btnStart" runat="server" Text="Start Work" CssClass="btn btn-primary"
                     formnovalidate="formnovalidate" OnClick="btnStart_Click" />
            </div>
        </div>
    </asp:Panel>

  
    <asp:Panel ID="pnlResolve" runat="server" Visible="false">
        <div class="tk-card" id="boxResolve">
            <div class="tk-card-head"><span class="tk-card-title">Provide Solution</span></div>
            <div class="tk-card-body">
                <div class="mb-3">
                    <label class="form-label">Solution</label>
                    <asp:TextBox ID="txtSolution" runat="server" CssClass="form-control"
                        TextMode="MultiLine" Rows="3" required="required"></asp:TextBox>
                </div>
                <div class="mb-3">
                    <label class="form-label">Resolution Notes (optional)</label>
                    <asp:TextBox ID="txtNotes" runat="server" CssClass="form-control"
                        TextMode="MultiLine" Rows="2"></asp:TextBox>
                </div>
                <div class="mb-3">
                    <label class="form-label">Resolution Attachment (optional)</label>
                    <asp:FileUpload ID="fuResolution" runat="server" CssClass="form-control" />
                    <small class="text-muted">jpg, png, pdf, doc, docx, xls, xlsx - max 5 MB</small>
                </div>
                <asp:Button ID="btnResolve" runat="server" Text="Mark as Resolved" CssClass="btn btn-primary"
                    formnovalidate="formnovalidate" OnClientClick="return validateBox('boxResolve');"
                    OnClick="btnResolve_Click" />
            </div>
        </div>
    </asp:Panel>

   
    <asp:Panel ID="pnlSolution" runat="server" Visible="false">
        <div class="tk-card">
            <div class="tk-card-head"><span class="tk-card-title">Solution</span></div>
            <div class="tk-card-body">
                <p class="mb-1"><b>Solution:</b> <asp:Label ID="lblSolution" runat="server"></asp:Label></p>
                <p class="mb-1"><b>Notes:</b> <asp:Label ID="lblNotes" runat="server"></asp:Label></p>
                <p class="mb-0 text-muted">Resolved by <asp:Label ID="lblResolvedBy" runat="server"></asp:Label>
                    on <asp:Label ID="lblResolvedOn" runat="server"></asp:Label></p>
            </div>
        </div>
    </asp:Panel>

    
    <asp:Panel ID="pnlConfirm" runat="server" Visible="false">
        <div class="tk-card">
            <div class="tk-card-head"><span class="tk-card-title">Confirm Solution</span></div>
            <div class="tk-card-body">
                <p class="text-muted">The sender checks the solution. Confirm it to close the ticket, or reopen it for more work.</p>
                <div class="mb-3">
                    <label class="form-label">Reopen Remarks (optional)</label>
                    <asp:TextBox ID="txtReopenRemarks" runat="server" CssClass="form-control"
                        TextMode="MultiLine" Rows="2"></asp:TextBox>
                </div>
                <asp:Button ID="btnConfirm" runat="server" Text="Confirm Solution" CssClass="btn btn-green me-2"
                formnovalidate="formnovalidate" OnClientClick="return confirm('Close this ticket?');" OnClick="btnConfirm_Click" />
                <asp:Button ID="btnReopen" runat="server" Text="Reopen Ticket" CssClass="btn btn-primary" formnovalidate="formnovalidate"
                OnClientClick="return confirm('Reopen this ticket?');" OnClick="btnReopen_Click" />
            </div>
        </div>
    </asp:Panel>

 
    <asp:Panel ID="pnlFiles" runat="server" Visible="false">
        <div class="tk-card">
            <div class="tk-card-head"><span class="tk-card-title">Attachments</span></div>
            <div class="tk-card-body">
                <asp:Repeater ID="rptFiles" runat="server">
                    <ItemTemplate>
                        <div class="mb-1">
                           <a href='<%#: TicketAttachmentUrl(Eval("AttachmentId")) %>' target="_blank"><%#: Eval("FileName") %></a>
                            <span class="text-muted"> - <%#: Eval("UploadedDate") %></span>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </asp:Panel>

    <div class="tk-card" id="boxReply">
        <div class="tk-card-head"><span class="tk-card-title">Comments</span></div>
        <div class="tk-card-body">
            <asp:Repeater ID="rptReplies" runat="server">
                <ItemTemplate>
                    <div class="tk-comment">
                        <div class="tk-comment-name"><%#: Eval("RepliedBy") %></div>
                        <div class="tk-comment-date"><%#: Eval("RepliedAt") %></div>
                        <div><%#: Eval("ReplyMessage") %></div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <asp:Label ID="lblNoReplies" runat="server" CssClass="text-muted" Visible="false"
                Text="No comments yet"></asp:Label>

            <div class="mt-3">
                <asp:TextBox ID="txtReply" runat="server" CssClass="form-control mb-2"
                    TextMode="MultiLine" Rows="2" placeholder="Enter your comment" required="required"></asp:TextBox>
                <asp:Button ID="btnReply" runat="server" Text="Submit Reply" CssClass="btn btn-green"
                    formnovalidate="formnovalidate" OnClientClick="return validateBox('boxReply');"
                    OnClick="btnReply_Click" />
            </div>
        </div>
    </div>

  
    <div class="tk-card">
        <div class="tk-card-head"><span class="tk-card-title">Status History</span></div>
        <div class="tk-card-body">
            <table class="table mb-0">
                <thead>
                    <tr>
                        <th>Date</th>
                        <th>From</th>
                        <th>To</th>
                        <th>Changed By</th>
                        <th>Remarks</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptHistory" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td><%#: Eval("ChangedDate") %></td>
                                <td><%#: Eval("OldStatus") %></td>
                                <td><%#: Eval("NewStatus") %></td>
                                <td><%#: Eval("ChangedByName") %></td>
                                <td><%#: Eval("Remarks") %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
    <script>

function validateBox(boxId) {
    var fields = document.getElementById(boxId).querySelectorAll('input, select, textarea');
    for (var i = 0; i < fields.length; i++) {
        if (!fields[i].checkValidity()) {
            fields[i].reportValidity();
            return false;
        }
    }
    return true;
}
</script>
</asp:Content>
