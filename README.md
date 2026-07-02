# Ecommerce Microservices

Ecommerce reference application built with .NET 10 microservices and a React 18 frontend. The repository is designed as a functional MVP that demonstrates distributed architecture patterns without requiring Azure, AWS, or any cloud account.

## What this project demonstrates

- Clean Architecture per service.
- MediatR-oriented application use cases.
- RabbitMQ integration events.
- Outbox and Inbox patterns.
- Saga orchestration for checkout and compensation.
- Bounded RabbitMQ retries and dead-letter queues.
- Database per service.
- JWT authentication and role-based authorization.
- React 18 with TypeScript, Zustand, TanStack Query, Vitest, and Playwright.
- Docker Compose local infrastructure.
- OpenTelemetry instrumentation with Aspire Dashboard.
- CI checks for build, tests, audits, Compose, and real stack smoke tests.

## Services and data stores

| Component | Responsibility | Store |
| --- | --- | --- |
| API Gateway | Single frontend entry point, routing, JWT pre-authorization, rate limits, readiness | None |
| Identity | Registration, email confirmation, login, JWT, roles, admin seed | SQL Server |
| Catalog | Products, categories, prices, filters, product images | PostgreSQL + local image storage |
| Inventory | Stock, reservations, release, commit | SQL Server |
| Basket | Customer shopping cart | Redis |
| Ordering | Orders and checkout Saga orchestration | PostgreSQL |
| Payment | Simulated payment approval/rejection | MySQL |
| Review | Delivered-order eligibility, ratings, comments | PostgreSQL |
| Notification | Email queue, customer notifications, Inbox deduplication | PostgreSQL |
| Web | React storefront/admin UI | Browser |

MongoDB is included only as an optional Compose profile for future logistics experiments. The current MVP intentionally removed the dedicated Shipping Service.

## Local quick start

Prerequisites:

- Docker Desktop
- .NET SDK 10
- Node.js 22
- pnpm 11.7.0

Create local environment variables:

```powershell
Copy-Item .env.example .env
```

Build and start the full stack:

```powershell
docker compose up --build -d
```

Load demo data:

```powershell
docker compose --profile demo build demo-seed
docker compose --profile demo run --rm demo-seed
```

Open:

- Storefront: `http://localhost:5173`
- API Gateway: `http://localhost:5162`
- Gateway readiness: `http://localhost:5162/health/ready`
- RabbitMQ Management: `http://localhost:15672`
- MailHog: `http://localhost:8025`
- Aspire Dashboard: `http://localhost:18888`

Default local admin:

```txt
Email: admin@ecommerce.local
Password: Admin12345!
```

RabbitMQ local credentials:

```txt
User: ecommerce
Password: ecommerce
```

These are development defaults only. Change `.env` values for any non-local environment.

## Main MVP flow

1. Admin creates and publishes products with image, title, description, price, and stock.
2. Customer registers and confirms the account from the MailHog email link.
3. Customer logs in and receives a JWT.
4. Customer filters products and adds items to the basket.
5. Customer creates an order.
6. Ordering Saga requests inventory reservation.
7. Payment Service creates a simulated payment.
8. Customer completes or rejects the fake payment.
9. If payment succeeds, stock is committed and the order is marked as shipped.
10. Customer confirms delivery.
11. Reviews are enabled for delivered products.
12. Customer leaves rating and comment.

If stock is unavailable or payment is rejected, the Saga compensates by cancelling the order and releasing inventory.

## Useful local commands

Backend:

```powershell
dotnet restore backend/Ecommerce.slnx --configfile NuGet.config
dotnet build backend/Ecommerce.slnx --configuration Release
dotnet test backend/Ecommerce.slnx --configuration Release
dotnet list backend/Ecommerce.slnx package --vulnerable --include-transitive --config NuGet.config
```

Frontend:

```powershell
cd frontend/web
pnpm install --frozen-lockfile
pnpm test
pnpm build
pnpm audit --audit-level moderate
```

Real stack Playwright tests:

```powershell
cd frontend/web
$env:E2E_REAL_API='true'
pnpm test:e2e --grep '@stack'
```

Targeted full-stack tests:

```powershell
pnpm test:e2e --grep '@happy'
pnpm test:e2e --grep '@compensation'
pnpm test:e2e --grep '@messaging'
pnpm test:e2e --grep '@resilience'
```

Docker operations:

```powershell
docker compose ps
docker compose logs -f gateway
docker compose logs -f ordering payment inventory
docker compose down
docker compose down --volumes
```

`docker compose down --volumes` deletes databases and queues. Catalog images are bind-mounted under `backend/services/catalog-service/src/Ecommerce.Catalog.Api/storage/catalog-images`.

## Repository layout

```txt
backend/
  building-blocks/
  contracts/
  services/
    api-gateway/
    basket-service/
    catalog-service/
    identity-service/
    inventory-service/
    notification-service/
    ordering-service/
    payment-service/
    review-service/
frontend/
  web/
docs/
docker-compose.yml
```

Each backend service follows:

```txt
Service.Api
Service.Application
Service.Domain
Service.Infrastructure
```

## Documentation map

- `docs/architecture.md`: service map, communication, Outbox, Saga, simplified delivery.
- `docs/full-stack-compose.md`: Docker Compose setup and operations.
- `docs/demo-data-purchase-flow.md`: seeded products and real browser purchase flow.
- `docs/identity-service.md`: registration, email confirmation, JWT, roles.
- `docs/catalog-service.md`: products, categories, images, filters.
- `docs/catalog-admin-lifecycle.md`: product editing, states, images, and permanent deletion.
- `docs/inventory-service.md`: SQL Server stock and reservation model.
- `docs/basket-service.md`: Redis basket and catalog price snapshots.
- `docs/ordering-payment-saga.md`: checkout Saga and simulated payment.
- `docs/review-service.md`: delivered-order eligibility and ratings.
- `docs/order-notifications.md`: purchase status notifications.
- `docs/user-registration-notifications.md`: registration email notification flow.
- `docs/api-gateway.md`: YARP, auth, CORS, rate limits, readiness.
- `docs/react-web-app.md`: frontend structure and app flows.
- `docs/end-to-end-testing.md`: Playwright strategy.
- `docs/event-contract-testing.md`: event compatibility checks.
- `docs/observability.md`: OpenTelemetry and Aspire Dashboard.
- `docs/resilience.md`: HTTP resilience, RabbitMQ retries, DLQ operations.
- `docs/security-quality.md`: dependency audits and local secret handling.
- `docs/continuous-integration.md`: GitHub Actions workflow.
- `docs/final-validation.md`: final local acceptance results and reproduction commands.
- `docs/branching-strategy.md`: feature branch workflow.

Repository collaboration and disclosure guidance is available in
`CONTRIBUTING.md` and `SECURITY.md`.
