# 🔧 حل مشكلة "Invalid credentials" في Login

## المشكلة
عند محاولة Login، يظهر خطأ: **"Invalid credentials"**

## الأسباب المحتملة

1. ✅ **User غير موجود في Database**
2. ✅ **Password Hash غير صحيح**
3. ✅ **User غير Active (IsActive = false)**
4. ✅ **Email غير صحيح**

## الحلول السريعة

### الحل 1: استخدام Register (الأسهل) ⭐

أنشئ User جديد عبر Register endpoint:

```bash
POST https://localhost:7109/api/v1/auth/register
Content-Type: application/json

{
  "userName": "testuser",
  "email": "test@example.com",
  "password": "Test@123",
  "confirmPassword": "Test@123",
  "firstName": "Test",
  "lastName": "User"
}
```

بعدها استخدم نفس الـ Credentials للـ Login.

### الحل 2: استخدام Admin User الافتراضي

إذا تم إنشاء Admin User عبر Seed Data:

- **Email:** `admin@crm.com`
- **Password:** `Admin@123`

**ملاحظة:** تأكد من أن Seed Data تم تشغيله (أعد تشغيل API).

### الحل 3: حساب Password Hash يدوياً

#### أ. استخدام Test Endpoint

```bash
GET https://localhost:7109/api/v1/test/hash-password?password=Admin@123
```

سيُرجع Hash الصحيح.

#### ب. استخدام PowerShell

```powershell
$password = "Admin@123"
$bytes = [System.Text.Encoding]::UTF8.GetBytes($password)
$hash = [System.Security.Cryptography.SHA256]::Create().ComputeHash($bytes)
$base64 = [Convert]::ToBase64String($hash)
Write-Host $base64
```

#### ج. تحديث User في Database

```sql
-- استبدل 'YOUR_HASH' بالـ Hash من الخطوة السابقة
UPDATE Users 
SET PasswordHash = 'YOUR_HASH'
WHERE Email = 'admin@crm.com';
```

### الحل 4: التحقق من User في Database

```sql
-- تحقق من وجود User
SELECT 
    Id,
    UserName,
    Email,
    IsActive,
    PasswordHash
FROM Users
WHERE Email = 'admin@crm.com';

-- إذا كان IsActive = 0، فعّله
UPDATE Users
SET IsActive = 1
WHERE Email = 'admin@crm.com';
```

## خطوات Debug

### 1. تحقق من Backend Logs

افتح Console Output للـ API وابحث عن:
- `Login attempt with non-existent email`
- `Login attempt for inactive user`
- `Invalid password attempt`

### 2. تحقق من Swagger

1. افتح `https://localhost:7109/swagger`
2. جرب `/api/v1/Auth/login` مباشرة
3. استخدم:
   - Email: `admin@crm.com`
   - Password: `Admin@123`

### 3. تحقق من Frontend

افتح Browser Console (F12) وتحقق من:
- Network requests
- Error messages
- Response data

## الحل الموصى به

**الأفضل هو استخدام Register endpoint لإنشاء User جديد:**

1. افتح Frontend: `http://localhost:3000/register`
2. أنشئ حساب جديد
3. استخدم نفس الـ Credentials للـ Login

أو:

1. افتح Swagger
2. استخدم `/api/v1/auth/register`
3. أنشئ User جديد
4. استخدم `/api/v1/auth/login` للـ Login

## بعد الإصلاح

بعد تطبيق أي حل، جرّب Login مرة أخرى:

```bash
POST https://localhost:7109/api/v1/auth/login
Content-Type: application/json

{
  "email": "your-email@example.com",
  "password": "YourPassword"
}
```

يجب أن يعمل الآن! ✅

## ملاحظات مهمة

1. **Password Hash:** النظام يستخدم SHA256 + Base64
2. **Case Sensitive:** Email و Password حساسة لحالة الأحرف
3. **Active Users Only:** فقط Users مع `IsActive = true` يمكنهم Login
4. **Seed Data:** تأكد من تشغيل Seed Data عند أول تشغيل
