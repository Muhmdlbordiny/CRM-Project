# إصلاح خطأ Register: "Default role not found"

## المشكلة
عند محاولة التسجيل، يظهر الخطأ:
```
"Default role not found. Please contact administrator."
```

## السبب
لا توجد Roles في Database (Admin, Manager, Sales, Support).

## الحلول

### الحل 1: إعادة تشغيل API (الأسهل)
الكود الآن يحتوي على Seed Data تلقائي. فقط:

1. **أوقف الـ API** (إذا كان يعمل)
2. **أعد تشغيله**
3. سيتم إنشاء Roles تلقائياً عند أول تشغيل

### الحل 2: تشغيل SQL Script يدوياً
إذا كنت تريد إنشاء Roles يدوياً:

1. افتح SQL Server Management Studio
2. اتصل بـ Database: `CRM_DB`
3. شغّل الملف: `docs/SEED_ROLES.sql`

أو شغّل هذا الكود مباشرة:

```sql
-- Insert Roles
INSERT INTO Roles (Id, Name, Description, CreatedAt)
SELECT NEWID(), 'Admin', 'Administrator Role', GETUTCDATE()
WHERE NOT EXISTS (SELECT 1 FROM Roles WHERE Name = 'Admin');

INSERT INTO Roles (Id, Name, Description, CreatedAt)
SELECT NEWID(), 'Manager', 'Manager Role', GETUTCDATE()
WHERE NOT EXISTS (SELECT 1 FROM Roles WHERE Name = 'Manager');

INSERT INTO Roles (Id, Name, Description, CreatedAt)
SELECT NEWID(), 'Sales', 'Sales Role', GETUTCDATE()
WHERE NOT EXISTS (SELECT 1 FROM Roles WHERE Name = 'Sales');

INSERT INTO Roles (Id, Name, Description, CreatedAt)
SELECT NEWID(), 'Support', 'Support Role', GETUTCDATE()
WHERE NOT EXISTS (SELECT 1 FROM Roles WHERE Name = 'Support');
```

### الحل 3: الكود الآن يدعم Auto-Create
الكود تم تحديثه لإنشاء Role "Sales" تلقائياً إذا لم يكن موجوداً. لكن الأفضل هو استخدام Seed Data.

## التحقق من الحل

بعد تطبيق أي حل، تحقق:

```sql
SELECT * FROM Roles;
```

يجب أن ترى 4 Roles:
- Admin
- Manager
- Sales
- Support

## بعد الإصلاح

جرّب Register مرة أخرى:

```bash
curl -X 'POST' \
  'https://localhost:44398/api/v1/Auth/register' \
  -H 'Content-Type: application/json' \
  -d '{
  "userName": "mohamedelbordiny",
  "email": "mohamedelbordiny@gmail.com",
  "password": "Mo@12345",
  "confirmPassword": "Mo@12345",
  "firstName": "Mohamed",
  "lastName": "Elbordiny",
  "phoneNumber": "01276738534"
}'
```

يجب أن يعمل الآن! ✅
