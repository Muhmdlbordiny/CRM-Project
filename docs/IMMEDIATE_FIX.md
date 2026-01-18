# 🚨 حل فوري لمشكلة Login

## المشكلة
خطأ 401 عند Login - "Invalid credentials"

## السبب
**Seed Data معطل** - لا يوجد Users أو Roles في Database!

## الحل الفوري (اختر واحد)

### ✅ الحل 1: تفعيل Seed Data (تم إصلاحه)

الكود تم تحديثه. فقط:

1. **أعد تشغيل الـ API**
2. سيتم إنشاء Roles و Admin User تلقائياً
3. استخدم:
   - Email: `admin@crm.com`
   - Password: `Admin@123`

### ✅ الحل 2: استخدام Register (الأسرع)

1. افتح Frontend: `http://localhost:3000/register`
2. أنشئ حساب جديد
3. استخدم نفس الـ Credentials للـ Login

أو عبر Swagger:
```bash
POST https://localhost:44398/api/v1/auth/register
{
  "userName": "testuser",
  "email": "test@example.com",
  "password": "Test@123",
  "confirmPassword": "Test@123",
  "firstName": "Test",
  "lastName": "User"
}
```

### ✅ الحل 3: استخدام SQL Script

شغّل هذا SQL في Database:

```sql
-- 1. إنشاء Roles
IF NOT EXISTS (SELECT 1 FROM Roles WHERE Name = 'Admin')
BEGIN
    INSERT INTO Roles (Id, Name, Description, CreatedAt)
    VALUES (NEWID(), 'Admin', 'Administrator Role', GETUTCDATE());
END

IF NOT EXISTS (SELECT 1 FROM Roles WHERE Name = 'Sales')
BEGIN
    INSERT INTO Roles (Id, Name, Description, CreatedAt)
    VALUES (NEWID(), 'Sales', 'Sales Role', GETUTCDATE());
END

-- 2. حساب Password Hash
-- استخدم Test Endpoint: GET /api/v1/test/hash-password?password=Admin@123
-- أو PowerShell:
-- $password = "Admin@123"
-- $bytes = [System.Text.Encoding]::UTF8.GetBytes($password)
-- $hash = [System.Security.Cryptography.SHA256]::Create().ComputeHash($bytes)
-- $base64 = [Convert]::ToBase64String($hash)
-- Write-Host $base64

-- 3. إنشاء Admin User
-- استبدل 'YOUR_HASH' بالـ Hash من Test Endpoint
DECLARE @UserId UNIQUEIDENTIFIER = NEWID();
DECLARE @AdminRoleId UNIQUEIDENTIFIER = (SELECT Id FROM Roles WHERE Name = 'Admin');

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'admin@crm.com')
BEGIN
    INSERT INTO Users (Id, UserName, Email, PasswordHash, FirstName, LastName, IsActive, CreatedAt)
    VALUES (
        @UserId,
        'admin',
        'admin@crm.com',
        'YOUR_HASH_HERE', -- استبدل بالـ Hash من Test Endpoint
        'Admin',
        'User',
        1,
        GETUTCDATE()
    );
    
    IF @AdminRoleId IS NOT NULL
    BEGIN
        INSERT INTO UserRoles (UserId, RoleId)
        VALUES (@UserId, @AdminRoleId);
    END
END
```

## خطوات سريعة

### الطريقة الأسهل:
1. **أعد تشغيل API** (Seed Data سيعمل تلقائياً)
2. استخدم Register لإنشاء User جديد
3. Login بنفس الـ Credentials

### التحقق:
```sql
-- تحقق من وجود Users
SELECT * FROM Users;

-- تحقق من وجود Roles
SELECT * FROM Roles;
```

## بعد الإصلاح

جرّب Login:
- Email: `admin@crm.com`
- Password: `Admin@123`

أو استخدم User الذي أنشأته عبر Register.

**يجب أن يعمل الآن! ✅**
