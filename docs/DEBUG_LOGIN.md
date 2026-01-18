# 🔍 Debug Login Issues

## المشكلة: "Invalid credentials" عند Login

### الأسباب المحتملة:

1. **User غير موجود في Database**
2. **Password Hash غير صحيح**
3. **User غير Active**
4. **Email غير صحيح**

## خطوات Debug

### 1. تحقق من وجود User في Database

```sql
SELECT Id, UserName, Email, IsActive, PasswordHash 
FROM Users 
WHERE Email = 'your-email@example.com';
```

### 2. تحقق من Password Hash

إذا كان User موجود لكن Login لا يعمل، قد تكون المشكلة في Password Hash.

**الحل:** أنشئ User جديد عبر Register أو استخدم SQL Script:

```sql
-- Hash Password: Admin@123
-- استخدم هذا الكود في C# أو PowerShell لـ Hash Password
```

### 3. إنشاء User جديد عبر Register

الأفضل هو استخدام Register endpoint لإنشاء User جديد:

```bash
POST /api/v1/auth/register
{
  "userName": "testuser",
  "email": "test@example.com",
  "password": "Test@123",
  "confirmPassword": "Test@123",
  "firstName": "Test",
  "lastName": "User"
}
```

### 4. تحديث Password Hash يدوياً

إذا كنت تريد تحديث Password Hash لـ User موجود:

```sql
-- Hash Password: Admin@123
-- في C#:
-- using var sha256 = SHA256.Create();
-- var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes("Admin@123"));
-- var hash = Convert.ToBase64String(hashedBytes);

-- استبدل 'HASHED_PASSWORD' بالـ Hash الفعلي
UPDATE Users 
SET PasswordHash = 'HASHED_PASSWORD'
WHERE Email = 'admin@crm.com';
```

### 5. استخدام Admin User الافتراضي

إذا تم إنشاء Admin User عبر Seed Data:

- **Email:** `admin@crm.com`
- **Password:** `Admin@123`

## حل سريع: إنشاء User جديد

الأسهل هو استخدام Register endpoint لإنشاء User جديد، ثم استخدام نفس الـ Credentials للـ Login.

## التحقق من Logs

تحقق من Logs في Backend لمعرفة السبب الدقيق:

```csharp
// في AuthService.cs، تم إضافة Logging
// تحقق من Console Output أو Log Files
```

## Test Login مباشرة

جرّب Login عبر Swagger:

1. افتح `https://localhost:7109/swagger`
2. اذهب إلى `/api/v1/Auth/login`
3. استخدم:
   - Email: `admin@crm.com`
   - Password: `Admin@123`

إذا لم يعمل، استخدم Register لإنشاء User جديد.
