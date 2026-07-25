# Mike.Ecommerce

An advanced, production-style **e-commerce microservices platform** built on **.NET 8**, showcasing patterns used in real distributed systems: CQRS, saga orchestration, the transactional outbox/inbox pattern, event-driven messaging, resilience, and full observability.

This is a learning/portfolio build — the goal is breadth and depth of real-world microservice patterns, not a minimal CRUD demo.

## Architecture overview

```mermaid
flowchart TB
    subgraph Clients
        Shopper[Shopping.Web<br/>Razor Pages]
        Admin[Admin.Web<br/>Razor Pages]
    end

    Gateway[YarpApiGateway]

    subgraph Services["Core Services"]
        Identity[Identity.API<br/>JWT + Permissions]
        Catalog[Catalog.API<br/>Marten/PostgreSQL]
        Basket[Basket.API<br/>Marten + Redis cache]
        Discount[Discount.Grpc<br/>SQLite]
        Ordering[Ordering.API<br/>Clean Architecture + SQL Server]
        Payment[Payment.API<br/>Mock gateway + PostgreSQL]
        Inventory[Inventory.API<br/>PostgreSQL]
        Notification[Notification.API<br/>MailKit + RazorLight]
        Search[Search.API<br/>Elasticsearch]
    end

    Bus[(RabbitMQ<br/>MassTransit)]

    Shopper --> Gateway
    Admin --> Gateway
    Gateway --> Identity
    Gateway --> Catalog
    Gateway --> Basket
    Gateway --> Ordering
    Gateway --> Payment
    Gateway --> Inventory
    Gateway --> Search
    Basket -. gRPC .-> Discount

    Ordering <--> Bus
    Payment <--> Bus
    Inventory <--> Bus
    Notification <--> Bus
    Catalog --> Bus
    Basket --> Bus
    Search --> Bus
```

### Order fulfillment saga

`Ordering.Application`'s `OrderFulfillmentStateMachine` (MassTransit, persisted via `MassTransit.EntityFrameworkCore`) orchestrates the checkout flow end-to-end, including compensation on failure:

```mermaid
stateDiagram-v2
    [*] --> AwaitingPayment: OrderCreated
    AwaitingPayment --> AwaitingInventoryReservation: PaymentApproved
    AwaitingPayment --> Cancelled: PaymentDeclined
    AwaitingInventoryReservation --> Completed: InventoryReserved
    AwaitingInventoryReservation --> Cancelled: InventoryReservationFailed\n(triggers RefundPaymentCommand)
    Cancelled --> [*]
    Completed --> [*]
```

## Services

| Service | Responsibility | Storage | Notes |
|---|---|---|---|
| **Identity.API** | Auth, JWT + refresh tokens, permission-claim policies | PostgreSQL | Vertical-slice CQRS |
| **Catalog.API** | Product catalog | PostgreSQL (Marten) | Document store, no outbox (eventual consistency accepted) |
| **Basket.API** | Shopping cart | PostgreSQL (Marten) + Redis cache | Calls Discount over gRPC, `AddStandardResilienceHandler()` |
| **Discount.Grpc** | Promo/discount lookups | SQLite | 4-RPC gRPC service |
| **Ordering.API** | Order lifecycle + saga orchestration | SQL Server | Clean Architecture, strongly-typed IDs, EF outbox/inbox |
| **Payment.API** | Mock payment processing | PostgreSQL | EF outbox/inbox |
| **Inventory.API** | Stock reservation | PostgreSQL | All-or-nothing reservation, EF outbox/inbox |
| **Notification.API** | Transactional emails | — | MailKit SMTP + RazorLight HTML templates |
| **Search.API** | Product search | Elasticsearch | Indexed from Catalog events |
| **YarpApiGateway** | Single entry point / reverse proxy | — | Routes all client traffic to the above services |
| **Shopping.Web** | Customer storefront | — | Razor Pages + jQuery |
| **Admin.Web** | Back-office administration | — | Razor Pages + jQuery |

## Key patterns

- **CQRS + vertical slices** via MediatR across most services.
- **Saga orchestration** for order fulfillment, with explicit compensation (refund) on downstream failure.
- **Transactional outbox/inbox** (EF Core, `MassTransit.EntityFrameworkCore`) on Ordering, Payment, and Inventory — the services where consistency matters most. Catalog and Basket (Marten-backed) publish directly, accepting eventual consistency.
- **Event-driven integration** via RabbitMQ + MassTransit; typed integration events/commands live in `BuildingBlocks.Messaging`.
- **Resilience** via Polly's `AddStandardResilienceHandler()` on inter-service HTTP/gRPC calls.
- **Observability**: Serilog → Seq (structured logs), OpenTelemetry traces → Jaeger, Prometheus metrics → Grafana.
- **Shared building blocks** (`src/BuildingBlocks/*`) for CQRS primitives, messaging, observability wiring, and JWT/permission-based authorization — kept out of individual services to avoid duplication.

## Project structure

```
src/
├── ApiGateways/
│   └── YarpApiGateway/          # Reverse proxy / single client entry point
├── BuildingBlocks/
│   ├── BuildingBlocks/          # CQRS markers, MediatR behaviors, exceptions, pagination
│   ├── BuildingBlocks.Auth/     # Shared JWT + dynamic permission-claim policies
│   ├── BuildingBlocks.Messaging/# MassTransit/RabbitMQ + EF outbox wiring, event contracts
│   └── BuildingBlocks.Observability/ # Serilog/Seq + OpenTelemetry
├── Services/
│   ├── Identity/                # Identity.API, Identity.Infrastructure
│   ├── Catalog/                 # Catalog.API
│   ├── Basket/                  # Basket.API
│   ├── Discount/                # Discount.Grpc
│   ├── Ordering/                # Ordering.API/.Application/.Domain/.Infrastructure (+ saga)
│   ├── Payment/                 # Payment.API
│   ├── Inventory/                # Inventory.API
│   ├── Notification/            # Notification.API
│   └── Search/                  # Search.API
└── WebApps/
    ├── Shopping.Web/            # Customer storefront (Razor Pages + jQuery)
    └── Admin.Web/               # Back-office admin (Razor Pages + jQuery)
```

## Tech stack

- **.NET 8** (LTS), C#, Central Package Management (`Directory.Packages.props`)
- **MediatR** — CQRS/mediator pattern
- **MassTransit 8.x + RabbitMQ** — messaging, sagas, outbox/inbox
- **Marten** — document store over PostgreSQL (Catalog, Basket)
- **Entity Framework Core** — relational persistence (Identity, Ordering, Payment, Inventory, Discount)
- **PostgreSQL, SQL Server, SQLite, Redis, Elasticsearch**
- **YARP** — API gateway / reverse proxy
- **Serilog + Seq**, **OpenTelemetry + Jaeger**, **Prometheus + Grafana** — observability
- **Polly** (via `Microsoft.Extensions.Http.Resilience`) — resilience/retry policies
- **MailKit + RazorLight** — transactional HTML email
- **Docker Compose** — local orchestration of all services and infrastructure

## Running locally

Requires Docker Desktop.

```bash
docker compose up -d --build
```

This brings up all infrastructure (PostgreSQL, SQL Server, Redis, RabbitMQ, Elasticsearch, Seq, Jaeger, Prometheus, Grafana, Mailpit) and application services.

| Endpoint | URL |
|---|---|
| API Gateway | http://localhost:6004 |
| Shopping.Web | http://localhost:6005 |
| Admin.Web | http://localhost:6011 |
| RabbitMQ management | http://localhost:15672 |
| Seq (logs) | http://localhost:5341 |
| Jaeger (traces) | http://localhost:16686 |
| Prometheus | http://localhost:9090 |
| Grafana | http://localhost:3000 |
| Mailpit (dev email inbox) | http://localhost:8025 |

Individual service ports (for direct/local access) are defined in `docker-compose.yml`.

## Status

Actively under development. Core services, the order fulfillment saga, observability stack, and both web front ends are implemented and run end-to-end via Docker Compose. Automated test coverage (xUnit + Testcontainers + NetArchTest) is planned but not yet started.
