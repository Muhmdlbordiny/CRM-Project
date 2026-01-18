# ⚡ Quick Start Guide

دليل سريع لتشغيل النظام في دقائق.

## المتطلبات

- .NET 8 SDK
- Node.js 18+
- SQL Server (LocalDB)

## خطوات سريعة

### 1. Backend

```bash
# استعادة Packages
cd src/CRM.API
dotnet restore

# إنشاء Database
dotnet ef migrations add InitialCreate --project ../CRM.Infrastructure
dotnet ef database update

# تشغيل API
dotnet run
```

API سيكون على: `https://localhost:5001/swagger`

### 2. Frontend

```bash
# تثبيت Dependencies
cd frontend
npm install

# إنشاء ملف .env
echo "VITE_API_URL=http://localhost:5001/api/v1" > .env

# تشغيل Frontend
npm run dev
```

Frontend سيكون على: `http://localhost:3000`

## إنشاء Admin User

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
VALUES (@UserId, 'admin', 'admin@crm.com', 'HASHED_PASSWORD', 'Admin', 'User', 1, GETUTCDATE());

INSERT INTO UserRoles (UserId, RoleId)
VALUES (@UserId, @AdminRoleId);
```

**ملاحظة:** في Production، استخدم ASP.NET Identity PasswordHasher.

## Credentials الافتراضية

- Email: `admin@crm.com`
- Password: `Admin@123` (يجب تغييره بعد أول Login)

## الخطوات التالية

1. راجع `docs/SETUP_GUIDE.md` للـ Setup المفصل
2. راجع `docs/ARCHITECTURE.md` لفهم Architecture
3. راجع `docs/API_ENDPOINTS.md` لقائمة API Endpoints

## Troubleshooting

- **Database Connection Failed:** تأكد من تشغيل SQL Server
- **CORS Error:** تحقق من CORS settings في `Program.cs`
- **Port Already in Use:** غيّر Port في `launchSettings.json`
