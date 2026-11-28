# SurveyBasket

SurveyBasket is a full-featured REST API for creating, publishing, and analyzing online polls. It provides JWT and refresh-token authentication, ASP.NET Core Identity role and permission management, poll/question/answer administration, member voting, result aggregation, email notifications, scheduled jobs, rate limiting, structured logging, API versioning, Swagger documentation, and health checks.

## Features

- **Authentication** — Registration, login, email confirmation, password reset, JWT access tokens, refresh tokens, and token revocation.
- **Identity and authorization** — ASP.NET Core Identity users and roles, permission-based policies, and an assigned default **Member** role.
- **Poll management** — Create, update, delete, publish, unpublish, and list polls by publication period.
- **Questions and answers** — Manage active poll questions and their answer choices.
- **Voting** — Members can retrieve available questions and submit one vote per poll.
- **Analytics** — Raw poll vote data, votes per day, and votes per question.
- **User and role administration** — Manage users, assignments, role permissions, and account disabling.
- **Notifications** — HTML email confirmation, password reset, and new-poll notifications through MailKit/MimeKit.
- **Background processing** — Hangfire scheduled and queued jobs with a protected dashboard.
- **Observability** — Serilog, SQL Server/file/console sinks, global exception handling, and health checks.
- **API tooling** — Swagger/OpenAPI, API version headers, validation, CORS, and fixed-window rate limiting.

## Technology Stack

- .NET 9 / ASP.NET Core Web API
- C# with nullable and implicit using support
- Entity Framework Core 9
- SQL Server
- ASP.NET Core Identity
- JWT Bearer authentication
- FluentValidation
- Mapster
- Hangfire SQL Server storage
- Serilog
- MailKit and MimeKit
- Swashbuckle / Swagger
- ASP.NET API Versioning
- ASP.NET Core Hybrid Caching
- Microsoft HealthChecks

## Project Structure

```text
SurveyBasket.sln
SurveyBasket/
├── Abstractions/             Shared Result, Error, pagination, and constants
├── Authentication/           JWT provider and custom permission authorization
├── Contracts/                Request and response DTOs
├── Controllers/              API endpoints
├── Entities/                 EF Core and Identity domain models
├── Errors/                   Typed application errors and global exception handling
├── Extensions/               HTTP, user, and application helper extensions
├── Health/                   Custom mail-provider health check
├── Helpers/                  Supporting utilities
├── Mapping/                  Mapster mapping configuration
├── Persistence/
│   ├── ApplicationDbContext.cs
│   ├── EntitiesConfigurations/
│   └── Migrations/
├── Services/                 Business logic and external integrations
├── Settings/                 Strongly typed configuration models
├── Swagger/                  API version and Swagger configuration
└── Templates/                HTML email templates
```

## Architecture

The application follows a controller → service → Entity Framework Core structure:

1. Controllers receive versioned HTTP requests and expose REST endpoints.
2. FluentValidation validates request DTOs before controller actions execute.
3. Services implement application behavior and return a common `Result` or `Result<T>` abstraction.
4. `ApplicationDbContext` persists domain entities to SQL Server and tracks audit fields on auditable entities.
5. Mapster converts entities and contracts.
6. ASP.NET Core middleware provides CORS, authorization, rate limiting, Swagger, and global problem-details responses.

### Domain Model

- `Poll` contains a title, summary, start/end dates, slug, publication state, and audit data.
- `Question` belongs to a poll and can contain several `Answer` choices.
- `Answer` represents an available choice for a question.
- `Vote` belongs to a member and a poll; it contains one or more `VoteAnswer` entries.
- `ApplicationUser` and `ApplicationRole` extend ASP.NET Core Identity and support role claims and permissions.
- `RefreshToken` supports refresh-token rotation and revocation.

## Getting Started

### Prerequisites

- .NET 9 SDK
- SQL Server (local or hosted)
- Windows integrated authentication is configured by default; update the connection strings for SQL Server authentication if needed.
- An SMTP account for email confirmation, password reset, and notifications

### 1. Clone the repository

```bash
git clone https://github.com/eslam-eltayar/SurveyBasket.git
cd SurveyBasket
```

### 2. Configure the database

The default SQL Server connection strings in `SurveyBasket/appsettings.json` are:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=SurveyBasket;Trusted_Connection=True;Encrypt=False",
    "HangfireConnection": "Server=.;Database=SurveyBasketJobs;Trusted_Connection=True;Encrypt=False"
  }
}
```

Update these values for your SQL Server instance. Integrated authentication requires the application process account to have access to SQL Server.

### 3. Configure secrets

The project uses a user-secrets ID and expects the following values:

```bash
dotnet user-secrets init --project SurveyBasket

dotnet user-secrets set "Jwt:Key" "A-long-random-secret-key-for-jwt-signing" --project SurveyBasket
dotnet user-secrets set "MailSettings:Password" "your-smtp-password" --project SurveyBasket
dotnet user-secrets set "HangfireSettings:UserName" "your-hangfire-admin" --project SurveyBasket
dotnet user-secrets set "HangfireSettings:Password" "your-hangfire-password" --project SurveyBasket
```

Production and deployment environments can provide the same values through environment variables or a secret provider.

### 4. Create the database

Restore packages and apply EF Core migrations:

```bash
dotnet restore

dotnet ef database update --project SurveyBasket --startup-project SurveyBasket
```

If the EF CLI is not installed:

```bash
dotnet tool install --global dotnet-ef
```

Migrations seed identity roles and default users, including a member role, during database initialization.

### 5. Run the API

```bash
dotnet run --project SurveyBasket
```

With the HTTPS launch profile:

- API: `https://localhost:7133`
- Swagger UI: `https://localhost:7133/swagger`
- Hangfire dashboard: `https://localhost:7133/jobs`
- Health check: `https://localhost:7133/_health`
- API-tagged health check: `https://localhost:7133/_health-check-api`

Swagger is available in the Development environment.

## Configuration Reference

| Key | Purpose |
|---|---|
| `ConnectionStrings:DefaultConnection` | Main SurveyBasket database |
| `ConnectionStrings:HangfireConnection` | Separate Hangfire database |
| `Jwt:Key` | Symmetric JWT signing key; keep this secret |
| `Jwt:Issuer` | JWT issuer name |
| `Jwt:Audience` | JWT audience name |
| `Jwt:ExpiryMinutes` | Access-token lifetime |
| `MailSettings:*` | SMTP sender, display name, host, port, and password |
| `HangfireSettings:*` | Basic-auth credentials for `/jobs` |
| `AllowedOrigins` | Origins allowed by CORS |
| `Serilog:*` | Logging levels, sinks, and enrichment |

## API Overview

The API uses controller routes and supports API versioning through the `x-api-version` header. The default version is `1`.

### Authentication — `/Auth`

- `POST /Auth` — Login
- `POST /Auth/register` — Register
- `POST /Auth/confirm-email` — Confirm email
- `POST /Auth/resend-confirmation-email` — Resend confirmation email
- `POST /Auth/forget-password` — Request a password reset code
- `POST /Auth/reset-password` — Reset a password
- `POST /Auth/refresh` — Refresh an access token
- `PUT /Auth/revoke-refresh-token` — Revoke a refresh token

### Account — `/Account`

- `GET /Account/info` — Get the current account information

### Polls — `/api/polls`

- `GET /api/polls` — List all polls
- `GET /api/polls/current` — List currently active published polls
- `GET /api/polls/{id}` — Get a poll
- `POST /api/polls` — Create a poll
- `PUT /api/polls/{id}` — Update a poll
- `DELETE /api/polls/{id}` — Delete a poll
- `PUT /api/polls/{id}/toggle-publish` — Publish or unpublish a poll

Poll read, create, update, and delete operations require configured permissions.

### Questions — `/api/polls/{pollId}/questions`

- `GET /api/polls/{pollId}/questions` — List questions
- `GET /api/polls/{pollId}/questions/{id}` — Get a question
- `POST /api/polls/{pollId}/questions` — Add a question
- `PUT /api/polls/{pollId}/questions/{id}` — Update a question
- `DELETE /api/polls/{pollId}/questions/{id}` — Delete a question
- `PUT /api/polls/{pollId}/questions/{id}/toggle-status` — Activate or deactivate a question

### Voting — `/api/polls/{pollId}/vote`

- `GET /api/polls/{pollId}/vote` — Get available questions for the authenticated Member
- `POST /api/polls/{pollId}/vote` — Submit a vote

A member can submit only one vote for a poll.

### Results — `/api/polls/{pollId}/results`

- `GET /api/polls/{pollId}/results/row-data` — Raw poll-vote data
- `GET /api/polls/{pollId}/results/votes-per-day` — Aggregated votes by day
- `GET /api/polls/{pollId}/results/votes-per-question` — Aggregated votes by question

### Users — `/api/users`

- CRUD and identity operations for application users, including account enable/disable behavior.

### Roles — `/api/roles`

- CRUD operations for roles and role permission assignments.

Exact route and authorization details are best inspected through Swagger and the controller classes under `SurveyBasket/Controllers`.

## Authorization

Two authorization styles are used:

- **Role authorization** — The voting endpoints require `DefaultRoles.Member`.
- **Permission authorization** — Administrative controllers use `[HasPermission(...)]` attributes backed by dynamic ASP.NET Core authorization policies and role claims.

## Rate Limiting

The API includes fixed-window policies:

- User-based limiting: 2 requests per 20 seconds
- IP-based limiting is available but not enabled globally on `AuthController`

Limited requests receive HTTP `429 Too Many Requests`.

## Background Jobs

Hangfire stores jobs in `HangfireConnection` and runs a Hangfire server inside the API process.

- Dashboard: `/jobs`
- Dashboard credentials: `HangfireSettings:UserName` and `HangfireSettings:Password`
- Recurring job: `SendNewPollsNotification`, runs daily
- Publishing a poll that starts immediately can enqueue a new-poll notification job

## Health Checks

The application exposes:

- `/_health` — SQL Server, Hangfire, external API URLs, and mail-provider checks
- `/_health-check-api` — Checks tagged with `api`

## Build and Test

Build the solution:

```bash
dotnet build SurveyBasket.sln
```

Run the application:

```bash
dotnet run --project SurveyBasket
```

Run in a specific environment:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet run --project SurveyBasket
```

> This repository is currently an API-only project and does not contain a separate test project.

## Security Notes

- Never commit real JWT keys, SMTP passwords, or Hangfire dashboard passwords.
- Use user secrets for local development and environment variables or a secret manager in deployment.
- Replace the development SQL Server connection strings and verify database account permissions.
- Restrict CORS origins when deploying beyond the configured localhost origins.
- The login and email-related flows log application events; verify production logging does not expose sensitive data.
