<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AddProject.aspx.cs" Inherits="HRMS_Main.AddProject" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

      <style>
     body {
         background-color: #f8f9fa;
         color: #202c4b;
     }

     .add-project-page {
         padding: 16px;
     }

     .add-project-card,
     .add-project-card .form-control,
     .add-project-card .form-select {
         border-color: #e5e7eb;
     }

     .add-project-card .form-label {
         margin-bottom: 4px;
     }

     .add-project-card .project-orange {
         --bs-btn-color: #fff;
         --bs-btn-bg: #f26522;
         --bs-btn-border-color: #f26522;
         --bs-btn-hover-color: #fff;
         --bs-btn-hover-bg: #d95117;
         --bs-btn-hover-border-color: #d95117;
         --bs-btn-active-color: #fff;
         --bs-btn-active-bg: #d95117;
         --bs-btn-active-border-color: #d95117;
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



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="ContentPageToken" runat="server" />
    <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static" Text="Sign out"
        CssClass="d-none" CausesValidation="false" OnClick="SignOut_Click" />

     <main class="add-project-page">
     <section class="card add-project-card">
         <div class="card-body">
             <h1 id="projectFormTitle" runat="server" class="h5 mb-3">Add Project</h1>

             <div class="mb-2">
                 <asp:Label runat="server" AssociatedControlID="txtProjectName"
                     CssClass="form-label" Text="Project Name" />
                 <asp:TextBox ID="txtProjectName" runat="server"
                     CssClass="form-control form-control-sm" MaxLength="255" />
             </div>

             <div class="mb-2">
                 <asp:Label runat="server" AssociatedControlID="txtClientName"
                     CssClass="form-label" Text="Client Name" />
                 <asp:TextBox ID="txtClientName" runat="server"
                     CssClass="form-control form-control-sm" MaxLength="255" />
             </div>

             <div class="mb-2">
                 <asp:Label runat="server" AssociatedControlID="txtDescription"
                     CssClass="form-label" Text="Description" />
                 <asp:TextBox ID="txtDescription" runat="server"
                     CssClass="form-control form-control-sm" TextMode="MultiLine" Rows="4" />
             </div>

             <div class="mb-2">
                 <asp:Label runat="server" AssociatedControlID="txtStartDate"
                     CssClass="form-label" Text="Start Date" />
                 <asp:TextBox ID="txtStartDate" runat="server"
                     CssClass="form-control form-control-sm" TextMode="Date" />
             </div>

             <div class="mb-2">
                 <asp:Label runat="server" AssociatedControlID="txtEndDate"
                     CssClass="form-label" Text="End Date" />
                 <asp:TextBox ID="txtEndDate" runat="server"
                     CssClass="form-control form-control-sm" TextMode="Date" />
             </div>

             <div class="mb-2">
                 <asp:Label runat="server" AssociatedControlID="ddlPriority"
                     CssClass="form-label" Text="Priority" />
                 <asp:DropDownList ID="ddlPriority" runat="server"
                     CssClass="form-select form-select-sm">
                     <asp:ListItem Text="Select Priority" Value="" />
                     <asp:ListItem Text="High" Value="High" />
                     <asp:ListItem Text="Medium" Value="Medium" />
                     <asp:ListItem Text="Low" Value="Low" />
                 </asp:DropDownList>
             </div>

             <div class="mb-2">
                 <asp:Label runat="server" AssociatedControlID="txtProjectValue"
                     CssClass="form-label" Text="Project Value" />
                 <asp:TextBox ID="txtProjectValue" runat="server"
                     CssClass="form-control form-control-sm" inputmode="decimal" />
             </div>

             <div class="mb-2">
                 <asp:Label runat="server" AssociatedControlID="ddlPriceType"
                     CssClass="form-label" Text="Price Type" />
                 <asp:DropDownList ID="ddlPriceType" runat="server"
                     CssClass="form-select form-select-sm">
                     <asp:ListItem Text="Select Currency Type" Value="" />
                     <asp:ListItem Text="INR" Value="INR" />
                     <asp:ListItem Text="USD" Value="USD" />
                     <asp:ListItem Text="EUR" Value="EUR" />
                 </asp:DropDownList>
             </div>

             <div class="mb-2">
                 <asp:Label runat="server" AssociatedControlID="ddlStatus"
                     CssClass="form-label" Text="Status" />
                 <asp:DropDownList ID="ddlStatus" runat="server"
                     CssClass="form-select form-select-sm">
                     <asp:ListItem Text="Select Status" Value="" />
                     <asp:ListItem Text="Active" Value="Active" />
                     <asp:ListItem Text="Inactive" Value="Inactive" />
                 </asp:DropDownList>
             </div>

             <div class="mb-3">
                 <label class="form-label d-block" id="teamMembersLabel">Team Members</label>

                 <div class="dropdown">
                     <button type="button" id="teamMembersButton"
                         class="btn btn-outline-secondary dropdown-toggle"
                         data-bs-toggle="dropdown" data-bs-auto-close="outside"
                         aria-expanded="false" aria-describedby="teamMembersLabel">
                         Select Team Members
       
                     </button>

                     <div class="dropdown-menu p-3"
                         aria-labelledby="teamMembersButton"
                         style="max-height: 240px; overflow-y: auto;">
                         <asp:CheckBoxList ID="cblTeamMembers" runat="server"
                             RepeatLayout="Flow" CssClass="d-block" />
                     </div>
                 </div>
             </div>

             <div class="mb-2">
                 <asp:Label runat="server" AssociatedControlID="txtManagerName"
                     CssClass="form-label" Text="Manager Name" />
                 <asp:TextBox ID="txtManagerName" runat="server"
                     CssClass="form-control form-control-sm" />
             </div>

             <div class="mb-3">
                 <asp:Label runat="server" AssociatedControlID="fuProjectLogo"
                     CssClass="form-label" Text="Upload Project Logo" />
                 <asp:FileUpload ID="fuProjectLogo" runat="server"
                     CssClass="form-control" accept=".png,.jpg,.jpeg" />
             </div>

             <div class="mb-3">
                 <asp:Label runat="server" AssociatedControlID="fuProjectFile"
                     CssClass="form-label" Text="Upload File" />
                 <asp:FileUpload ID="fuProjectFile" runat="server"
                     CssClass="form-control" accept=".pdf" />
             </div>

             <div class="text-end">
                 <asp:Label ID="lblSaveError" runat="server"
                     CssClass="text-danger me-2" role="alert" />

                 <asp:Button ID="btnSaveProject" runat="server" Text="Save"
                     CssClass="btn btn-sm project-orange"
                     OnClick="btnSaveProject_Click" />
             </div>
         </div>
     </section>
 </main>

</asp:Content>
