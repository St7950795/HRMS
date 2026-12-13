<%@ Page Title="" Language="C#" MasterPageFile="~/Manager.Master" AutoEventWireup="true" CodeBehind="ManagerTickets.aspx.cs" Inherits="HRMS_Main.ManagerTickets" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .tk-card { background:#fff; border:1px solid #E5E7EB; border-radius:10px; margin-bottom:20px; box-shadow:0 1px 3px rgba(0,0,0,0.05); }
        .tk-card-head { padding:16px 22px; border-bottom:1px solid #E5E7EB; display:flex; justify-content:space-between; align-items:center; }
        .tk-card-title { color:#1E88FF; font-size:18px; font-weight:500; text-decoration:none; }
        .tk-card-body { padding:18px 22px; }
        .tk-chip { background:#1E88FF; color:#fff; font-weight:600; font-size:12px; border-radius:20px; padding:5px 16px; display:inline-block; margin-bottom:12px; }
        .tk-subject { font-size:17px; font-weight:700; color:#1F2937; margin-right:8px; }
        .tk-status { border:1px solid #1F2937; border-radius:4px; font-size:12px; font-weight:600; padding:2px 8px; vertical-align:middle; }
        .tk-priority { font-size:12px; font-weight:600; border-radius:4px; padding:4px 10px; color:#fff; }
        .tk-High { background:#EF4444; }
        .tk-Medium { background:#F5B400; }
        .tk-Low { background:#10B981; }
        .tk-info { display:flex; flex-wrap:wrap; gap:24px; color:#6B7280; margin-top:10px; font-size:15px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <asp:PlaceHolder ID="FmStatus" runat="server" />

    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
        <div class="my-auto mb-2">
            <h2 class="mb-1">Tickets</h2>
            <nav>
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item"><i class="ti ti-smart-home"></i></li>
                    <li class="breadcrumb-item">Tickets</li>
                    <li class="breadcrumb-item active" aria-current="page">Manager Tickets</li>
                </ol>
            </nav>
        </div>
    </div>

    <asp:Repeater ID="rptTickets" runat="server">
        <ItemTemplate>
            <div class="tk-card">
                <div class="tk-card-head">
                    <a class="tk-card-title" href='ManagerTicketDetails.aspx?id=<%#: Eval("TicketId") %>'><%#: Eval("Subject") %></a>
                    <span class='tk-priority tk-<%#: Eval("Priority") %>'>&bull; <%#: Eval("Priority") %></span>
                </div>
                <div class="tk-card-body">
                    <span class="tk-chip"><%#: Eval("TicketNo") %></span>
                    <div>
                        <span class="tk-subject">Raised by <%#: Eval("RaisedByName") %></span>
                        <span class="tk-status">&bull; <%#: Eval("Status") %></span>
                    </div>
                    <div class="tk-info">
                        <span>Created Date: <%#: Eval("CreatedAt") %></span>
                    </div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
    <asp:Label ID="lblEmpty" runat="server" CssClass="text-muted" Visible="false"
        Text="No tickets waiting for assignment"></asp:Label>

</asp:Content>