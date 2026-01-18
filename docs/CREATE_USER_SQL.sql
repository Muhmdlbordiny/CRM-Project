-- SQL Script to Create/Update User with Correct Password Hash
-- Use this if you need to manually create or fix a user

-- Step 1: Create User with Hashed Password
-- Password: Admin@123
-- Hash (SHA256 Base64): يجب حسابها من C# Code

-- Example: Hash "Admin@123" using SHA256
-- في C#:
-- using var sha256 = SHA256.Create();
-- var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes("Admin@123"));
-- var hash = Convert.ToBase64String(hashedBytes);

-- أو استخدم PowerShell:
-- $password = "Admin@123"
-- $bytes = [System.Text.Encoding]::UTF8.GetBytes($password)
-- $hash = [System.Security.Cryptography.SHA256]::Create().ComputeHash($bytes)
-- $base64 = [Convert]::ToBase64String($hash)
-- Write-Host $base64

-- Step 2: Insert User
DECLARE @UserId UNIQUEIDENTIFIER = NEWID();
DECLARE @SalesRoleId UNIQUEIDENTIFIER = (SELECT Id FROM Roles WHERE Name = 'Sales');

-- استبدل 'YOUR_HASHED_PASSWORD' بالـ Hash الفعلي
-- Hash لـ "Admin@123" = "x61Ey612Kl2gp2ml3Q9+xUrF7vzKQN5oJ4Qz0pM1O0=" (مثال)
INSERT INTO Users (Id, UserName, Email, PasswordHash, FirstName, LastName, IsActive, CreatedAt)
VALUES (
    @UserId,
    'admin',
    'admin@crm.com',
    'x61Ey612Kl2gp2ml3Q9+xUrF7vzKQN5oJ4Qz0pM1O0=', -- استبدل بالـ Hash الصحيح
    'Admin',
    'User',
    1,
    GETUTCDATE()
);

-- Step 3: Assign Role
IF @SalesRoleId IS NOT NULL
BEGIN
    INSERT INTO UserRoles (UserId, RoleId)
    VALUES (@UserId, @SalesRoleId);
END

-- Step 4: Verify
SELECT 
    u.Id,
    u.UserName,
    u.Email,
    u.IsActive,
    r.Name AS RoleName
FROM Users u
LEFT JOIN UserRoles ur ON u.Id = ur.UserId
LEFT JOIN Roles r ON ur.RoleId = r.Id
WHERE u.Email = 'admin@crm.com';
