# IAM Service

Identity & Access Management service for UC-01 (Onboarding & Identity) in the Digital Banking Ecosystem. Handles user registration, authentication, MFA, session management, device trust, and OAuth2 consent grants.

## Tech Stack

- **.NET 10** with Clean Architecture
- **CQRS + MediatR 12.x**: Commands (write via EF Core) and Queries (read via Dapper)
- **PostgreSQL 16**: Primary persistence
- **Redis 7**: Session caching (HybridCache)
- **Keycloak**: JWT issuance and PKCE-based authentication
- **MassTransit + Kafka**: Domain event publishing
- **OpenTelemetry**: Distributed tracing
- **xUnit + FluentAssertions + NSubstitute**: Testing

## Prerequisites

- .NET 10 SDK
- PostgreSQL 16 (for integration tests: Docker Desktop required)
- Redis 7 (for local caching)
- Keycloak (external token service)
- Master repository (for documentation and context when using Claude Code): https://github.com/maihai86/Banking-Training

Clone the master repository:
```bash
git clone https://github.com/maihai86/Banking-Training.git
cd base-training
```

Then clone this repository into the same directory.
```bash
git clone https://github.com/maihai86/bank-training-iam-service.git backend-iam-service
```

For local development, start PostgreSQL + Redis via Docker:

```bash
docker run -d --name postgres -e POSTGRES_PASSWORD=password -p 5432:5432 postgres:16-alpine
docker run -d --name redis -p 6379:6379 redis:7-alpine
```

## Quick Start

### Build

```bash
dotnet build IamService.slnx
```

### Run Tests

```bash
# All tests
dotnet test IamService.slnx

# Unit tests only
dotnet test tests/IamService.UnitTests/IamService.UnitTests.csproj

# Architecture tests
dotnet test tests/IamService.ArchitectureTests/IamService.ArchitectureTests.csproj

# Integration tests (requires Docker)
dotnet test tests/IamService.IntegrationTests/IamService.IntegrationTests.csproj
```

### Run the API

```bash
dotnet run --project src/IamService.Api/IamService.Api.csproj
```

API listens on `https://localhost:5001` by default. Health checks:
- Liveness: `GET /health/live`
- Readiness: `GET /health/ready`

## Debug

### Visual Studio / VS Code

1. Set breakpoints in code
2. Press `F5` or **Run → Start Debugging**
3. API runs on `https://localhost:5001`

### Command Line

```bash
# Run with debug symbols
dotnet run --project src/IamService.Api/IamService.Api.csproj --configuration Debug
```

### Logs & Tracing

- Request correlation IDs: Enabled via `CorrelationIdMiddleware`
- Performance logging: Threshold 500ms via `PerformanceLoggingBehavior`
- Audit logging: All commands logged via `AuditLoggingBehavior`

## Database Migrations

Create a new migration:

```bash
dotnet ef migrations add <MigrationName> \
  --project src/IamService.Infrastructure \
  --startup-project src/IamService.Api
```

Apply migrations:

```bash
dotnet ef database update \
  --project src/IamService.Infrastructure \
  --startup-project src/IamService.Api
```

## Publish

### Build Release Package

```bash
dotnet publish -c Release -o ./publish src/IamService.Api/IamService.Api.csproj
```

### Build Docker Image

```bash
dotnet publish src/IamService.Api/IamService.Api.csproj -c Release -o publish
docker build -t iam-service:latest -f Dockerfile publish
docker run -p 5001:8080 iam-service:latest
```

### Configuration

Set environment variables (see `appsettings.Production.json`):

- `ConnectionStrings:Default` — PostgreSQL connection
- `Redis:ConnectionString` — Redis connection
- `Keycloak:Authority` — Keycloak realm URL
- `Keycloak:ClientId` — OAuth2 client ID
- `Kafka:Bootstraps` — Kafka brokers

## API Endpoints

All endpoints under `/api/v1`:

| Method | Path | Description |
|--------|------|-------------|
| POST | `/auth/register` | Register new user |
| POST | `/auth/login` | Authenticate user |
| POST | `/auth/logout` | Revoke session |
| POST | `/auth/refresh` | Refresh access token |
| POST | `/auth/reset-password` | Initiate password reset |
| POST | `/mfa/enroll` | Enroll TOTP MFA |
| POST | `/mfa/verify` | Verify MFA code |
| POST | `/devices/trust` | Trust device |
| DELETE | `/devices/{deviceId}` | Revoke device |
| GET | `/sessions` | List active sessions |
| DELETE | `/sessions/{sessionId}` | Revoke session |
| POST | `/consents/grant` | Grant OAuth2 consent |
| DELETE | `/consents/{consentId}` | Revoke consent |

## Architecture

**Layers** (dependency rules enforced by architecture tests):

```
Api → Application → Domain ← Infrastructure
```

- **Domain**: Business logic, aggregates, value objects, no external dependencies
- **Application**: CQRS handlers, validators, pipeline behaviors
- **Infrastructure**: EF Core, Dapper, Keycloak, Kafka implementations
- **Api**: Thin HTTP adapter, endpoint routing only

**Patterns**:
- Value Objects with validation factories
- Aggregates with domain events
- Result type for error handling (no exceptions for business failures)
- Outbox pattern for reliable event publishing
- Rate limiting on authentication endpoints

## Project Status

- ✅ Solution structure and clean architecture skeleton
- ✅ Domain aggregates (User, Session, DeviceTrust, Consent)
- ✅ Application layer with CQRS handlers and validators
- ✅ Infrastructure (EF Core, Dapper, Keycloak, Kafka)
- ✅ API endpoints with middleware and rate limiting
- ✅ Unit, integration, and architecture tests (80%+ coverage)
- ⏳ Database migrations (run `dotnet ef migrations add InitialCreate` after docker-compose is running)
- ⏳ Docker-compose setup for local development (in `../docker`)

See `CLAUDE.md` for detailed architecture and folder structure.
