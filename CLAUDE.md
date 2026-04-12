# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Repository Purpose

Source code for the **IAM Service** — the Identity & Access Management component of UC-01 (Onboarding & Identity). Detailed design: `../docs/design/uc01/uc01-backend-iam-service.md`. Documents are primarily in Vietnamese with technical terms in English.

## Project Status

See `TASKS.md` for a complete checklist of all implementation tasks. All core features and infrastructure components are complete (89/89 tasks ✅).

## Build & Test Commands

```bash
# Build
dotnet build IamService.sln

# Run all tests
dotnet test IamService.sln

# Run a specific test project
dotnet test tests/IamService.UnitTests/IamService.UnitTests.csproj
dotnet test tests/IamService.IntegrationTests/IamService.IntegrationTests.csproj
dotnet test tests/IamService.ArchitectureTests/IamService.ArchitectureTests.csproj

# Run a single test by name
dotnet test --filter "FullyQualifiedName~UserTests.Register_ShouldCreate"

# Run the API
dotnet run --project src/IamService.Api/IamService.Api.csproj

# EF Core migrations
dotnet ef migrations add <MigrationName> --project src/IamService.Infrastructure --startup-project src/IamService.Api
dotnet ef database update --project src/IamService.Infrastructure --startup-project src/IamService.Api
```

## Clean Architecture Layers

```
Api → Application → Domain → Infrastructure
```

- **Domain**: No dependencies on other layers — aggregates, value objects, domain events
- **Application**: Depends on Domain only — CQRS handlers (MediatR), validators, pipeline behaviors; all external service interfaces live here (`ITokenService`, `IMfaService`, `IEventPublisher`, `IUserRepository`, etc.)
- **Infrastructure**: Implements Application/Domain interfaces — EF Core (writes), Dapper (reads), Keycloak, Kafka
- **Api**: Thin adapter only — dispatches to MediatR, zero business logic; rate limiting applied at endpoint level

**CQRS split**: Commands use EF Core via `EfUserRepository`/`EfConsentRepository`; Queries use Dapper via `DapperSessionReadRepository`/`DapperDeviceTrustReadRepository`.

## Detailed Folder Structure

```
src/IamService.Api/
├── Program.cs
├── appsettings.json / appsettings.Production.json
├── Endpoints/          # AuthEndpoints, MfaEndpoints, DeviceEndpoints, SessionEndpoints, ConsentEndpoints
├── Middleware/         # ExceptionHandlingMiddleware, RequestLoggingMiddleware, CorrelationIdMiddleware
└── Extensions/         # ServiceCollectionExtensions, WebApplicationExtensions

src/IamService.Application/
├── Features/
│   ├── Registration/Commands/    # RegisterUserCommand + Handler + Validator
│   │              /Events/       # UserRegisteredEventHandler (publishes to Kafka)
│   ├── Authentication/Commands/  # Login, Logout, RefreshToken
│   │              /Queries/      # GetSession
│   ├── Mfa/Commands/             # EnrollMfa, VerifyMfa
│   │   /Queries/                 # GetMfaStatus
│   ├── DeviceTrust/Commands/     # TrustDevice, RevokeDevice
│   │             /Queries/       # GetTrustedDevices
│   ├── PasswordReset/Commands/   # InitiatePasswordReset, CompletePasswordReset
│   └── Consent/Commands/         # GrantConsent, RevokeConsent
│              /Queries/          # GetActiveConsents
└── Common/
    ├── Behaviors/   # ValidationBehavior → AuditLoggingBehavior → PerformanceLoggingBehavior
    ├── Interfaces/  # IUserRepository, ISessionRepository, IDeviceTrustRepository,
    │                # ITokenService, IMfaService, IEventPublisher
    └── Models/      # TokenResponse, MfaChallenge

src/IamService.Domain/
├── Aggregates/
│   ├── User/        # User.cs, UserId.cs, UserStatus, KycVerificationStatus, MfaConfiguration + DomainEvents/
│   ├── Session/     # Session.cs, SessionId.cs + DomainEvents/
│   ├── DeviceTrust/ # DeviceTrust.cs, DeviceId.cs + DomainEvents/
│   └── Consent/     # Consent.cs, ConsentId.cs, ConsentScope + DomainEvents/
├── Common/          # AggregateRoot.cs, Entity.cs, ValueObject.cs, IDomainEvent.cs
├── ValueObjects/    # Email.cs, PhoneNumber.cs, HashedPassword.cs
└── Exceptions/      # UserAlreadyExistsException, InvalidCredentialsException,
                     # MfaRequiredException, DeviceNotTrustedException

src/IamService.Infrastructure/
├── Persistence/
│   ├── EfCore/      # IamDbContext, Configurations/, Repositories/ (write-side), Migrations/
│   └── Dapper/      # DapperSessionReadRepository, DapperDeviceTrustReadRepository (read-side)
├── Messaging/Kafka/
│   ├── Publishers/  # KafkaEventPublisher
│   └── Consumers/   # KycApprovedConsumer
├── ExternalServices/ # KeycloakTokenService, KeycloakAdminService, TotpMfaService
└── Caching/          # HybridCacheSessionStore (Redis)
```

## Domain Aggregates

| Aggregate | Key Behaviour | Domain Events |
|-----------|--------------|---------------|
| `User` | `Register()`, `EnrollMfa()`, `UpdateKycStatus()`, `LinkKeycloakIdentity()` | `UserRegistered`, `MfaEnrolled`, `KycStatusUpdated`, `UserSuspended` |
| `Session` | Created on login, revoked on logout | `SessionCreated`, `SessionRevoked` |
| `DeviceTrust` | Trusted/revoked per user | `DeviceTrusted` |
| `Consent` | OAuth2 consent grants/revocations | `ConsentGranted`, `ConsentRevoked` |

## Key Coding Patterns

- **Value Objects** — `sealed record` with private constructor and `static Result<T> Create(...)` factory
- **Aggregates** — extend `AggregateRoot<TId>` which holds `_domainEvents`; call `RaiseDomainEvent()` for all state changes
- **Result type** — domain methods return `Result` or `Result<T>`, never throw for business failures
- **Outbox pattern** — command handlers iterate `aggregate.DomainEvents`, publish each via `IEventPublisher`, then call `ClearDomainEvents()` before `SaveChangesAsync`
- **EF Core** — owns Value Objects via `.OwnsOne()`; `Version` property is the optimistic concurrency token; `DomainEvents` is ignored in mappings
- **Rate limiting** — applied at endpoint level (e.g., 10 login attempts / 15 min / IP via `RequireRateLimiting("auth-login")`)
- **Password reset** — always returns `202 Accepted` regardless of whether email exists (prevent user enumeration)

## Infrastructure Dependencies

| Dependency | Purpose | Config key |
|-----------|---------|-----------|
| PostgreSQL 16 | Primary persistence (EF Core writes + Dapper reads) | `ConnectionStrings:Default` |
| Redis 7 | Session caching (`HybridCache`) | `Redis:ConnectionString` |
| Keycloak | Token issuance/validation, PKCE + FIDO2 | `Keycloak:Authority`, `Keycloak:ClientId` |
| Kafka (MassTransit) | Domain event publishing + KYC event consumption | `Kafka:Bootstraps` |

## Kafka Events

**Published**: `UserRegisteredIntegrationEvent` (on registration), `LoginSucceededIntegrationEvent` (on session creation)

**Consumed**: `KycApprovedIntegrationEvent` from KYC/AML service → triggers `UpdateUserKycStatusCommand`

## API Endpoints

All endpoints under `/api/v1`:
- `/auth` — register, login, logout, refresh, reset-password
- `/mfa` — enroll, verify (auth required)
- `/devices` — trust/revoke (auth required)
- `/sessions` — list/revoke (auth required)
- `/consents` — grant/revoke OAuth2 consents (auth required)

Health: `/health/live` (liveness), `/health/ready` (checks postgres, redis, keycloak)

## Testing Approach

- **Unit tests** (xUnit + FluentAssertions): Domain aggregates and Application handlers in isolation
- **Integration tests** (Testcontainers): real PostgreSQL + Redis containers via `WebApplicationFactory`; `ITokenService` is stubbed to avoid Keycloak dependency
- **Architecture tests** (NetArchTest.Rules): enforce layer dependency rules and naming conventions (e.g., `CommandHandler` classes must reside in `IamService.Application.Features`)

## Keycloak Realm Configuration

The `banking` realm: PKCE (`S256`) mandatory, `directAccessGrantsEnabled: false`, access token 300s, session idle 1800s, password policy min 12 chars (upper + lower + digit + special, no username, history 5), brute force 5 failures → incremental wait up to 900s.
