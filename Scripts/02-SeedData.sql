-- Idempotent Data Population Script for Device Management System
-- This script can be run multiple times safely

USE [DeviceManagementDB]
GO

-- Insert Users if they don't exist
IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Id] = 1)
BEGIN
    SET IDENTITY_INSERT [Users] ON
    INSERT INTO [Users] ([Id], [Name], [Role], [Location], [CreatedAt], [UpdatedAt])
    VALUES (1, N'John Doe', N'Software Developer', N'Bucharest', GETUTCDATE(), GETUTCDATE())
    SET IDENTITY_INSERT [Users] OFF
    PRINT 'User John Doe inserted successfully.'
END
ELSE
BEGIN
    PRINT 'User John Doe already exists.'
END

IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Id] = 2)
BEGIN
    SET IDENTITY_INSERT [Users] ON
    INSERT INTO [Users] ([Id], [Name], [Role], [Location], [CreatedAt], [UpdatedAt])
    VALUES (2, N'Jane Smith', N'Project Manager', N'Cluj-Napoca', GETUTCDATE(), GETUTCDATE())
    SET IDENTITY_INSERT [Users] OFF
    PRINT 'User Jane Smith inserted successfully.'
END
ELSE
BEGIN
    PRINT 'User Jane Smith already exists.'
END

IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Id] = 3)
BEGIN
    SET IDENTITY_INSERT [Users] ON
    INSERT INTO [Users] ([Id], [Name], [Role], [Location], [CreatedAt], [UpdatedAt])
    VALUES (3, N'Mike Johnson', N'QA Engineer', N'Timișoara', GETUTCDATE(), GETUTCDATE())
    SET IDENTITY_INSERT [Users] OFF
    PRINT 'User Mike Johnson inserted successfully.'
END
ELSE
BEGIN
    PRINT 'User Mike Johnson already exists.'
END

IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Id] = 4)
BEGIN
    SET IDENTITY_INSERT [Users] ON
    INSERT INTO [Users] ([Id], [Name], [Role], [Location], [CreatedAt], [UpdatedAt])
    VALUES (4, N'Alice Brown', N'UI/UX Designer', N'Bucharest', GETUTCDATE(), GETUTCDATE())
    SET IDENTITY_INSERT [Users] OFF
    PRINT 'User Alice Brown inserted successfully.'
END
ELSE
BEGIN
    PRINT 'User Alice Brown already exists.'
END

IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Id] = 5)
BEGIN
    SET IDENTITY_INSERT [Users] ON
    INSERT INTO [Users] ([Id], [Name], [Role], [Location], [CreatedAt], [UpdatedAt])
    VALUES (5, N'David Wilson', N'DevOps Engineer', N'Iași', GETUTCDATE(), GETUTCDATE())
    SET IDENTITY_INSERT [Users] OFF
    PRINT 'User David Wilson inserted successfully.'
END
ELSE
BEGIN
    PRINT 'User David Wilson already exists.'
END
GO

-- Insert Devices if they don't exist
IF NOT EXISTS (SELECT 1 FROM [Devices] WHERE [Id] = 1)
BEGIN
    SET IDENTITY_INSERT [Devices] ON
    INSERT INTO [Devices] ([Id], [Name], [Manufacturer], [Type], [OperatingSystem], [OsVersion], [Processor], [RamAmount], [Description], [UserId], [CreatedAt], [UpdatedAt])
    VALUES (1, N'iPhone 14 Pro', N'Apple', N'phone', N'iOS', N'17.2', N'A16 Bionic', 6, N'Company phone for software development', 1, GETUTCDATE(), GETUTCDATE())
    SET IDENTITY_INSERT [Devices] OFF
    PRINT 'Device iPhone 14 Pro inserted successfully.'
END
ELSE
BEGIN
    PRINT 'Device iPhone 14 Pro already exists.'
END

IF NOT EXISTS (SELECT 1 FROM [Devices] WHERE [Id] = 2)
BEGIN
    SET IDENTITY_INSERT [Devices] ON
    INSERT INTO [Devices] ([Id], [Name], [Manufacturer], [Type], [OperatingSystem], [OsVersion], [Processor], [RamAmount], [Description], [UserId], [CreatedAt], [UpdatedAt])
    VALUES (2, N'iPad Air', N'Apple', N'tablet', N'iPadOS', N'17.2', N'M1', 8, N'Tablet pentru prezentări și design', 2, GETUTCDATE(), GETUTCDATE())
    SET IDENTITY_INSERT [Devices] OFF
    PRINT 'Device iPad Air inserted successfully.'
END
ELSE
BEGIN
    PRINT 'Device iPad Air already exists.'
END

IF NOT EXISTS (SELECT 1 FROM [Devices] WHERE [Id] = 3)
BEGIN
    SET IDENTITY_INSERT [Devices] ON
    INSERT INTO [Devices] ([Id], [Name], [Manufacturer], [Type], [OperatingSystem], [OsVersion], [Processor], [RamAmount], [Description], [UserId], [CreatedAt], [UpdatedAt])
    VALUES (3, N'Samsung Galaxy S23', N'Samsung', N'phone', N'Android', N'14', N'Snapdragon 8 Gen 2', 8, N'Android testing device', 3, GETUTCDATE(), GETUTCDATE())
    SET IDENTITY_INSERT [Devices] OFF
    PRINT 'Device Samsung Galaxy S23 inserted successfully.'
END
ELSE
BEGIN
    PRINT 'Device Samsung Galaxy S23 already exists.'
END

IF NOT EXISTS (SELECT 1 FROM [Devices] WHERE [Id] = 4)
BEGIN
    SET IDENTITY_INSERT [Devices] ON
    INSERT INTO [Devices] ([Id], [Name], [Manufacturer], [Type], [OperatingSystem], [OsVersion], [Processor], [RamAmount], [Description], [UserId], [CreatedAt], [UpdatedAt])
    VALUES (4, N'iPhone 13', N'Apple', N'phone', N'iOS', N'17.1', N'A15 Bionic', 4, N'Backup testing device', NULL, GETUTCDATE(), GETUTCDATE())
    SET IDENTITY_INSERT [Devices] OFF
    PRINT 'Device iPhone 13 inserted successfully.'
END
ELSE
BEGIN
    PRINT 'Device iPhone 13 already exists.'
END

IF NOT EXISTS (SELECT 1 FROM [Devices] WHERE [Id] = 5)
BEGIN
    SET IDENTITY_INSERT [Devices] ON
    INSERT INTO [Devices] ([Id], [Name], [Manufacturer], [Type], [OperatingSystem], [OsVersion], [Processor], [RamAmount], [Description], [UserId], [CreatedAt], [UpdatedAt])
    VALUES (5, N'MacBook Pro 13"', N'Apple', N'phone', N'macOS', N'Sonoma 14.2', N'M2', 16, N'Laptop pentru development', 1, GETUTCDATE(), GETUTCDATE())
    SET IDENTITY_INSERT [Devices] OFF
    PRINT 'Device MacBook Pro inserted successfully.'
END
ELSE
BEGIN
    PRINT 'Device MacBook Pro already exists.'
END

IF NOT EXISTS (SELECT 1 FROM [Devices] WHERE [Id] = 6)
BEGIN
    SET IDENTITY_INSERT [Devices] ON
    INSERT INTO [Devices] ([Id], [Name], [Manufacturer], [Type], [OperatingSystem], [OsVersion], [Processor], [RamAmount], [Description], [UserId], [CreatedAt], [UpdatedAt])
    VALUES (6, N'Surface Pro 9', N'Microsoft', N'tablet', N'Windows', N'11', N'Intel Core i7', 16, N'2-in-1 device pentru prezentări', 4, GETUTCDATE(), GETUTCDATE())
    SET IDENTITY_INSERT [Devices] OFF
    PRINT 'Device Surface Pro 9 inserted successfully.'
END
ELSE
BEGIN
    PRINT 'Device Surface Pro 9 already exists.'
END

IF NOT EXISTS (SELECT 1 FROM [Devices] WHERE [Id] = 7)
BEGIN
    SET IDENTITY_INSERT [Devices] ON
    INSERT INTO [Devices] ([Id], [Name], [Manufacturer], [Type], [OperatingSystem], [OsVersion], [Processor], [RamAmount], [Description], [UserId], [CreatedAt], [UpdatedAt])
    VALUES (7, N'Google Pixel 7', N'Google', N'phone', N'Android', N'13', N'Google Tensor G2', 8, N'Testing device pentru Android apps', NULL, GETUTCDATE(), GETUTCDATE())
    SET IDENTITY_INSERT [Devices] OFF
    PRINT 'Device Google Pixel 7 inserted successfully.'
END
ELSE
BEGIN
    PRINT 'Device Google Pixel 7 already exists.'
END

IF NOT EXISTS (SELECT 1 FROM [Devices] WHERE [Id] = 8)
BEGIN
    SET IDENTITY_INSERT [Devices] ON
    INSERT INTO [Devices] ([Id], [Name], [Manufacturer], [Type], [OperatingSystem], [OsVersion], [Processor], [RamAmount], [Description], [UserId], [CreatedAt], [UpdatedAt])
    VALUES (8, N'ThinkPad X1 Carbon', N'Lenovo', N'phone', N'Windows', N'11 Pro', N'Intel Core i7-1260P', 32, N'Laptop pentru DevOps și server management', 5, GETUTCDATE(), GETUTCDATE())
    SET IDENTITY_INSERT [Devices] OFF
    PRINT 'Device ThinkPad X1 Carbon inserted successfully.'
END
ELSE
BEGIN
    PRINT 'Device ThinkPad X1 Carbon already exists.'
END
GO

PRINT 'Data population completed successfully!'
GO

-- Show summary of inserted data
SELECT 'Users' as TableName, COUNT(*) as RecordCount FROM [Users]
UNION ALL
SELECT 'Devices' as TableName, COUNT(*) as RecordCount FROM [Devices]
GO