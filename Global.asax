<%@ Application Language="C#" %>
<%@ Import Namespace="System.Web.Routing" %>
<script runat="server">
    private static readonly string[] Pages = {
        "login.aspx", "admin.aspx", "manager.aspx", "employee.aspx",
        "departments.aspx", "AddRole.aspx", "AddDesignation.aspx", "EmployeeDetails.aspx"
    };

    protected void Application_Start(object sender, EventArgs e)
    {
        // Keep public URLs at the application root for existing links and postbacks.
        var routes = RouteTable.Routes;
        routes.MapPageRoute("Home", "", "~/St/login.aspx");
        foreach (var page in Pages)
            routes.MapPageRoute(page, page, "~/St/" + page);
    }

    // A direct folder URL would resolve relative assets under St.
    protected void Application_BeginRequest(object sender, EventArgs e)
    {
        var path = Request.AppRelativeCurrentExecutionFilePath;
        if (!path.StartsWith("~/St/", StringComparison.OrdinalIgnoreCase)) return;

        foreach (var page in Pages)
        {
            if (!path.Equals("~/St/" + page, StringComparison.OrdinalIgnoreCase)) continue;
            Response.Redirect(VirtualPathUtility.ToAbsolute("~/" + page) + Request.Url.Query, false);
            CompleteRequest();
            return;
        }
    }
</script>
