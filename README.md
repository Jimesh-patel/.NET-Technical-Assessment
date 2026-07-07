# 🏛️ Technical Assessment API

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white&style=flat-square)](#)
[![SQLite](https://img.shields.io/badge/Database-SQLite-003B57?logo=sqlite&logoColor=white&style=flat-square)](#)
[![JWT Auth](https://img.shields.io/badge/Security-JWT_Bearer-000000?logo=json-web-tokens&logoColor=white&style=flat-square)](#)
[![Docker](https://img.shields.io/badge/Container-Docker-2496ED?logo=docker&logoColor=white&style=flat-square)](#)
[![Clean Architecture](https://img.shields.io/badge/Pattern-Clean_Architecture-lightgrey?style=flat-square)](#)

A production-ready RESTful Web API built on **ASP.NET Core (.NET 10)** leveraging **Clean Architecture** principles. This application provides a scalable, audit-compliant foundation for managing products and their nested inventory items.

---

## 1. 🔍 The Problem Statement

In enterprise systems, inventory and catalog management often suffer from three major issues:
* **Tight Coupling**: Business logic is frequently mixed with data access code or HTTP controller logic, making updates to libraries or databases highly risky and prone to side-effects.
* **Lack of Auditability**: Crucial updates to products and stock quantities are made without identifying the responsible user, creating regulatory and tracing issues.
* **Insecure Operations**: Critical administrative actions (such as adding products or modifying quantities) are left unprotected or lack proper authorization gating.

### The Solution
This API provides a decoupled, secure solution:
* **Strict Separation of Concerns**: Implemented via Clean Architecture to isolate business rules from database or presentation concerns.
* **Audit Logging**: Automated tracking of `CreatedBy`/`ModifiedBy` and timestamp attributes pulled directly from verified JWT user claims.
* **Role-Based Security**: Complete route protection enforcing anonymous access for onboarding, and role-based permissions (`Admin` and `User`) for catalog operations.

---

## 2. 🛠️ Tech Stack

The application uses modern, standard libraries and patterns for optimal performance and safety:

| Category | Component | Technical Selection |
|---|---|---|
| **Core Runtime** | Framework | **.NET 10** (ASP.NET Core Web API) |
| **Persistence** | Database / ORM | **SQLite** + **Entity Framework Core 10** (Code-First) |
| **Security** | Authentication | **JWT Bearer Token** + **Refresh Token Rotation (RTR)** |
| | Passwords | **BCrypt.Net** (Adaptive Salt Hashing) |
| **Diagnostics** | Logging | **Serilog** (Console + Daily Rolling Files) |
| | Documentation | **Swagger / OpenAPI** (Swashbuckle 10) |
| **DevOps** | Containment | **Docker** & **Docker Compose** |
| **Testing** | Suite | **xUnit** + **Moq** + **FluentAssertions** |

---

## 📂 3. Project Structure

The codebase is organized following **Clean Architecture** rules to enforce the inward dependency principle:

```text
Solution
├── src
│   ├── 1. Domain (Enterprise Logic)
│   │   ├── Entities (User, Product, Item, RefreshToken)
│   │   ├── Enums (UserRole)
│   │   └── Repository Interfaces (IProductRepository, IUnitOfWork, etc.)
│   │
│   ├── 2. Application (Business Logic)
│   │   ├── DTOs (Auth, Products, Items, Common Response formats)
│   │   ├── Services & Interfaces (IAuthService, IProductService, IItemService)
│   │   └── Validators & Mappings (FluentValidation rules & AutoMapper profiles)
│   │
│   ├── 3. Infrastructure (External Frameworks)
│   │   ├── Database (ApplicationDbContext, EF Migrations, SQLite seed logic)
│   │   ├── Repositories (Implementation of Domain interfaces & Unit of Work)
│   │   └── Security Services (JWT TokenService, Password Hasher)
│   │
│   └── 4. API (Presentation / Hosting)
│       ├── Controllers (v1 Auth, Products, and Items endpoints)
│       ├── Middleware (Global Exception Handler)
│       └── Configuration Files (appsettings.json, launchSettings.json)
│
└── tests
    ├── API.Tests (Integration tests for controllers)
    ├── Application.Tests (Unit tests for services & validators)
    └── Infrastructure.Tests (Unit tests for database repositories using InMemory provider)
```

> [!NOTE]
> **Dependency Flow Constraint:** Outer layers depend only on inner layers. The Core layers (`Domain` and `Application`) contain zero references to SQLite, Entity Framework, Serilog, or HTTP routers.

---

## 🏁 4. API Endpoints Grid

The endpoints follow standard RESTful routing conventions. All endpoints except those marked as **Anonymous** require a valid HTTP header: `Authorization: Bearer <your_jwt_token>`.

| HTTP Verb | Route | Description | Auth Required | Authorized Roles |
|---|---|---|---|---|
| `POST` | `/api/v1/auth/register` | Register a new user | No | Anonymous |
| `POST` | `/api/v1/auth/login` | Authenticate credentials and receive tokens | No | Anonymous |
| `POST` | `/api/v1/auth/refresh` | Issue new access token using refresh token | No | Anonymous |
| `POST` | `/api/v1/auth/logout` | Revoke active refresh token | Yes | `User`, `Admin` |
| `GET` | `/api/v1/products` | Retrieve all products (paginated) | Yes | `User`, `Admin` |
| `GET` | `/api/v1/products/{id}` | Retrieve product details by ID | Yes | `User`, `Admin` |
| `POST` | `/api/v1/products` | Create a new product (sets audit log) | Yes | `Admin` |
| `PUT` | `/api/v1/products/{id}` | Update product name (updates audit log) | Yes | `Admin` |
| `DELETE` | `/api/v1/products/{id}` | Remove product and associated items | Yes | `Admin` |
| `GET` | `/api/v1/products/{productId}/items` | Retrieve items associated with a product | Yes | `User`, `Admin` |
| `POST` | `/api/v1/products/{productId}/items` | Create new item stock for a product | Yes | `Admin` |
| `PUT` | `/api/v1/products/{productId}/items/{itemId}`| Update quantity of an item | Yes | `Admin` |
| `DELETE` | `/api/v1/products/{productId}/items/{itemId}`| Delete a product item | Yes | `Admin` |

---

## 🔑 5. High Level Authentication Flow

Secure endpoint access is built using **JSON Web Tokens (JWT)** with **Refresh Token Rotation (RTR)**. When an access token expires, a refresh token can be exchanged for a new pair. If a refresh token is used twice, all active tokens for that user are revoked (replay protection).

```mermaid
sequenceDiagram
    autonumber
    actor Client
    participant API as AuthController
    participant Sec as TokenService
    participant DB as SQLite DB

    Client->>API: POST /api/v1/auth/login (Credentials)
    API->>DB: Fetch User & Hash
    DB-->>API: User Data (Role, PasswordHash)
    API->>API: Verify Password via BCrypt
    API->>Sec: Generate Token Pair
    Sec-->>API: AccessToken (15m) & RefreshToken (7d)
    API->>DB: Store Hash of RefreshToken
    API-->>Client: Returns AuthResponse (JSON Tokens)
    
    Note over Client, API: Subsequent Authorized Requests
    Client->>API: GET /api/v1/products (Header: Bearer AccessToken)
    API->>API: Validate Token Signature & Expiry
    API->>DB: Query Paginated Products
    DB-->>API: Product List
    API-->>Client: 200 OK (Paginated Data)
```

---

## ⚙️ 6. Main Features & Functionality

* **Self-Healing Database Initialization**: The application dynamically executes EF database migrations and seeds initial admin credentials and test products on first startup.
* **Audit Automation**: The infrastructure interceptor automatically captures creator/modifier identities from the `ClaimsPrincipal` username context and sets creation/modification timestamps.
* **Refresh Token Rotation**: Maximizes token lifespan security. Refreshing a token revokes the previous token and issues a new pair immediately.
* **Global Error Middleware**: Unhandled exceptions are intercepted and mapped to a unified response model (`ApiResponse`), preventing stack trace leaks.
* **Input Validation Filters**: Model binding payload validation is executed automatically via FluentValidation before reaching controller actions, ensuring immediate `400 Bad Request` feedback on invalid inputs.

---

## 🚀 7. Environment Setup (High Level)

### 1. Prerequisites
Ensure you have the following installed:
* **.NET 10 SDK**
* **Git**

### 2. Startup Commands
Clone the repository and run the API from your terminal:

```bash
# Clone the repository
git clone <repository-url>
cd TechnicalAssessment

# Restore project dependencies
dotnet restore

# Run the API project
dotnet run --project src/API
```

Once started:
* **API URL**: `http://localhost:5016` (Kestrel HTTP) or `https://localhost:7207` (Kestrel HTTPS)
* **Swagger/OpenAPI Documentation**: Open your browser at `http://localhost:5016/swagger` to inspect and test endpoints.

> [ TIP ]
> On first startup, the application creates a local SQLite database file named `app.db` in the `src/API` folder and seeds it automatically.

---

## 🌐 8. Deployment Procedures (High Level)

To deploy the application to production:

```bash
# 1. Compile and optimize for release
dotnet build -c Release

# 2. Package binaries for deployment
dotnet publish src/API/API.csproj -c Release -o ./publish /p:UseAppHost=false
```

### Deployment Configuration Steps
1. **Configure Variables**: Override `appsettings.json` secrets using environment variables in host containers or IIS configuration:
   * `ConnectionStrings__DefaultConnection` -> Path to write SQLite file (e.g. `Data Source=/var/data/app.db`).
   * `JwtSettings__SecretKey` -> Strong secret key (minimum 256-bit).
2. **Setup Volume Mounts (Containers)**: If running in Docker, ensure `/app/data` is mounted to a persistent host volume to prevent SQLite data loss.
3. **Database Migration**: The application applies migrations automatically on startup via `await context.Database.MigrateAsync()`.
4. **Proxy Setup**: Register the application behind a reverse proxy (such as Nginx, Apache, or IIS ARR) to handle SSL/TLS termination and path routing.

---
