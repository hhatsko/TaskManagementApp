-- Task Management App Database Schema
-- Database-First Approach
-- Free SQL Server Express/LocalDB

USE master;
GO

-- Create Database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'TaskManagementDB')
BEGIN
    CREATE DATABASE TaskManagementDB;
END
GO

USE TaskManagementDB;
GO

PRINT 'Database TaskManagementDB created/selected successfully';
