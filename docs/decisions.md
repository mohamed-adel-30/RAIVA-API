# RAIVA API — Architectural & Domain Decisions

These rules apply to the entire project. Any later change that conflicts with them requires an explicit decision update here before implementation.

## Database & Concurrency

- **SQL Server is the database.** Use the SQL Server EF Core provider only (`Microsoft.EntityFrameworkCore.SqlServer`). Do not add alternate database providers.
- **Optimistic concurrency on orders** uses SQL Server `rowversion`. Never assign or mutate the `rowversion` value in application code; let SQL Server generate and update it and map concurrency conflicts to `409 concurrency_conflict`.
- **Local provisioning and secrets:** The `raiva` database and `raiva_app` login exist in the local SQL Server 2022 container (created by `docker-compose.yml`). `ConnectionStrings:Default` is supplied locally via the `ConnectionStrings__Default` environment variable or .NET user-secrets and is never committed to source control. SQL Server `Developer` edition is for local development only and must never be used in production.

## Architecture & Layering

- **Four layers with dependencies pointing inward only:**
  - `Raiva.Api` references `Raiva.Infrastructure`
  - `Raiva.Infrastructure` references `Raiva.Application`
  - `Raiva.Application` references `Raiva.Domain`
  - `Raiva.Domain` references **nothing** — no project references and no NuGet packages.
- **Minimal APIs only** in `Raiva.Api` (no MVC controllers).
- **Single infrastructure registration point:** `Raiva.Infrastructure.DependencyInjection.AddInfrastructure(this IServiceCollection services, IConfiguration configuration)` is called from `Program.cs`.

## Target Runtime Note

- The solution currently targets `net9.0` via `Directory.Build.props` because the local environment has the .NET 9.0.100 SDK installed (no .NET 10 SDK).

## Money & Order Data

- **Money is `decimal` in EGP.** Never use `double` or `float` for prices, shipping fees, totals, or report aggregates.
- **Order item snapshots:** When an order is placed, each order item snapshots the product `name`, `size`, `colour`, and `unit price`. Placed order items never read from the product catalog again.
- **Order numbers** follow the format `RV-2026-000123` (`RV-{YYYY}-{6-digit zero-padded sequence}`).

## Order Lifecycle & Stock

- **Single status transition authority:** `Raiva.Domain.Orders.OrderStateMachine` is the only code permitted to change an order's status. Invalid transitions return `409 invalid_transition`.
- **Two stock counters per variant:** Every variant tracks `on hand` and `reserved` quantities.

## Customers, Checkout & Shipping

- **Customer key is the phone number.** Version one has no customer accounts.
- **Checkout is guest-only and cash on delivery (COD) only.**
- **Shipping zones** start inactive with a zero fee. No order can be placed into a zone until it is active with a real tariff (`422 zone_unavailable`).

## External Integrations

- **Bosta** (shipping) and **WhatsApp** (notifications) sit behind interfaces with stub implementations so the entire flow runs locally without external credentials.
- **Resilient notifications:** A failed WhatsApp send never fails an order.

## Out of Scope for Version One

- Card payments
- Coupons
- Customer accounts
- Automated returns
