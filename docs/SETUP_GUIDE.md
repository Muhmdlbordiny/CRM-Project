# 🚀 Setup Guide - CRM System

دليل شامل لإعداد وتشغيل نظام CRM.

## المتطلبات الأساسية

### Backend
- .NET 8 SDK
- SQL Server (LocalDB أو Express)
- Visual Studio 2022 أو VS Code

### Frontend
- Node.js 18+ و npm/yarn
- VS Code (موصى به)

## خطوات الإعداد

### 1. إعداد Backend

#### أ. استعادة المشروع
```bash
cd src/CRM.API
dotnet restore
```

#### ب. تحديث Connection String
افتح `src/CRM.API/appsettings.json` وعدّل Connection String:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CRM_DB;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

#### ج. إنشاء Database
```bash
cd src/CRM.API
dotnet ef migrations add InitialCreate --project ../CRM.Infrastructure
dotnet ef database update
```

**ملاحظة:** إذا لم يكن EF Tools مثبت:
```bash
dotnet tool install --global dotnet-ef
```

#### د. تشغيل Backend
```bash
cd src/CRM.API
dotnet run
```

الـ API سيكون متاح على:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger: `https://localhost:5001/swagger`

### 2. إعداد Frontend

#### أ. تثبيت Dependencies
```bash
cd frontend
npm install
```

#### ب. إعداد Environment Variables
أنشئ ملف `.env` في مجلد `frontend/`:

```env
VITE_API_URL=http://localhost:5001/api/v1
```

#### ج. تشغيل Frontend
```bash
npm run dev
```

الـ Frontend سيكون متاح على: `http://localhost:3000`

## إنشاء User Admin افتراضي

بعد إنشاء Database، قم بتشغيل SQL Script التالي:

```sql
-- إنشاء Roles
INSERT INTO Roles (Id, Name, Description, CreatedAt)
VALUES 
    (NEWID(), 'Admin', 'Administrator Role', GETUTCDATE()),
    (NEWID(), 'Manager', 'Manager Role', GETUTCDATE()),
    (NEWID(), 'Sales', 'Sales Role', GETUTCDATE()),
    (NEWID(), 'Support', 'Support Role', GETUTCDATE());

-- إنشاء Admin User
-- Password: Admin@123 (يجب Hash في Production)
DECLARE @UserId UNIQUEIDENTIFIER = NEWID();
DECLARE @AdminRoleId UNIQUEIDENTIFIER = (SELECT Id FROM Roles WHERE Name = 'Admin');

INSERT INTO Users (Id, UserName, Email, PasswordHash, FirstName, LastName, IsActive, CreatedAt)
VALUES (@UserId, 'admin', 'admin@crm.com', 'HASHED_PASSWORD_HERE', 'Admin', 'User', 1, GETUTCDATE());

INSERT INTO UserRoles (UserId, RoleId)
VALUES (@UserId, @AdminRoleId);
```

**ملاحظة:** في Production، استخدم ASP.NET Identity PasswordHasher لـ Hash الـ Password.

## اختبار النظام

### 1. اختبار Backend
1. افتح Swagger UI: `https://localhost:5001/swagger`
2. جرب `/api/v1/auth/login` endpoint
3. استخدم Credentials:
   - Email: `admin@crm.com`
   - Password: `Admin@123`

### 2. اختبار Frontend
1. افتح `http://localhost:3000`
2. سجل الدخول باستخدام نفس Credentials
3. جرب عرض Customers List

## Troubleshooting

### مشكلة: Database Connection Failed
- تأكد من تشغيل SQL Server
- تحقق من Connection String
- تأكد من وجود Database

### مشكلة: CORS Error
- تأكد من إعداد CORS في `Program.cs`
- تحقق من أن Frontend URL صحيح

### مشكلة: JWT Token Invalid
- تحقق من JwtSettings في `appsettings.json`
- تأكد من أن Secret Key طويل بما فيه الكفاية (32+ characters)

## الخطوات التالية

1. **Seed Data:** أنشئ Seed Data للـ Roles و Users
2. **Password Hashing:** استخدم BCrypt أو ASP.NET Identity
3. **File Upload:** أضف File Upload للـ Documents
4. **Email Service:** أضف Email Service للإشعارات
5. **Real-time:** أضف SignalR للـ Real-time Updates

## Production Deployment

### Backend
- استخدم Environment Variables للـ Configuration
- فعّل HTTPS
- استخدم Production Database
- فعّل Logging (Serilog + Application Insights)

### Frontend
- Build: `npm run build`
- استخدم Static Hosting (Vercel, Netlify)
- أضف Environment Variables في Hosting Platform

## الدعم

للمساعدة أو الأسئلة، راجع:
- `docs/ARCHITECTURE.md` - شرح Architecture
- `docs/API_ENDPOINTS.md` - قائمة API Endpoints
- `docs/DATABASE_SCHEMA.md` - Database Schema
