<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="HRMS_Main.WebForm1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">



    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@4.0.0/dist/css/bootstrap.min.css" integrity="sha384-Gn5384xqQ1aoWXA+058RXPxPg6fy4IWvTNh0E263XmFcJlSAwiGgFAW/dAiS6JXm" crossorigin="anonymous">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h1>this is a webform</h1>


    <!-- Main Calendar Content -->
    <div style="display: flex; flex-direction: row; align-items: flex-start; gap: 30px; width: 100%; margin-top: 20px;">

        <!-- Calendar -->
        <div style="border: 1px solid black; width: 65%; padding: 10px;">

            <asp:Calendar ID="Calendar1" runat="server"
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

            <!-- Add Event Button -->
            <asp:Button ID="Button1"
                runat="server"
                Text="+ Add Event"
                data-toggle="modal"
                data-target="#exampleModal"
                OnClientClick="return false;"
                Style="width: 100%; height: 55px; background-color: darkorange; color: white; border: none; border-radius: 5px; font-size: 18px; font-weight: bold; cursor: pointer; margin-bottom: 20px;" />

            <!-- Modal -->
            <div class="modal fade" id="exampleModal" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true">
                <div class="modal-dialog" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title" id="exampleModalLabel">Modal title</h5>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="modal-body">


                            <form>
                                <div class="form-group">
                                    
                                    <label for="Date">Event Title</label>
                                    <asp:TextBox ID="TextBox1" class="form-control"  runat="server"></asp:TextBox>
                                    
                                    
                                </div>
                                <div class="form-group">
                                    <label for="Date">Date</label>
                                    <asp:TextBox ID="TextBox2" class="form-control"  runat="server" TextMode="Date"></asp:TextBox>
                                    
                                </div>
                                <div class="form-check">
                                
                                  <label class="form-check-label" for="eventtype">Event Type</label>

                                    <asp:DropDownList ID="DropDownList1" runat="server"></asp:DropDownList>

                                </div>
                                <button type="submit" class="btn btn-primary">Submit</button>
                            </form>


                        </div>
                        
                    </div>
                </div>
            </div>








            <!-- Events Repeater -->
            <asp:Repeater ID="Repeater1" runat="server">

                <ItemTemplate>

                    <div style="border: 1px solid #ddd; border-left: 5px solid #007bff; padding: 15px; margin-bottom: 12px; border-radius: 5px; background-color: #f8f9fa;">

                        <h4 style="margin: 0 0 8px 0; color: #333;">
                            <%# Eval("Eventtitle") %>
                    </h4>

                        <p style="margin: 5px 0; color: #666;">
                            Date: <%# Eval("date") %>
                        </p>

                        <p style="margin: 5px 0; color: #666;">
                            Type: <%# Eval("eventtype") %>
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


