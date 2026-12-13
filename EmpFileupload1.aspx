<%@ Page Title="" Language="C#" MasterPageFile="~/Employee.Master" AutoEventWireup="true" CodeBehind="EmpFileupload1.aspx.cs" Inherits="HRMS_Main.EmpFileupload1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

     <style>
      .upload-card {
          background: white;
          border: 1px solid #ddd;
          border-radius: 7px;
          margin-top: 40px;
      }

      .upload-header {
          padding: 20px 25px;
          border-bottom: 1px solid #ddd;
          font-size: 20px;
          font-weight: bold;
      }

      .upload-body {
          padding: 35px 40px 25px;
      }

      .upload-row {
          display: flex;
          gap: 30px;
          align-items: center;
          margin-top: 18px;
      }

      .upload-row input {
          height: 48px;
      }

      .upload-row .document-name {
          flex: 1;
          min-width: 0;
      }

      .upload-row .file-control {
          flex: 1;
          min-width: 0;
      }

      .orange-btn {
          background: #f26522;
          color: white;
          border: none;
          border-radius: 6px;
          padding: 12px 18px;
      }

      .orange-btn:hover {
          background: #e85a18;
          color: white;
      }

      .upload-actions {
          display: flex;
          gap: 10px;
          align-items: center;
      }

      @media(max-width: 768px) {
          .upload-row {
              flex-direction: column;
              align-items: stretch;
              gap: 12px;
          }

          .upload-actions {
              justify-content: flex-end;
          }

          .upload-body {
              padding: 20px;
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

        <div class="page-breadcrumb mb-4">

            <h2>File Upload</h2>

            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item">Employee</li>
                    <li class="breadcrumb-item active">File Upload</li>
                </ol>
            </nav>

        </div>


        <div class="upload-card">

            <div class="upload-header">
                File Upload
            </div>


            <div class="upload-body">

                

                <div id="uploadContainer" ClientIDMode="Static">

                    <div class="upload-row">

                        <input type="text"
                            name="documentNames"
                            class="form-control document-name"
                            placeholder="Document Name" />

                        <input type="file"
                            name="documents"
                            class="form-control file-control" />

                        <div class="upload-actions">

                            <button type="button"
                                class="orange-btn"
                                onclick="addRow()">

                                <i class="fa fa-plus"></i>

                            </button>

                            <button type="button"
                                class="btn"
                                onclick="removeRow(this)">

                                <i class="fa fa-trash"></i>

                            </button>

                        </div>

                    </div>

                </div>


                <div class="mt-4">

                    <asp:Button ID="btnSave" runat="server"
                        Text="Save"
                        CssClass="orange-btn"
                        OnClick="btnSave_Click" />

                </div>

            </div>

        </div>

    </div>


    <script>

function addRow() {

    var container = document.getElementById("uploadContainer");

    if (!container) {
        alert("Upload container not found!");
        return;
    }

    var newRow = document.createElement("div");

    newRow.className = "upload-row";

    newRow.innerHTML = `
                <input type="text"
                    name="documentNames"
                    class="form-control document-name"
                    placeholder="Document Name" />

                <input type="file"
                    name="documents"
                    class="form-control file-control" />

                <div class="upload-actions">

                    <button type="button"
                        class="orange-btn"
                        onclick="addRow()">

                        <i class="fa fa-plus"></i>

                    </button>

                    <button type="button"
                        class="btn"
                        onclick="removeRow(this)">

                        <i class="fa fa-trash"></i>

                    </button>

                </div>
            `;

    container.appendChild(newRow);

}


function removeRow(button) {

    var container = document.getElementById("uploadContainer");

    if (!container) {
        alert("Upload container not found!");
        return;
    }

    var row = button.parentElement.parentElement;

    if (container.children.length > 1) {

        container.removeChild(row);

    }
    else {

        alert("At least one document is required.");

    }
}
</script>
</asp:Content>
