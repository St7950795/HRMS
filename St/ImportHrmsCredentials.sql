-- Run in Pulse360_FinalDb once after HrmsProcedures.sql.
-- Copies existing HRMS hashes from the legacy database on this SQL Server instance.
SET XACT_ABORT ON;
SET NOCOUNT ON;

IF DB_ID(N'HRMS_Pulse360') IS NULL
    THROW 51010, 'The legacy HRMS_Pulse360 credentials database is unavailable.', 1;

BEGIN TRANSACTION;

UPDATE target
SET Email = u.Email, PasswordHash = legacy.PasswordHash
FROM dbo.HrmsPasswordCredentials target
JOIN dbo.[User] u ON u.UserId = target.UserId
JOIN HRMS_Pulse360.dbo.[User] legacy
    ON legacy.UserId = u.UserId AND legacy.Email COLLATE DATABASE_DEFAULT = u.Email
WHERE target.Email <> u.Email AND legacy.PasswordHash LIKE N'pbkdf2-sha256:%';

INSERT dbo.HrmsPasswordCredentials(UserId, Email, PasswordHash)
SELECT u.UserId, u.Email, legacy.PasswordHash
FROM dbo.[User] u
JOIN HRMS_Pulse360.dbo.[User] legacy
    ON legacy.UserId = u.UserId AND legacy.Email COLLATE DATABASE_DEFAULT = u.Email
WHERE legacy.PasswordHash LIKE N'pbkdf2-sha256:%'
  AND NOT EXISTS
  (
      SELECT 1 FROM dbo.HrmsPasswordCredentials c WITH (UPDLOCK, HOLDLOCK)
      WHERE c.UserId = u.UserId
  );

COMMIT TRANSACTION;
