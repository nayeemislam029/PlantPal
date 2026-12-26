-- Run once to create database (if not exists)
IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = 'PlantPal')
BEGIN
    CREATE DATABASE PlantPal;
END
GO

USE PlantPal;
GO

SET NOCOUNT ON;
GO

-- 1. Roles (only 2: Admin, User)
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Roles')
BEGIN
    CREATE TABLE dbo.Roles (
        RoleId   INT IDENTITY(1,1) PRIMARY KEY,
        Name     NVARCHAR(50) NOT NULL UNIQUE
    );
END
GO

-- 2. Users
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE dbo.Users (
        UserId       INT IDENTITY(1,1) PRIMARY KEY,
        Username     NVARCHAR(100) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(256) NOT NULL,
        Email        NVARCHAR(256) NULL,
        RoleId       INT NOT NULL,
        IsActive     BIT NOT NULL DEFAULT(1),
        CreatedAt    DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        LastLogin    DATETIME2 NULL,
        CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId)
    );
    CREATE INDEX IX_Users_RoleId ON dbo.Users(RoleId);
END
GO

-- 3. Plants
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Plants')
BEGIN
    CREATE TABLE dbo.Plants (
        PlantId      INT IDENTITY(1,1) PRIMARY KEY,
        UserId       INT NOT NULL,
        Name         NVARCHAR(150) NOT NULL,
        Species      NVARCHAR(150) NULL,
        PlantType    NVARCHAR(20) NOT NULL,     -- IndoorPlant, OutdoorPlant, Succulent
        Location     NVARCHAR(100) NULL,
        PurchaseDate DATE NOT NULL,
        LastWatered  DATE NOT NULL,
        Notes        NVARCHAR(500) NULL,
        CONSTRAINT FK_Plants_Users FOREIGN KEY (UserId)
            REFERENCES dbo.Users(UserId) ON DELETE CASCADE
    );
    CREATE INDEX IX_Plants_UserId ON dbo.Plants(UserId);
END
GO

-- 4. Seed Roles
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleId = 1)
BEGIN
    SET IDENTITY_INSERT dbo.Roles ON;
    INSERT INTO dbo.Roles (RoleId, Name) VALUES
        (1, 'Admin'),
        (2, 'User');
    SET IDENTITY_INSERT dbo.Roles OFF;
    DBCC CHECKIDENT ('dbo.Roles', RESEED, 2);
END
GO

-- 5. Seed admin (password: Admin@123)
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'admin')
BEGIN
    DECLARE @pwd NVARCHAR(256);
    SET @pwd = CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', 'Admin@123'), 1);
    INSERT INTO dbo.Users (Username, PasswordHash, Email, RoleId, IsActive)
    VALUES ('admin', @pwd, 'admin@plantpal.local', 1, 1);
END
GO

-- Verify
SELECT 'Tables' AS Kind, COUNT(*) AS Count FROM sys.tables
UNION ALL SELECT 'Roles', COUNT(*) FROM dbo.Roles
UNION ALL SELECT 'Users', COUNT(*) FROM dbo.Users;
GO
