# CPQ Backend

Backend for a **CPQ (Configure–Price–Quote)** system: product configuration, pricing, commercial
offers, document generation, and web price monitoring.

Built with **.NET 11 / C# 15**, ASP.NET Core, EF Core, PostgreSQL, MongoDB, RabbitMQ, and Minio.

## Highlights

- **Modular monolith** — each business module (`Auth`, `Company`, `OrganizationAccess`,
  `ProductConfigurator`, `Documents`, `WebPrices`, `Support`) follows a
  Contract / Application / Domain / Infrastructure / Api layering, composed at runtime
  by three deployable hosts
- **CQRS** with an in-process dispatcher ([CoreLabs.Cqrs](https://github.com/Sybescane/CoreLabs-CQRS)):
  commands, queries, pipeline behaviors, startup handler validation, logging / metrics / tracing behaviors
- **C# 15 union types** for operation results — every command/query declares its full outcome set
  (`union GetMemberResult(MemberDto, MemberNotFoundError, Error)`), callers handle all cases
  with compiler-enforced exhaustive pattern matching
- **.NET 11 Runtime Async** enabled solution-wide (`Directory.Build.props`)
- **Observability**: OpenTelemetry metrics & traces, Prometheus endpoint, prebuilt Grafana
  dashboards, VictoriaMetrics
- **Messaging**: RabbitMQ consumers with an EF Core-based **outbox**
- **Testing**: xUnit unit tests per layer, Testcontainers-based integration tests (PostgreSQL)

## Solution layout

```
Core.CPQ.API.Host            # main API host (Swagger, OpenTelemetry)
Core.CPQ.Company.API.Host    # company/admin API host
Core.CPQ.Worker.Host         # background workers, RabbitMQ consumers, Quartz jobs

Core.CPQ.<Module>.Contract   # commands, queries, DTOs, result unions, error types
Core.CPQ.<Module>.Application# handlers, services
Core.CPQ.<Module>.Domain     # entities, domain logic
Core.CPQ.<Module>.Infrastructure# EF Core (per-module database), external integrations
Core.CPQ.<Module>.Api        # controllers / endpoints

Core.CPQ.Framework*          # shared kernel: results, bus, EF Core helpers, features, API plumbing
```

## Getting started

Prerequisites: .NET 11 SDK, Docker.

```bash
# infrastructure: PostgreSQL, MongoDB, RabbitMQ, Minio, VictoriaMetrics, Grafana
docker compose -f docker-compose.infra.yml up -d

# API
dotnet run --project Core.CPQ.API.Host

# background worker
dotnet run --project Core.CPQ.Worker.Host
```

Grafana dashboards are provisioned automatically from `infra/grafana/dashboards`
(default `admin` / `admin`).

## Testing

```bash
# unit tests
dotnet test --filter "FullyQualifiedName!~IntegrationTests"

# integration tests (require Docker)
dotnet test --filter "FullyQualifiedName~IntegrationTests"
```

## License

[MIT](LICENSE)
