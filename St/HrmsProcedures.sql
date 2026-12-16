-- Install in the Pulse360 schema database configured by the Hrms connection string.

IF OBJECT_ID(N'dbo.HrmsPasswordCredentials', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HrmsPasswordCredentials
    (
        UserId int NOT NULL PRIMARY KEY REFERENCES dbo.[User](UserId) ON DELETE CASCADE,
        Email nvarchar(256) NOT NULL,
        PasswordHash nvarchar(512) NOT NULL
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_FindIdentity
    @email nvarchar(256), @id int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UserId, CONCAT(u.FirstName, ' ', u.LastName), u.Email, r.RoleName, u.DepartmentId
    FROM dbo.[User] u JOIN dbo.[Role] r ON r.RoleId = u.RoleId
    WHERE u.Status = 'Active' AND r.RoleName IN ('Admin','Manager','Employee','User')
        AND ((@id IS NOT NULL AND u.UserId = @id) OR (@id IS NULL AND u.Email = @email));
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_FindPasswordHash
    @id int, @email nvarchar(256)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.PasswordHash
    FROM dbo.HrmsPasswordCredentials c
    JOIN dbo.[User] u ON u.UserId = c.UserId AND u.Email = c.Email
    WHERE c.UserId = @id AND c.Email = @email AND u.Status = 'Active';
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_UpgradePassword
    @id int, @hash nvarchar(max), @old nvarchar(max)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.HrmsPasswordCredentials SET PasswordHash=@hash
    WHERE UserId=@id AND @hash LIKE 'pbkdf2-sha256:%'
        AND CONVERT(varbinary(max),PasswordHash)=CONVERT(varbinary(max),@old);
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_LoadBrand
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (1) OrganizationName, OrganizationLogo
    FROM dbo.Organization ORDER BY OrganizationId DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_ListPeople
    @id int, @role nvarchar(20), @department int, @start date, @end date
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UserId, CONCAT(u.FirstName,' ',u.LastName),
    u.Email,u.PhoneNumber,COALESCE(d.Name,''),COALESCE(g.Name,''),u.DateOfJoining,u.ProfilePicture
    FROM dbo.[User] u LEFT JOIN dbo.Departments d ON d.DepartmentId=u.DepartmentId
    LEFT JOIN dbo.Designations g ON g.DesignationId=u.DesignationtId WHERE (@role='Admin' OR u.UserId=@id OR
    (@role='Manager' AND u.DepartmentId=@department)) AND u.Status='Active' ORDER BY u.FirstName,u.LastName;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_FindProfile
    @id int, @role nvarchar(20), @department int, @profile int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UserId, CONCAT(u.FirstName,' ',u.LastName),
    u.Email,u.PhoneNumber,COALESCE(d.Name,''),COALESCE(g.Name,''),u.DateOfJoining,u.ProfilePicture
    FROM dbo.[User] u LEFT JOIN dbo.Departments d ON d.DepartmentId=u.DepartmentId
    LEFT JOIN dbo.Designations g ON g.DesignationId=u.DesignationtId WHERE (@role='Admin' OR u.UserId=@id OR
    (@role='Manager' AND u.DepartmentId=@department)) AND u.UserId=@profile AND u.Status='Active';
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_ListProjects
    @id int, @role nvarchar(20), @department int, @start date, @end date
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (100) p.ProjectId,p.ProjectName,p.ManagerName,p.EndDate,p.Status,p.LogoPath
    FROM dbo.AllProjects p WHERE (@role='Admin' OR EXISTS
    (SELECT 1 FROM dbo.ProjectsUser m JOIN dbo.[User] u ON u.UserId=m.UsersUserId
        WHERE m.ProjectsProjectId=p.ProjectId AND (@role='Admin' OR u.UserId=@id OR
    (@role='Manager' AND u.DepartmentId=@department)))) ORDER BY p.EndDate,p.ProjectId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_FindProject
    @id int, @role nvarchar(20), @department int, @project int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (100) p.ProjectId,p.ProjectName,p.ManagerName,p.EndDate,p.Status,p.LogoPath
    FROM dbo.AllProjects p WHERE (@role='Admin' OR EXISTS
    (SELECT 1 FROM dbo.ProjectsUser m JOIN dbo.[User] u ON u.UserId=m.UsersUserId
        WHERE m.ProjectsProjectId=p.ProjectId AND (@role='Admin' OR u.UserId=@id OR
    (@role='Manager' AND u.DepartmentId=@department)))) AND p.ProjectId=@project;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_ListAttendance
    @id int, @role nvarchar(20), @department int, @start date, @end date
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (100) CONCAT(u.FirstName,' ',u.LastName),
            a.[Date],a.CheckIn,a.CheckOut,a.WorkingHours,a.Status
            FROM dbo.Attendance a JOIN dbo.[User] u ON u.UserId=a.UserId
            WHERE a.[Date]>=@start AND a.[Date]<@end AND (@role='Admin' OR u.UserId=@id OR
    (@role='Manager' AND u.DepartmentId=@department)) ORDER BY a.[Date] DESC,a.AttendanceId DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_ListLeave
    @id int, @role nvarchar(20), @department int, @start date, @end date
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (100) l.LeaveRequestId,l.UserId,
            CONCAT(u.FirstName,' ',u.LastName),t.LeaveType,l.StartDate,l.EndDate,l.NumberOfDays,l.Status
            FROM dbo.LeaveRequests l JOIN dbo.[User] u ON u.UserId=l.UserId
            JOIN dbo.MasterLeaveTypes t ON t.LeaveTypeId=l.LeaveTypeId
            WHERE l.StartDate<@end AND l.EndDate>=@start AND (@role='Admin' OR u.UserId=@id OR
    (@role='Manager' AND u.DepartmentId=@department)) ORDER BY l.StartDate DESC,l.LeaveRequestId DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_ListLeaveTypes
    @id int, @role nvarchar(20), @department int, @start date, @end date
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DISTINCT t.LeaveTypeId,t.LeaveType
    FROM dbo.MasterLeaveTypes t JOIN dbo.LeaveBalances b ON b.LeaveTypeId=t.LeaveTypeId
    WHERE b.UserId=@id ORDER BY t.LeaveType;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_LeaveBalance
    @id int, @role nvarchar(20), @department int, @start date, @end date
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COALESCE(SUM(TotalLeaves),0),COALESCE(SUM(UsedLeaves),0)
    FROM dbo.LeaveBalances WHERE UserId=@id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_ListTasks
    @id int, @role nvarchar(20), @department int, @start date, @end date
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (100) t.TaskId,t.Title,p.ProjectName,t.Deadline,t.Status
            FROM dbo.Task t JOIN dbo.AllProjects p ON p.ProjectId=t.ProjectId
            WHERE @role='Admin' OR EXISTS (SELECT 1 FROM dbo.Taskmember m JOIN dbo.[User] u ON u.UserId=m.UserId
              WHERE m.TaskId=t.TaskId AND (@role='Admin' OR u.UserId=@id OR
    (@role='Manager' AND u.DepartmentId=@department))) ORDER BY t.Deadline,t.TaskId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_AddProject
    @name nvarchar(150), @client nvarchar(150), @description nvarchar(1000), @start date, @deadline date
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.AllProjects
    (ProjectName,ClientName,Description,StartDate,EndDate,Priority,ProjectValue,PriceType,FilePath,LogoPath,Status,ManagerName)
    VALUES (@name,@client,@description,@start,@deadline,'Medium',0,'','','','Active','')
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_RequestLeave
    @id int, @type int, @from date, @to date, @reason nvarchar(1000)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @days int=DATEDIFF(day,@from,@to)+1;
    SELECT @days=@days-COUNT(DISTINCT TRY_CONVERT(date,e.Date))
    FROM dbo.Events e JOIN dbo.EventTypes t ON t.Id=e.EventTypeId
    WHERE e.Status='Active' AND t.Name='Holiday' AND TRY_CONVERT(date,e.Date) BETWEEN @from AND @to;
    IF @days>0 AND EXISTS (SELECT 1 FROM dbo.LeaveBalances WHERE UserId=@id
        AND LeaveTypeId=@type AND TotalLeaves-UsedLeaves>=@days)
        AND NOT EXISTS (SELECT 1 FROM dbo.LeaveRequests WHERE UserId=@id
            AND Status IN ('Pending','Approved') AND StartDate<=@to AND EndDate>=@from)
    BEGIN
        INSERT dbo.LeaveRequests (UserId,LeaveTypeId,StartDate,EndDate,NumberOfDays,Reason,ApprovedBy,Status,StatusHistory)
        VALUES (@id,@type,@from,@to,@days,@reason,'','Pending','Submitted');
        SELECT 1;
    END
    ELSE SELECT 0;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_DecideLeave
    @id int, @role nvarchar(20), @department int, @leave int, @approve bit, @status nvarchar(10), @reviewer nvarchar(256)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @employee int,@type int,@days int;
    SELECT @employee=l.UserId,@type=l.LeaveTypeId,@days=l.NumberOfDays
    FROM dbo.LeaveRequests l WITH (UPDLOCK) JOIN dbo.[User] u ON u.UserId=l.UserId
    WHERE l.LeaveRequestId=@leave AND l.Status='Pending' AND u.UserId<>@id
        AND (@role='Admin' OR (@role='Manager' AND u.DepartmentId=@department));
    IF @employee IS NULL BEGIN SELECT 0; RETURN; END;
    IF @approve=1
    BEGIN
        IF @days<=0 BEGIN SELECT 0; RETURN; END;
        UPDATE dbo.LeaveBalances SET UsedLeaves=UsedLeaves+@days WHERE LeaveBalanceId=(
            SELECT TOP (1) LeaveBalanceId FROM dbo.LeaveBalances WITH (UPDLOCK)
            WHERE UserId=@employee AND LeaveTypeId=@type AND TotalLeaves-UsedLeaves>=@days ORDER BY LeaveBalanceId);
        IF @@ROWCOUNT<>1 BEGIN SELECT 0; RETURN; END;
    END;
    UPDATE dbo.LeaveRequests SET Status=@status,ApprovedBy=@reviewer,
        StatusHistory=CONCAT(StatusHistory,CHAR(10),@status,' on ',CONVERT(nvarchar(19),SYSDATETIME(),120))
        WHERE LeaveRequestId=@leave;
    SELECT 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_RecordAttendance
    @id int, @today date, @now datetime2, @out bit
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @attendance int;
    SELECT TOP (1) @attendance=AttendanceId FROM dbo.Attendance WITH (UPDLOCK)
        WHERE UserId=@id AND [Date]>=@today AND [Date]<DATEADD(day,1,@today) ORDER BY AttendanceId DESC;
    IF @out=1
        UPDATE dbo.Attendance SET CheckOut=@now,
            WorkingHours=DATEDIFF(second,CheckIn,@now)/3600.0,
            ProductionHours=CASE WHEN DATEDIFF(second,CheckIn,@now)/3600.0>BreakHours
                THEN DATEDIFF(second,CheckIn,@now)/3600.0-BreakHours ELSE 0 END
        WHERE AttendanceId=@attendance AND CheckOut IS NULL AND CheckIn<=@now;
    ELSE IF @attendance IS NULL
        INSERT dbo.Attendance (UserId,[Date],CheckIn,WorkingHours,ProductionHours,OvertimeHours,BreakHours,Late,Status)
        VALUES (@id,@today,@now,0,0,0,0,0,'Present');
    ELSE
        UPDATE dbo.Attendance SET CheckIn=@now,Status='Present'
        WHERE AttendanceId=@attendance AND CheckIn IS NULL AND CheckOut IS NULL;
    SELECT @@ROWCOUNT;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_CompleteTask
    @id int, @role nvarchar(20), @department int, @task int
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE t SET Status='Completed' FROM dbo.Task t
                    WHERE t.TaskId=@task AND t.Status<>'Completed' AND
                    (@role='Admin' OR EXISTS (SELECT 1 FROM dbo.Taskmember m JOIN dbo.[User] u ON u.UserId=m.UserId
                    WHERE m.TaskId=t.TaskId AND (@role='Admin' OR u.UserId=@id OR
                (@role='Manager' AND u.DepartmentId=@department))));
    SELECT @@ROWCOUNT;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_ListDepartments
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Name, Status FROM dbo.Departments ORDER BY Name;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_AddDepartment
    @name nvarchar(150), @createdBy nvarchar(256)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Departments WITH (UPDLOCK) WHERE Name = @name)
    BEGIN
        SELECT 0;
        RETURN;
    END;
    INSERT dbo.Departments (Name, NoOfEmployee, Status, CreatedAt, CreatedBy)
    VALUES (@name, 0, 'Active', SYSDATETIME(), @createdBy);
    SELECT 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_AdminDashboardSummary
    @id int, @role nvarchar(20), @department int, @start date, @end date
AS
BEGIN
    SET NOCOUNT ON;
    IF @role <> 'Admin'
        RETURN;

    SELECT a.Records, a.Present, a.Absent, a.ProductionHours, a.OvertimeHours, a.BreakHours, a.WorkingHours,
        p.Projects, p.Clients, t.Tasks, t.Completed, t.OnHold, t.InProgress, t.Pending, u.NewHires
    FROM (
        SELECT COUNT(*) AS Records, COUNT(CASE WHEN Status = 'Present' THEN 1 END) AS Present,
            COUNT(CASE WHEN Status = 'Absent' THEN 1 END) AS Absent,
            COALESCE(SUM(ProductionHours), 0) AS ProductionHours, COALESCE(SUM(OvertimeHours), 0) AS OvertimeHours,
            COALESCE(SUM(BreakHours), 0) AS BreakHours, COALESCE(SUM(WorkingHours), 0) AS WorkingHours
        FROM dbo.Attendance WHERE [Date] >= @start AND [Date] < @end
    ) a
    CROSS JOIN (
        SELECT COUNT(*) AS Projects, COUNT(DISTINCT NULLIF(LTRIM(RTRIM(ClientName)), '')) AS Clients FROM dbo.AllProjects
    ) p
    CROSS JOIN (
        SELECT COUNT(*) AS Tasks, COUNT(CASE WHEN Status = 'Completed' THEN 1 END) AS Completed,
            COUNT(CASE WHEN Status IN ('Onhold', 'On Hold') THEN 1 END) AS OnHold,
            COUNT(CASE WHEN Status IN ('Inprogress', 'In Progress') THEN 1 END) AS InProgress,
            COUNT(CASE WHEN Status = 'Pending' THEN 1 END) AS Pending
        FROM dbo.Task
    ) t
    CROSS JOIN (
        SELECT COUNT(*) AS NewHires FROM dbo.[User] WHERE DateOfJoining >= @start AND DateOfJoining < @end
    ) u;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Hrms_AdminDashboardItems
    @id int, @role nvarchar(20), @department int, @start date, @end date
AS
BEGIN
    SET NOCOUNT ON;
    IF @role <> 'Admin'
        RETURN;

    DECLARE @today date = CONVERT(date, SYSDATETIME());
    DECLARE @tomorrow date = DATEADD(day, 1, @today);

    SELECT 'Schedules' AS Category, e.Title, e.ItemDate
    FROM (
        SELECT TOP (5) Title, TRY_CONVERT(date, [Date], 23) AS ItemDate
        FROM dbo.Events
        WHERE Status = 'Active' AND TRY_CONVERT(date, [Date], 23) >= @today
        ORDER BY TRY_CONVERT(date, [Date], 23), Id
    ) e
    UNION ALL
    SELECT 'Recent Activities', a.Title, a.CreatedDate
    FROM (
        SELECT TOP (5) Title, CreatedDate FROM dbo.Activiti
        WHERE CreatedDate IS NOT NULL ORDER BY CreatedDate DESC, ActivityId DESC
    ) a
    UNION ALL
    SELECT 'Birthdays', CONCAT(FirstName, ' ', LastName),
        CASE WHEN MONTH(DateOfBirth) = MONTH(@today) AND DAY(DateOfBirth) = DAY(@today) THEN @today ELSE @tomorrow END
    FROM dbo.[User] WHERE Status = 'Active' AND (
        (MONTH(DateOfBirth) = MONTH(@today) AND DAY(DateOfBirth) = DAY(@today))
        OR (MONTH(DateOfBirth) = MONTH(@tomorrow) AND DAY(DateOfBirth) = DAY(@tomorrow))
    );
END;
GO
