-- Sag Correction Input Tables for MaxSurvey
-- Stores the BHA components, hole sections, and run-level parameters used as inputs
-- to the Sag Correction algorithm. One SagInput row per run (replaced on resubmit).
-- Run this against the MxS database before deploying the updated code.

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SagInput')
BEGIN
    CREATE TABLE [dbo].[SagInput] (
        [Id]                   UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        [WellId]               UNIQUEIDENTIFIER NOT NULL,
        [RunId]                UNIQUEIDENTIFIER NOT NULL,
        [RecordName]           NVARCHAR(256)    NULL,
        [Description]          NVARCHAR(256)    NULL,
        [MudWeightPpg]         FLOAT            NOT NULL DEFAULT 0,
        [FormationIndex]       FLOAT            NOT NULL DEFAULT 0,
        [ToolType]             NVARCHAR(64)     NULL,
        [Rss]                  BIT              NOT NULL DEFAULT 0,
        [UsePseudoStabilizers] BIT              NOT NULL DEFAULT 1,
        [SurveyToBit]          FLOAT            NOT NULL DEFAULT 0,
        [DlsUnitFactor]        FLOAT            NOT NULL DEFAULT 1,
        [DepthUnitFactor]      FLOAT            NOT NULL DEFAULT 1,
        [CalcHoleSize]         BIT              NOT NULL DEFAULT 0,
        [GeoPilotIsEdl]        BIT              NOT NULL DEFAULT 0,
        [RegulusActuatorForce] FLOAT            NOT NULL DEFAULT 0,
        [RegulusActuatorPos]   FLOAT            NOT NULL DEFAULT 0,
        [DdeMode]              NVARCHAR(32)      NULL,
        [CreatedDate]          DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy]            NVARCHAR(256)    NULL,
        CONSTRAINT [FK_SagInput_Run] FOREIGN KEY ([RunId]) REFERENCES [dbo].[Run]([Id]) ON DELETE CASCADE
    );
    -- One active input set per run; resubmits replace the existing row.
    CREATE UNIQUE INDEX [UQ_SagInput_RunId] ON [dbo].[SagInput]([RunId]);
    CREATE INDEX [IX_SagInput_WellId] ON [dbo].[SagInput]([WellId]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SagComponent')
BEGIN
    CREATE TABLE [dbo].[SagComponent] (
        [Id]                     UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        [SagInputId]             UNIQUEIDENTIFIER NOT NULL,
        [SortOrder]              INT              NOT NULL DEFAULT 0,
        [Kind]                   NVARCHAR(64)     NULL,
        [BitDistance]            FLOAT            NOT NULL DEFAULT 0,
        [Od]                     FLOAT            NOT NULL DEFAULT 0,
        [InnerDiameter]          FLOAT            NOT NULL DEFAULT 0,
        [Weight]                 FLOAT            NOT NULL DEFAULT 0,
        [Material]               NVARCHAR(64)     NULL,
        [EnduranceBendingStress] FLOAT            NOT NULL DEFAULT 0,
        [YoungsModulus]          FLOAT            NOT NULL DEFAULT 0,
        [Gauge]                  FLOAT            NOT NULL DEFAULT 0,
        [Blades]                 INT              NOT NULL DEFAULT 0,
        [StabilizerType]         NVARCHAR(64)     NULL,
        [Bearing]                BIT              NOT NULL DEFAULT 0,
        [Removable]              BIT              NOT NULL DEFAULT 0,
        [Force]                  FLOAT            NOT NULL DEFAULT 0,
        [AngleDegrees]           FLOAT            NOT NULL DEFAULT 0,
        CONSTRAINT [FK_SagComponent_SagInput] FOREIGN KEY ([SagInputId]) REFERENCES [dbo].[SagInput]([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_SagComponent_SagInputId] ON [dbo].[SagComponent]([SagInputId]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SagHoleSection')
BEGIN
    CREATE TABLE [dbo].[SagHoleSection] (
        [Id]              UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        [SagInputId]      UNIQUEIDENTIFIER NOT NULL,
        [SortOrder]       INT              NOT NULL DEFAULT 0,
        [Distance]        FLOAT            NOT NULL DEFAULT 0,
        [GaugeInches]     FLOAT            NOT NULL DEFAULT 0,
        [Wob]             FLOAT            NOT NULL DEFAULT 0,
        [Length]          FLOAT            NOT NULL DEFAULT 0,
        [OvergaugeInches] FLOAT            NOT NULL DEFAULT 0,
        CONSTRAINT [FK_SagHoleSection_SagInput] FOREIGN KEY ([SagInputId]) REFERENCES [dbo].[SagInput]([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_SagHoleSection_SagInputId] ON [dbo].[SagHoleSection]([SagInputId]);
END
GO
