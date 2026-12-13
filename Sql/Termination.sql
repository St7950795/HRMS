-- Install in the working Pulse360 database after restoring its schema.

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetTerminations
AS
BEGIN
    SELECT t.TerminationId,
           t.UserID,
           u.FirstName + ' ' + u.LastName AS EmployeeName,
           u.ProfilePicture,
           t.TerminationType,
           t.NoticeDate,
           t.ResignDate,
           t.Reason
    FROM dbo.Termination t
    INNER JOIN dbo.[User] u ON t.UserID = u.UserId
    ORDER BY t.TerminationId
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetTerminationById
    @TerminationId INT
AS
BEGIN
    SELECT TerminationId, UserID, TerminationType, NoticeDate, ResignDate, Reason
    FROM dbo.Termination
    WHERE TerminationId = @TerminationId
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_InsertTermination
    @UserID INT,
    @TerminationType NVARCHAR(100),
    @NoticeDate DATETIME2,
    @ResignDate DATETIME2,
    @Reason NVARCHAR(MAX)
AS
BEGIN
    INSERT INTO dbo.Termination (UserID, TerminationType, NoticeDate, ResignDate, Reason)
    VALUES (@UserID, @TerminationType, @NoticeDate, @ResignDate, @Reason)
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_UpdateTermination
    @TerminationId INT,
    @UserID INT,
    @TerminationType NVARCHAR(100),
    @NoticeDate DATETIME2,
    @ResignDate DATETIME2,
    @Reason NVARCHAR(MAX)
AS
BEGIN
    UPDATE dbo.Termination
    SET UserID = @UserID,
        TerminationType = @TerminationType,
        NoticeDate = @NoticeDate,
        ResignDate = @ResignDate,
        Reason = @Reason
    WHERE TerminationId = @TerminationId
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_DeleteTermination
    @TerminationId INT
AS
BEGIN
    DELETE FROM dbo.Termination
    WHERE TerminationId = @TerminationId
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetTerminationEmployees
AS
SELECT UserId, CONCAT(FirstName, ' ', LastName) AS FullName
FROM dbo.[User] ORDER BY FirstName, LastName;
GO
