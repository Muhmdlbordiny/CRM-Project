# 🚀 CRM System - Professional Full-Stack Application

نظام CRM احترافي وقابل للتوسع مبني باستخدام Clean Architecture و Best Practices.

## 🛠️ Tech Stack

### Backend
- **ASP.NET Core Web API** (.NET 8)
- **Entity Framework Core** (SQL Server)
- **JWT Authentication** + Refresh Token
- **Clean Architecture** + Repository Pattern + Unit of Work
- **AutoMapper** للـ Object Mapping
- **Swagger/OpenAPI** للـ API Documentation

### Frontend
- **React 18** + **TypeScript**
- **Vite** (Build Tool)
- **Material UI (MUI)** للـ UI Components
- **Redux Toolkit** للـ State Management
- **React Query** للـ Data Fetching
- **Formik + Yup** للـ Form Validation
- **Axios** للـ HTTP Requests
- **React Router** للـ Navigation

## 📁 Project Structure

```
CRM/
├── src/
│   ├── CRM.Domain/              # Domain Layer (Entities, Enums)
│   ├── CRM.Application/         # Application Layer (DTOs, Services, Interfaces)
│   ├── CRM.Infrastructure/      # Infrastructure Layer (EF Core, Repositories)
│   └── CRM.API/                 # Presentation Layer (Controllers, Middleware)
├── frontend/                    # React Frontend Application
│   └── src/
│       ├── app/                 # App Configuration (Store, Routes, Theme)
│       ├── features/             # Feature-based Modules
│       ├── components/           # Shared Components
│       ├── hooks/                # Custom Hooks
│       ├── utils/                # Utilities (Axios, Helpers)
│       └── types/                # TypeScript Types
└── docs/                        # Documentation
```

## 🎯 Features

### ✅ إدارة المستخدمين والصلاحيات
- تسجيل الدخول / تسجيل الخروج
- JWT + Refresh Token
- Roles & Permissions (Admin, Manager, Sales, Support)
- إدارة المستخدمين (CRUD)
- تفعيل / تعطيل المستخدم
- Audit Logs

### ✅ إدارة العملاء (Customers)
- CRUD كامل للعملاء
- تصنيف العملاء (Lead, Prospect, Customer)
- Tags & Notes
- رفع ملفات (Documents)
- سجل التعديلات (History)

### ✅ إدارة جهات الاتصال (Contacts)
- ربط جهات الاتصال بالعملاء
- أدوار جهة الاتصال
- CRUD كامل

### ✅ إدارة الـ Leads
- إنشاء Leads
- تحويل Lead إلى Customer
- Assign Lead لمندوب مبيعات
- Status Pipeline (New, Contacted, Qualified, Proposal, Won, Lost)

### ✅ إدارة الفرص (Opportunities)
- Pipeline Kanban Board
- مراحل البيع
- قيمة الصفقة
- تاريخ الإغلاق المتوقع
- احتمالية الفوز

### ✅ إدارة الأنشطة (Activities)
- Calls, Meetings, Tasks, Emails
- Reminders & Due Dates
- Calendar View

### ✅ إدارة التذاكر (Support Tickets)
- فتح تذكرة دعم
- أولويات (Low, Medium, High)
- Status (Open, In Progress, Resolved, Closed)
- Comments & Attachments

### ✅ التقارير و الـ Dashboards
- Sales Dashboard
- Charts (Bar, Line, Pie)
- Conversion Rate
- Pipeline Stats

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK
- Node.js 18+ و npm/yarn
- SQL Server (LocalDB أو Express)

### Backend Setup

```bash
cd src/CRM.API
dotnet restore
dotnet ef database update
dotnet run
```

### Frontend Setup

```bash
cd frontend
npm install
npm run dev
```

## 📝 API Documentation

بعد تشغيل الـ Backend، افتح Swagger UI على:
`https://localhost:5001/swagger`

## 🔐 Default Credentials

```
Email: admin@crm.com
Password: Admin@123
```

## 📚 Documentation

راجع ملفات الـ Documentation في مجلد `docs/`:
- `ARCHITECTURE.md` - شرح Architecture
- `API_ENDPOINTS.md` - قائمة كاملة بـ API Endpoints
- `DATABASE_SCHEMA.md` - ERD و Database Schema

## 🎨 UI Screenshots

(سيتم إضافة Screenshots لاحقاً)

## 🤝 Contributing

هذا مشروع تعليمي. يمكنك استخدامه كـ Template لمشاريعك.

## 📄 License

MIT License
