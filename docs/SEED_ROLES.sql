-- SQL Script to Seed Roles in CRM Database
-- Run this script in your SQL Server Database

-- Insert Roles if they don't exist
IF NOT EXISTS (SELECT 1 FROM Roles WHERE Name = 'Admin')
BEGIN
    INSERT INTO Roles (Id, Name, Description, CreatedAt)
    VALUES (NEWID(), 'Admin', 'Administrator Role', GETUTCDATE());
END

IF NOT EXISTS (SELECT 1 FROM Roles WHERE Name = 'Manager')
BEGIN
    INSERT INTO Roles (Id, Name, Description, CreatedAt)
    VALUES (NEWID(), 'Manager', 'Manager Role', GETUTCDATE());
END

IF NOT EXISTS (SELECT 1 FROM Roles WHERE Name = 'Sales')
BEGIN
    INSERT INTO Roles (Id, Name, Description, CreatedAt)
    VALUES (NEWID(), 'Sales', 'Sales Role', GETUTCDATE());
END

IF NOT EXISTS (SELECT 1 FROM Roles WHERE Name = 'Support')
BEGIN
    INSERT INTO Roles (Id, Name, Description, CreatedAt)
    VALUES (NEWID(), 'Support', 'Support Role', GETUTCDATE());
END

-- Optional: Create Default Admin User
-- Password: Admin@123 (Hashed with SHA256)
IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'admin@crm.com')
BEGIN
    DECLARE @AdminUserId UNIQUEIDENTIFIER = NEWID();
    DECLARE @AdminRoleId UNIQUEIDENTIFIER = (SELECT Id FROM Roles WHERE Name = 'Admin');
    
    -- Password Hash for "Admin@123" using SHA256
    -- Note: In production, use BCrypt or ASP.NET Identity PasswordHasher
    INSERT INTO Users (Id, UserName, Email, PasswordHash, FirstName, LastName, IsActive, CreatedAt)
    VALUES (
        @AdminUserId,
        'admin',
        'admin@crm.com',
        'HASHED_PASSWORD_HERE', -- Replace with actual hash
        'Admin',
        'User',
        1,
        GETUTCDATE()
    );
    
    IF @AdminRoleId IS NOT NULL
    BEGIN
        INSERT INTO UserRoles (UserId, RoleId)
        VALUES (@AdminUserId, @AdminRoleId);
    END
END
