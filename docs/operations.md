# Banking System Operations Guide

## Runtime Modes

The app supports three main runtime modes:

1. development with in-memory storage
2. local SQL Server
3. full-stack containers

## Environment Variables

Important runtime variables:

- `ASPNETCORE_ENVIRONMENT`
- `ASPNETCORE_URLS`
- `DatabaseProvider`
- `ConnectionStrings__BankingDatabase`
- `DataProtection__KeysPath`
- `MSSQL_SA_PASSWORD`

Reference files:

- [.env.example](/Users/agent47/Desktop/All%20Projects/banking-system/.env.example:1)
- [.env.sqlserver.example](/Users/agent47/Desktop/All%20Projects/banking-system/.env.sqlserver.example:1)
- [.env.fullstack.example](/Users/agent47/Desktop/All%20Projects/banking-system/.env.fullstack.example:1)

## Health Endpoints

Anonymous:

- `/api/health`
- `/health/live`
- `/health/ready`

Authenticated:

- `/api/ops/runtime`

## Local Commands

Development:

```bash
dotnet run --project src/BankingSystem.Api/BankingSystem.Api.csproj
```

SQL Server mode:

```bash
set -a
source .env.sqlserver.example
set +a
dotnet run --no-launch-profile --project src/BankingSystem.Api/BankingSystem.Api.csproj
```

Full-stack containers:

```bash
set -a
source .env.fullstack.example
set +a
docker compose -f docker-compose.fullstack.yml up --build
```

## Verification Commands

Unit/integration-style tests:

```bash
dotnet test tests/BankingSystem.Api.Tests/BankingSystem.Api.Tests.csproj
```

Smoke verification against a running app:

```bash
bash scripts/smoke-test.sh
```

## Observability Basics

The app emits:

- structured request timing in logs
- request IDs via `X-Request-Id`
- readiness and liveness endpoints

Container checks:

```bash
docker logs -f banking-system-app
docker stats
```

Process-level diagnostics:

```bash
dotnet-counters monitor --process-id <PID> System.Runtime Microsoft.AspNetCore.Hosting
```

## Security Defaults

Implemented in app runtime:

- HSTS in production
- secure cookie policy outside development
- anti-forgery validation by default
- login rate limiting
- CSP, referrer policy, nosniff, frame denial
- forwarded-header handling for reverse-proxy deployment

## GitHub Automation

Included workflows:

- CI build/test/container smoke
- security workflow with dependency review and CodeQL
- Dependabot for NuGet, Docker, and GitHub Actions

## Operator Notes

If the full-stack container path is restarted from scratch:

- SQL Server data is persisted in the `sqlserver-data` volume
- ASP.NET Core data-protection keys are persisted in the `app-data-protection` volume

If keys are destroyed, existing auth cookies become invalid. That is expected.
