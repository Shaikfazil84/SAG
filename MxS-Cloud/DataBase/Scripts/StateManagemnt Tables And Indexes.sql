-- =============================================
-- User State Management - Create Tables (EF Core)
-- Created: 2026-02-02
-- =============================================

-- Create UserState table (parent)
CREATE TABLE [dbo].[UserState] (
    [Id] UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    [Email] NVARCHAR(255) NOT NULL,
    [StateJson] NVARCHAR(MAX) NULL,
    [CreatedDate] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
    [LastUpdated] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
    
    CONSTRAINT [PK_UserState] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

-- Create WellState table (child)
CREATE TABLE [dbo].[WellState] (
    [Id] UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    [UserStateId] UNIQUEIDENTIFIER NOT NULL,
    [WellId] UNIQUEIDENTIFIER NOT NULL,
    [StateJson] NVARCHAR(MAX) NULL,
    [CreatedDate] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
    [LastUpdated] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
    
    CONSTRAINT [PK_WellState] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_WellState_UserState] FOREIGN KEY ([UserStateId]) 
        REFERENCES [dbo].[UserState]([Id]) 
        ON DELETE CASCADE
);
GO

-- Create indexes
CREATE UNIQUE NONCLUSTERED INDEX [UQ_UserState_Email] 
ON [dbo].[UserState] ([Email] ASC);
GO

CREATE UNIQUE NONCLUSTERED INDEX [UQ_WellState_UserWell] 
ON [dbo].[WellState] ([UserStateId] ASC, [WellId] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_UserState_LastUpdated] 
ON [dbo].[UserState] ([LastUpdated] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_WellState_UserStateId] 
ON [dbo].[WellState] ([UserStateId] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_WellState_WellId] 
ON [dbo].[WellState] ([WellId] ASC);
GO

PRINT 'UserState and WellState tables created successfully';
GO
