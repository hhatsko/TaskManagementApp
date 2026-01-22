-- Create Tables for Task Management App
USE TaskManagementDB;
GO

-- Drop tables if they exist (for clean reinstall)
IF OBJECT_ID('ActivityLogs', 'U') IS NOT NULL DROP TABLE ActivityLogs;
IF OBJECT_ID('Comments', 'U') IS NOT NULL DROP TABLE Comments;
IF OBJECT_ID('Tasks', 'U') IS NOT NULL DROP TABLE Tasks;
IF OBJECT_ID('Projects', 'U') IS NOT NULL DROP TABLE Projects;
IF OBJECT_ID('Users', 'U') IS NOT NULL DROP TABLE Users;
GO

-- Users Table
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Role NVARCHAR(50) NOT NULL DEFAULT 'User', -- 'User' or 'Admin'
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT CK_Users_Role CHECK (Role IN ('User', 'Admin'))
);
GO

-- Projects Table
CREATE TABLE Projects (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    OwnerId INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_Projects_Users FOREIGN KEY (OwnerId) REFERENCES Users(Id) ON DELETE CASCADE
);
GO

-- Tasks Table
CREATE TABLE Tasks (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    ProjectId INT NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Todo', -- 'Todo', 'InProgress', 'Done'
    Priority NVARCHAR(50) NOT NULL DEFAULT 'Medium', -- 'Low', 'Medium', 'High', 'Critical'
    AssignedToId INT NULL,
    DueDate DATETIME2 NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_Tasks_Projects FOREIGN KEY (ProjectId) REFERENCES Projects(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Tasks_Users FOREIGN KEY (AssignedToId) REFERENCES Users(Id) ON DELETE NO ACTION,
    CONSTRAINT CK_Tasks_Status CHECK (Status IN ('Todo', 'InProgress', 'Done')),
    CONSTRAINT CK_Tasks_Priority CHECK (Priority IN ('Low', 'Medium', 'High', 'Critical'))
);
GO

-- Comments Table
CREATE TABLE Comments (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TaskId INT NOT NULL,
    UserId INT NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_Comments_Tasks FOREIGN KEY (TaskId) REFERENCES Tasks(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Comments_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE NO ACTION
);
GO

-- ActivityLogs Table (Audit Trail)
CREATE TABLE ActivityLogs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EntityType NVARCHAR(100) NOT NULL, -- 'Project', 'Task', 'Comment', 'User'
    EntityId INT NOT NULL,
    Action NVARCHAR(50) NOT NULL, -- 'Created', 'Updated', 'Deleted', 'StatusChanged'
    UserId INT NULL,
    Changes NVARCHAR(MAX) NULL, -- JSON format
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_ActivityLogs_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE SET NULL
);
GO

-- Create Indexes for Performance
CREATE NONCLUSTERED INDEX IX_Projects_OwnerId ON Projects(OwnerId);
CREATE NONCLUSTERED INDEX IX_Tasks_ProjectId ON Tasks(ProjectId);
CREATE NONCLUSTERED INDEX IX_Tasks_AssignedToId ON Tasks(AssignedToId);
CREATE NONCLUSTERED INDEX IX_Tasks_Status ON Tasks(Status);
CREATE NONCLUSTERED INDEX IX_Comments_TaskId ON Comments(TaskId);
CREATE NONCLUSTERED INDEX IX_Comments_UserId ON Comments(UserId);
CREATE NONCLUSTERED INDEX IX_ActivityLogs_EntityType_EntityId ON ActivityLogs(EntityType, EntityId);
CREATE NONCLUSTERED INDEX IX_ActivityLogs_CreatedAt ON ActivityLogs(CreatedAt DESC);
GO

PRINT 'Tables created successfully with indexes';
