# TodoFullStackApp

A full-stack Todo application with an ASP.NET Core Web API, Entity Framework Core, PostgreSQL, ASP.NET Core Identity, JWT authentication, and a React + Vite frontend.

The backend provides registration and login endpoints and protects Todo endpoints with JWT bearer authentication. The React frontend includes login/register forms, stores the signed-in user and token in browser `localStorage`, and sends the token with Todo requests.

## Tech Stack

- .NET 11 / ASP.NET Core Web API
- ASP.NET Core Identity and JWT bearer authentication
- Entity Framework Core 11 with PostgreSQL
- React 19 and Vite
- Docker Compose and Nginx
- GitHub Actions for builds and Docker image publishing

## Features

- Register and log in with ASP.NET Core Identity
- Issue JWT access tokens for successful registration and login
- Require authentication for all Todo API endpoints
- Associate each Todo with its owner and restrict access to that user's todos
- Create, list, update, and delete todos
- Store users and todos in PostgreSQL
- Serve the React frontend through Vite in development or Nginx in Docker
- Apply pending database migrations automatically when the API starts

## Project Structure

```text
TodoFullStackApp/
|-- .github/
|   `-- workflows/
|       `-- ci-cd.yml                         # Builds backend/frontend and publishes Docker images on main
|-- backend/                                   # ASP.NET Core API
|   |-- Controllers/
|   |   |-- AuthController.cs                 # Register, login, and logout endpoints
|   |   `-- TodosController.cs                # Authenticated Todo CRUD endpoints
|   |-- DTOs/
|   |   |-- AuthDtos.cs                       # Register, login, and authentication response records
|   |   |-- CreateTodoDto.cs                  # Request body for creating a Todo
|   |   |-- UpdateTodoDto.cs                  # Request body for updating a Todo
|   |   `-- TodoResponseDto.cs                # Todo response data returned by the API
|   |-- Data/
|   |   `-- AppDbContext.cs                   # EF Core context for Identity and Todo entities
|   |-- Middleware/
|   |   `-- ExceptionHandlingMiddleware.cs    # Converts unhandled exceptions into JSON responses
|   |-- Migrations/
|   |   |-- 20261216134825_InitialCreate.cs   # Creates the Todos table
|   |   |-- 20261216134825_InitialCreate.Designer.cs
|   |   |                                       # EF Core metadata for the initial migration
|   |   |-- 20261217094752_AddIdentityTables.cs
|   |   |                                       # Creates ASP.NET Core Identity tables
|   |   |-- 20261217094752_AddIdentityTables.Designer.cs
|   |   |                                       # EF Core metadata for the Identity migration
|   |   |-- 20261217101717_AddUserIdToTodos.cs # Adds ownership and user relationship to Todos
|   |   |-- 20261217101717_AddUserIdToTodos.Designer.cs
|   |   |                                       # EF Core metadata for the Todo ownership migration
|   |   `-- AppDbContextModelSnapshot.cs       # Snapshot of the current EF Core model
|   |-- Models/
|   |   |-- ApplicationUser.cs                # Identity user extended with a full name
|   |   `-- TodoItem.cs                       # Todo entity related to its owning user
|   |-- Properties/
|   |   `-- launchSettings.json               # Local HTTP/HTTPS launch profiles
|   |-- Repositories/
|   |   |-- ITodoRepository.cs                # Todo data-access contract
|   |   `-- TodoRepository.cs                 # EF Core Todo data-access implementation
|   |-- Services/
|   |   |-- ITodoService.cs                   # Todo business-logic contract
|   |   |-- TodoService.cs                    # Todo operations and DTO mapping
|   |   `-- TokenService.cs                   # Creates signed JWT access tokens
|   |-- .dockerignore                         # Excludes files from the backend Docker build context
|   |-- Dockerfile                            # Builds and runs the API container
|   |-- appsettings.json                      # API, database, and JWT configuration defaults
|   |-- appsettings.Development.json          # Development logging settings
|   |-- Program.cs                            # Dependency injection, Identity, JWT, CORS, and middleware setup
|   |-- TodoApi.csproj                        # .NET target framework and package references
|   `-- TodoApi.http                          # HTTP client requests for local API checks
|-- frontend/                                 # React + Vite Todo client
|   |-- public/
|   |   |-- favicon.svg                       # Browser tab icon
|   |   `-- icons.svg                         # Shared SVG icon symbols
|   |-- src/
|   |   |-- assets/
|   |   |   |-- hero.png                      # Hero image asset
|   |   |   |-- react.svg                     # React template logo
|   |   |   `-- vite.svg                      # Vite template logo
|   |   |-- components/
|   |   |   `-- AuthForm.jsx                  # Login/register form and auth mode switch
|   |   |-- services/
|   |   |   |-- authService.js                # Register/login/logout, token, and user storage
|   |   |   |-- todoService.js                # Authenticated Todo API requests
|   |   |   `-- todoApi.js                    # Earlier Todo API helper
|   |   |-- App.css                           # Todo UI styles (legacy stylesheet)
|   |   |-- App.jsx                            # Authenticated Todo UI and CRUD interactions
|   |   |-- index.css                          # Global styles
|   |   `-- main.jsx                           # React application entry point
|   |-- .dockerignore                         # Excludes files from the frontend Docker build context
|   |-- .env                                   # Local Vite API URL
|   |-- .gitignore                             # Frontend build, dependency, and editor ignores
|   |-- Dockerfile                             # Builds the frontend and serves it with Nginx
|   |-- eslint.config.js                       # ESLint configuration
|   |-- index.html                             # Vite HTML entry point
|   |-- nginx.conf                             # Nginx static-file and SPA routing configuration
|   |-- package.json                           # Frontend scripts and dependencies
|   |-- package-lock.json                      # Locked npm dependency versions
|   |-- README.md                              # Frontend Vite template documentation
|   `-- vite.config.js                         # Vite and React plugin configuration
|-- TodoApi.Tests/                             # xUnit backend unit tests
|   |-- TodoApi.Tests.csproj                    # Test SDK, xUnit, Moq, and project-reference configuration
|   |-- TodoServiceTests.cs                     # Tests Todo business logic and repository interactions
|   `-- TodosControllerTests.cs                 # Tests authenticated controller responses
|-- .Deploy_To_Docker/
|   `-- docker-compose.prod.yml                 # Production deployment of PostgreSQL, API, and frontend on Docker Desktop
|-- .gitignore                                 # Repository-wide .NET build and temporary-file ignores
|-- docker-compose.yml                         # PostgreSQL, API, and frontend services
`-- README.md                                  # Project documentation
```

Generated directories such as `backend/bin`, `backend/obj`, `frontend/node_modules`, and `frontend/dist` are omitted.

## Prerequisites

- .NET 11 SDK
- Node.js 24 and npm
- PostgreSQL if running without Docker
- Docker Desktop / Docker Compose for the containerized setup
- `dotnet-ef` CLI for migration commands

Install or update `dotnet-ef` if needed:

```powershell
dotnet tool install --global dotnet-ef
# Or update an existing installation:
dotnet tool update --global dotnet-ef
```

## Configuration and Secrets

The API reads its PostgreSQL connection string from `ConnectionStrings:DefaultConnection` and JWT settings from `Jwt`. For local development, set these as environment variables before starting the API:

```powershell
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5433;Database=TodoDb;Username=postgres;Password=<your-password>"
$env:Jwt__Key = "<use-a-random-secret-at-least-32-characters-long>"
$env:Jwt__Issuer = "TodoApi"
$env:Jwt__Audience = "TodoWebClient"
$env:Jwt__ExpiryMinutes = "60"
```

ASP.NET Core maps the double underscore (`__`) in environment variable names to configuration sections. Do not use the development credentials or signing key from `appsettings.json` in production; supply production secrets through a secure environment-specific configuration or secret manager.

The frontend reads `VITE_API_URL` as the API root and appends `/auth/...` or `/todos` itself. For local development, set it to `http://localhost:5254/api` (without `/todos`). The checked-in `frontend/.env` uses this local API root.

## Run Locally

### Start PostgreSQL

Run a local PostgreSQL instance configured to match `ConnectionStrings__DefaultConnection`, or start only the database service from the repository root:

```powershell
docker compose up -d postgres-db
```

The Compose database is exposed on host port `5433`.

### Start the backend

From the repository root, configure the environment variables above, then run:

```powershell
dotnet restore backend/TodoApi.csproj
dotnet run --project backend/TodoApi.csproj --launch-profile http
```

The API is available at `http://localhost:5254`. The application applies pending EF Core migrations at startup. To apply migrations manually instead:

```powershell
dotnet ef database update --project backend/TodoApi.csproj --startup-project backend/TodoApi.csproj
```

### Start the frontend

In another terminal:

```powershell
cd frontend
npm ci
$env:VITE_API_URL = "http://localhost:5254/api"
npm run dev
```

Vite serves the frontend at `http://localhost:5173`.

## Run with Docker Compose

From the repository root:

```powershell
docker compose up --build
```

Compose starts PostgreSQL, the API, and the Nginx-served frontend:

| Service | Address |
|---|---|
| Frontend | `http://localhost:5173` |
| API | `http://localhost:8080` |
| PostgreSQL | `localhost:5433` |

The API waits for PostgreSQL to become healthy and applies migrations on startup. The Compose file contains development database credentials; replace them and provide a secure JWT signing key before using this setup outside local development.

The frontend Docker build uses the API root URL, `http://localhost:8080/api`. Both the Compose build argument and frontend Dockerfile default use this root without appending `/todos`.

## Authentication

| Method | Route | Description | Success |
|---|---|---|---|
| `POST` | `/api/auth/register` | Register a user and return a JWT | `200 OK` |
| `POST` | `/api/auth/login` | Validate credentials and return a JWT | `200 OK` |
| `POST` | `/api/auth/logout` | Authenticated logout response | `200 OK` |

Register request:

```json
{
  "fullName": "Example User",
  "email": "user@example.com",
  "password": "example123"
}
```

Login request:

```json
{
  "email": "user@example.com",
  "password": "example123"
}
```

Registration and login return an object containing `token`, `email`, `fullName`, and `expiration`. Passwords must be at least six characters and satisfy the configured ASP.NET Core Identity password rules, including a required digit.

Example registration request:

```bash
curl -X POST http://localhost:5254/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"fullName":"Example User","email":"user@example.com","password":"example123"}'
```

Send the returned JWT with protected requests using the bearer authorization header:

```bash
curl http://localhost:5254/api/todos \
  -H "Authorization: Bearer <JWT_TOKEN>"
```

Logout does not revoke a JWT on the server. Discard the token on the client; it remains valid until its configured expiration.

## Todo API

All Todo routes require a valid JWT bearer token.

| Method | Route | Description | Success |
|---|---|---|---|
| `GET` | `/api/todos` | Get todos, newest first | `200 OK` |
| `GET` | `/api/todos/{id}` | Get one todo | `200 OK` |
| `POST` | `/api/todos` | Create a todo | `201 Created` |
| `PUT` | `/api/todos/{id}` | Update a todo's title and completion state | `204 No Content` |
| `DELETE` | `/api/todos/{id}` | Delete a todo | `204 No Content` |

Create request:

```json
{
  "title": "Learn ASP.NET Core"
}
```

Update request:

```json
{
  "title": "Learn ASP.NET Core",
  "isCompleted": true
}
```

Todo titles are required and limited to 100 characters. New todos start incomplete. Responses include `id`, `title`, `isCompleted`, and `createdAt`. Todos are scoped to the authenticated user: listing, fetching, updating, or deleting a Todo only accesses records owned by that user. A Todo that does not exist or belongs to another user returns `404 Not Found`.

## OpenAPI and Migrations

In Development, the OpenAPI document is available at `http://localhost:5254/openapi/v1.json`.

The project includes migrations for the Todo table and ASP.NET Core Identity tables. Create a migration after changing the EF Core model:

```powershell
dotnet ef migrations add MigrationName --project backend/TodoApi.csproj --startup-project backend/TodoApi.csproj
dotnet ef database update --project backend/TodoApi.csproj --startup-project backend/TodoApi.csproj
```

## Frontend Commands

Run from the `frontend` directory:

```powershell
npm ci
npm run dev
npm run build
npm run lint
```

The frontend provides login and registration forms and sends the stored bearer token with its Todo API requests. If a Todo request receives `401 Unauthorized`, the app clears the local session and returns to the authentication form.

## Backend Tests

The `TodoApi.Tests` project uses xUnit and Moq to test Todo service and controller behavior:

- `TodoServiceTests.cs` verifies user-scoped retrieval, creation, and deletion.
- `TodosControllerTests.cs` verifies controller results for successful and missing Todo operations.

Run the backend test suite from the repository root:

```powershell
dotnet test TodoApi.Tests/TodoApi.Tests.csproj
```

To run tests with release-build settings:

```powershell
dotnet test TodoApi.Tests/TodoApi.Tests.csproj --configuration Release
```

## CI/CD

The GitHub Actions workflow builds the backend with .NET 11 and runs the xUnit tests, and builds the frontend with Node.js 24 for pushes and pull requests targeting `main`. On pushes to `main`, it also publishes these Docker images to GitHub Container Registry:

- `ghcr.io/<repository-owner>/dotnet-todo-api:latest`
- `ghcr.io/<repository-owner>/dotnet-todo-web:latest`

## Backend Architecture and Request Flow

1. **Controllers** receive HTTP requests and return API responses.
2. **DTOs** define the request and response data exposed to clients.
3. **Services** coordinate application logic and map entities to DTOs.
4. **Repositories** read and write data through Entity Framework Core.
5. **Models** represent database entities, including Todo items and Identity users.
6. **Data** contains the EF Core context used to connect models to PostgreSQL.
7. **Middleware** handles cross-cutting request concerns, including JSON error responses.

Think of the backend like a restaurant:

- **Controller (Waiter):** Takes the customer's order (HTTP request) and brings back the food (HTTP response); it should not cook.
- **DTO (Menu):** Describes the data clients can submit or receive without exposing internal entity details.
- **Service (Head Chef):** Coordinates application logic and prepares the requested result.
- **Repository (Pantry Manager):** Retrieves or stores data through the database context.
- **Middleware (Restaurant Manager):** Handles unexpected problems consistently so clients receive a structured response.

## Production Docker Compose Deployment

A deployment-ready Compose file is included in [`.Deploy_To_Docker/docker-compose.prod.yml`](<./.Deploy_To_Docker/docker-compose.prod.yml>). It automates the Docker Desktop deployment with:

- PostgreSQL 18 with a persistent Docker volume
- The latest API image published to `ghcr.io/jmar96/dotnet-todo-api`
- The latest frontend image published to `ghcr.io/jmar96/dotnet-todo-web`
- Automatic database health checks and API startup dependencies
- Development-style host ports: frontend `5173`, API `8080`, and PostgreSQL `5433`

Replace the bundled database password and JWT signing key before using this deployment outside local development.

## Deploy to Docker Desktop
Open the Docker Desktop and run this in terminal:
```
cd .Deploy_To_Docker

docker compose -f docker-compose.prod.yml pull
docker compose -f docker-compose.prod.yml up -d

```