<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="FmEventCalendar.aspx.cs" Inherits="HRMS_Main.FmEventCalendar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">



    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@4.0.0/dist/css/bootstrap.min.css" integrity="sha384-Gn5384xqQ1aoWXA+058RXPxPg6fy4IWvTNh0E263XmFcJlSAwiGgFAW/dAiS6JXm" crossorigin="anonymous">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />
    <asp:PlaceHolder ID="FmStatus" runat="server" />

    <h1>Event Calendar</h1>


    <!-- Main Calendar Content -->
    <div style="display: flex; flex-direction: row; align-items: flex-start; gap: 30px; width: 100%; margin-top: 20px;">

        <!-- Calendar -->
        <div style="border: 1px solid black; width: 65%; padding: 10px;">

            <asp:Calendar ID="Calendar1" runat="server" OnDayRender="Calendar1_DayRender"
                Height="100%" Width="100%" BackColor="#FFFFCC" BorderColor="#FFCC66" BorderWidth="1px" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt" ForeColor="#663399" ShowGridLines="True">
                <DayHeaderStyle BackColor="#FFCC66" Font-Bold="True" Height="1px" />
                <NextPrevStyle Font-Size="9pt" ForeColor="#FFFFCC" />
                <OtherMonthDayStyle ForeColor="#CC9966" />
                <SelectedDayStyle BackColor="#CCCCFF" Font-Bold="True" />
                <SelectorStyle BackColor="#FFCC66" />
                <TitleStyle BackColor="#990000" Font-Bold="True" Font-Size="9pt" ForeColor="#FFFFCC" />
                <TodayDayStyle BackColor="#FFCC66" ForeColor="White" />
            </asp:Calendar>

        </div>

        <!-- Right Side Event Panel -->
        <div id="sidebar-container"
            style="border: 1px solid #ccc; width: 35%; min-height: 600px; padding: 20px;">

            <a href="Addevent.aspx" class="btn btn-primary mb-3">Add Event</a>
            <asp:Repeater ID="Repeater1" runat="server">

                <ItemTemplate>

                    <div style="border: 1px solid #ddd; border-left: 5px solid #007bff; padding: 15px; margin-bottom: 12px; border-radius: 5px; background-color: #f8f9fa;">

                        <h4 style="margin: 0 0 8px 0; color: #333;">
                            <%#: Eval("Eventtitle") %>
                    </h4>

                        <p style="margin: 5px 0; color: #666;">
                            Date: <%#: Eval("date") %>
                        </p>

                        <p style="margin: 5px 0; color: #666;">
                            Type: <%#: Eval("status") %>
                        </p>

                    </div>

                </ItemTemplate>

            </asp:Repeater>

        </div>

    </div>



    <script src="https://code.jquery.com/jquery-3.2.1.slim.min.js" integrity="sha384-KJ3o2DKtIkvYIK3UENzmM7KCkRr/rE9/Qpg6aAZGJwFDMVNA/GpGFF93hXpG5KkN" crossorigin="anonymous"></script>
    <script src="https://cdn.jsdelivr.net/npm/popper.js@1.12.9/dist/umd/popper.min.js" integrity="sha384-ApNbgh9B+Y1QKtv3Rn7W3mgPxhU9K/ScQsAP7hUibX39j7fakFPskvXusvfa0b4Q" crossorigin="anonymous"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.0.0/dist/js/bootstrap.min.js" integrity="sha384-JZR6Spejh4U02d8jOt6vLEHfe/JQGiRRSQQxSfFWpi1MquVdAyjUar5+76PVCmYl" crossorigin="anonymous"></script>




</asp:Content>


