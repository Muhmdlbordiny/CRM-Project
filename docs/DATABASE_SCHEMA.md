# 📊 Database Schema Documentation

## ERD Overview

```
┌─────────────┐         ┌─────────────┐         ┌─────────────┐
│    Users    │─────────│  UserRoles  │─────────│    Roles    │
└─────────────┘         └─────────────┘         └─────────────┘
      │
      │ 1:N
      │
┌─────────────┐         ┌─────────────┐
│ AuditLogs   │         │  Customers  │
└─────────────┘         └─────────────┘
                              │
                              │ 1:N
                              │
        ┌─────────────────────┼─────────────────────┐
        │                     │                     │
┌─────────────┐      ┌─────────────┐      ┌─────────────┐
│  Contacts   │      │    Leads    │      │Opportunities│
└─────────────┘      └─────────────┘      └─────────────┘
                              │                     │
                              │                     │
                    ┌─────────────┐      ┌─────────────┐
                    │ Activities  │      │   Tickets   │
                    └─────────────┘      └─────────────┘
```

## Tables Description

### 1. Users Table
```sql
CREATE TABLE Users (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    UserName NVARCHAR(100) NOT NULL UNIQUE,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FirstName NVARCHAR(100),
    LastName NVARCHAR(100),
    PhoneNumber NVARCHAR(20),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy UNIQUEIDENTIFIER,
    UpdatedAt DATETIME2,
    UpdatedBy UNIQUEIDENTIFIER,
    DeletedAt DATETIME2
);

CREATE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_Users_IsActive ON Users(IsActive);
```

### 2. Roles Table
```sql
CREATE TABLE Roles (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Name NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(255),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
```

### 3. UserRoles Table (Many-to-Many)
```sql
CREATE TABLE UserRoles (
    UserId UNIQUEIDENTIFIER NOT NULL,
    RoleId UNIQUEIDENTIFIER NOT NULL,
    PRIMARY KEY (UserId, RoleId),
    FOREIGN KEY (UserId) REFERENCES Users(Id),
    FOREIGN KEY (RoleId) REFERENCES Roles(Id)
);
```

### 4. Customers Table
```sql
CREATE TABLE Customers (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Name NVARCHAR(255) NOT NULL,
    Email NVARCHAR(255),
    Phone NVARCHAR(20),
    Company NVARCHAR(255),
    Address NVARCHAR(500),
    Source NVARCHAR(100), -- Facebook, Website, Call, Referral, etc.
    Status INT NOT NULL DEFAULT 0, -- 0: Lead, 1: Prospect, 2: Customer
    Industry NVARCHAR(100),
    Website NVARCHAR(255),
    Notes NVARCHAR(MAX),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy UNIQUEIDENTIFIER,
    UpdatedAt DATETIME2,
    UpdatedBy UNIQUEIDENTIFIER,
    DeletedAt DATETIME2,
    FOREIGN KEY (CreatedBy) REFERENCES Users(Id)
);

CREATE INDEX IX_Customers_Status ON Customers(Status);
CREATE INDEX IX_Customers_Email ON Customers(Email);
CREATE INDEX IX_Customers_Source ON Customers(Source);
```

### 5. Contacts Table
```sql
CREATE TABLE Contacts (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    CustomerId UNIQUEIDENTIFIER NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255),
    Phone NVARCHAR(20),
    JobTitle NVARCHAR(100),
    Role NVARCHAR(50), -- Decision Maker, Technical, Influencer, etc.
    IsPrimary BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy UNIQUEIDENTIFIER,
    UpdatedAt DATETIME2,
    UpdatedBy UNIQUEIDENTIFIER,
    DeletedAt DATETIME2,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    FOREIGN KEY (CreatedBy) REFERENCES Users(Id)
);

CREATE INDEX IX_Contacts_CustomerId ON Contacts(CustomerId);
```

### 6. Leads Table
```sql
CREATE TABLE Leads (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Title NVARCHAR(255) NOT NULL,
    CustomerId UNIQUEIDENTIFIER, -- Nullable if Lead is not yet a Customer
    Status INT NOT NULL DEFAULT 0, -- 0: New, 1: Contacted, 2: Qualified, 3: Proposal, 4: Won, 5: Lost
    AssignedToUserId UNIQUEIDENTIFIER,
    Source NVARCHAR(100),
    EstimatedValue DECIMAL(18,2),
    ExpectedCloseDate DATETIME2,
    Description NVARCHAR(MAX),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy UNIQUEIDENTIFIER,
    UpdatedAt DATETIME2,
    UpdatedBy UNIQUEIDENTIFIER,
    DeletedAt DATETIME2,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    FOREIGN KEY (AssignedToUserId) REFERENCES Users(Id),
    FOREIGN KEY (CreatedBy) REFERENCES Users(Id)
);

CREATE INDEX IX_Leads_Status ON Leads(Status);
CREATE INDEX IX_Leads_AssignedToUserId ON Leads(AssignedToUserId);
CREATE INDEX IX_Leads_ExpectedCloseDate ON Leads(ExpectedCloseDate);
```

### 7. Opportunities Table
```sql
CREATE TABLE Opportunities (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Title NVARCHAR(255) NOT NULL,
    CustomerId UNIQUEIDENTIFIER NOT NULL,
    Stage INT NOT NULL DEFAULT 0, -- 0: New, 1: Qualified, 2: Proposal, 3: Negotiation, 4: Won, 5: Lost
    Amount DECIMAL(18,2) NOT NULL,
    ExpectedCloseDate DATETIME2 NOT NULL,
    WinProbability INT NOT NULL DEFAULT 0, -- 0-100
    AssignedToUserId UNIQUEIDENTIFIER,
    Description NVARCHAR(MAX),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy UNIQUEIDENTIFIER,
    UpdatedAt DATETIME2,
    UpdatedBy UNIQUEIDENTIFIER,
    DeletedAt DATETIME2,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    FOREIGN KEY (AssignedToUserId) REFERENCES Users(Id),
    FOREIGN KEY (CreatedBy) REFERENCES Users(Id)
);

CREATE INDEX IX_Opportunities_Stage ON Opportunities(Stage);
CREATE INDEX IX_Opportunities_CustomerId ON Opportunities(CustomerId);
CREATE INDEX IX_Opportunities_ExpectedCloseDate ON Opportunities(ExpectedCloseDate);
```

### 8. Activities Table
```sql
CREATE TABLE Activities (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Type INT NOT NULL, -- 0: Call, 1: Meeting, 2: Task, 3: Email
    Subject NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX),
    CustomerId UNIQUEIDENTIFIER,
    OpportunityId UNIQUEIDENTIFIER,
    LeadId UNIQUEIDENTIFIER,
    DueDate DATETIME2,
    ReminderAt DATETIME2,
    Status INT NOT NULL DEFAULT 0, -- 0: Pending, 1: Completed, 2: Cancelled
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy UNIQUEIDENTIFIER NOT NULL,
    UpdatedAt DATETIME2,
    UpdatedBy UNIQUEIDENTIFIER,
    DeletedAt DATETIME2,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    FOREIGN KEY (OpportunityId) REFERENCES Opportunities(Id),
    FOREIGN KEY (LeadId) REFERENCES Leads(Id),
    FOREIGN KEY (CreatedBy) REFERENCES Users(Id)
);

CREATE INDEX IX_Activities_Type ON Activities(Type);
CREATE INDEX IX_Activities_CustomerId ON Activities(CustomerId);
CREATE INDEX IX_Activities_DueDate ON Activities(DueDate);
CREATE INDEX IX_Activities_CreatedBy ON Activities(CreatedBy);
```

### 9. Tickets Table
```sql
CREATE TABLE Tickets (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Title NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX),
    CustomerId UNIQUEIDENTIFIER NOT NULL,
    Priority INT NOT NULL DEFAULT 1, -- 0: Low, 1: Medium, 2: High
    Status INT NOT NULL DEFAULT 0, -- 0: Open, 1: InProgress, 2: Resolved, 3: Closed
    AssignedToUserId UNIQUEIDENTIFIER,
    Category NVARCHAR(100), -- Technical, Billing, General, etc.
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy UNIQUEIDENTIFIER NOT NULL,
    UpdatedAt DATETIME2,
    UpdatedBy UNIQUEIDENTIFIER,
    ResolvedAt DATETIME2,
    DeletedAt DATETIME2,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    FOREIGN KEY (AssignedToUserId) REFERENCES Users(Id),
    FOREIGN KEY (CreatedBy) REFERENCES Users(Id)
);

CREATE INDEX IX_Tickets_Status ON Tickets(Status);
CREATE INDEX IX_Tickets_Priority ON Tickets(Priority);
CREATE INDEX IX_Tickets_CustomerId ON Tickets(CustomerId);
CREATE INDEX IX_Tickets_AssignedToUserId ON Tickets(AssignedToUserId);
```

### 10. TicketComments Table
```sql
CREATE TABLE TicketComments (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    TicketId UNIQUEIDENTIFIER NOT NULL,
    Comment NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (TicketId) REFERENCES Tickets(Id),
    FOREIGN KEY (CreatedBy) REFERENCES Users(Id)
);

CREATE INDEX IX_TicketComments_TicketId ON TicketComments(TicketId);
```

### 11. CustomerNotes Table
```sql
CREATE TABLE CustomerNotes (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    CustomerId UNIQUEIDENTIFIER NOT NULL,
    Note NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    FOREIGN KEY (CreatedBy) REFERENCES Users(Id)
);

CREATE INDEX IX_CustomerNotes_CustomerId ON CustomerNotes(CustomerId);
```

### 12. CustomerDocuments Table
```sql
CREATE TABLE CustomerDocuments (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    CustomerId UNIQUEIDENTIFIER NOT NULL,
    FileName NVARCHAR(255) NOT NULL,
    FilePath NVARCHAR(500) NOT NULL,
    FileSize BIGINT,
    ContentType NVARCHAR(100),
    UploadedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UploadedBy UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    FOREIGN KEY (UploadedBy) REFERENCES Users(Id)
);

CREATE INDEX IX_CustomerDocuments_CustomerId ON CustomerDocuments(CustomerId);
```

### 13. AuditLogs Table
```sql
CREATE TABLE AuditLogs (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    UserId UNIQUEIDENTIFIER,
    Action NVARCHAR(50) NOT NULL, -- Create, Update, Delete, Login, etc.
    EntityType NVARCHAR(100) NOT NULL, -- Customer, Lead, Opportunity, etc.
    EntityId UNIQUEIDENTIFIER,
    OldValues NVARCHAR(MAX),
    NewValues NVARCHAR(MAX),
    IpAddress NVARCHAR(50),
    UserAgent NVARCHAR(500),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

CREATE INDEX IX_AuditLogs_UserId ON AuditLogs(UserId);
CREATE INDEX IX_AuditLogs_EntityType ON AuditLogs(EntityType);
CREATE INDEX IX_AuditLogs_CreatedAt ON AuditLogs(CreatedAt);
```

### 14. RefreshTokens Table
```sql
CREATE TABLE RefreshTokens (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    UserId UNIQUEIDENTIFIER NOT NULL,
    Token NVARCHAR(500) NOT NULL,
    ExpiresAt DATETIME2 NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    RevokedAt DATETIME2,
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

CREATE INDEX IX_RefreshTokens_UserId ON RefreshTokens(UserId);
CREATE INDEX IX_RefreshTokens_Token ON RefreshTokens(Token);
```

## Enums

### CustomerStatus
- 0: Lead
- 1: Prospect
- 2: Customer

### LeadStatus
- 0: New
- 1: Contacted
- 2: Qualified
- 3: Proposal
- 4: Won
- 5: Lost

### OpportunityStage
- 0: New
- 1: Qualified
- 2: Proposal
- 3: Negotiation
- 4: Won
- 5: Lost

### ActivityType
- 0: Call
- 1: Meeting
- 2: Task
- 3: Email

### TicketPriority
- 0: Low
- 1: Medium
- 2: High

### TicketStatus
- 0: Open
- 1: InProgress
- 2: Resolved
- 3: Closed

## Relationships Summary

- **Users** → **UserRoles** → **Roles** (Many-to-Many)
- **Users** → **Customers** (CreatedBy)
- **Users** → **Leads** (AssignedTo, CreatedBy)
- **Users** → **Opportunities** (AssignedTo, CreatedBy)
- **Users** → **Activities** (CreatedBy)
- **Users** → **Tickets** (AssignedTo, CreatedBy)
- **Customers** → **Contacts** (1:N)
- **Customers** → **Leads** (1:N, nullable)
- **Customers** → **Opportunities** (1:N)
- **Customers** → **Activities** (1:N, nullable)
- **Customers** → **Tickets** (1:N)
- **Leads** → **Activities** (1:N, nullable)
- **Opportunities** → **Activities** (1:N, nullable)
