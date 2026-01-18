# 📡 API Endpoints Documentation

## Base URL
```
https://localhost:5001/api/v1
```

## Authentication

### Login
```http
POST /auth/login
Content-Type: application/json

{
  "email": "admin@crm.com",
  "password": "Admin@123"
}

Response:
{
  "success": true,
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "abc123...",
    "expiresIn": 900,
    "user": {
      "id": "guid",
      "userName": "admin",
      "email": "admin@crm.com",
      "roles": ["Admin"]
    }
  }
}
```

### Refresh Token
```http
POST /auth/refresh-token
Content-Type: application/json

{
  "refreshToken": "abc123..."
}

Response:
{
  "success": true,
  "data": {
    "accessToken": "new_token...",
    "refreshToken": "new_refresh_token...",
    "expiresIn": 900
  }
}
```

### Logout
```http
POST /auth/logout
Authorization: Bearer {token}
```

---

## Users Management

### Get All Users
```http
GET /users?page=1&pageSize=10&search=&isActive=true
Authorization: Bearer {token}
Roles: Admin, Manager

Response:
{
  "success": true,
  "data": {
    "items": [...],
    "totalCount": 50,
    "page": 1,
    "pageSize": 10,
    "totalPages": 5
  }
}
```

### Get User By Id
```http
GET /users/{id}
Authorization: Bearer {token}
```

### Create User
```http
POST /users
Authorization: Bearer {token}
Roles: Admin

{
  "userName": "john.doe",
  "email": "john@example.com",
  "password": "Password@123",
  "firstName": "John",
  "lastName": "Doe",
  "phoneNumber": "+1234567890",
  "roleIds": ["role-guid-1", "role-guid-2"]
}
```

### Update User
```http
PUT /users/{id}
Authorization: Bearer {token}
Roles: Admin

{
  "firstName": "John",
  "lastName": "Doe Updated",
  "phoneNumber": "+1234567890",
  "roleIds": ["role-guid-1"]
}
```

### Delete User (Soft Delete)
```http
DELETE /users/{id}
Authorization: Bearer {token}
Roles: Admin
```

### Activate User
```http
PATCH /users/{id}/activate
Authorization: Bearer {token}
Roles: Admin
```

### Deactivate User
```http
PATCH /users/{id}/deactivate
Authorization: Bearer {token}
Roles: Admin
```

---

## Customers Management

### Get All Customers
```http
GET /customers?page=1&pageSize=10&status=Customer&source=Website&search=
Authorization: Bearer {token}

Query Parameters:
- page: int (default: 1)
- pageSize: int (default: 10)
- status: CustomerStatus? (Lead, Prospect, Customer)
- source: string?
- search: string? (searches in name, email, company)
- sortBy: string? (name, createdAt, etc.)
- sortOrder: string? (asc, desc)
```

### Get Customer By Id
```http
GET /customers/{id}
Authorization: Bearer {token}
```

### Create Customer
```http
POST /customers
Authorization: Bearer {token}
Roles: Admin, Manager, Sales

{
  "name": "Acme Corporation",
  "email": "contact@acme.com",
  "phone": "+1234567890",
  "company": "Acme Corp",
  "address": "123 Main St",
  "source": "Website",
  "status": "Lead",
  "industry": "Technology"
}
```

### Update Customer
```http
PUT /customers/{id}
Authorization: Bearer {token}
Roles: Admin, Manager, Sales
```

### Delete Customer (Soft Delete)
```http
DELETE /customers/{id}
Authorization: Bearer {token}
Roles: Admin, Manager
```

### Get Customer Notes
```http
GET /customers/{id}/notes
Authorization: Bearer {token}
```

### Add Customer Note
```http
POST /customers/{id}/notes
Authorization: Bearer {token}

{
  "note": "Customer interested in premium package"
}
```

### Get Customer Documents
```http
GET /customers/{id}/documents
Authorization: Bearer {token}
```

### Upload Customer Document
```http
POST /customers/{id}/documents
Authorization: Bearer {token}
Content-Type: multipart/form-data

Form Data:
- file: File
- description: string? (optional)
```

### Get Customer History
```http
GET /customers/{id}/history
Authorization: Bearer {token}
```

---

## Contacts Management

### Get Customer Contacts
```http
GET /customers/{customerId}/contacts
Authorization: Bearer {token}
```

### Get Contact By Id
```http
GET /contacts/{id}
Authorization: Bearer {token}
```

### Create Contact
```http
POST /customers/{customerId}/contacts
Authorization: Bearer {token}

{
  "firstName": "Jane",
  "lastName": "Smith",
  "email": "jane@acme.com",
  "phone": "+1234567890",
  "jobTitle": "CTO",
  "role": "Decision Maker",
  "isPrimary": true
}
```

### Update Contact
```http
PUT /contacts/{id}
Authorization: Bearer {token}
```

### Delete Contact
```http
DELETE /contacts/{id}
Authorization: Bearer {token}
```

---

## Leads Management

### Get All Leads
```http
GET /leads?page=1&pageSize=10&status=New&assignedToUserId=&search=
Authorization: Bearer {token}
```

### Get Lead By Id
```http
GET /leads/{id}
Authorization: Bearer {token}
```

### Create Lead
```http
POST /leads
Authorization: Bearer {token}
Roles: Admin, Manager, Sales

{
  "title": "New Lead from Website",
  "customerId": "customer-guid", // nullable
  "status": "New",
  "assignedToUserId": "user-guid",
  "source": "Website",
  "estimatedValue": 50000,
  "expectedCloseDate": "2024-12-31T00:00:00Z",
  "description": "Lead description"
}
```

### Update Lead
```http
PUT /leads/{id}
Authorization: Bearer {token}
```

### Delete Lead
```http
DELETE /leads/{id}
Authorization: Bearer {token}
```

### Assign Lead
```http
POST /leads/{id}/assign/{userId}
Authorization: Bearer {token}
Roles: Admin, Manager
```

### Convert Lead to Customer
```http
POST /leads/{id}/convert-to-customer
Authorization: Bearer {token}

{
  "customerName": "Acme Corporation",
  "customerEmail": "contact@acme.com",
  // other customer fields
}
```

### Get Lead History
```http
GET /leads/{id}/history
Authorization: Bearer {token}
```

---

## Opportunities Management

### Get All Opportunities
```http
GET /opportunities?page=1&pageSize=10&stage=&customerId=&assignedToUserId=
Authorization: Bearer {token}
```

### Get Opportunities for Kanban
```http
GET /opportunities/kanban?assignedToUserId=
Authorization: Bearer {token}

Response:
{
  "success": true,
  "data": {
    "new": [...],
    "qualified": [...],
    "proposal": [...],
    "negotiation": [...],
    "won": [...],
    "lost": [...]
  }
}
```

### Get Opportunity By Id
```http
GET /opportunities/{id}
Authorization: Bearer {token}
```

### Create Opportunity
```http
POST /opportunities
Authorization: Bearer {token}
Roles: Admin, Manager, Sales

{
  "title": "Enterprise Deal",
  "customerId": "customer-guid",
  "stage": "New",
  "amount": 100000,
  "expectedCloseDate": "2024-12-31T00:00:00Z",
  "winProbability": 50,
  "assignedToUserId": "user-guid",
  "description": "Large enterprise opportunity"
}
```

### Update Opportunity
```http
PUT /opportunities/{id}
Authorization: Bearer {token}
```

### Delete Opportunity
```http
DELETE /opportunities/{id}
Authorization: Bearer {token}
```

### Move Opportunity Stage
```http
POST /opportunities/{id}/move-stage
Authorization: Bearer {token}

{
  "newStage": "Proposal"
}
```

### Get Opportunity History
```http
GET /opportunities/{id}/history
Authorization: Bearer {token}
```

---

## Activities Management

### Get All Activities
```http
GET /activities?page=1&pageSize=10&type=&customerId=&opportunityId=&leadId=&dueDateFrom=&dueDateTo=
Authorization: Bearer {token}
```

### Get Activity By Id
```http
GET /activities/{id}
Authorization: Bearer {token}
```

### Create Activity
```http
POST /activities
Authorization: Bearer {token}

{
  "type": "Meeting",
  "subject": "Product Demo",
  "description": "Demo meeting with customer",
  "customerId": "customer-guid",
  "opportunityId": "opportunity-guid", // optional
  "leadId": "lead-guid", // optional
  "dueDate": "2024-12-15T14:00:00Z",
  "reminderAt": "2024-12-15T13:00:00Z"
}
```

### Update Activity
```http
PUT /activities/{id}
Authorization: Bearer {token}
```

### Delete Activity
```http
DELETE /activities/{id}
Authorization: Bearer {token}
```

### Get Calendar Activities
```http
GET /activities/calendar?startDate=2024-12-01&endDate=2024-12-31
Authorization: Bearer {token}

Response:
{
  "success": true,
  "data": [
    {
      "id": "guid",
      "type": "Meeting",
      "subject": "Product Demo",
      "dueDate": "2024-12-15T14:00:00Z",
      "customerName": "Acme Corp"
    }
  ]
}
```

---

## Tickets Management

### Get All Tickets
```http
GET /tickets?page=1&pageSize=10&status=&priority=&assignedToUserId=&customerId=
Authorization: Bearer {token}
```

### Get Ticket By Id
```http
GET /tickets/{id}
Authorization: Bearer {token}
```

### Create Ticket
```http
POST /tickets
Authorization: Bearer {token}
Roles: Admin, Manager, Support, Sales

{
  "title": "Login Issue",
  "description": "Customer cannot login to portal",
  "customerId": "customer-guid",
  "priority": "High",
  "category": "Technical"
}
```

### Update Ticket
```http
PUT /tickets/{id}
Authorization: Bearer {token}
```

### Delete Ticket
```http
DELETE /tickets/{id}
Authorization: Bearer {token}
Roles: Admin
```

### Assign Ticket
```http
POST /tickets/{id}/assign/{userId}
Authorization: Bearer {token}
Roles: Admin, Manager
```

### Add Ticket Comment
```http
POST /tickets/{id}/comments
Authorization: Bearer {token}

{
  "comment": "Working on the issue..."
}
```

### Get Ticket Comments
```http
GET /tickets/{id}/comments
Authorization: Bearer {token}
```

### Upload Ticket Attachment
```http
POST /tickets/{id}/attachments
Authorization: Bearer {token}
Content-Type: multipart/form-data

Form Data:
- file: File
```

### Change Ticket Status
```http
PATCH /tickets/{id}/status
Authorization: Bearer {token}

{
  "status": "InProgress"
}
```

---

## Dashboard & Reports

### Get Sales Summary
```http
GET /dashboard/sales-summary?from=2024-01-01&to=2024-12-31
Authorization: Bearer {token}

Response:
{
  "success": true,
  "data": {
    "totalRevenue": 500000,
    "totalOpportunities": 50,
    "wonOpportunities": 20,
    "lostOpportunities": 10,
    "conversionRate": 66.67,
    "averageDealSize": 25000
  }
}
```

### Get Conversion Rate
```http
GET /dashboard/conversion-rate?from=2024-01-01&to=2024-12-31
Authorization: Bearer {token}
```

### Get Pipeline Stats
```http
GET /dashboard/pipeline-stats?from=2024-01-01&to=2024-12-31
Authorization: Bearer {token}

Response:
{
  "success": true,
  "data": {
    "new": { "count": 10, "value": 250000 },
    "qualified": { "count": 15, "value": 375000 },
    "proposal": { "count": 8, "value": 200000 },
    "negotiation": { "count": 5, "value": 125000 },
    "won": { "count": 20, "value": 500000 },
    "lost": { "count": 10, "value": 250000 }
  }
}
```

### Get Top Customers
```http
GET /dashboard/top-customers?from=2024-01-01&to=2024-12-31&limit=10
Authorization: Bearer {token}
```

### Get Revenue Chart Data
```http
GET /dashboard/revenue-chart?from=2024-01-01&to=2024-12-31&groupBy=month
Authorization: Bearer {token}

Response:
{
  "success": true,
  "data": [
    { "period": "2024-01", "revenue": 50000 },
    { "period": "2024-02", "revenue": 75000 },
    ...
  ]
}
```

---

## Audit Logs

### Get Audit Logs
```http
GET /audit-logs?page=1&pageSize=10&userId=&entityType=&action=&from=&to=
Authorization: Bearer {token}
Roles: Admin
```

---

## Error Responses

### 400 Bad Request
```json
{
  "success": false,
  "message": "Validation failed",
  "errors": {
    "email": ["Email is required"],
    "password": ["Password must be at least 8 characters"]
  }
}
```

### 401 Unauthorized
```json
{
  "success": false,
  "message": "Unauthorized"
}
```

### 403 Forbidden
```json
{
  "success": false,
  "message": "You don't have permission to perform this action"
}
```

### 404 Not Found
```json
{
  "success": false,
  "message": "Resource not found"
}
```

### 500 Internal Server Error
```json
{
  "success": false,
  "message": "An error occurred while processing your request"
}
```
