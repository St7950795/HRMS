# HRMS

Group 3 - Project 1

## Run locally

Open `HRMS_Main.slnx` in Visual Studio and start IIS Express over HTTPS. Open `https://localhost:44344/login.aspx` and sign in with an active account from the restored Pulse360 database. Admin, Manager, and Employee accounts open `admin.aspx`, `manager.aspx`, and `employee.aspx` respectively.

The `Hrms` connection in `Web.config` points to Pulse360's live `Pulse360_FinalDb` database. Dashboard data and changes are shared with Pulse360. `HrmsCredentials` points to `HRMS_Pulse360` for salted password hashes. HRMS checks the user ID, email, active status, and role in the live database. The separate credentials store keeps the existing Pulse360 password format independent. Update `Pulse360ImageRoot` if you move Pulse360's `wwwroot` folder.

Install the stored procedures in both databases before starting the site. From the project folder, run the following command or open `Sql/HrmsProcedures.sql` in SQL Server Management Studio with the HRMS database selected. The script can be run again to update the procedures.

```powershell
sqlcmd -b -S '(localdb)\MSSQLLocalDB' -E -d Pulse360_FinalDb -i .\Sql\HrmsProcedures.sql
sqlcmd -b -S '(localdb)\MSSQLLocalDB' -E -d HRMS_Pulse360 -i .\Sql\HrmsProcedures.sql
```

Password sign-in accepts salted PBKDF2-SHA256 hashes. After restoring the original plaintext-password backup, build the project, install the stored procedures, then run `Sql/HashLegacyPasswords.ps1` against the HRMS database copy. Run the password migration only on the HRMS credentials copy. New accounts need a matching hash in that copy before they can use password sign-in in HRMS.

For Google sign-in, set `HRMS_GOOGLE_CLIENT_ID` and `HRMS_GOOGLE_CLIENT_SECRET` in the IIS process environment. Register the HTTPS callback from `GoogleRedirectUri` with the Google OAuth client. The verified Gmail address must match an active HRMS account.

Dashboards require an active sign-in session. Signing out or letting the session expire returns you to the login page. Managers see records for their own department. Employees see their own attendance and leave, plus assigned projects and tasks.

## Follow a request

The `.aspx` pages use Web Forms controls such as `asp:TextBox`, `asp:DropDownList`, `asp:Button`, and `asp:Repeater`. Page event handlers pass control values to `HrmsController`, which calls `IAuthService` or `IDashboardService`. The service implementations call the stored procedures using `CommandType.StoredProcedure`. Form input models are in `Models`, and the dashboard's display data is in `ViewModels`.

For example, **Submit Request** raises `RequestLeave_Click`. The handler passes the selected leave type, dates, and reason to `HrmsController.RequestLeave`. The controller builds a `LeaveForm` and calls `IDashboardService.RequestLeave`. Its implementation runs `dbo.Hrms_RequestLeave`.

