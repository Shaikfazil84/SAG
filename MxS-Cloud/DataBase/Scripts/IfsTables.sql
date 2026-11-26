-- =============================================================================
-- IfsTables.sql
-- Creates/updates all tables backing the IFS (Independent Final Survey) feature,
-- matching the EF Core models in Server/Core/Sperry.MxS.Core.Common/Models/Ifs
-- and their Fluent configurations in Server/Core/Sperry.MxS.Core.Repository/Configurations.
--
-- Sections:
--   1. IfsSession           - one row per (Well, Run, RecordName|Description)
--   2. IfsInput              - raw CI (continuous inclinometry) input rows
--   3. IfsFinalSurvey        - IFS "Results" tab: merged final trajectory
--   4. IfsMwdSurvey          - IFS "Results" tab: MWD reference/tie-in stations
--   5. Calc/chart tables     - IfsCalcFilteredCi, IfsCalcSmoothedCi,
--                              IfsCalcInterpolatedMwd, IfsCalcTiedInc
--   6. FK/cascade wiring     - IfsSession -> Run (Cascade), children -> IfsSession (Cascade)
--   7. Well ALTER            - IFS import/export template reference columns
--
-- Idempotent: safe to run multiple times against the same database.
-- Run this once per environment.
-- =============================================================================

-- =============================================================================
-- 1) IfsSession
-- =============================================================================
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'IfsSession' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.IfsSession
    (
        Id                      UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_IfsSession_Id DEFAULT (NEWID()),
        WellId                  UNIQUEIDENTIFIER NOT NULL,
        RunId                   UNIQUEIDENTIFIER NULL,
        RecordName              NVARCHAR(100)    NOT NULL,
        Description             NVARCHAR(255)    NOT NULL,
        RecordDescriptionKey    AS (CAST(RecordName AS NVARCHAR(100)) + N'|' + CAST(Description AS NVARCHAR(255))) PERSISTED,
        IncDiffLimit            FLOAT            NOT NULL,
        DepthIncrement          FLOAT            NOT NULL,
        MinNMeas                INT              NOT NULL,
        StartDepth              FLOAT            NOT NULL,
        TieMWD                  BIT              NOT NULL,
        UseAngDiffFilter        BIT              NOT NULL,
        Status                  TINYINT          NOT NULL CONSTRAINT DF_IfsSession_Status DEFAULT (1),
        CreatedDate             DATETIME2        NOT NULL CONSTRAINT DF_IfsSession_CreatedDate DEFAULT (GETUTCDATE()),
        LastProcessedDate       DATETIME2        NULL,
        IsApproved              BIT              NOT NULL CONSTRAINT DF_IfsSession_IsApproved DEFAULT (0),
        ApprovedDate            DATETIME2        NULL,
        ApprovedBy              NVARCHAR(256)    NULL,
        IsStale                 BIT              NOT NULL CONSTRAINT DF_IfsSession_IsStale DEFAULT (0),
        CONSTRAINT PK_IfsSession PRIMARY KEY CLUSTERED (Id)
    );

    CREATE UNIQUE INDEX UQ_IfsSession_WellRun_RecordDesc ON dbo.IfsSession (WellId, RunId, RecordDescriptionKey);
    CREATE INDEX IX_IfsSession_Lookup ON dbo.IfsSession (WellId, RunId, RecordDescriptionKey);
END
GO

-- =============================================================================
-- 2) IfsInput - raw CI rows submitted for a session
-- =============================================================================
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'IfsInput' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.IfsInput
    (
        Id          UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_IfsInput_Id DEFAULT (NEWID()),
        SessionId   UNIQUEIDENTIFIER NOT NULL,
        Depth       FLOAT            NOT NULL,
        Inc         FLOAT            NOT NULL,
        Az          FLOAT            NULL,
        DateTime    DATETIME2        NULL,
        Enabled     BIT              NOT NULL CONSTRAINT DF_IfsInput_Enabled DEFAULT (1),
        CONSTRAINT PK_IfsInput PRIMARY KEY CLUSTERED (Id)
    );

    CREATE INDEX IX_IfsInput_SessionId ON dbo.IfsInput (SessionId);
END
GO

-- =============================================================================
-- 3) IfsFinalSurvey - "Results" tab, Final Survey table
-- =============================================================================
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'IfsFinalSurvey' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.IfsFinalSurvey
    (
        Id              UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_IfsFinalSurvey_Id DEFAULT (NEWID()),
        SessionId       UNIQUEIDENTIFIER NOT NULL,
        Depth           FLOAT            NOT NULL,
        IncFinal        FLOAT            NOT NULL,
        AzFinal         FLOAT            NULL,
        North           FLOAT            NULL,
        East            FLOAT            NULL,
        TVD             FLOAT            NULL,
        DL              FLOAT            NULL,
        IsMwdStation    BIT              NOT NULL CONSTRAINT DF_IfsFinalSurvey_IsMwdStation DEFAULT (0),
        CONSTRAINT PK_IfsFinalSurvey PRIMARY KEY CLUSTERED (Id)
    );

    CREATE INDEX IX_IfsFinalSurvey_SessionId ON dbo.IfsFinalSurvey (SessionId);
END
GO

-- =============================================================================
-- 4) IfsMwdSurvey - "Results" tab, MWD Reference table
-- =============================================================================
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'IfsMwdSurvey' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.IfsMwdSurvey
    (
        Id          UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_IfsMwdSurvey_Id DEFAULT (NEWID()),
        SessionId   UNIQUEIDENTIFIER NOT NULL,
        Depth       FLOAT            NOT NULL,
        Inc         FLOAT            NOT NULL,
        Az          FLOAT            NOT NULL,
        North       FLOAT            NULL,
        East        FLOAT            NULL,
        TVD         FLOAT            NULL,
        DL          FLOAT            NULL,
        CONSTRAINT PK_IfsMwdSurvey PRIMARY KEY CLUSTERED (Id)
    );

    CREATE INDEX IX_IfsMwdSurvey_SessionId ON dbo.IfsMwdSurvey (SessionId);
END
GO

-- =============================================================================
-- 5) Calc/chart tables ("Filtered CI", "Calc" tabs)
-- =============================================================================
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'IfsCalcFilteredCi' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.IfsCalcFilteredCi
    (
        Id          UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_IfsCalcFilteredCi_Id DEFAULT (NEWID()),
        SessionId   UNIQUEIDENTIFIER NOT NULL,
        Depth       FLOAT            NOT NULL,
        Inc         FLOAT            NOT NULL,
        Az          FLOAT            NULL,
        CONSTRAINT PK_IfsCalcFilteredCi PRIMARY KEY CLUSTERED (Id)
    );

    CREATE INDEX IX_IfsCalcFilteredCi_SessionId ON dbo.IfsCalcFilteredCi (SessionId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'IfsCalcSmoothedCi' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.IfsCalcSmoothedCi
    (
        Id          UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_IfsCalcSmoothedCi_Id DEFAULT (NEWID()),
        SessionId   UNIQUEIDENTIFIER NOT NULL,
        Depth       FLOAT            NOT NULL,
        IncSm       FLOAT            NULL,
        NMeas       INT              NULL,
        AzSm        FLOAT            NULL,
        NMeasAz     INT              NULL,
        CONSTRAINT PK_IfsCalcSmoothedCi PRIMARY KEY CLUSTERED (Id)
    );

    CREATE INDEX IX_IfsCalcSmoothedCi_SessionId ON dbo.IfsCalcSmoothedCi (SessionId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'IfsCalcInterpolatedMwd' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.IfsCalcInterpolatedMwd
    (
        Id          UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_IfsCalcInterpolatedMwd_Id DEFAULT (NEWID()),
        SessionId   UNIQUEIDENTIFIER NOT NULL,
        Depth       FLOAT            NOT NULL,
        IncInterp   FLOAT            NULL,
        AzInterp    FLOAT            NULL,
        CONSTRAINT PK_IfsCalcInterpolatedMwd PRIMARY KEY CLUSTERED (Id)
    );

    CREATE INDEX IX_IfsCalcInterpolatedMwd_SessionId ON dbo.IfsCalcInterpolatedMwd (SessionId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'IfsCalcTiedInc' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.IfsCalcTiedInc
    (
        Id          UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_IfsCalcTiedInc_Id DEFAULT (NEWID()),
        SessionId   UNIQUEIDENTIFIER NOT NULL,
        Depth       FLOAT            NOT NULL,
        IncSmTie    FLOAT            NOT NULL,
        AzSmTie     FLOAT            NULL,
        CONSTRAINT PK_IfsCalcTiedInc PRIMARY KEY CLUSTERED (Id)
    );

    CREATE INDEX IX_IfsCalcTiedInc_SessionId ON dbo.IfsCalcTiedInc (SessionId);
END
GO

-- =============================================================================
-- 6) FK / cascade wiring
--
-- Configures FK relationships for IfsSession, matching IfsSessionConfiguration.cs.
-- Design: only IfsSession -> Run (Cascade).
-- so deleting a Well cascades Well -> Run -> IfsSession without a multiple-cascade-path
-- conflict. Run this once per environment.
-- =============================================================================

-- 6a) Check for orphaned/unlinked Run references first (constraint creation will fail if any exist).
SELECT s.* FROM dbo.IfsSession s WHERE s.RunId IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.Run r WHERE r.Id = s.RunId);

-- 6b) Remove orphaned/unlinked IfsSession rows (no RunId, or Run was deleted/archived).
DELETE s
FROM dbo.IfsSession s
WHERE s.RunId IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.Run r WHERE r.Id = s.RunId);

-- 6c) FK to Run - Cascade (deleting a Run, or a Well via its Runs, deletes the IfsSession rows).
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_IfsSession_Run_RunId')
BEGIN
    ALTER TABLE dbo.IfsSession WITH CHECK ADD CONSTRAINT FK_IfsSession_Run_RunId
        FOREIGN KEY (RunId) REFERENCES dbo.Run (Id)
        ON DELETE CASCADE;
    ALTER TABLE dbo.IfsSession CHECK CONSTRAINT FK_IfsSession_Run_RunId;
END
GO

-- 6d) FKs from every IFS child table -> IfsSession, all Cascade.
-- Single path per child (child -> IfsSession -> Run -> Well), so no multi-cascade-path conflict.
-- Clears orphans first (child rows whose SessionId no longer exists) since the constraint
-- creation below would otherwise fail.

DELETE c FROM dbo.IfsInput c WHERE NOT EXISTS (SELECT 1 FROM dbo.IfsSession s WHERE s.Id = c.SessionId);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_IfsInput_IfsSession_SessionId')
BEGIN
    ALTER TABLE dbo.IfsInput WITH CHECK ADD CONSTRAINT FK_IfsInput_IfsSession_SessionId
        FOREIGN KEY (SessionId) REFERENCES dbo.IfsSession (Id)
        ON DELETE CASCADE;
    ALTER TABLE dbo.IfsInput CHECK CONSTRAINT FK_IfsInput_IfsSession_SessionId;
END
GO

DELETE c FROM dbo.IfsFinalSurvey c WHERE NOT EXISTS (SELECT 1 FROM dbo.IfsSession s WHERE s.Id = c.SessionId);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_IfsFinalSurvey_IfsSession_SessionId')
BEGIN
    ALTER TABLE dbo.IfsFinalSurvey WITH CHECK ADD CONSTRAINT FK_IfsFinalSurvey_IfsSession_SessionId
        FOREIGN KEY (SessionId) REFERENCES dbo.IfsSession (Id)
        ON DELETE CASCADE;
    ALTER TABLE dbo.IfsFinalSurvey CHECK CONSTRAINT FK_IfsFinalSurvey_IfsSession_SessionId;
END
GO

DELETE c FROM dbo.IfsMwdSurvey c WHERE NOT EXISTS (SELECT 1 FROM dbo.IfsSession s WHERE s.Id = c.SessionId);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_IfsMwdSurvey_IfsSession_SessionId')
BEGIN
    ALTER TABLE dbo.IfsMwdSurvey WITH CHECK ADD CONSTRAINT FK_IfsMwdSurvey_IfsSession_SessionId
        FOREIGN KEY (SessionId) REFERENCES dbo.IfsSession (Id)
        ON DELETE CASCADE;
    ALTER TABLE dbo.IfsMwdSurvey CHECK CONSTRAINT FK_IfsMwdSurvey_IfsSession_SessionId;
END
GO

DELETE c FROM dbo.IfsCalcFilteredCi c WHERE NOT EXISTS (SELECT 1 FROM dbo.IfsSession s WHERE s.Id = c.SessionId);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_IfsCalcFilteredCi_IfsSession_SessionId')
BEGIN
    ALTER TABLE dbo.IfsCalcFilteredCi WITH CHECK ADD CONSTRAINT FK_IfsCalcFilteredCi_IfsSession_SessionId
        FOREIGN KEY (SessionId) REFERENCES dbo.IfsSession (Id)
        ON DELETE CASCADE;
    ALTER TABLE dbo.IfsCalcFilteredCi CHECK CONSTRAINT FK_IfsCalcFilteredCi_IfsSession_SessionId;
END
GO

DELETE c FROM dbo.IfsCalcSmoothedCi c WHERE NOT EXISTS (SELECT 1 FROM dbo.IfsSession s WHERE s.Id = c.SessionId);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_IfsCalcSmoothedCi_IfsSession_SessionId')
BEGIN
    ALTER TABLE dbo.IfsCalcSmoothedCi WITH CHECK ADD CONSTRAINT FK_IfsCalcSmoothedCi_IfsSession_SessionId
        FOREIGN KEY (SessionId) REFERENCES dbo.IfsSession (Id)
        ON DELETE CASCADE;
    ALTER TABLE dbo.IfsCalcSmoothedCi CHECK CONSTRAINT FK_IfsCalcSmoothedCi_IfsSession_SessionId;
END
GO

DELETE c FROM dbo.IfsCalcInterpolatedMwd c WHERE NOT EXISTS (SELECT 1 FROM dbo.IfsSession s WHERE s.Id = c.SessionId);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_IfsCalcInterpolatedMwd_IfsSession_SessionId')
BEGIN
    ALTER TABLE dbo.IfsCalcInterpolatedMwd WITH CHECK ADD CONSTRAINT FK_IfsCalcInterpolatedMwd_IfsSession_SessionId
        FOREIGN KEY (SessionId) REFERENCES dbo.IfsSession (Id)
        ON DELETE CASCADE;
    ALTER TABLE dbo.IfsCalcInterpolatedMwd CHECK CONSTRAINT FK_IfsCalcInterpolatedMwd_IfsSession_SessionId;
END
GO

DELETE c FROM dbo.IfsCalcTiedInc c WHERE NOT EXISTS (SELECT 1 FROM dbo.IfsSession s WHERE s.Id = c.SessionId);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_IfsCalcTiedInc_IfsSession_SessionId')
BEGIN
    ALTER TABLE dbo.IfsCalcTiedInc WITH CHECK ADD CONSTRAINT FK_IfsCalcTiedInc_IfsSession_SessionId
        FOREIGN KEY (SessionId) REFERENCES dbo.IfsSession (Id)
        ON DELETE CASCADE;
    ALTER TABLE dbo.IfsCalcTiedInc CHECK CONSTRAINT FK_IfsCalcTiedInc_IfsSession_SessionId;
END
GO

-- =============================================================================
-- 7) Well ALTER - IFS import/export template references (Well.cs: IFSImportTemplateId,
-- IFSExportTemplateId). Plain Guid columns, no FK enforced by design (resolved in code
-- against ExportImportTemplateInformation, same as ImportTemplateId/ExportTemplateId).
-- =============================================================================
IF COL_LENGTH('dbo.Well', 'IFSImportTemplateId') IS NULL
BEGIN
    ALTER TABLE dbo.Well ADD IFSImportTemplateId UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT DF_Well_IFSImportTemplateId DEFAULT ('00000000-0000-0000-0000-000000000000');
END
GO

IF COL_LENGTH('dbo.Well', 'IFSExportTemplateId') IS NULL
BEGIN
    ALTER TABLE dbo.Well ADD IFSExportTemplateId UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT DF_Well_IFSExportTemplateId DEFAULT ('00000000-0000-0000-0000-000000000000');
END
GO
