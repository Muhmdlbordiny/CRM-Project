# 🏗️ Architecture Documentation

## Clean Architecture Overview

هذا المشروع يتبع **Clean Architecture** مع فصل واضح للطبقات:

```
┌─────────────────────────────────────┐
│      Presentation Layer (API)       │  ← Controllers, Middleware
├─────────────────────────────────────┤
│      Application Layer              │  ← Use Cases, DTOs, Services
├─────────────────────────────────────┤
│      Domain Layer                   │  ← Entities, Enums, Interfaces
├─────────────────────────────────────┤
│      Infrastructure Layer           │  ← EF Core, Repositories, External Services
└─────────────────────────────────────┘
```

## Layer Responsibilities

### 1. Domain Layer (`CRM.Domain`)
- **Entities**: الكيانات الأساسية (User, Customer, Lead, etc.)
- **Enums**: التعدادات (CustomerStatus, LeadStatus, etc.)
- **Interfaces**: واجهات عامة (IAuditableEntity, IBaseEntity)
- **Value Objects**: (اختياري)

**لا يعتمد على أي طبقة أخرى**

### 2. Application Layer (`CRM.Application`)
- **DTOs**: Data Transfer Objects للـ Requests/Responses
- **Interfaces**: واجهات Repositories و Services
- **Services**: منطق الأعمال (Use Cases)
- **Validators**: FluentValidation Rules
- **Mappings**: AutoMapper Profiles

**يعتمد فقط على Domain Layer**

### 3. Infrastructure Layer (`CRM.Infrastructure`)
- **Persistence**: DbContext, Entity Configurations
- **Repositories**: Implementations للـ Repository Pattern
- **UnitOfWork**: Implementation
- **Identity**: JWT Token Service
- **Logging**: Serilog Configuration

**يعتمد على Domain و Application Layers**

### 4. Presentation Layer (`CRM.API`)
- **Controllers**: REST API Endpoints
- **Middleware**: Exception Handling, Request Logging
- **Filters**: Validation, Authorization
- **Configuration**: DI, Swagger, JWT

**يعتمد على Application و Infrastructure Layers**

## Design Patterns Used

### 1. Repository Pattern
- Abstraction للـ Data Access
- يسهل Unit Testing
- يسمح بتغيير Data Source بسهولة

### 2. Unit of Work Pattern
- يدير Transactions
- يضمن Consistency
- يقلل عدد Database Calls

### 3. Dependency Injection
- Loose Coupling
- Testability
- Built-in في ASP.NET Core

### 4. CQRS (مبسط)
- Separation بين Read و Write Operations
- يمكن التوسع لاحقاً لـ MediatR

## Database Design Principles

### 1. Soft Delete
- جميع Entities ترث من `BaseEntity`
- `DeletedAt` field للـ Soft Delete
- Global Query Filter في EF Core

### 2. Audit Trail
- `CreatedAt`, `UpdatedAt`, `CreatedBy`, `UpdatedBy`
- `AuditLogs` table لتسجيل جميع العمليات

### 3. Normalization
- Normalized Database Structure
- Foreign Keys للـ Relationships
- Indexes على Fields المهمة

## Security Architecture

### 1. Authentication
- JWT Access Token (15 دقيقة)
- Refresh Token (7 أيام)
- Token Storage: HttpOnly Cookies (أفضل) أو LocalStorage

### 2. Authorization
- Role-Based Access Control (RBAC)
- Policy-Based Authorization (اختياري)
- Claims-Based (JWT Claims)

### 3. Data Protection
- Password Hashing (BCrypt أو ASP.NET Identity)
- HTTPS Only
- CORS Configuration
- Input Validation (FluentValidation)

## API Design Principles

### 1. RESTful Conventions
- GET: Read
- POST: Create
- PUT: Update (Full)
- PATCH: Update (Partial)
- DELETE: Delete

### 2. Versioning
- URL Versioning: `/api/v1/...`
- Header Versioning (اختياري)

### 3. Pagination
- Page-based: `?page=1&pageSize=10`
- Cursor-based (اختياري للمستقبل)

### 4. Filtering & Sorting
- Query Parameters: `?status=Active&sortBy=name&sortOrder=asc`

### 5. Response Format
```json
{
  "success": true,
  "data": { ... },
  "message": "Success",
  "errors": null
}
```

## Frontend Architecture

### 1. Feature-Based Structure
```
features/
├── auth/
│   ├── pages/
│   ├── components/
│   ├── api/
│   └── store/
├── customers/
│   └── ...
```

### 2. State Management
- **Redux Toolkit**: Global State (Auth, User)
- **React Query**: Server State (Data Fetching, Caching)

### 3. Component Architecture
- **Pages**: Top-level Route Components
- **Components**: Reusable UI Components
- **Hooks**: Custom Logic Hooks

### 4. API Integration
- Axios Instance مع Interceptors
- Automatic Token Refresh
- Error Handling Middleware

## Scalability Considerations

### Current Architecture
- Monolithic (Single API)
- Single Database
- Suitable for Small-Medium Teams

### Future Scalability Options

#### 1. Microservices
- Split by Domain:
  - Identity Service
  - Sales Service
  - Support Service
- API Gateway (Ocelot, YARP)
- Message Queue (RabbitMQ, Kafka)

#### 2. Caching
- Redis للـ Session Storage
- In-Memory Cache للـ Frequently Accessed Data
- CDN للـ Static Assets

#### 3. Database Optimization
- Read Replicas
- Sharding (لو لزم)
- Elasticsearch للـ Search

#### 4. Real-time Features
- SignalR للـ Real-time Updates
- WebSockets للـ Live Collaboration

## Testing Strategy

### Backend
- **Unit Tests**: Services, Repositories
- **Integration Tests**: API Endpoints
- **E2E Tests**: Full User Flows

### Frontend
- **Unit Tests**: Components, Hooks
- **Integration Tests**: Feature Flows
- **E2E Tests**: Cypress أو Playwright

## Deployment Considerations

### Backend
- Docker Containerization
- CI/CD Pipeline (GitHub Actions, Azure DevOps)
- Environment Variables للـ Configuration

### Frontend
- Static Hosting (Vercel, Netlify)
- CDN Distribution
- Environment Variables للـ API URLs

## Monitoring & Logging

### Backend
- Serilog للـ Structured Logging
- Application Insights (Azure) أو ELK Stack
- Health Checks

### Frontend
- Error Tracking (Sentry)
- Analytics (Google Analytics, Mixpanel)
- Performance Monitoring
