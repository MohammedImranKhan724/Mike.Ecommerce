# Mike.Ecommerce

![.NET](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white)
![RabbitMQ](https://img.shields.io/badge/RabbitMQ-MassTransit-FF6600?logo=rabbitmq&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927?logo=microsoftsqlserver&logoColor=white)
![Redis](https://img.shields.io/badge/Redis-7-DC382D?logo=redis&logoColor=white)
![Elasticsearch](https://img.shields.io/badge/Elasticsearch-8.15-005571?logo=elasticsearch&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker&logoColor=white)

A production-style **e-commerce microservices platform** on .NET 8 — nine independently deployable services behind a single API gateway, exercising the patterns real distributed systems need: CQRS, saga orchestration, the transactional outbox/inbox pattern, event-driven messaging, gRPC, and full observability. Built as a learning/portfolio project — the goal is breadth and depth of real-world microservice patterns, not a minimal CRUD demo.

> A shopper browses the catalog and searches products → adds items to a basket (discount-checked over gRPC) → checks out → an order-fulfillment saga orchestrates payment, then inventory reservation, compensating with a refund if reservation fails → a notification email goes out on completion.

## Table of contents

- [Features](#features)
- [Tech stack](#tech-stack)
- [Architecture](#architecture)
- [Project structure](#project-structure)
- [Services & data ownership](#services--data-ownership)
- [Order fulfillment saga](#order-fulfillment-saga)
- [Authentication: JWT + refresh tokens + permission claims](#authentication-jwt--refresh-tokens--permission-claims)
- [Messaging: outbox/inbox + event-driven integration](#messaging-outboxinbox--event-driven-integration)
- [Observability](#observability)
- [API surface](#api-surface)
- [Getting started](#getting-started)
- [Configuration](#configuration)
- [Engineering notes](#engineering-notes)
- [Status](#status)

---

## Features

- **Nine independently deployable services** — Identity, Catalog, Basket, Discount, Ordering, Payment, Inventory, Notification, Search — each with its own datastore, fronted by a single YARP gateway.
- **CQRS + vertical slices** via MediatR, with Carter minimal-API modules per feature folder (one folder per command/query, not per controller).
- **Saga orchestration** for order fulfillment (MassTransit state machine) with explicit compensation — a failed inventory reservation triggers a payment refund before the order is cancelled.
- **Transactional outbox/inbox** on the services where a lost or duplicated event has real cost (Ordering, Payment, Inventory); Marten-backed document stores (Catalog, Basket) publish directly and accept eventual consistency.
- **Polyglot persistence** — PostgreSQL (relational + Marten document store), SQL Server, SQLite, Redis, and Elasticsearch, each picked per service's access pattern.
- **JWT + refresh tokens** with a dynamic, claims-based permission system (`[RequireAuthorization(Permissions.OrdersWrite)]`) — no policy has to be pre-registered per permission string.
- **gRPC** for the hot internal path (Basket → Discount coupon lookups) with Polly resilience; REST everywhere else.
- **Full observability stack** — structured logs (Serilog → Seq), distributed tracing (OpenTelemetry → Jaeger), and metrics (Prometheus → Grafana) wired identically into every service via one shared extension.
- **Dockerized end-to-end** — one `docker compose up` brings up all 9 services plus 9 infrastructure containers (Postgres, SQL Server, Redis, RabbitMQ, Elasticsearch, Mailpit, Seq, Jaeger, Prometheus, Grafana).

---

## Tech stack

| Layer | Technology |
|---|---|
| API style | ASP.NET Core 8 minimal APIs via [Carter](https://github.com/CarterCommunity/Carter), MediatR (CQRS), FluentValidation |
| Gateway | [YARP](https://microsoft.github.io/reverse-proxy/) reverse proxy — routing, per-route rate limiting, per-route auth policy |
| Messaging | RabbitMQ + MassTransit 8.x — pub/sub events, saga state machines, EF Core transactional outbox/inbox |
| Persistence | PostgreSQL (EF Core + [Marten](https://martendb.io/) document store), SQL Server (EF Core), SQLite, Redis (basket cache), Elasticsearch (search index) |
| Internal RPC | gRPC (`Grpc.AspNetCore`) — Basket → Discount |
| Auth | ASP.NET Core Identity + JWT bearer, refresh-token rotation, dynamic permission-claim policies |
| Email | MailKit + RazorLight (Razor-rendered HTML templates), routed to Mailpit in local dev |
| Resilience | `Microsoft.Extensions.Http.Resilience` (Polly) on inter-service HTTP/gRPC clients |
| Observability | Serilog → Seq (logs), OpenTelemetry → Jaeger (traces), Prometheus → Grafana (metrics) |
| Web clients | ASP.NET Core 8 Razor Pages (Shopping.Web, Admin.Web) + jQuery, cookie auth via the gateway |
| Containerization | Docker Compose — 9 app services + 9 infrastructure containers |

---

## Architecture

```mermaid
flowchart TB
    subgraph Clients
        Shopper["Shopping.Web<br/>Razor Pages"]
        Admin["Admin.Web<br/>Razor Pages"]
    end

    Gateway["YarpApiGateway<br/>Routing · Rate limiting · Auth policy"]

    subgraph Services["Core services"]
        Identity["Identity.API<br/>JWT · Permissions · PostgreSQL"]
        Catalog["Catalog.API<br/>Marten · PostgreSQL"]
        Basket["Basket.API<br/>Marten + Redis cache"]
        Discount["Discount.Grpc<br/>SQLite"]
        Ordering["Ordering.API<br/>Clean Architecture · SQL Server"]
        Payment["Payment.API<br/>Mock gateway · PostgreSQL"]
        Inventory["Inventory.API<br/>PostgreSQL"]
        Notification["Notification.API<br/>MailKit + RazorLight"]
        Search["Search.API<br/>Elasticsearch"]
    end

    Bus[("RabbitMQ<br/>MassTransit")]

    Shopper --> Gateway
    Admin --> Gateway
    Gateway --> Identity
    Gateway --> Catalog
    Gateway --> Basket
    Gateway --> Ordering
    Gateway --> Payment
    Gateway --> Inventory
    Gateway --> Search
    Basket -. "gRPC" .-> Discount

    Ordering <--> Bus
    Payment <--> Bus
    Inventory <--> Bus
    Notification <--> Bus
    Catalog --> Bus
    Basket --> Bus
    Search --> Bus
```

**Why this shape:** every service owns its own database — there is no shared schema, so services only ever integrate through the gateway (synchronous, client-facing) or the bus (asynchronous, service-to-service). `Shopping.Web`/`Admin.Web` never call a service directly; they're pure HTTP clients of `YarpApiGateway`, which centralizes auth-policy enforcement and rate limiting so individual services don't re-implement it. Basket's one synchronous cross-service call (discount lookup) goes over gRPC instead of the bus because it's on the checkout request path and needs a response, not eventual consistency.

---

## Project structure

```
src/
├── ApiGateways/
│   └── YarpApiGateway/               # Reverse proxy — single client entry point
├── BuildingBlocks/
│   ├── BuildingBlocks/               # CQRS markers, MediatR behaviors, exceptions, pagination
│   ├── BuildingBlocks.Auth/          # Shared JWT validation + dynamic permission-claim policies
│   ├── BuildingBlocks.Messaging/     # MassTransit/RabbitMQ + EF outbox wiring, event/command contracts
│   └── BuildingBlocks.Observability/ # Serilog/Seq + OpenTelemetry/Prometheus wiring
├── Services/
│   ├── Identity/                     # Identity.API, Identity.Infrastructure
│   ├── Catalog/                      # Catalog.API (Marten)
│   ├── Basket/                       # Basket.API (Marten + Redis + gRPC client)
│   ├── Discount/                     # Discount.Grpc (SQLite)
│   ├── Ordering/                     # Ordering.API/.Application/.Domain/.Infrastructure (+ saga)
│   ├── Payment/                      # Payment.API
│   ├── Inventory/                    # Inventory.API
│   ├── Notification/                 # Notification.API
│   └── Search/                       # Search.API (Elasticsearch)
└── WebApps/
    ├── Shopping.Web/                 # Customer storefront (Razor Pages + jQuery)
    └── Admin.Web/                    # Back-office admin (Razor Pages + jQuery)
```

| Project | Responsibility |
|---|---|
| `BuildingBlocks` | `ICommand`/`IQuery` CQRS markers, `ValidationBehavior`/`LoggingBehavior` MediatR pipeline behaviors, `PaginatedResult<T>`, exception types + `CustomExceptionHandler` (RFC 7807 responses) |
| `BuildingBlocks.Auth` | `AddSharedJwtAuthentication()` — JWT bearer validation, dynamic `PermissionPolicyProvider`/`PermissionAuthorizationHandler` so `RequireAuthorization(Permissions.X)` works without pre-registering a policy per permission |
| `BuildingBlocks.Messaging` | Typed integration events/commands, `AddMessageBroker`/`AddOutboxedMessageBroker` MassTransit + RabbitMQ wiring |
| `BuildingBlocks.Observability` | `AddObservability(serviceName)` — one call wires Serilog+Seq and OpenTelemetry traces/metrics identically in every service |
| `YarpApiGateway` | Single client entry point — path-based routing, per-route rate-limiter policy, per-route auth policy, DI composition root for the front door |

---

## Services & data ownership

| Service | Responsibility | Storage | Notes |
|---|---|---|---|
| **Identity.API** | Auth, JWT + refresh tokens, permission-claim policies | PostgreSQL | Vertical-slice CQRS |
| **Catalog.API** | Product catalog, categories, reviews | PostgreSQL (Marten) | Document store, publishes directly (no outbox — eventual consistency accepted) |
| **Basket.API** | Shopping cart + wishlist | PostgreSQL (Marten) + Redis cache | Calls Discount over gRPC with `AddStandardResilienceHandler()` |
| **Discount.Grpc** | Per-product coupons + order-level promo codes | SQLite | 4-RPC coupon surface + a `ValidatePromoCode` RPC used by Basket at checkout |
| **Ordering.API** | Order lifecycle + saga orchestration | SQL Server | Clean Architecture, strongly-typed IDs (`OrderId`, `CustomerId`, ...), EF outbox/inbox |
| **Payment.API** | Mock payment processing | PostgreSQL | EF outbox/inbox, consumes `ProcessPaymentCommand`/`RefundPaymentCommand` |
| **Inventory.API** | Stock levels + reservation | PostgreSQL | All-or-nothing reservation, EF outbox/inbox |
| **Notification.API** | Transactional emails | — | MailKit SMTP + RazorLight HTML templates, consumes order lifecycle events |
| **Search.API** | Product search | Elasticsearch | Indexed from Catalog's `ProductCreated/Updated/DeletedEvent`, idempotent upsert by product ID |

**Ordering's core aggregate**, the richest domain in the solution:

```mermaid
erDiagram
    Customer ||--o{ Order : places
    Order ||--o{ OrderItem : contains
    OrderItem }o--|| Product : references
```

`Order` is an `Aggregate<OrderId>` with private setters and factory/mutation methods only (`Create`, `MarkAsPaid`, `MarkAsShipped`, `MarkAsCompleted`, `Cancel`) — every transition raises a domain event (`OrderCreatedEvent`, `OrderUpdatedEvent`) and illegal transitions throw a `DomainException` rather than silently no-opping. IDs are strongly typed value objects (`OrderId`, `CustomerId`, `ProductId`, `OrderItemId`) instead of raw `Guid`, so a `CustomerId` can't accidentally be passed where an `OrderId` is expected.

---

## Order fulfillment saga

`Ordering.Application`'s `OrderFulfillmentStateMachine` (MassTransit, persisted via `MassTransit.EntityFrameworkCore`) orchestrates checkout end-to-end, including compensation on failure:

```mermaid
stateDiagram-v2
    [*] --> AwaitingPayment: OrderCreated
    AwaitingPayment --> AwaitingInventoryReservation: PaymentApproved
    AwaitingPayment --> Cancelled: PaymentDeclined
    AwaitingInventoryReservation --> Completed: InventoryReserved
    AwaitingInventoryReservation --> Cancelled: InventoryReservationFailed\n(publishes RefundPaymentCommand first)
    Cancelled --> [*]
    Completed --> [*]
```

- Every saga event correlates by `OrderId` (`CorrelateById(context => context.Message.OrderId)`), so out-of-order or redelivered messages land on the right saga instance.
- **Compensation is explicit, not implicit**: if inventory reservation fails *after* payment already succeeded, the saga publishes `RefundPaymentCommand` before transitioning to `Cancelled` — it undoes the one side effect that already happened rather than just failing silently.
- On completion the saga fans out two messages: `ShipOrderCommand` and `SendNotificationCommand` — shipping and email are independent side effects of the same state transition, not chained off each other.

---

## Authentication: JWT + refresh tokens + permission claims

```mermaid
sequenceDiagram
    participant U as User
    participant W as Shopping.Web / Admin.Web
    participant G as YarpApiGateway
    participant I as Identity.API

    U->>W: email + password
    W->>G: POST /identity-service/auth/login
    G->>I: forward (rate-limited: "strict" policy)
    I->>I: verify password (ASP.NET Core Identity)
    I->>I: issue JWT access token (15 min) + opaque refresh token (7 days)
    I-->>G: AuthResponse
    G-->>W: AuthResponse
    W-->>U: signed in (cookie session), tokens stored for gateway calls

    Note over W,G: On access-token expiry
    W->>G: POST /identity-service/auth/refresh
    G->>I: forward
    I->>I: validate hash, rotate refresh token on same installation
    I-->>W: new access + refresh token
```

- Refresh tokens are stored **hashed** (`SHA256`) against an `ApplicationUserInstallation` row, never in plaintext; login opens a new installation (multi-device, independently revocable), refresh rotates the token in place on the same installation.
- `RevokeRefreshTokenAsync` removes a single device's session without touching any other logged-in device.
- Authorization is **claims-based, not role-based**: `PermissionPolicyProvider` builds an `IAuthorizationPolicy` on the fly for any `RequireAuthorization("orders.write")`-style string, and `PermissionAuthorizationHandler` checks it against a `permission` claim baked into the JWT at login — no per-permission policy registration needed.
- Enforcement happens at **two layers**: the gateway rejects unauthenticated calls to routes marked `"AuthorizationPolicy": "authenticated"` in `appsettings.json` before they reach a service, and each service additionally enforces fine-grained permissions per endpoint (`RequireAuthorization(Permissions.OrdersWrite)`).
- Auth failures return RFC 7807 `ProblemDetails`, not bare 401/403s.

---

## Messaging: outbox/inbox + event-driven integration

```csharp
services.AddMassTransit(config =>
{
    config.AddConsumers(assembly);
    config.AddEntityFrameworkOutbox<TDbContext>(o =>
    {
        o.UseSqlServer(); // or o.UsePostgres() — must match the DbContext's provider
        o.UseBusOutbox();
    });
    config.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(new Uri(configuration["MessageBroker:Host"]!), h => { /* ... */ });
        cfg.ConfigureEndpoints(context);
    });
});
```

- **Transactional outbox/inbox** (`AddOutboxedMessageBroker<TDbContext>`) is applied on **Ordering, Payment, and Inventory** — the services where a lost or duplicated event has real business cost — so a handler's `SaveChangesAsync()` and its `IPublishEndpoint.Publish(...)` commit atomically. Catalog and Basket are Marten-backed and publish directly, accepting eventual consistency since a missed catalog-index update is low-stakes and self-heals on the next write.
- **Idempotent consumers where redelivery is possible**: Search's product-index consumers `Upsert` by product ID rather than insert, so a redelivered `ProductCreatedEvent` just re-writes the same document instead of erroring or duplicating.
- Typed event/command contracts (`OrderCreatedEvent`, `ProcessPaymentCommand`, `ReserveInventoryCommand`, ...) live in `BuildingBlocks.Messaging`, shared by every publisher/consumer pair — no stringly-typed message contracts.
- MassTransit is pinned to `8.5.10` (the last Apache-2.0 major before commercial licensing) — see `Directory.Packages.props`.

---

## Observability

One shared `AddObservability(serviceName)` call wires every service identically:

- **Logs**: Serilog, enriched with trace/span IDs (`Enrich.WithSpan()`) and a `Service` property, shipped to console + [Seq](https://datalust.co/seq).
- **Traces**: OpenTelemetry, instrumenting ASP.NET Core + outgoing `HttpClient` calls + a custom `"MassTransit"` activity source, exported via OTLP to [Jaeger](https://www.jaegertracing.io/) — so a single checkout request can be traced across the gateway, Ordering, the saga, Payment, and Inventory.
- **Metrics**: ASP.NET Core, HttpClient, and .NET runtime instrumentation, scraped by [Prometheus](https://prometheus.io/) at `/metrics` and visualized in [Grafana](https://grafana.com/).

---

## API surface

All service routes are exposed through the gateway under a `{service}-service/` prefix. Representative endpoints:

| Gateway prefix | Service | Auth | Rate limit | Key routes |
|---|---|---|---|---|
| `/identity-service` | Identity.API | — | strict | `POST auth/login`, `auth/register`, `auth/refresh`, `auth/revoke`, `GET auth/me` |
| `/catalog-service` | Catalog.API | — | standard | `GET/POST products`, `GET/PUT/DELETE products/{id}`, `GET products/category/{category}`, `categories` CRUD, `products/{productId}/reviews` |
| `/basket-service` | Basket.API | required | standard | `GET/POST/DELETE basket`, `POST basket/checkout`, `GET wishlist`, `POST wishlist/items`, `DELETE wishlist/items/{productId}` |
| `/ordering-service` | Ordering.API | required | standard | `POST orders`, `GET orders`, `GET orders/customer/{customerId}`, `GET orders/search/{orderName}`, `PUT orders/{id}`, `PUT orders/{id}/status`, `DELETE orders/{id}` |
| `/payment-service` | Payment.API | required | strict | `POST payments/process`, `POST payments/order/{orderId}/refund`, `GET payments`, `GET payments/{id}`, `GET payments/order/{orderId}` |
| `/inventory-service` | Inventory.API | — | standard | `GET inventory`, `GET inventory/{productId}`, `POST inventory/{productId}/adjust` |
| `/search-service` | Search.API | — | standard | `GET search/products?q=&category=&brand=&minPrice=&maxPrice=` |
| `/discount-service` | Discount.Grpc | required | standard | gRPC `GetDiscount`/`CreateDiscount`/`UpdateDiscount`/`DeleteDiscount`/`ValidatePromoCode` |

Auth column reflects the gateway route's `AuthorizationPolicy`; several endpoints additionally require a specific permission claim (see [Authentication](#authentication-jwt--refresh-tokens--permission-claims)). Interactive Swagger docs are served by each service in development.

---

## Getting started

### Prerequisites

- [Docker](https://www.docker.com/) + Docker Compose — no local .NET/database install needed.

### Run with Docker

```bash
git clone https://github.com/MohammedImranKhan724/Mike.Ecommerce.git
cd Mike.Ecommerce
docker compose up -d --build
```

This brings up all infrastructure (PostgreSQL, SQL Server, Redis, RabbitMQ, Elasticsearch, Seq, Jaeger, Prometheus, Grafana, Mailpit) and all 9 application services.

| Service | URL |
|---|---|
| API Gateway | http://localhost:6004 |
| Shopping.Web | http://localhost:6005 |
| Admin.Web | http://localhost:6011 |
| RabbitMQ management | http://localhost:15672 |
| Seq (logs) | http://localhost:5341 |
| Jaeger (traces) | http://localhost:16686 |
| Prometheus | http://localhost:9090 |
| Grafana | http://localhost:3000 |
| Mailpit (view emails) | http://localhost:8025 |

Individual service ports (for direct/local access, bypassing the gateway) are defined in `docker-compose.yml`. Each service applies its own EF Core migrations and seeds demo data automatically on startup — no manual DB setup required. Identity seeds an admin account (`admin@mike-ecommerce.local` / `ChangeMe!123`); Ordering and Catalog seed matching demo product/customer rows so a fresh environment can place an order immediately.

### Running a single service outside Docker

Point the service's connection string / `MessageBroker` settings at local infrastructure (or a subset started via `docker compose up postgres rabbitmq -d`), then:

```bash
dotnet run --project src/Services/Ordering/Ordering.API
```

---

## Configuration

Secrets are **not** committed — `appsettings.json` ships with placeholder values (`REPLACE_WITH_...`) and real values are supplied via [.NET user-secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) locally or environment variables in Docker/production.

| Setting | Purpose | Local dev source |
|---|---|---|
| `Jwt:Key` | Symmetric key signing/validating access tokens — must be identical across Identity.API and every resource service | `dotnet user-secrets set "Jwt:Key" "<value>"` in each service, or shared via env var in Compose |
| `Jwt:Issuer` / `Jwt:Audience` | Token issuer/audience validation | `appsettings.json` (non-secret, already consistent across services) |
| `ConnectionStrings:Database` | Per-service PostgreSQL/SQL Server/SQLite connection string | `ConnectionStrings__Database` env var (see `docker-compose.yml`) |
| `ConnectionStrings:Redis` | Basket's Redis cache endpoint | `ConnectionStrings__Redis` env var |
| `MessageBroker:Host/UserName/Password` | RabbitMQ connection | `MessageBroker__*` env vars |
| `Elasticsearch:Url` | Search's Elasticsearch endpoint | `Elasticsearch__Url` env var |
| `Email:Smtp:*` / `Email:EnableMailing` | Notification's SMTP target | Points at Mailpit in Compose; `EnableMailing=false` outside Docker logs instead of sending |
| `Serilog:Seq:Url` / `Otel:OtlpEndpoint` | Observability sinks | Default to `localhost`; overridden to the Compose service names in `docker-compose.yml` |

In Docker Compose, everything above is already wired via environment variables — no extra setup needed for the containerized flow.

---

## Engineering notes

- **RFC 7807 everywhere**: `CustomExceptionHandler` maps every domain/validation exception to a typed `ProblemDetails` response (with a `traceId` and, for validation failures, a `validationErrors` array) at the API host level — handlers throw, they don't build error responses.
- **Audit + domain-event interceptors**: EF Core `SaveChanges` interceptors (`AuditableEntityInterceptor`, `DispatchDomainEventsInterceptor`) stamp `CreatedAtUtc`/`LastModifiedAtUtc` and dispatch queued domain events automatically — no per-handler boilerplate.
- **Strongly-typed IDs** (`OrderId`, `CustomerId`, `ProductId`, ...) in Ordering's domain model prevent primitive-obsession bugs like passing a `CustomerId` where an `OrderId` is expected — the compiler catches it instead of a runtime lookup miss.
- **Elasticsearch client gotcha (documented, not just fixed)**: the ES client is pinned to the `8.x` line to match the `8.15.0` server in Compose — the `9.x` client sends an `Accept: compatible-with=9` header the server rejects with a 400, and this client doesn't throw on a failed write by default, so every consumer explicitly checks `response.IsValidResponse` rather than trusting a non-throwing call.
- **gRPC over plaintext in Docker**: Basket's Discount gRPC client needs `AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true)` because Discount.Grpc runs cleartext HTTP/2 (no inter-container TLS) — otherwise `Grpc.Net.Client` refuses to call an `http://` endpoint.
- **MassTransit pinned to 8.5.10**: the last Apache-2.0-licensed major before MassTransit's commercial license requirement (v9+).
- **Central Package Management** (`Directory.Packages.props`) pins every package version once for the whole solution, so services can't silently drift onto different versions of shared dependencies.

---

## Status

Actively under development. All 9 services, the order fulfillment saga, the full observability stack, and both web front ends run end-to-end via `docker compose up`. Automated test coverage (xUnit + Testcontainers + NetArchTest) is planned but not yet started.
