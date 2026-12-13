<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="Events.aspx.cs" Inherits="HRMS_Main.Events" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

        <style>

    /* Main layout */
    .event-layout {
        display: flex;
        gap: 22px;
        width: 100%;
        align-items: flex-start;
    }

    /* Calendar section */
    .calendar-section {
        flex: 1;
        min-width: 0;
    }

    .calendar-card {
        width: 100%;
        background: #fff;
        border: 1px solid #ddd;
        border-radius: 5px;
        padding: 10px;
    }

    /* Calendar table */
    .event-calendar {
        width: 100% !important;
        height: auto !important;
        border-collapse: collapse;
        table-layout: fixed;
        font-family: Arial, sans-serif;
        font-size: 14px;
        color: #263448;
    }

    .event-calendar table {
        width: 100%;
    }

    .event-calendar td {
        height: 95px;
        border: 1px solid #ddd;
        padding: 8px;
        vertical-align: top;
    }

    .event-calendar th {
        height: 45px;
        background-color: #fff;
        color: #263448;
        border: 1px solid #ddd;
        padding: 10px;
        text-align: center;
    }

    .event-calendar tr {
        height: auto;
    }

    .event-calendar .calendar-title {
        background: white;
        color: #263448;
        font-size: 22px;
        font-weight: bold;
    }

    .event-calendar .calendar-nav {
        background: white;
        color: #263448;
    }

    /* Right section */
    .events-section {
        width: 32%;
        min-width: 280px;
        background: #fafafa;
        border: 1px solid #eee;
        border-radius: 7px;
        overflow: hidden;
    }

    /* Add event button */
    .btn-add-event {
        width: 100%;
        background-color: #f26522;
        color: white;
        border: none;
        border-radius: 6px;
        padding: 20px 10px;
        font-size: 23px;
        font-weight: bold;
        cursor: pointer;
    }

    .btn-add-event:hover {
        background-color: #e85a18;
        color: white;
    }

    /* Event cards */
    .events-container {
        padding: 24px;
    }

    .event-item {
        background-color: white;
        border: 1px solid #ddd;
        border-radius: 7px;
        padding: 18px 20px;
        margin-bottom: 18px;
        min-height: 118px;
        box-shadow: 0 2px 5px rgba(0,0,0,0.08);
    }

    .event-item h4 {
        color: #263448;
        font-size: 22px;
        font-weight: bold;
        margin-bottom: 14px;
    }

    .event-item p {
        color: #42a6a6;
        font-size: 19px;
        font-weight: bold;
        margin-bottom: 0;
    }

    /* Responsive layout */
    @media(max-width: 900px) {

        .event-layout {
            flex-direction: column;
        }

        .calendar-section {
            width: 100%;
        }

        .events-section {
            width: 100%;
        }

    }

</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <asp:PlaceHolder ID="FmStatus" runat="server" />    
   <div class="content">

      
        <div class="page-breadcrumb mb-3">

            <h2 class="mb-1">Calendar</h2>

            <nav>
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">Application</li>
                    <li class="breadcrumb-item active">Calendar</li>
                </ol>
            </nav>

        </div>



        <div class="event-layout">


        
            <div class="calendar-section">

                <div class="calendar-card">

                    <asp:Calendar ID="Calendar1"
                        runat="server"
                        CssClass="event-calendar"
                        OnDayRender="Calendar1_DayRender"
                        BackColor="White"
                        BorderColor="#DDDDDD"
                        BorderWidth="1px"
                        DayNameFormat="Short"
                        Font-Names="Arial"
                        Font-Size="11pt"
                        ForeColor="#263448"
                        ShowGridLines="True"
                        Width="100%">

                        <DayHeaderStyle
                            BackColor="White"
                            Font-Bold="True"
                            ForeColor="#263448"
                            Height="45px" />

                        <DayStyle Height="95px" />

                        <NextPrevStyle
                            Font-Size="12pt"
                            ForeColor="#263448" />

                        <OtherMonthDayStyle
                            ForeColor="#BBBBBB" />

                        <SelectedDayStyle
                            BackColor="#FFF4D8"
                            Font-Bold="True"
                            ForeColor="#263448" />

                        <SelectorStyle
                            BackColor="White" />

                        <TitleStyle
                            BackColor="White"
                            Font-Bold="True"
                            Font-Size="20pt"
                            ForeColor="#263448"
                            Height="55px" />

                        <TodayDayStyle
                            BackColor="#FFF4D8"
                            ForeColor="#263448" />

                    </asp:Calendar>

                </div>

            </div>


           
            <div class="events-section">


               

              
                <div class="events-container">

                    <asp:Repeater ID="Repeater1" runat="server">

                        <ItemTemplate>

                            <div class="event-item">

                                <h4>
                                    <%#: Eval("Eventtitle") %>
                                </h4>

                                <p>
                                    <%#: Eval("date") %>
                                </p>

                            </div>

                        </ItemTemplate>

                    </asp:Repeater>

                </div>

            </div>

        </div>


      

    </div>

</asp:Content>

