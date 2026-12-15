using System;
using System.Data;
using System.Web.UI.WebControls;
using HRMS_Main.Controllers;
using HRMS_Main.Services;

namespace HRMS_Main
{
    public partial class OrganizationList : DashboardPage
    {
        protected override string RequiredRole => "Admin";

        protected Repeater OrganizationRows;
        protected PlaceHolder EmptyOrganizations;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            var organizations = new DataTable();
            using (var connection = Database.Open())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"SELECT OrganizationName, OrganizationDescription, OrganizationAddress,
                                               OrganizationPhone, OrganizationEmail
                                        FROM dbo.Organization
                                        ORDER BY OrganizationName, OrganizationId";
                using (var reader = command.ExecuteReader())
                    organizations.Load(reader);
            }

            OrganizationRows.DataSource = organizations;
            OrganizationRows.DataBind();
            EmptyOrganizations.Visible = organizations.Rows.Count == 0;
        }
    }
}
