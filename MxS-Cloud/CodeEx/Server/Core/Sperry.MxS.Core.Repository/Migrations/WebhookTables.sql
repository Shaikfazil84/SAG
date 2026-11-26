-- Webhook Integration Tables for MaxSurvey
-- Run this against the MxS database before deploying the updated code.

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'WebhookProvider')
BEGIN
    CREATE TABLE [dbo].[WebhookProvider] (
        [Id]                        UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        [Name]                      NVARCHAR(200)    NOT NULL,
        [Code]                      NVARCHAR(50)     NOT NULL,
        [BaseApiUrl]                NVARCHAR(500)    NULL,
        [ApiKey]                    NVARCHAR(500)    NULL,
        [SigningSecret]             NVARCHAR(500)    NULL,
        [CorrectionEndpointPattern] NVARCHAR(500)    NULL,
        [SchemaVersion]             NVARCHAR(10)     NULL,
        [IsActive]                  BIT              NOT NULL DEFAULT 1,
        [CreatedAt]                 DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
        [UpdatedAt]                 DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME()
    );
    CREATE UNIQUE INDEX [IX_WebhookProvider_Code] ON [dbo].[WebhookProvider]([Code]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'WebhookWellMapping')
BEGIN
    CREATE TABLE [dbo].[WebhookWellMapping] (
        [Id]             UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        [ProviderId]     UNIQUEIDENTIFIER NOT NULL,
        [ExternalWellId] NVARCHAR(200)    NOT NULL,
        [ExternalWellboreId] NVARCHAR(200) NULL,
        [InternalWellId] UNIQUEIDENTIFIER NOT NULL,
        [DepthUnit]      NVARCHAR(20)     NULL,
        [IsActive]       BIT              NOT NULL DEFAULT 1,
        CONSTRAINT [FK_WebhookWellMapping_Provider] FOREIGN KEY ([ProviderId]) REFERENCES [dbo].[WebhookProvider]([Id])
    );
    CREATE UNIQUE INDEX [IX_WebhookWellMapping_Provider_ExternalWell] ON [dbo].[WebhookWellMapping]([ProviderId], [ExternalWellId]);
END
GO

-- Added after the initial release; brings databases created by the original script up to date.
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.WebhookWellMapping') AND name = 'ExternalWellboreId')
BEGIN
    ALTER TABLE [dbo].[WebhookWellMapping] ADD [ExternalWellboreId] NVARCHAR(200) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'WebhookEvent')
BEGIN
    CREATE TABLE [dbo].[WebhookEvent] (
        [Id]                UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        [ProviderId]        UNIQUEIDENTIFIER NOT NULL,
        [ExternalEventId]   NVARCHAR(200)    NOT NULL,
        [EventType]         NVARCHAR(100)    NOT NULL,
        [ExternalSurveyId]  NVARCHAR(200)    NULL,
        [ExternalWellId]    NVARCHAR(200)    NULL,
        [InternalSurveyId]  UNIQUEIDENTIFIER NULL,
        [InternalWellId]    UNIQUEIDENTIFIER NULL,
        [RawPayload]        NVARCHAR(MAX)    NULL,
        [Status]            INT              NOT NULL DEFAULT 0,
        [ReceivedAt]        DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
        [ProcessedAt]       DATETIME2        NULL,
        [CorrectionPushedAt] DATETIME2       NULL,
        [ErrorMessage]      NVARCHAR(2000)   NULL,
        CONSTRAINT [FK_WebhookEvent_Provider] FOREIGN KEY ([ProviderId]) REFERENCES [dbo].[WebhookProvider]([Id])
    );
    CREATE UNIQUE INDEX [IX_WebhookEvent_Provider_ExternalEvent] ON [dbo].[WebhookEvent]([ProviderId], [ExternalEventId]);
    CREATE INDEX [IX_WebhookEvent_InternalSurveyId] ON [dbo].[WebhookEvent]([InternalSurveyId]);
END
GO
