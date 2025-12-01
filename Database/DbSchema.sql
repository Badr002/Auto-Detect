-- Database Schema for Bug Hunting & Ticket Automation System
-- SQL Server 2019+

USE master;
GO

IF EXISTS (SELECT * FROM sys.databases WHERE name = 'AutoDetectDB')
    DROP DATABASE AutoDetectDB;
GO

CREATE DATABASE AutoDetectDB;
GO

USE AutoDetectDB;
GO

-- Users Table
CREATE TABLE [dbo].[Users] (
    [UserId] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [Username] NVARCHAR(100) NOT NULL UNIQUE,
    [Email] NVARCHAR(255) NOT NULL UNIQUE,
    [PasswordHash] NVARCHAR(MAX) NOT NULL,
    [FirstName] NVARCHAR(100) NOT NULL,
    [LastName] NVARCHAR(100) NOT NULL,
    [Role] NVARCHAR(50) NOT NULL, -- 'Engineer', 'Developer', 'Manager', 'Admin'
    [Department] NVARCHAR(100) NOT NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

CREATE INDEX IX_Users_Email ON [dbo].[Users]([Email]);
CREATE INDEX IX_Users_Role ON [dbo].[Users]([Role]);

-- Bug Reports Table
CREATE TABLE [dbo].[BugReports] (
    [BugId] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [Title] NVARCHAR(255) NOT NULL,
    [Description] NVARCHAR(MAX) NOT NULL,
    [Severity] NVARCHAR(50) NOT NULL, -- 'Critical', 'High', 'Medium', 'Low'
    [Status] NVARCHAR(50) NOT NULL, -- 'New', 'Assigned', 'In Progress', 'Resolved', 'Closed'
    [ReportedBy] UNIQUEIDENTIFIER NOT NULL,
    [AssignedTo] UNIQUEIDENTIFIER,
    [Module] NVARCHAR(200) NOT NULL,
    [StackTrace] NVARCHAR(MAX),
    [ReproductionSteps] NVARCHAR(MAX),
    [Environment] NVARCHAR(100),
    [AIAnalysis] NVARCHAR(MAX), -- JSON format AI analysis
    [ConfidenceScore] DECIMAL(5, 2), -- 0-100 confidence that this is a real bug
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [ResolvedAt] DATETIME2,
    FOREIGN KEY ([ReportedBy]) REFERENCES [dbo].[Users]([UserId]),
    FOREIGN KEY ([AssignedTo]) REFERENCES [dbo].[Users]([UserId])
);

CREATE INDEX IX_BugReports_Status ON [dbo].[BugReports]([Status]);
CREATE INDEX IX_BugReports_Severity ON [dbo].[BugReports]([Severity]);
CREATE INDEX IX_BugReports_ReportedBy ON [dbo].[BugReports]([ReportedBy]);
CREATE INDEX IX_BugReports_AssignedTo ON [dbo].[BugReports]([AssignedTo]);

-- Tickets Table
CREATE TABLE [dbo].[Tickets] (
    [TicketId] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [TicketNumber] NVARCHAR(50) NOT NULL UNIQUE,
    [Title] NVARCHAR(255) NOT NULL,
    [Description] NVARCHAR(MAX) NOT NULL,
    [Status] NVARCHAR(50) NOT NULL, -- 'Open', 'In Progress', 'Pending Review', 'Closed'
    [Priority] NVARCHAR(50) NOT NULL, -- 'Critical', 'High', 'Medium', 'Low'
    [BugId] UNIQUEIDENTIFIER,
    [CreatedBy] UNIQUEIDENTIFIER NOT NULL,
    [AssignedTo] UNIQUEIDENTIFIER,
    [ManagerId] UNIQUEIDENTIFIER,
    [AIGeneratedSummary] NVARCHAR(MAX),
    [RecommendedAssignee] NVARCHAR(255),
    [RecommendedPriority] NVARCHAR(50),
    [AutomationScore] DECIMAL(5, 2),
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [ClosedAt] DATETIME2,
    FOREIGN KEY ([BugId]) REFERENCES [dbo].[BugReports]([BugId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [dbo].[Users]([UserId]),
    FOREIGN KEY ([AssignedTo]) REFERENCES [dbo].[Users]([UserId]),
    FOREIGN KEY ([ManagerId]) REFERENCES [dbo].[Users]([UserId])
);

CREATE INDEX IX_Tickets_Status ON [dbo].[Tickets]([Status]);
CREATE INDEX IX_Tickets_Priority ON [dbo].[Tickets]([Priority]);
CREATE INDEX IX_Tickets_BugId ON [dbo].[Tickets]([BugId]);
CREATE INDEX IX_Tickets_AssignedTo ON [dbo].[Tickets]([AssignedTo]);

-- Ticket Comments Table
CREATE TABLE [dbo].[TicketComments] (
    [CommentId] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [TicketId] UNIQUEIDENTIFIER NOT NULL,
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [Comment] NVARCHAR(MAX) NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([TicketId]) REFERENCES [dbo].[Tickets]([TicketId]),
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([UserId])
);

CREATE INDEX IX_TicketComments_TicketId ON [dbo].[TicketComments]([TicketId]);

-- Workflow Automation Logs Table
CREATE TABLE [dbo].[WorkflowLogs] (
    [LogId] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [TicketId] UNIQUEIDENTIFIER,
    [BugId] UNIQUEIDENTIFIER,
    [Action] NVARCHAR(200) NOT NULL,
    [Details] NVARCHAR(MAX),
    [TriggeredBy] NVARCHAR(100), -- 'User', 'AIAgent', 'System'
    [Status] NVARCHAR(50),
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([TicketId]) REFERENCES [dbo].[Tickets]([TicketId]),
    FOREIGN KEY ([BugId]) REFERENCES [dbo].[BugReports]([BugId])
);

CREATE INDEX IX_WorkflowLogs_TicketId ON [dbo].[WorkflowLogs]([TicketId]);
CREATE INDEX IX_WorkflowLogs_BugId ON [dbo].[WorkflowLogs]([BugId]);

-- Audit Trail Table
CREATE TABLE [dbo].[AuditTrail] (
    [AuditId] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [Action] NVARCHAR(200) NOT NULL,
    [EntityType] NVARCHAR(100),
    [EntityId] UNIQUEIDENTIFIER,
    [OldValues] NVARCHAR(MAX),
    [NewValues] NVARCHAR(MAX),
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([UserId])
);

CREATE INDEX IX_AuditTrail_UserId ON [dbo].[AuditTrail]([UserId]);
CREATE INDEX IX_AuditTrail_CreatedAt ON [dbo].[AuditTrail]([CreatedAt]);

-- AI Agent Configuration Table
CREATE TABLE [dbo].[AIAgentConfigs] (
    [ConfigId] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [AgentName] NVARCHAR(100) NOT NULL UNIQUE,
    [AgentType] NVARCHAR(50) NOT NULL, -- 'BugAnalyzer', 'TicketRouter', 'PriorityAssigner'
    [Configuration] NVARCHAR(MAX) NOT NULL, -- JSON format configuration
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

-- Notification Settings Table
CREATE TABLE [dbo].[NotificationSettings] (
    [NotificationId] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [UserId] UNIQUEIDENTIFIER NOT NULL UNIQUE,
    [NotifyOnBugReported] BIT NOT NULL DEFAULT 1,
    [NotifyOnTicketAssigned] BIT NOT NULL DEFAULT 1,
    [NotifyOnStatusChange] BIT NOT NULL DEFAULT 1,
    [NotifyOnComment] BIT NOT NULL DEFAULT 1,
    [PreferredNotificationMethod] NVARCHAR(50), -- 'Email', 'InApp', 'Both'
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([UserId])
);

-- Performance Metrics Table
CREATE TABLE [dbo].[PerformanceMetrics] (
    [MetricId] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [MetricType] NVARCHAR(100) NOT NULL,
    [Value] DECIMAL(18, 2) NOT NULL,
    [Unit] NVARCHAR(50),
    [Period] NVARCHAR(50), -- 'Daily', 'Weekly', 'Monthly'
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

GO

-- Stored Procedures

CREATE PROCEDURE sp_GetBugsByStatus
    @Status NVARCHAR(50)
AS
BEGIN
    SELECT * FROM [dbo].[BugReports]
    WHERE Status = @Status
    ORDER BY CreatedAt DESC;
END;
GO

CREATE PROCEDURE sp_GetTicketsByAssignee
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT * FROM [dbo].[Tickets]
    WHERE AssignedTo = @UserId AND Status != 'Closed'
    ORDER BY Priority DESC, CreatedAt ASC;
END;
GO

CREATE PROCEDURE sp_CreateTicketFromBug
    @BugId UNIQUEIDENTIFIER,
    @CreatedBy UNIQUEIDENTIFIER
AS
BEGIN
    DECLARE @TicketNumber NVARCHAR(50) = 'TKT-' + FORMAT(GETUTCDATE(), 'yyyyMMddHHmmss');
    DECLARE @BugTitle NVARCHAR(255);
    DECLARE @BugDescription NVARCHAR(MAX);
    DECLARE @Severity NVARCHAR(50);
    
    SELECT @BugTitle = Title, @BugDescription = Description, @Severity = Severity
    FROM [dbo].[BugReports]
    WHERE BugId = @BugId;
    
    INSERT INTO [dbo].[Tickets] 
    (TicketNumber, Title, Description, Status, Priority, BugId, CreatedBy)
    VALUES 
    (@TicketNumber, @BugTitle, @BugDescription, 'Open', @Severity, @BugId, @CreatedBy);
END;
GO

-- Sample Data Insertion

INSERT INTO [dbo].[Users] (Username, Email, PasswordHash, FirstName, LastName, Role, Department)
VALUES 
('john.engineer', 'john@autodetect.com', 'hash123', 'John', 'Engineer', 'Engineer', 'Engineering'),
('jane.dev', 'jane@autodetect.com', 'hash456', 'Jane', 'Developer', 'Developer', 'Development'),
('mike.manager', 'mike@autodetect.com', 'hash789', 'Mike', 'Manager', 'Manager', 'Management'),
('admin.user', 'admin@autodetect.com', 'hash999', 'Admin', 'User', 'Admin', 'Administration');

GO
