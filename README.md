# TaskManagement API

A production-ready **Project & Task Management API** built with **ASP.NET Core 9**, **Clean Architecture**, **CQRS with MediatR**, **Entity Framework Core**, and **JWT Authentication**.

---

## 🏗️ Architecture Overview

This project follows **Clean Architecture** principles with strict separation of concerns across four layers:

```
┌─────────────────────────────────────────────────┐
│                  API Layer                       │
│         (Controllers, Middleware)                │
├─────────────────────────────────────────────────┤
│              Application Layer                   │
│      (CQRS, MediatR, DTOs, Validators)          │
├─────────────────────────────────────────────────┤
│             Infrastructure Layer                 │
│    (EF Core, JWT Service, Repositories)         │
├─────────────────────────────────────────────────┤
│               Domain Layer                       │
│       (Entities, Enums, Exceptions)             │
└─────────────────────────────────────────────────┘
```

### Layer Dependencies
- **Domain** → No dependencies (pure C#)
- **Application** → Domain
- **Infrastructure** → Application, Domain
- **API** → Application, Infrastructure

---

## 🚀 Tech Stack

| Technology | Purpose |
|------------|---------|
| .NET 9 | Runtime |
| ASP.NET Core Web API | HTTP API framework |
| Entity Framework Core 9 | ORM / Data access |
| SQL Server | Database |
| MediatR | CQRS & Mediator pattern |
| FluentValidation | Input validation |
| JWT Bearer | Authentication |
| BCrypt.NET | Password hashing |
| Swagger / OpenAPI | API documentation |
| Docker | Containerization |
| xUnit + Moq + FluentAssertions | Unit testing |

---

## ✨ Features

### Core Features
- ✅ JWT Authentication (Register / Login)
- ✅ Projects CRUD (Create, Read, Update, Delete)
- ✅ Tasks Management (Create, Update Status, Get by Project, Delete)
- ✅ User-scoped data isolation

### Bonus Features
- ✅ **CQRS Pattern** — Commands and Queries separated via MediatR
- ✅ **MediatR Pipeline** — Validation behavior intercepts all requests
- ✅ **Generic Response Wrapper** — `ApiResponse<T>` for consistent API responses
- ✅ **Role-based Authorization** — Admin / User roles
- ✅ **API Versioning** — URL-based versioning (`/api/v1/...`)
- ✅ **Global Exception Handling** — Centralized error handling middleware
- ✅ **Docker Support** — Multi-stage Dockerfile + docker-compose
- ✅ **Unit Tests** — xUnit with Moq and FluentAssertions
- ✅ **FluentValidation** — Declarative validation rules
- ✅ **Swagger/OpenAPI** — Interactive API documentation with JWT support

---

## 📋 API Endpoints

### Authentication
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| `POST` | `/api/v1/auth/register` | ❌ | Register a new user |
| `POST` | `/api/v1/auth/login` | ❌ | Login and receive JWT token |

### Projects
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| `POST` | `/api/v1/projects` | ✅ | Create a project |
| `GET` | `/api/v1/projects` | ✅ | Get all user's projects |
| `GET` | `/api/v1/projects/{id}` | ✅ | Get project by ID |
| `PUT` | `/api/v1/projects/{id}` | ✅ | Update a project |
| `DELETE` | `/api/v1/projects/{id}` | ✅ | Delete a project |

### Tasks
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| `POST` | `/api/v1/projects/{projectId}/tasks` | ✅ | Create a task |
| `GET` | `/api/v1/projects/{projectId}/tasks` | ✅ | Get tasks by project |
| `PATCH` | `/api/v1/tasks/{id}/status` | ✅ | Update task status |
| `DELETE` | `/api/v1/tasks/{id}` | ✅ | Delete a task |

---

## 🛠️ Setup Instructions

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/sql-server) (or Docker)
- [Docker](https://www.docker.com/) (optional)

### Option 1: Docker (Recommended)

```bash
# Clone the repository
git clone <repository-url>
cd TaskManagement

# Start with Docker Compose
docker-compose up -d

# API will be available at http://localhost:5000
# Swagger UI at http://localhost:5000
```

### Option 2: Local Development

1. **Clone and navigate:**
```bash
git clone <repository-url>
cd TaskManagement
```

2. **Update the connection string** in `src/TaskManagement.API/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TaskManagementDb;Trusted_Connection=true;TrustServerCertificate=true"
  }
}
```

3. **Apply database migrations:**
```bash
cd src/TaskManagement.API
dotnet ef database update --project ../TaskManagement.Infrastructure
```

> **Note:** If running for the first time in Development mode, the database will be created automatically on startup via `EnsureCreated()`.

4. **Run the application:**
```bash
dotnet run --project src/TaskManagement.API
```

5. **Open Swagger UI:**
Navigate to `https://localhost:7201` in your browser.

---

## 🧪 Running Tests

```bash
dotnet test
```

---

## 📁 Project Structure

```
TaskManagement/
├── src/
│   ├── TaskManagement.Domain/              # Entities, Enums, Exceptions
│   │   ├── Entities/
│   │   │   ├── Common/BaseEntity.cs
│   │   │   ├── User.cs
│   │   │   ├── Project.cs
│   │   │   └── TaskItem.cs
│   │   ├── Enums/
│   │   └── Exceptions/
│   │
│   ├── TaskManagement.Application/         # CQRS, DTOs, Validators
│   │   ├── Common/
│   │   │   ├── ApiResponse.cs
│   │   │   └── Behaviors/ValidationBehavior.cs
│   │   ├── Features/
│   │   │   ├── Auth/
│   │   │   ├── Projects/
│   │   │   └── Tasks/
│   │   ├── Interfaces/
│   │   └── DependencyInjection.cs
│   │
│   ├── TaskManagement.Infrastructure/      # EF Core, JWT, Services
│   │   ├── Data/
│   │   │   ├── ApplicationDbContext.cs
│   │   │   └── Configurations/
│   │   ├── Services/
│   │   └── DependencyInjection.cs
│   │
│   └── TaskManagement.API/                 # Controllers, Middleware
│       ├── Controllers/V1/
│       ├── Middleware/
│       └── Program.cs
│
├── tests/
│   └── TaskManagement.UnitTests/
│
├── Dockerfile
├── docker-compose.yml
└── README.md
```

---

## 🔐 Authentication Flow

1. **Register** a new user via `POST /api/v1/auth/register`
2. **Login** via `POST /api/v1/auth/login` to receive a JWT token
3. **Include the token** in subsequent requests:
   ```
   Authorization: Bearer <your-jwt-token>
   ```

### Sample Registration Request
```json
{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john@example.com",
  "password": "Password123"
}
```

### Sample Login Request
```json
{
  "email": "john@example.com",
  "password": "Password123"
}
```

---

## 📦 Database Migrations

Migrations are generated from the Infrastructure project:

```bash
# Add a new migration
dotnet ef migrations add <MigrationName> --project src/TaskManagement.Infrastructure --startup-project src/TaskManagement.API

# Update database
dotnet ef database update --project src/TaskManagement.Infrastructure --startup-project src/TaskManagement.API

# Remove last migration
dotnet ef migrations remove --project src/TaskManagement.Infrastructure --startup-project src/TaskManagement.API
```

---

## 🔒 Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ConnectionStrings__DefaultConnection` | SQL Server connection string | `Server=localhost,1433;...` |
| `JwtSettings__Secret` | JWT signing key (min 32 chars) | Set in appsettings |
| `JwtSettings__Issuer` | JWT issuer | `TaskManagementAPI` |
| `JwtSettings__Audience` | JWT audience | `TaskManagementClient` |
| `JwtSettings__ExpirationInMinutes` | Token expiration | `60` |

---

## 📝 Design Decisions

1. **CQRS with MediatR** — Clean separation of read and write operations with pipeline behaviors
2. **FluentValidation Pipeline** — Validates all commands/queries before reaching handlers
3. **Generic Response Wrapper** — Consistent API response format across all endpoints
4. **User-scoped Data** — Each user only sees their own projects and tasks
5. **Soft Entity Naming** — `TaskItem` instead of `Task` to avoid conflicts with `System.Threading.Tasks.Task`
6. **Global Exception Handling** — All domain exceptions mapped to appropriate HTTP status codes

---

## 📄 License

This project was built as a technical assessment task.
