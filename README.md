# HRMS

ASP.NET Web Forms application for Admin, Manager, and Employee users.

## Set up a development copy

### Fresh clone with all modules

No database backup, SQL Server Management Studio, or sqlcmd is needed. Install Visual Studio 2026 on Windows with **ASP.NET and web development**, IIS Express, the **.NET Framework 4.7.2** targeting pack, and **SQL Server Express LocalDB** (2019 or newer, default MSSQLLocalDB instance).

1. Clone the repository and open Windows PowerShell in the folder containing **HRMS_Main.slnx**.
2. Run the following command once per checkout.

   ~~~powershell
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Setup-Development.ps1
   ~~~

3. Save the random password printed at the end. It works for all three local development accounts.
4. Open **HRMS_Main.slnx**, restore NuGet packages, and launch IIS Express. Open **https://localhost:44344/login.aspx** using the HTTPS port shown by Visual Studio.

| Role | Email |
| --- | --- |
| Admin | admin@example.test |
| Manager | manager@example.test |
| Employee | employee@example.test |

The installer creates a separate HRMS_Demo database on your Windows account, runs the schema and module scripts, adds fictional records, and writes the ignored **Web.Local.config**. The data includes an organization, department, designations, leave balances, a project, task, event, training, and payroll examples. You can create tickets, upload documents, and enter transactions in the app. Keep the checkout writable for local uploads. Google sign-in and email delivery require separate provider credentials.

**Already have Web.Local.config?** The installer stops to protect your settings. To switch from the earlier login-only demo or start again with a new password, stop IIS Express and rename that file to a safe location outside the repository. Run the installer again. Your old database stays intact. Restore the previous file to reconnect to it.

**LocalDB connection fails?** Run **SqlLocalDB info** under the same Windows account as Visual Studio. If LocalDB is installed but the default instance is missing, run **SqlLocalDB create MSSQLLocalDB -s**. For an existing instance, use **SqlLocalDB start MSSQLLocalDB**.

### Optional setup for an existing Pulse360 database

Skip the following manual database instructions if you ran **Setup-Development.ps1**. They are for developers who need an existing dataset.

1. Open the solution and restore NuGet packages.
2. Connect to a compatible local Pulse360 database with the base tables and existing user accounts.
3. Copy the example settings file per checkout.

   ~~~powershell
   Copy-Item .\Web.Local.example.config .\Web.Local.config
   ~~~

   Edit **HrmsConnectionString** in **Web.Local.config**. Set **Data Source** to your instance (for example, **(localdb)\MSSQLLocalDB** or **.\SQLEXPRESS**) and **Initial Catalog** to the database you restored. With Windows authentication, grant your Windows user access to that database. Everyone can use the same database name on separate local instances. When the local settings file is absent, the app uses **Pulse360_FinalDb** in LocalDB. If you have Pulse360 uploads locally, set **Pulse360ImageRoot** to the Pulse360 wwwroot folder. The app otherwise uses its bundled fallback images.

4. Install **St/HrmsProcedures.sql** in the working database. It creates the HRMS credential table and installs login and dashboard procedures. With sqlcmd, substitute your server and database names below.

   ~~~powershell
   sqlcmd -b -S '(localdb)\MSSQLLocalDB' -E -d Pulse360_FinalDb -i .\St\HrmsProcedures.sql
   ~~~

5. Build the solution. If the existing **HRMS_Pulse360** credentials database is on the same instance, import its PBKDF2-SHA256 hashes once. The import matches user IDs and emails and keeps current HRMS credentials for matching accounts.

   ~~~powershell
   sqlcmd -b -S '(localdb)\MSSQLLocalDB' -E -d Pulse360_FinalDb -i .\St\ImportHrmsCredentials.sql
   ~~~

   Use **St/HashLegacyPasswords.ps1** in Windows PowerShell if your source database has a different name. For a confirmed plaintext development backup, pass its name as **-SourceDatabase** and add **-AllowPlaintextDevelopmentPasswords** to derive hashes for HRMS. The working database can serve as the source if it contains that backup. Password sign-in uses **dbo.HrmsPasswordCredentials** and an active account in **dbo.User** in the working database.

6. Start **IIS Express** and open **https://localhost:44344/login.aspx**, or use the HTTPS URL Visual Studio opens. Sign in with a development account and check the dashboard matches its role.

For optional Google sign-in, set **HRMS_GOOGLE_CLIENT_ID** and **HRMS_GOOGLE_CLIENT_SECRET** in the IIS Express process environment. Register the HTTPS callback in Google and override **GoogleRedirectUri** in Web.Local.config if you use a different HTTPS port. The verified Google email must match an active account.

#### Events, training, and documents

Install **Sql/MaithaliModules.sql** in the working Pulse360 database configured by **HrmsConnectionString**. The script creates the module tables and procedures and can be run again. It requires the existing Pulse360 user and role tables.

~~~powershell
sqlcmd -b -S '(localdb)\MSSQLLocalDB' -E -d Pulse360_FinalDb -i .\Sql\MaithaliModules.sql
~~~

Admins can manage events, trainers, training, and admin documents from the sidebar. Employees can check the event calendar and manage their own documents. Give the application identity write access to **App_Data** for local file uploads.

#### Tickets and personnel records

Install the following scripts in the working Pulse360 database configured by **HrmsConnectionString**. The ticket procedures require the workflow columns shown in **Sql/DevelopmentSchema.sql**. Reinstall **Sql/Tickets_Procedures.sql** when upgrading to the signed-in ticket assignment changes.

~~~powershell
$server = '(localdb)\MSSQLLocalDB'
$database = 'Pulse360_FinalDb'
foreach ($script in 'Tickets_Procedures.sql', 'Promotion.sql', 'Resignation.sql', 'Termination.sql') {
    sqlcmd -b -S $server -E -d $database -i (Join-Path .\Sql $script)
    if ($LASTEXITCODE -ne 0) { throw "Failed to install $script." }
}
~~~

Admins can manage tickets, promotions, resignations, and terminations in the sidebar. Managers see tickets in their department according to ticket visibility. Employees see tickets they raised or were assigned. Attachments are stored under **App_Data** and served through the protected ticket page. Optional personnel notifications require **HRMS_SMTP_EMAIL** and **HRMS_SMTP_PASSWORD** in the IIS process environment.

#### Projects, tasks, attendance, leave, and payroll

Install Nishant’s project and task procedures and Varun’s attendance, leave, timesheet, and payroll procedures in the working Pulse360 database.

~~~powershell
$server = '(localdb)\MSSQLLocalDB'
$database = 'Pulse360_FinalDb'
foreach ($script in 'SQL(nishant).sql', 'sql2(nishant).sql', 'VarunModules.sql') {
    sqlcmd -b -S $server -E -d $database -i (Join-Path .\Sql $script)
    if ($LASTEXITCODE -ne 0) { throw "Failed to install $script." }
}
~~~

**Sql/Submitted** contains the original teammate submissions for reference. Use the installers in **Sql** for setup. They resolve duplicate definitions and omit sample commands that would change data.

## Add a protected Web Forms page

1. In Visual Studio, right-click **HRMS_Main** and choose **Add → New Item → Web Form with Master Page**. Add the page at the project root so existing master assets resolve. Choose the master that matches the intended role.

   | Role | Master page |
   | --- | --- |
   | Admin | Admin.Master |
   | Manager | Manager.Master |
   | Employee | Employee.Master |

2. Keep the generated Page directive and designer file. In the code-behind, inherit from **HRMS_Main.Controllers.DashboardPage** and override **RequiredRole**. For example, in **Training.aspx.cs** for an Admin page:

   ~~~csharp
   namespace HRMS_Main
   {
       public partial class Training : Controllers.DashboardPage
       {
           protected override string RequiredRole => "Admin";
       }
   }
   ~~~

   DashboardPage checks the account and role before the page's load and postback handlers run. Keep the token and sign-out button in **ContentPlaceHolder1** so the master page menu can sign out. Add your feature controls alongside them.

   ~~~aspx
   <asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
       <asp:HiddenField ID="ContentPageToken" runat="server" />
       <asp:Button ID="DashboardLogout" runat="server" ClientIDMode="Static"
           Text="Sign out" OnClick="SignOut_Click" />
       <h2>Training</h2>
   </asp:Content>
   ~~~

3. Add the link under the matching role in **Controls/HrmsSidebar.ascx**.

   ~~~aspx
   <a href="<%: ResolveUrl("~/Training.aspx") %>">Training</a>
   ~~~

   Keep database calls in a service. Use **Database.Open()** so the service picks up the developer's local connection. Check in any SQL changes as a script teammates can apply locally.
4. Build and open the new page directly. Try its assigned role, a different role, and a signed-out session. Verify the page's postback actions and logout.

## Work together on GitHub

The repository owner invites the five teammates from the GitHub repository's **Settings → Collaborators** page. Each teammate accepts the invitation, clones **https://github.com/St7950795/HRMS**, and completes the local setup above.

Start each feature from the latest default branch. Create a feature branch with a command such as **git switch -c feature/training**. Commit the new .aspx, .aspx.cs, .aspx.designer.cs, project file changes, and any SQL scripts. Push the branch and open a pull request. After merging, teammates pull the latest default branch and apply any new SQL scripts to their local databases.

Share approved development data separately from Git. Web.Local.config, Visual Studio user settings, and common database backup and data files are ignored. Check **git status** before committing.
