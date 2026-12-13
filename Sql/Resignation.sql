-- Install in the working Pulse360 database after restoring its schema.

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetResignationEmployees
AS
BEGIN
    SELECT UserId, FirstName + ' ' + LastName AS FullName, DepartmentId
    FROM dbo.[User]
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetResignations
AS
BEGIN
    SELECT r.ResignationId,r.UserID,r.DepartmentId,u.FirstName + ' ' + u.LastName AS EmployeeName,u.ProfilePicture,d.Name AS DepartmentName,
    r.Reason,r.NoticeDate,r.ResignDate
    FROM dbo.Resignation r
    INNER JOIN dbo.[User] u ON r.UserID = u.UserId
    INNER JOIN dbo.Departments d ON r.DepartmentId = d.DepartmentId
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_InsertResignation
    @UserID INT,
    @DepartmentId INT,
    @NoticeDate DATETIME2,
    @ResignDate DATETIME2,
    @Reason NVARCHAR(500)
AS
BEGIN
    INSERT INTO dbo.Resignation(UserID,DepartmentId,NoticeDate,ResignDate,Reason)
    VALUES(@UserID,@DepartmentId,@NoticeDate,@ResignDate,@Reason)
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetResignationById
@ResignationId INT
AS
BEGIN
    SELECT *
    FROM dbo.Resignation
    WHERE ResignationId = @ResignationId
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_UpdateResignation
    @ResignationId INT,
    @UserID INT,
    @DepartmentId INT,
    @NoticeDate DATETIME2,
    @ResignDate DATETIME2,
    @Reason NVARCHAR(500)
AS
BEGIN
    UPDATE dbo.Resignation
    SET UserID = @UserID,DepartmentId = @DepartmentId,NoticeDate = @NoticeDate,ResignDate = @ResignDate,Reason = @Reason
    WHERE ResignationId = @ResignationId
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_DeleteResignation
@ResignationId INT
AS
BEGIN
    DELETE FROM dbo.Resignation
    WHERE ResignationId = @ResignationId
END;
GO
