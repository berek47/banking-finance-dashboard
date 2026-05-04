# Banking System

This repository is now a .NET-only banking and finance portal built with `ASP.NET Core MVC`, `Web API`, and `SQL Server`.

## Stack

- `.NET 8`
- `C#`
- `ASP.NET Core MVC + Web API`
- `Entity Framework Core`
- `SQL Server`

## Repo Layout

```text
src/
  BankingSystem.Api/
tests/
  BankingSystem.Api.Tests/
docker-compose.sqlserver.yml
BankingSystem.sln
```

## Features

- dashboard overview
- bank account portfolio
- transaction history
- internal transfer workflow
- reporting and cash-flow analysis
- cookie-based demo authentication
- SQL Server migrations and seed data

## Demo Accounts

- `admin@atlasbank.local` / `Password123!`
- `analyst@atlasbank.local` / `Password123!`

## Run In Development

The development profile uses the in-memory provider.

```bash
dotnet restore BankingSystem.sln
dotnet run --project src/BankingSystem.Api/BankingSystem.Api.csproj
```

The app listens on:

```text
http://127.0.0.1:5015
```

## Run With SQL Server

Start SQL Server locally:

```bash
docker compose -f docker-compose.sqlserver.yml up -d
```

Load the SQL Server environment variables and run without the development launch profile:

```bash
set -a
source .env.sqlserver.example
set +a
dotnet run --no-launch-profile --project src/BankingSystem.Api/BankingSystem.Api.csproj
```

## Run Full Stack In Containers

Build and run the MVC app and SQL Server together:

```bash
set -a
source .env.fullstack.example
set +a
docker compose -f docker-compose.fullstack.yml up --build
```

The containerized app also serves on:

```text
http://127.0.0.1:5015
```

To stop it:

```bash
docker compose -f docker-compose.fullstack.yml down
```

## Deploy Free On Render

The repo includes a root-level [render.yaml](/Users/agent47/Desktop/All%20Projects/banking-system/render.yaml:1) so you can deploy directly from the GitHub repository root without pointing Render at a subfolder.

Important:

- the free Render deployment uses `DatabaseProvider=InMemory`
- demo data is seeded on startup
- data is not persistent across restarts or instance replacement

This is the best free demo-hosting path for the current stack.

Steps:

1. Push this repo to GitHub.
2. In Render, choose `New +` -> `Blueprint`.
3. Connect your repository: `berek47/banking-finance-dashboard`
4. Render will detect `render.yaml` at the repo root.
5. Deploy the web service.

For a persistent production database, use the SQL Server container path or move to a managed SQL platform such as Azure SQL.

## Run Tests

```bash
dotnet test tests/BankingSystem.Api.Tests/BankingSystem.Api.Tests.csproj
```

Note: some sandboxed environments may block the local test host socket even when the code is valid. On a normal local machine the test suite should pass.

## Configuration

Base app configuration lives in:

- [src/BankingSystem.Api/appsettings.json](/Users/agent47/Desktop/All%20Projects/banking-system/src/BankingSystem.Api/appsettings.json:1)
- [src/BankingSystem.Api/appsettings.Development.json](/Users/agent47/Desktop/All%20Projects/banking-system/src/BankingSystem.Api/appsettings.Development.json:1)

Environment examples:

- [.env.example](/Users/agent47/Desktop/All%20Projects/banking-system/.env.example:1)
- [.env.sqlserver.example](/Users/agent47/Desktop/All%20Projects/banking-system/.env.sqlserver.example:1)
- [.env.fullstack.example](/Users/agent47/Desktop/All%20Projects/banking-system/.env.fullstack.example:1)

Production-sensitive values should be provided through environment variables instead of committed config. The app and container stack support:

- `DatabaseProvider`
- `ConnectionStrings__BankingDatabase`
- `MSSQL_SA_PASSWORD`
- `DataProtection__KeysPath`

## Operational Endpoints

Anonymous health endpoints:

- `/api/health`
- `/health/live`
- `/health/ready`

Authenticated runtime metadata:

- `/api/ops/runtime`

## CI

GitHub Actions CI is included at:

- [.github/workflows/ci.yml](/Users/agent47/Desktop/All%20Projects/banking-system/.github/workflows/ci.yml:1)

It runs:

- `dotnet restore`
- `dotnet build`
- `dotnet test`
- production Docker image build

## Performance And Operations

For local runtime profiling, use tools such as:

```bash
dotnet-counters monitor --process-id <PID> System.Runtime Microsoft.AspNetCore.Hosting
```

For container observation:

```bash
docker logs -f banking-system-app
docker stats
```

## Database

EF Core migrations are stored in:

- [src/BankingSystem.Api/Data/Migrations](/Users/agent47/Desktop/All%20Projects/banking-system/src/BankingSystem.Api/Data/Migrations)

The application automatically:

- applies migrations for relational providers
- creates the in-memory store for development
- seeds demo users, accounts, transactions, and transfers

## Deployment Assets

Production-oriented packaging files now included:

- [src/BankingSystem.Api/Dockerfile](/Users/agent47/Desktop/All%20Projects/banking-system/src/BankingSystem.Api/Dockerfile:1)
- [docker-compose.fullstack.yml](/Users/agent47/Desktop/All%20Projects/banking-system/docker-compose.fullstack.yml:1)
- [.dockerignore](/Users/agent47/Desktop/All%20Projects/banking-system/.dockerignore:1)
