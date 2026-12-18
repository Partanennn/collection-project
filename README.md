# Collection Project

Creating Book and Movie collection .NET project that connects to postgreSQL.

.NET API project for learning and testing .NET and AI usage in projects. Probably will still be mostly hand write code so I actually learn the things.

Might add frontend here also at somepoint and learn some new framework or just use Claude to generate it completely, probably the latter.

## Structure

### backend/Collection.Api

Has all code.

### Data

Data related things, DBContext, Migrations etc.

### Domain

Core things; Entity classes, enums

### Features

Controllers, services, and DTOs are grouped with the feature they belong to.

Authentication endpoints are registered in `Program.cs` and are not part of the
Features folder structure. They are provided by ASP.NET Core Identity through
`MapIdentityApi<User>`.

### Infrastructure

Entity handling, Error handling, CORS etc.

---

## Authentication API

The API uses ASP.NET Core Identity with bearer-token authentication. Controllers
require authentication, and the Identity endpoints are available under the
`/api/auth` route group:

| Method | Route | Description |
| --- | --- | --- |
| `POST` | `/api/auth/register` | Register a user with an email and password |
| `POST` | `/api/auth/login` | Sign in and receive an access token and refresh token |
| `POST` | `/api/auth/refresh` | Exchange a refresh token for a new access token |
| `GET` | `/api/auth/confirmEmail` | Confirm an email address from a confirmation link |
| `POST` | `/api/auth/resendConfirmationEmail` | Resend an email confirmation link |
| `POST` | `/api/auth/forgotPassword` | Request a password-reset link |
| `POST` | `/api/auth/resetPassword` | Reset a password using an email and reset code |
| `POST` | `/api/auth/manage/2fa` | Manage two-factor authentication settings |
| `GET` | `/api/auth/manage/info` | Get information for the current authenticated user |
| `POST` | `/api/auth/manage/info` | Update information for the current authenticated user |

The password policy requires at least 10 characters, and email addresses must be
unique. Send authenticated controller requests with a bearer token:

```http
Authorization: Bearer <access-token>
```

Request and response schemas for these endpoints are available in the generated
OpenAPI document when running in Development.

## docker-compose.yml

The API and PostgreSQL run on an isolated Docker network. Containers use the
service name `db` for discovery.

Development host ports are defined in `docker-compose.override.yml`, which
Docker Compose automatically applies:
- API: `localhost:${API_PORT:-8080}`
- PostgreSQL: `localhost:${DB_PORT:-5432}`

The base `docker-compose.yml` does not publish ports. To run without development
overrides:
`docker compose -f docker-compose.yml up --build -d`

Copy the environment template and set strong values:
`cp .env.example .env`

Start the API and database:
`docker compose up --build -d`

Open the API at `http://localhost:8080` (or the value of `API_PORT`). The API
automatically applies EF Core migrations at startup.

Stop the containers:
`docker compose down`

## Migration

`dotnet ef migrations add {Name} --project src/Collection.Api --output-dir Data/Migrations`

## Update Database
`dotnet ef database update --project src/Collection.Api`
