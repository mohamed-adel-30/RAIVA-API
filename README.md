# RAIVA API

Cash-on-delivery (COD) store API for a single brand with a single shop.

> **SDK note:** This skeleton currently targets `net9.0` (configured in `Directory.Build.props`) to match the locally installed .NET 9.0.100 SDK.

## Prerequisites

- .NET 9 SDK (`9.0.x`)
- Docker Desktop (for the local SQL Server 2022 container), **or** SQL Server Express LocalDB on Windows

## Quick Start

1. Copy `.env.example` to `.env` and replace the password placeholders with strong local passwords (do not commit `.env`):

   ```powershell
   Copy-Item .env.example .env
   ```

2. Start the local SQL Server 2022 container (binds only to `127.0.0.1:1433` and initializes the `raiva` database and `raiva_app` login):

   ```powershell
   docker compose up -d --wait
   ```

3. Configure `ConnectionStrings:Default` locally using .NET user-secrets (never commit database credentials):

   ```powershell
   dotnet user-secrets --project src/Raiva.Api init
   dotnet user-secrets --project src/Raiva.Api set "ConnectionStrings:Default" "Server=127.0.0.1,1433;Database=raiva;User Id=raiva_app;Password=<your-local-app-password>;TrustServerCertificate=True;"
   ```

   Alternatively, set the `ConnectionStrings__Default` environment variable.

4. Run the API:

   ```powershell
   dotnet run --project src/Raiva.Api
   ```

   In development, the API listens on `http://localhost:5080`. Verify with:

   ```powershell
   Invoke-RestMethod http://localhost:5080/health
   ```

   Expected response:

   ```json
   {"status":"ok","service":"raiva-api"}
   ```

## SQL Server 2022 Connection Settings (Docker)

| Setting | Value |
| --- | --- |
| Host / Port | `127.0.0.1,1433` (localhost only) |
| Database | `raiva` |
| App Login / User | `raiva_app` |
| Edition | `Developer` (**local development only — never use in production**) |
| TLS in local dev | `TrustServerCertificate=True` |
| Volume | `mssql_data` mounted at `/var/opt/mssql` |

## Using Windows LocalDB (When Docker Is Unavailable)

If Docker is not available on Windows, you can use SQL Server Express LocalDB:

1. Ensure LocalDB is running:

   ```powershell
   sqllocaldb start MSSQLLocalDB
   ```

2. Point `ConnectionStrings:Default` at LocalDB via user-secrets or `ConnectionStrings__Default`:

   ```powershell
   dotnet user-secrets --project src/Raiva.Api set "ConnectionStrings:Default" "Server=(localdb)\MSSQLLocalDB;Database=raiva;Trusted_Connection=True;TrustServerCertificate=True;"
   ```

## Layer Map

Dependencies point inward only:

```text
Raiva.Api  ──▶  Raiva.Infrastructure  ──▶  Raiva.Application  ──▶  Raiva.Domain
```

| Project | Responsibility | References |
| --- | --- | --- |
| `src/Raiva.Domain` | Core domain rules, entities, value objects, `OrderStateMachine` | None (zero packages or project references) |
| `src/Raiva.Application` | Use cases, interfaces, DTOs, orchestration | `Raiva.Domain` |
| `src/Raiva.Infrastructure` | EF Core SQL Server persistence, Bosta/WhatsApp integrations, `DependencyInjection.AddInfrastructure` | `Raiva.Application` |
| `src/Raiva.Api` | Minimal APIs, auth, CORS (`storefront`), health check, composition root | `Raiva.Infrastructure` |

## Documentation

- [docs/decisions.md](docs/decisions.md) — non-negotiable architectural and domain rules
- [docs/api-contract.md](docs/api-contract.md) — planned endpoint index and RFC 7807 error codes
