# ServiceHub

[![CI](https://github.com/oktaysay/ServiceHub/actions/workflows/ci.yml/badge.svg)](https://github.com/oktaysay/ServiceHub/actions/workflows/ci.yml)

Technical service and stock management API built with ASP.NET Core and PostgreSQL.
It is a learning project based on a real repair shop workflow.

![Ticket tracking page](docs/tracking.png)

## Features

- Customer, device, part and service ticket endpoints
- Service ticket status rules: a device cannot be delivered before it is repaired
- Public ticket tracking page with a random code, without personal data
- Parts used in repairs decrease stock in the same transaction
- Optimistic concurrency prevents two users from taking the last part
- JWT authentication with refresh token rotation
- Admin role for creating parts
- Central error handling with ProblemDetails
- ERP integration with outbox, retry, timeout and idempotency (simulated ERP)
- Hangfire job sends pending ERP transfers every minute
- Service ticket report with filtering, paging and an index
- ERP material stock lookup over SOAP, exposed as JSON (simulated ERP)
- Redis cache for the part list, with a fast fallback when Redis is down

## Architecture

```mermaid
flowchart LR
    Client --> Api[ServiceHub.Api]
    Api --> Infrastructure[ServiceHub.Infrastructure]
    Infrastructure --> Application[ServiceHub.Application]
    Application --> Domain[ServiceHub.Domain]
    Infrastructure --> Db[(PostgreSQL)]
```

| Project | Responsibility |
|---|---|
| Api | Controllers, authentication, error handling |
| Application | Reserved for use cases |
| Domain | Entities and business rules |
| Infrastructure | EF Core, migrations, Identity |

## Ticket status flow

```mermaid
stateDiagram-v2
    [*] --> Received
    Received --> Diagnosing
    Diagnosing --> WaitingApproval
    WaitingApproval --> Repairing
    WaitingApproval --> Cancelled
    Repairing --> Completed
    Completed --> Delivered
```

## Endpoints

| Method | Path | Access |
|---|---|---|
| POST | /api/auth/register | Public |
| POST | /api/auth/login | Public |
| POST | /api/auth/refresh | Public |
| GET | /api/tracking/{code} | Public |
| GET, POST | /api/customers | Signed in |
| GET, PUT | /api/customers/{id} | Signed in |
| POST | /api/devices | Signed in |
| GET | /api/devices/{id} | Signed in |
| GET | /api/parts | Signed in |
| POST | /api/parts | Admin |
| GET | /api/parts/{id} | Signed in |
| POST | /api/service-tickets | Signed in |
| GET | /api/service-tickets/{id} | Signed in |
| PATCH | /api/service-tickets/{id}/status | Signed in |
| POST | /api/service-tickets/{id}/parts | Signed in |
| GET | /api/reports/tickets | Signed in |
| GET | /api/erp-transfers | Admin |
| GET | /api/erp-materials/{code} | Signed in |
| POST | /api/erp-transfers/send | Admin |

## Run locally

Requires the .NET 10 SDK and Docker.

```bash
echo "POSTGRES_PASSWORD=$(openssl rand -hex 16)" > .env
echo "JWT_KEY=$(openssl rand -hex 32)" >> .env
source .env
docker compose up -d

dotnet user-secrets set "ConnectionStrings:ServiceHub" "Host=localhost;Port=5432;Database=servicehub;Username=servicehub;Password=$POSTGRES_PASSWORD" --project src/ServiceHub.Api
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)" --project src/ServiceHub.Api

dotnet tool restore
dotnet ef database update --project src/ServiceHub.Infrastructure --startup-project src/ServiceHub.Api
dotnet run --project src/ServiceHub.Api --launch-profile http
```

To create a development admin user, set `Seed:AdminEmail` and `Seed:AdminPassword` in User Secrets.

## Run with Docker

Create the `.env` file and apply the migrations as shown above, then start all services:

```bash
docker compose --profile app up -d --build
curl http://localhost:8080/api/health
```

## Tests

```bash
dotnet test
```

Integration tests start a temporary PostgreSQL container, so Docker must be running.

GitHub Actions builds the solution and runs the tests on every pull request.

## Planned

- Simple admin panel
