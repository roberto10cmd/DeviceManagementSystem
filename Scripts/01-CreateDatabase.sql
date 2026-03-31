-- Idempotent Database Creation Script for Device Management System
-- This script can be run multiple times safely

-- Create database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'DeviceManagementDB')
BEGIN
    CREATE DATABASE [DeviceManagementDB]
    PRINT 'Database DeviceManagementDB created successfully.'
END
ELSE
BEGIN
    PRINT 'Database DeviceManagementDB already exists.'
END
GO

USE [DeviceManagementDB]
GO

-- Create Users table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[Users] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Role] nvarchar(100) NOT NULL,
        [Location] nvarchar(100) NOT NULL,
        [CreatedAt] datetime2(7) NOT NULL,
        [UpdatedAt] datetime2(7) NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([Id] ASC)
    )
    PRINT 'Users table created successfully.'
END
ELSE
BEGIN
    PRINT 'Users table already exists.'
END
GO

-- Create Devices table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Devices' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[Devices] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Manufacturer] nvarchar(50) NOT NULL,
        [Type] nvarchar(20) NOT NULL,
        [OperatingSystem] nvarchar(50) NOT NULL,
        [OsVersion] nvarchar(20) NULL,
        [Processor] nvarchar(100) NULL,
        [RamAmount] int NOT NULL,
        [Description] nvarchar(500) NULL,
        [UserId] int NULL,
        [CreatedAt] datetime2(7) NOT NULL,
        [UpdatedAt] datetime2(7) NOT NULL,
        CONSTRAINT [PK_Devices] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_Devices_Users_UserId] FOREIGN KEY([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE SET NULL
    )
    PRINT 'Devices table created successfully.'
END
ELSE
BEGIN
    PRINT 'Devices table already exists.'
END
GO

-- Create index on foreign key if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Devices_UserId' AND object_id = OBJECT_ID('Devices'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Devices_UserId] ON [dbo].[Devices] ([UserId])
    PRINT 'Index IX_Devices_UserId created successfully.'
END
ELSE
BEGIN
    PRINT 'Index IX_Devices_UserId already exists.'
END
GO

PRINT 'Database schema setup completed successfully!'
GO