-- Install in the working Pulse360 database. Existing tickets and replies are retained.
IF OBJECT_ID(N'dbo.Tickets', N'U') IS NULL OR OBJECT_ID(N'dbo.TicketReplies', N'U') IS NULL
    THROW 51000, 'Restore the Pulse360 Tickets and TicketReplies tables before installing this module.', 1;
GO

IF COL_LENGTH(N'dbo.Tickets', N'TicketNo') IS NULL ALTER TABLE dbo.Tickets ADD TicketNo nvarchar(30) NULL;
IF COL_LENGTH(N'dbo.Tickets', N'RaisedBy') IS NULL ALTER TABLE dbo.Tickets ADD RaisedBy int NULL;
IF COL_LENGTH(N'dbo.Tickets', N'AssignedDate') IS NULL ALTER TABLE dbo.Tickets ADD AssignedDate datetime2 NULL;
IF COL_LENGTH(N'dbo.Tickets', N'StartedDate') IS NULL ALTER TABLE dbo.Tickets ADD StartedDate datetime2 NULL;
IF COL_LENGTH(N'dbo.Tickets', N'ResolvedDate') IS NULL ALTER TABLE dbo.Tickets ADD ResolvedDate datetime2 NULL;
IF COL_LENGTH(N'dbo.Tickets', N'ClosedDate') IS NULL ALTER TABLE dbo.Tickets ADD ClosedDate datetime2 NULL;
IF COLUMNPROPERTY(OBJECT_ID(N'dbo.Tickets'), N'AssignedTo', 'AllowsNull') = 0
    ALTER TABLE dbo.Tickets ALTER COLUMN AssignedTo int NULL;
IF COLUMNPROPERTY(OBJECT_ID(N'dbo.Tickets'), N'AssignedBy', 'AllowsNull') = 0
    ALTER TABLE dbo.Tickets ALTER COLUMN AssignedBy int NULL;
GO

IF OBJECT_ID(N'dbo.TicketHistory', N'U') IS NULL
CREATE TABLE dbo.TicketHistory
(
    HistoryId int IDENTITY PRIMARY KEY, TicketId int NOT NULL REFERENCES dbo.Tickets(TicketId),
    OldStatus nvarchar(100) NULL, NewStatus nvarchar(100) NOT NULL, ChangedBy int NOT NULL,
    ChangedDate datetime2 NOT NULL DEFAULT SYSDATETIME(), Remarks nvarchar(max) NULL
);

IF OBJECT_ID(N'dbo.TicketResolution', N'U') IS NULL
CREATE TABLE dbo.TicketResolution
(
    ResolutionId int IDENTITY PRIMARY KEY, TicketId int NOT NULL REFERENCES dbo.Tickets(TicketId),
    ResolvedBy int NOT NULL, Solution nvarchar(max) NOT NULL, ResolutionNotes nvarchar(max) NULL,
    ResolvedDate datetime2 NOT NULL
);

IF OBJECT_ID(N'dbo.TicketAttachment', N'U') IS NULL
CREATE TABLE dbo.TicketAttachment
(
    AttachmentId int IDENTITY PRIMARY KEY, TicketId int NOT NULL REFERENCES dbo.Tickets(TicketId),
    FileName nvarchar(255) NOT NULL, FilePath nvarchar(500) NOT NULL, UploadedBy int NOT NULL,
    UploadedDate datetime2 NOT NULL
);
GO

CREATE OR ALTER FUNCTION dbo.HrmsFs_TicketActorRole(@ActorId int)
RETURNS nvarchar(50)
AS
BEGIN
    RETURN (SELECT r.RoleName FROM dbo.[User] u JOIN dbo.[Role] r ON r.RoleId = u.RoleId
            WHERE u.UserId = @ActorId AND u.[Status] = 'Active');
END;
GO

CREATE OR ALTER FUNCTION dbo.HrmsFs_CanReadTicket(@ActorId int, @TicketId int)
RETURNS bit
AS
BEGIN
    DECLARE @Role nvarchar(50) = dbo.HrmsFs_TicketActorRole(@ActorId);
    IF @Role IS NULL RETURN 0;

    IF EXISTS
    (
        SELECT 1 FROM dbo.Tickets t
        JOIN dbo.[User] actor ON actor.UserId = @ActorId
        LEFT JOIN dbo.[User] owner ON owner.UserId = t.RaisedBy
        WHERE t.TicketId = @TicketId
          AND (@Role = 'Admin' OR t.RaisedBy = @ActorId OR t.AssignedTo = @ActorId
               OR (@Role = 'Manager' AND t.Visibility = 'Public' AND owner.DepartmentId = actor.DepartmentId))
    ) RETURN 1;
    RETURN 0;
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetTickets
    @ActorId int, @Mode nvarchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT t.*, COALESCE(r.FirstName + ' ' + r.LastName, '-') AS RaisedByName,
           COALESCE(a.FirstName + ' ' + a.LastName, 'Not assigned') AS AssignedToName,
           COALESCE(m.FirstName + ' ' + m.LastName, '-') AS AssignedByName,
           (SELECT COUNT(*) FROM dbo.TicketReplies x WHERE x.TicketId = t.TicketId) AS CommentCount
    FROM dbo.Tickets t
    LEFT JOIN dbo.[User] r ON r.UserId = t.RaisedBy
    LEFT JOIN dbo.[User] a ON a.UserId = t.AssignedTo
    LEFT JOIN dbo.[User] m ON m.UserId = t.AssignedBy
    WHERE dbo.HrmsFs_CanReadTicket(@ActorId, t.TicketId) = 1
      AND ((@Mode = 'All' AND dbo.HrmsFs_TicketActorRole(@ActorId) IN ('Admin','Manager'))
           OR (@Mode = 'Raised' AND t.RaisedBy = @ActorId)
           OR (@Mode = 'Assigned' AND t.AssignedTo = @ActorId))
    ORDER BY t.CreatedAt DESC, t.TicketId DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetTicketById
    @ActorId int, @TicketId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT t.*, COALESCE(r.FirstName + ' ' + r.LastName, '-') AS RaisedByName,
           COALESCE(a.FirstName + ' ' + a.LastName, 'Not assigned') AS AssignedToName,
           COALESCE(m.FirstName + ' ' + m.LastName, '-') AS AssignedByName,
           (SELECT COUNT(*) FROM dbo.TicketReplies x WHERE x.TicketId = t.TicketId) AS CommentCount
    FROM dbo.Tickets t
    LEFT JOIN dbo.[User] r ON r.UserId = t.RaisedBy
    LEFT JOIN dbo.[User] a ON a.UserId = t.AssignedTo
    LEFT JOIN dbo.[User] m ON m.UserId = t.AssignedBy
    WHERE dbo.HrmsFs_CanReadTicket(@ActorId, t.TicketId) = 1
      AND t.TicketId = @TicketId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_InsertTicket
    @ActorId int, @Subject nvarchar(200), @Description nvarchar(max), @Priority nvarchar(20), @RaisedBy int
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.HrmsFs_TicketActorRole(@ActorId) IS NULL
       OR (@RaisedBy <> @ActorId AND NOT (dbo.HrmsFs_TicketActorRole(@ActorId) = 'Admin'))
       OR NOT EXISTS (SELECT 1 FROM dbo.[User] WHERE UserId = @RaisedBy AND [Status] = 'Active')
        THROW 51001, 'Ticket unavailable.', 1;
    INSERT dbo.Tickets(TicketTitle,EventCategory,Subject,TicketDescription,Priority,[Status],Visibility,CreatedAt,RaisedBy)
    VALUES (@Subject,'General',@Subject,@Description,@Priority,'Open','Public',SYSDATETIME(),@RaisedBy);
    DECLARE @NewId int = SCOPE_IDENTITY();
    UPDATE dbo.Tickets SET TicketNo = CONCAT('TKT-', 10000 + @NewId) WHERE TicketId = @NewId;
    INSERT dbo.TicketHistory(TicketId,OldStatus,NewStatus,ChangedBy,Remarks)
    VALUES (@NewId,NULL,'Open',@ActorId,'Ticket raised');
    SELECT @NewId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetTicketEmployees
    @ActorId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT UserId, CONCAT(FirstName, ' ', LastName) AS EmployeeName
    FROM dbo.[User] WHERE [Status] = 'Active' AND dbo.HrmsFs_TicketActorRole(@ActorId) = 'Admin'
    ORDER BY FirstName, LastName;
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetAssignableEmployees
    @ActorId int, @TicketId int
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.HrmsFs_CanReadTicket(@ActorId, @TicketId) = 0
        THROW 51001, 'Ticket unavailable.', 1;
    SELECT u.UserId, CONCAT(u.FirstName, ' ', u.LastName) AS EmployeeName
    FROM dbo.[User] u
    JOIN dbo.[User] actor ON actor.UserId = @ActorId
    JOIN dbo.[Role] r ON r.RoleId = u.RoleId
    WHERE u.[Status] = 'Active'
      AND (dbo.HrmsFs_TicketActorRole(@ActorId) = 'Admin' OR
           (dbo.HrmsFs_TicketActorRole(@ActorId) = 'Manager' AND u.DepartmentId = actor.DepartmentId AND r.RoleName IN ('Employee', 'User')))
    ORDER BY u.FirstName, u.LastName;
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_AssignTicket
    @ActorId int, @TicketId int, @AssignedTo int, @Comment nvarchar(500)
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.HrmsFs_CanReadTicket(@ActorId, @TicketId) = 0
        THROW 51001, 'Ticket unavailable.', 1;
    IF NOT EXISTS (
        SELECT 1 FROM dbo.[User] u JOIN dbo.[User] actor ON actor.UserId = @ActorId
        JOIN dbo.[Role] r ON r.RoleId = u.RoleId
        WHERE u.UserId = @AssignedTo AND u.[Status] = 'Active'
          AND (dbo.HrmsFs_TicketActorRole(@ActorId) = 'Admin' OR
               (dbo.HrmsFs_TicketActorRole(@ActorId) = 'Manager' AND u.DepartmentId = actor.DepartmentId AND r.RoleName IN ('Employee','User')))
    ) THROW 51001, 'Ticket assignee unavailable.', 1;
    IF dbo.HrmsFs_CanReadTicket(@ActorId, @TicketId) = 0
        THROW 51001, 'Ticket unavailable.', 1;
    DECLARE @OldStatus nvarchar(100);
    SELECT @OldStatus = [Status] FROM dbo.Tickets WITH (UPDLOCK, HOLDLOCK)
    WHERE TicketId = @TicketId AND (1 = 1);
    IF @OldStatus IS NULL OR @OldStatus NOT IN ('Open','Reopened')
        THROW 51002, 'This ticket action is not available.', 1;
    UPDATE dbo.Tickets SET AssignedTo = @AssignedTo, AssignedBy = @ActorId, AssignedDate = SYSDATETIME(), [Status] = 'Assigned' WHERE TicketId = @TicketId;
    IF @Comment <> ''
        INSERT dbo.TicketReplies(TicketId,ReplyMessage,RepliedBy,RepliedAt)
        SELECT @TicketId,@Comment,LEFT(CONCAT(FirstName,' ',LastName),100),SYSDATETIME() FROM dbo.[User] WHERE UserId = @ActorId;
    INSERT dbo.TicketHistory(TicketId, OldStatus, NewStatus, ChangedBy, Remarks)
    VALUES (@TicketId, @OldStatus, 'Assigned', @ActorId, @Comment);
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_StartTicketWork
    @ActorId int, @TicketId int
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.HrmsFs_CanReadTicket(@ActorId, @TicketId) = 0
        THROW 51001, 'Ticket unavailable.', 1;
    DECLARE @OldStatus nvarchar(100);
    SELECT @OldStatus = [Status] FROM dbo.Tickets WITH (UPDLOCK, HOLDLOCK)
    WHERE TicketId = @TicketId AND (AssignedTo = @ActorId OR dbo.HrmsFs_TicketActorRole(@ActorId) = 'Admin' OR (dbo.HrmsFs_TicketActorRole(@ActorId) = 'Manager' AND AssignedTo IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.[User] a JOIN dbo.[User] t ON t.UserId = AssignedTo AND a.DepartmentId = t.DepartmentId WHERE a.UserId = @ActorId)));
    IF @OldStatus IS NULL OR @OldStatus NOT IN ('Assigned','Reopened')
        THROW 51002, 'This ticket action is not available.', 1;
    UPDATE dbo.Tickets SET [Status] = 'In Progress', StartedDate = SYSDATETIME() WHERE TicketId = @TicketId;
    INSERT dbo.TicketHistory(TicketId, OldStatus, NewStatus, ChangedBy, Remarks)
    VALUES (@TicketId, @OldStatus, 'In Progress', @ActorId, 'Work started');
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_ResolveTicket
    @ActorId int, @TicketId int, @Solution nvarchar(max), @Notes nvarchar(max)
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.HrmsFs_CanReadTicket(@ActorId, @TicketId) = 0
        THROW 51001, 'Ticket unavailable.', 1;
    DECLARE @OldStatus nvarchar(100);
    SELECT @OldStatus = [Status] FROM dbo.Tickets WITH (UPDLOCK, HOLDLOCK)
    WHERE TicketId = @TicketId AND (AssignedTo = @ActorId OR dbo.HrmsFs_TicketActorRole(@ActorId) = 'Admin');
    IF @OldStatus IS NULL OR @OldStatus NOT IN ('In Progress')
        THROW 51002, 'This ticket action is not available.', 1;
    UPDATE dbo.Tickets SET [Status] = 'Resolved', ResolvedDate = SYSDATETIME() WHERE TicketId = @TicketId;
    INSERT dbo.TicketResolution(TicketId,ResolvedBy,Solution,ResolutionNotes,ResolvedDate)
    VALUES (@TicketId,@ActorId,@Solution,@Notes,SYSDATETIME());
    INSERT dbo.TicketHistory(TicketId, OldStatus, NewStatus, ChangedBy, Remarks)
    VALUES (@TicketId, @OldStatus, 'Resolved', @ActorId, 'Solution submitted');
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_CloseTicket
    @ActorId int, @TicketId int
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.HrmsFs_CanReadTicket(@ActorId, @TicketId) = 0
        THROW 51001, 'Ticket unavailable.', 1;
    DECLARE @OldStatus nvarchar(100);
    SELECT @OldStatus = [Status] FROM dbo.Tickets WITH (UPDLOCK, HOLDLOCK)
    WHERE TicketId = @TicketId AND (RaisedBy = @ActorId OR dbo.HrmsFs_TicketActorRole(@ActorId) = 'Admin');
    IF @OldStatus IS NULL OR @OldStatus NOT IN ('Resolved')
        THROW 51002, 'This ticket action is not available.', 1;
    UPDATE dbo.Tickets SET [Status] = 'Closed', ClosedDate = SYSDATETIME() WHERE TicketId = @TicketId;
    INSERT dbo.TicketHistory(TicketId, OldStatus, NewStatus, ChangedBy, Remarks)
    VALUES (@TicketId, @OldStatus, 'Closed', @ActorId, 'Solution accepted');
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_ReopenTicket
    @ActorId int, @TicketId int, @Remarks nvarchar(max)
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.HrmsFs_CanReadTicket(@ActorId, @TicketId) = 0
        THROW 51001, 'Ticket unavailable.', 1;
    DECLARE @OldStatus nvarchar(100);
    SELECT @OldStatus = [Status] FROM dbo.Tickets WITH (UPDLOCK, HOLDLOCK)
    WHERE TicketId = @TicketId AND (RaisedBy = @ActorId OR dbo.HrmsFs_TicketActorRole(@ActorId) = 'Admin');
    IF @OldStatus IS NULL OR @OldStatus NOT IN ('Resolved')
        THROW 51002, 'This ticket action is not available.', 1;
    UPDATE dbo.Tickets SET [Status] = 'Reopened', ResolvedDate = NULL WHERE TicketId = @TicketId;
    INSERT dbo.TicketHistory(TicketId, OldStatus, NewStatus, ChangedBy, Remarks)
    VALUES (@TicketId, @OldStatus, 'Reopened', @ActorId, @Remarks);
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_AddTicketReply
    @ActorId int, @TicketId int, @Message nvarchar(500)
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.HrmsFs_CanReadTicket(@ActorId, @TicketId) = 0
        THROW 51001, 'Ticket unavailable.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Tickets WHERE TicketId = @TicketId AND [Status] <> 'Closed')
        THROW 51002, 'Ticket is closed.', 1;
    INSERT dbo.TicketReplies(TicketId,ReplyMessage,RepliedBy,RepliedAt)
    SELECT @TicketId,@Message,LEFT(CONCAT(FirstName,' ',LastName),100),SYSDATETIME()
    FROM dbo.[User] WHERE UserId = @ActorId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetTicketReplies
    @ActorId int, @TicketId int
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.HrmsFs_CanReadTicket(@ActorId, @TicketId) = 0
        THROW 51001, 'Ticket unavailable.', 1;
    SELECT ReplyId,ReplyMessage,RepliedBy,RepliedAt FROM dbo.TicketReplies WHERE TicketId = @TicketId ORDER BY RepliedAt, ReplyId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetTicketResolution
    @ActorId int, @TicketId int
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.HrmsFs_CanReadTicket(@ActorId, @TicketId) = 0
        THROW 51001, 'Ticket unavailable.', 1;
    SELECT TOP (1) x.Solution,x.ResolutionNotes,x.ResolvedDate,CONCAT(u.FirstName,' ',u.LastName) AS ResolvedByName
    FROM dbo.TicketResolution x JOIN dbo.[User] u ON u.UserId = x.ResolvedBy
    WHERE x.TicketId = @TicketId ORDER BY x.ResolvedDate DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetTicketHistory
    @ActorId int, @TicketId int
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.HrmsFs_CanReadTicket(@ActorId, @TicketId) = 0
        THROW 51001, 'Ticket unavailable.', 1;
    SELECT x.OldStatus,x.NewStatus,x.ChangedDate,x.Remarks,CONCAT(u.FirstName,' ',u.LastName) AS ChangedByName
    FROM dbo.TicketHistory x LEFT JOIN dbo.[User] u ON u.UserId = x.ChangedBy
    WHERE x.TicketId = @TicketId ORDER BY x.ChangedDate,x.HistoryId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_InsertTicketAttachment
    @ActorId int, @TicketId int, @FileName nvarchar(255), @FilePath nvarchar(500)
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.HrmsFs_CanReadTicket(@ActorId, @TicketId) = 0
        THROW 51001, 'Ticket unavailable.', 1;
    INSERT dbo.TicketAttachment(TicketId,FileName,FilePath,UploadedBy,UploadedDate)
    VALUES (@TicketId,@FileName,@FilePath,@ActorId,SYSDATETIME());
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetTicketAttachments
    @ActorId int, @TicketId int
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.HrmsFs_CanReadTicket(@ActorId, @TicketId) = 0
        THROW 51001, 'Ticket unavailable.', 1;
    SELECT AttachmentId,FileName,FilePath,UploadedDate FROM dbo.TicketAttachment WHERE TicketId = @TicketId;
END;
GO
