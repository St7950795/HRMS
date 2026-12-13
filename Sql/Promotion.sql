-- Install in the working Pulse360 database after restoring its schema.

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetEmployees
AS
BEGIN
    SELECT UserId, FirstName + ' ' + LastName AS FullName
    FROM dbo.[User]
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetDesignations
AS

BEGIN
    SELECT DesignationId, Name
    FROM dbo.Designations
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetPromotions
AS
BEGIN
    SELECT
        Promotion.PromotionId, Promotion.UserID,
        [User].FirstName + ' ' + [User].LastName AS EmployeeName,
        [User].ProfilePicture AS ProfilePicture,
        Promotion.DesignationFrom,
        Promotion.DesignationTo,
        Promotion.Date
    FROM dbo.Promotion
    INNER JOIN dbo.[User]
        ON Promotion.UserID = [User].UserId
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_InsertPromotion
    @UserID int, @DesignationFrom nvarchar(100), @DesignationTo nvarchar(100), @Date datetime2
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;

    INSERT dbo.Promotion(UserID, DesignationFrom, DesignationTo, [Date])
    VALUES (@UserID, @DesignationFrom, @DesignationTo, @Date);

    IF CONVERT(date, @Date) = CONVERT(date, SYSDATETIME())
    BEGIN
        UPDATE u SET DesignationtId = d.DesignationId
        FROM dbo.[User] u
        CROSS APPLY
        (
            SELECT MIN(DesignationId) AS DesignationId
            FROM dbo.Designations
            WHERE DepartmentId = u.DepartmentId AND Name = @DesignationTo
            HAVING COUNT(*) = 1
        ) d
        WHERE u.UserId = @UserID;
        IF @@ROWCOUNT = 0
            THROW 51003, 'Select a designation in the employee department.', 1;
    END

    COMMIT TRANSACTION;
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_UpdatePromotion
    @PromotionId INT,
    @UserID INT,
    @DesignationFrom NVARCHAR(100),
    @DesignationTo NVARCHAR(100),
    @Date DATETIME2
AS
BEGIN
    UPDATE dbo.Promotion
    SET
        UserID = @UserID,
        DesignationFrom = @DesignationFrom,
        DesignationTo = @DesignationTo,
        Date = @Date
    WHERE PromotionId = @PromotionId
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_DeletePromotion
    @PromotionId INT
AS
BEGIN
    DELETE FROM dbo.Promotion
    WHERE PromotionId = @PromotionId
END;
GO

CREATE OR ALTER PROCEDURE dbo.HrmsFs_GetPromotionById @PromotionId int
AS
SELECT PromotionId, UserID, DesignationFrom, DesignationTo, [Date]
FROM dbo.Promotion WHERE PromotionId = @PromotionId;
GO
