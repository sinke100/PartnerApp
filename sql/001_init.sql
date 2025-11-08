/* ============================
   PartnerAppDb – full setup
   ============================ */

-- 0) Create database if needed
IF DB_ID('PartnerAppDb') IS NULL
BEGIN
  CREATE DATABASE PartnerAppDb;
END
GO
USE PartnerAppDb;
GO

/* -----------------------------------------
   1) OIB validation function (checksum)
   ----------------------------------------- */
CREATE OR ALTER FUNCTION dbo.IsOibValid (@oib CHAR(11))
RETURNS BIT
AS
BEGIN
    -- Reject null or non-digit patterns immediately
    IF @oib IS NULL OR @oib NOT LIKE '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'
        RETURN 0;

    DECLARE @x INT = 10, @i INT = 1, @digit INT;

    WHILE @i <= 10
    BEGIN
        SET @digit = CONVERT(INT, SUBSTRING(@oib, @i, 1));
        SET @x = (@x + @digit) % 10;
        IF @x = 0 SET @x = 10;
        SET @x = (@x * 2) % 11;
        SET @i += 1;
    END;

    SET @x = 11 - @x;
    IF @x = 1 SET @x = 0;

    RETURN IIF(@x = CONVERT(INT, RIGHT(@oib,1)), 1, 0);
END;
GO

/* -----------------------------------------
   2) Tables
   ----------------------------------------- */

-- Partners
IF OBJECT_ID('dbo.Partners','U') IS NULL
BEGIN
CREATE TABLE dbo.Partners
(
    PartnerId        INT           IDENTITY(1,1) PRIMARY KEY,
    FirstName        NVARCHAR(255) NOT NULL,
    LastName         NVARCHAR(255) NOT NULL,
    Address          NVARCHAR(255) NULL,

    -- exactly 20 digits → CHAR(20) + digits-only CHECK
    PartnerNumber    CHAR(20)      NOT NULL,
        CONSTRAINT UX_Partners_PartnerNumber UNIQUE (PartnerNumber),

    -- Croatian OIB (optional) – validated by function if present
    CroatianPIN      CHAR(11)      NULL,

    PartnerTypeId    TINYINT       NOT NULL
        CONSTRAINT CK_Partners_PartnerTypeId CHECK (PartnerTypeId IN (1,2)),

    CreatedAtUtc     DATETIME2     NOT NULL
        CONSTRAINT DF_Partners_CreatedAtUtc DEFAULT (GETUTCDATE()),

    CreateByUser     NVARCHAR(255) NOT NULL,

    IsForeign        BIT           NOT NULL,

    -- unique, alphanumeric, length 10–20 (when present)
    ExternalCode     NVARCHAR(20)  NULL,

    Gender           CHAR(1)       NOT NULL
        CONSTRAINT CK_Partners_Gender CHECK (Gender IN ('M','F','N')),

    -- DB-level validations
    CONSTRAINT CK_Partners_PartnerNumber_DigitsOnly CHECK (PartnerNumber NOT LIKE '%[^0-9]%'),

    -- If ExternalCode provided, enforce length and ASCII-alnum only.
    -- BIN2 collation ensures ASCII range checks behave predictably.
    CONSTRAINT CK_Partners_ExternalCode_IfProvided CHECK (
        ExternalCode IS NULL
        OR (LEN(ExternalCode) BETWEEN 10 AND 20
            AND ExternalCode COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9A-Za-z]%')
    ),

    -- Minimal length check for First/Last (2..255)
    CONSTRAINT CK_Partners_FirstName_MinLen CHECK (LEN(FirstName) >= 2),
    CONSTRAINT CK_Partners_LastName_MinLen  CHECK (LEN(LastName)  >= 2),

    -- Very light email sanity (not full RFC; app will do stricter)
    CONSTRAINT CK_Partners_Email_Basic CHECK (CreateByUser LIKE '%_@_%._%'),
    CONSTRAINT UX_Partners_CreateByUser UNIQUE (CreateByUser)
);
END;
GO

-- Enforce valid OIBs only when provided
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Partners_OibValid')
BEGIN
    ALTER TABLE dbo.Partners
    ADD CONSTRAINT CK_Partners_OibValid
        CHECK (CroatianPIN IS NULL OR dbo.IsOibValid(CroatianPIN) = 1);
END;
GO

-- Uniqueness constraints
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_Partners_ExternalCode')
    CREATE UNIQUE INDEX UQ_Partners_ExternalCode ON dbo.Partners(ExternalCode) WHERE ExternalCode IS NOT NULL;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_Partners_Oib')
    CREATE UNIQUE INDEX UQ_Partners_Oib ON dbo.Partners(CroatianPIN) WHERE CroatianPIN IS NOT NULL;
-- Optional (common-sense) uniqueness for PartnerNumber (spec doesn’t say, but avoids dupes)
-- IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_Partners_PartnerNumber')
--    CREATE UNIQUE INDEX UQ_Partners_PartnerNumber ON dbo.Partners(PartnerNumber);
-- GO

-- Helpful index for default listing (CreatedAtUtc DESC sort)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Partners_CreatedAtUtc')
    CREATE INDEX IX_Partners_CreatedAtUtc ON dbo.Partners(CreatedAtUtc DESC);
GO


-- Policies
IF OBJECT_ID('dbo.Policies','U') IS NULL
BEGIN
CREATE TABLE dbo.Policies
(
    PolicyId      INT           IDENTITY(1,1) PRIMARY KEY,
    PartnerId     INT           NOT NULL
                   CONSTRAINT FK_Policies_Partners
                   FOREIGN KEY REFERENCES dbo.Partners(PartnerId),
    PolicyNumber  NVARCHAR(15)  NOT NULL,
    Amount        DECIMAL(18,2) NOT NULL
                   CONSTRAINT CK_Policies_Amount_NonNegative CHECK (Amount >= 0),
    CreatedAtUtc  DATETIME2     NOT NULL
                   CONSTRAINT DF_Policies_CreatedAtUtc DEFAULT (GETUTCDATE()),

    -- 10..15 and alphanumeric only
    CONSTRAINT CK_Policies_PolicyNumber_Len CHECK (LEN(PolicyNumber) BETWEEN 10 AND 15),
    CONSTRAINT CK_Policies_PolicyNumber_Alnum CHECK (
        PolicyNumber COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9A-Za-z]%'
    )
);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Policies_PartnerId')
    CREATE INDEX IX_Policies_PartnerId ON dbo.Policies(PartnerId);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Policies_CreatedAtUtc')
    CREATE INDEX IX_Policies_CreatedAtUtc ON dbo.Policies(CreatedAtUtc DESC);
GO


/* -----------------------------------------
   3) Convenience view (list page aggregates)
   ----------------------------------------- */
CREATE OR ALTER VIEW dbo.vPartnerPolicyStats
AS
SELECT
    p.PartnerId,
    COUNT(po.PolicyId)                                  AS PolicyCount,
    COALESCE(SUM(po.Amount), 0)                         AS PolicyTotalAmount,
    COALESCE(MAX(po.Amount), 0)                         AS PolicyMaxAmount,
    CAST(IIF(COALESCE(MAX(po.Amount),0) >= 5000, 1, 0) AS BIT) AS HasHighValuePolicy_Max,
    CAST(IIF(COALESCE(SUM(po.Amount),0) >= 5000, 1, 0) AS BIT) AS HasHighValuePolicy_Sum
FROM dbo.Partners p
LEFT JOIN dbo.Policies po ON po.PartnerId = p.PartnerId
GROUP BY p.PartnerId;
GO



