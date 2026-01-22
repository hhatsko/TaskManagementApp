-- Seed Initial Data for Task Management App
USE TaskManagementDB;
GO

-- Insert Sample Users
-- Passwords: Admin123! for admin, User123! for regular users (hashed with BCrypt)
INSERT INTO Users (Email, PasswordHash, FirstName, LastName, Role, CreatedAt, UpdatedAt)
VALUES 
    ('admin@taskapp.com', '$2a$11$.xgecnL6anfkq2fi52hguuNvM9.zjaKOpz72LhrfpEdCUjmQsbRPK', 'Admin', 'User', 'Admin', GETUTCDATE(), GETUTCDATE()),
    ('john.doe@example.com', '$2a$11$FI12YiONgysh6di5OH7pYO78oMoXDAJjP4quYLBl3I1ySq05T4qpe', 'John', 'Doe', 'User', GETUTCDATE(), GETUTCDATE()),
    ('jane.smith@example.com', '$2a$11$FI12YiONgysh6di5OH7pYO78oMoXDAJjP4quYLBl3I1ySq05T4qpe', 'Jane', 'Smith', 'User', GETUTCDATE(), GETUTCDATE());
GO

-- Insert Sample Projects
INSERT INTO Projects (Name, Description, OwnerId, CreatedAt, UpdatedAt)
VALUES 
    ('Website Redesign', 'Complete redesign of the company website with modern UI/UX', 2, GETUTCDATE(), GETUTCDATE()),
    ('Mobile App Development', 'Build cross-platform mobile app for customers', 2, GETUTCDATE(), GETUTCDATE()),
    ('Database Migration', 'Migrate legacy database to new architecture', 3, GETUTCDATE(), GETUTCDATE());
GO

-- Insert Sample Tasks
INSERT INTO Tasks (Title, Description, ProjectId, Status, Priority, AssignedToId, DueDate, CreatedAt, UpdatedAt)
VALUES 
    ('Design Homepage', 'Create mockups for new homepage layout', 1, 'Todo', 'High', 2, DATEADD(DAY, 7, GETUTCDATE()), GETUTCDATE(), GETUTCDATE()),
    ('Setup Development Environment', 'Configure local dev environment with latest tools', 1, 'InProgress', 'Medium', 2, DATEADD(DAY, 3, GETUTCDATE()), GETUTCDATE(), GETUTCDATE()),
    ('Write API Endpoints', 'Implement REST API for user management', 2, 'InProgress', 'Critical', 3, DATEADD(DAY, 14, GETUTCDATE()), GETUTCDATE(), GETUTCDATE()),
    ('Design Database Schema', 'Create ER diagram and table structures', 2, 'Done', 'High', 3, DATEADD(DAY, -2, GETUTCDATE()), GETUTCDATE(), GETUTCDATE()),
    ('Analyze Current Database', 'Document current database structure and dependencies', 3, 'Todo', 'Medium', NULL, DATEADD(DAY, 10, GETUTCDATE()), GETUTCDATE(), GETUTCDATE());
GO

-- Insert Sample Comments
INSERT INTO Comments (TaskId, UserId, Content, CreatedAt)
VALUES 
    (1, 2, 'I''ve started working on the wireframes. Should have something to review by tomorrow.', GETUTCDATE()),
    (2, 2, 'Development environment is almost ready. Just need to configure the database connection.', DATEADD(HOUR, -2, GETUTCDATE())),
    (3, 3, 'API endpoints are 60% complete. Authentication is working well.', DATEADD(HOUR, -5, GETUTCDATE())),
    (4, 3, 'Database schema is finalized and approved by the team.', DATEADD(DAY, -1, GETUTCDATE()));
GO

-- Insert Sample Activity Logs
INSERT INTO ActivityLogs (EntityType, EntityId, Action, UserId, Changes, CreatedAt)
VALUES 
    ('Project', 1, 'Created', 2, '{"Name":"Website Redesign","Description":"Complete redesign of the company website with modern UI/UX"}', DATEADD(DAY, -7, GETUTCDATE())),
    ('Task', 1, 'Created', 2, '{"Title":"Design Homepage","Status":"Todo","Priority":"High"}', DATEADD(DAY, -6, GETUTCDATE())),
    ('Task', 2, 'StatusChanged', 2, '{"OldStatus":"Todo","NewStatus":"InProgress"}', DATEADD(DAY, -3, GETUTCDATE())),
    ('Task', 4, 'StatusChanged', 3, '{"OldStatus":"InProgress","NewStatus":"Done"}', DATEADD(DAY, -2, GETUTCDATE())),
    ('Comment', 1, 'Created', 2, '{"Content":"I''ve started working on the wireframes..."}', GETUTCDATE());
GO

PRINT 'Sample data inserted successfully';
PRINT '';
PRINT 'Test Users:';
PRINT '  Admin: admin@taskapp.com (Role: Admin)';
PRINT '  John Doe: john.doe@example.com (Role: User)';
PRINT '  Jane Smith: jane.smith@example.com (Role: User)';
PRINT '';
PRINT 'Note: Replace password hashes with real BCrypt hashes in production';
