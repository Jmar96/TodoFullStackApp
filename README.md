# TodoFullStackApp

A full-stack Todo application built with ASP.NET Core Web API, Entity Framework Core, PostgreSQL, and a planned React + Vite frontend.

> The current repository contains the backend implementation. A frontend directory is not included yet.

## Tech Stack

- .NET 11 / ASP.NET Core Web API
- Entity Framework Core 11
- PostgreSQL
- Npgsql provider
- OpenAPI
- RESTful controller-based API

## Features

- Create, read, update, and delete todos
- Filter out database entities from API responses with DTOs
- Store todos in PostgreSQL through Entity Framework Core
- Return todo items from newest to oldest
- Global JSON error responses
- CORS support for Vite (`http://localhost:5173`) and React (`http://localhost:3000`)

## Project Structure

```text
TodoFullStackApp/
|-- README.md                        # Project documentation and setup guide
|-- .gitignore                       # Git rules for build output, packages, and temporary files
`-- backend/                         # ASP.NET Core Web API and PostgreSQL integration
    |-- Controllers/                 # Handles incoming HTTP requests and API responses
    |   `-- TodosController.cs       # CRUD endpoints for the /api/todos route
    |-- DTOs/                        # Request and response contracts exposed by the API
    |   |-- CreateTodoDto.cs        # Data accepted when creating a todo
    |   |-- UpdateTodoDto.cs        # Data accepted when updating a todo
    |   `-- TodoResponseDto.cs      # Data returned to API clients
    |-- Data/                        # Entity Framework Core database configuration
    |   `-- AppDbContext.cs         # Database context and Todos DbSet
    |-- Middleware/                  # Cross-cutting HTTP request pipeline components
    |   `-- ExceptionHandlingMiddleware.cs
    |                                # Converts exceptions into JSON responses
    |-- Migrations/                  # Entity Framework Core database schema history
    |   |-- 20261216134825_InitialCreate.cs
    |   |                            # Creates the initial Todos table
    |   |-- 20261216134825_InitialCreate.Designer.cs
    |   |                            # Migration metadata used by EF Core
    |   `-- AppDbContextModelSnapshot.cs
    |                                # Current EF Core model snapshot
    |-- Models/                      # Domain entities mapped to database tables
    |   `-- TodoItem.cs              # Todo entity with ID, title, status, and creation date
    |-- Properties/                  # Launch and environment configuration
    |   `-- launchSettings.json      # HTTP/HTTPS URLs and development settings
    |-- Repositories/                # Direct database access abstractions
    |   |-- ITodoRepository.cs       # Repository interface for Todo operations
    |   `-- TodoRepository.cs        # EF Core implementation of Todo data access
    |-- Services/                    # Application and business logic
    |   |-- ITodoService.cs          # Service interface for Todo operations
    |   `-- TodoService.cs           # Business logic and entity-to-DTO mapping
    |-- bin/                         # Generated compiled binaries and build artifacts
    |-- obj/                         # Generated NuGet and incremental-build files
    |-- appsettings.json             # Shared application and PostgreSQL settings
    |-- appsettings.Development.json # Development-specific configuration overrides
    |-- Program.cs                   # Application startup, dependency injection, CORS, and middleware
    |-- TodoApi.csproj               # .NET project dependencies and target framework
    `-- TodoApi.http                 # HTTP request examples for API testing
```

## Prerequisites

- A .NET 11 SDK
- PostgreSQL
- Entity Framework Core CLI tooling

Install or update `dotnet-ef`:

```powershell
dotnet tool install --global dotnet-ef
# Or, when updating:
dotnet tool update --global dotnet-ef
```

## PostgreSQL Configuration

The default connection string is in `backend/appsettings.json`:

```json
"DefaultConnection": "Host=localhost;Port=5433;Database=TodoDb;Username=postgres;Password=root1234"
```

Create or update the PostgreSQL connection for your environment. The database and credentials shown above are local development defaults.

## Run the Backend

From the repository root:

```powershell
dotnet restore backend/TodoApi.csproj
dotnet ef database update --project backend/TodoApi.csproj --startup-project backend/TodoApi.csproj
dotnet run --project backend/TodoApi.csproj --launch-profile http
```

The HTTP profile is configured to use:

- API: `http://localhost:5254`
- OpenAPI document: `http://localhost:5254/openapi/v1.json`
- HTTPS profile: `https://localhost:7234`

OpenAPI is only exposed when `ASPNETCORE_ENVIRONMENT=Development`.

## EF Core Migrations

The repository already contains an `InitialCreate` migration. Apply it with:

```powershell
dotnet ef database update --project backend/TodoApi.csproj --startup-project backend/TodoApi.csproj
```

After changing the EF Core entities or `AppDbContext`, create and apply a new migration:

```powershell
dotnet ef migrations add MigrationName --project backend/TodoApi.csproj --startup-project backend/TodoApi.csproj
dotnet ef database update --project backend/TodoApi.csproj --startup-project backend/TodoApi.csproj
```

## API Endpoints

The API base URL is `http://localhost:5254/api/todos`.

| Method | Route | Description | Success Status |
|---|---|---|---|
| `GET` | `/api/todos` | Get all todos, newest first | `200 OK` |
| `GET` | `/api/todos/{id}` | Get one todo | `200 OK` |
| `POST` | `/api/todos` | Create a todo | `201 Created` |
| `PUT` | `/api/todos/{id}` | Replace a todo's title and completion state | `200 OK` |
| `DELETE` | `/api/todos/{id}` | Delete a todo | `204 No Content` |

### Todo JSON

Create:

```json
{
  "title": "Learn .NET"
}
```

Update:

```json
{
  "title": "Learn ASP.NET Core",
  "isCompleted": true
}
```

Response:

```json
{
  "id": 1,
  "title": "Learn ASP.NET Core",
  "isCompleted": true,
  "createdAt": "2026-12-16T14:00:00Z"
}
```

Validation rules:

- `title` is required
- `title` cannot exceed 100 characters
- New todos start with `isCompleted = false`
- Error responses use JSON and include `statusCode` and `message`

## Example Requests

PowerShell:

```powershell
Invoke-RestMethod -Method Get -Uri "http://localhost:5254/api/todos"

$body = @{ title = "Learn ASP.NET Core" } | ConvertTo-Json
Invoke-RestMethod -Method Post -Uri "http://localhost:5254/api/todos" -Body $body -ContentType "application/json"
```

curl:

```bash
curl http://localhost:5254/api/todos

curl -X POST http://localhost:5254/api/todos \
  -H "Content-Type: application/json" \
  -d '{"title":"Learn ASP.NET Core"}'
```




## Backend Architecture and Request Flow
Here is what each layer does when a request comes in:
1. Controllers (Already exists): Receives HTTP requests (GET, POST, PUT, DELETE) and sends responses.
2. DTOs (Data Transfer Objects): Defines only the data we want to receive from or send to the frontend (hiding internal database fields).
3. Services: Contains your business logic (e.g., validation rules, transforming data).
4. Repositories: Talks directly to the database to fetch or save data.
5. Models (Entities): C# classes that represent your actual PostgreSQL database tables.
6. Data: Holds the DbContext, which acts as the bridge between your C# models and PostgreSQL.
7. Middleware: Catches errors globally so your API returns clean error messages instead of crashing.

Think of backend like a restaurant:
• Controller (Waiter): Takes the customer's order (HTTP request) and brings back the food (HTTP response). It shouldn't cook.
• DTO (The Menu): Shows only what the customer needs to see or order, hiding kitchen secrets (internal database fields).
• Service (Head Chef): Checks if the order makes sense (business rules/validation) and coordinates the work.
• Repository (Pantry Manager): Goes straight to the fridge/database (AppDbContext) to grab or store ingredients.
• Middleware (Restaurant Manager): Steps in smoothly if something goes wrong in the kitchen so the customer gets a polite apology instead of seeing chaos.


