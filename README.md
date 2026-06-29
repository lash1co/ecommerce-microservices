# Ecommerce Microservices

Ecommerce reference application built with .NET 10 microservices and a React 18 frontend.

The goal of this repository is to demonstrate practical microservice patterns in a functional MVP:

- Clean Architecture per service.
- MediatR-oriented application use cases.
- RabbitMQ integration events.
- Outbox pattern.
- Saga pattern for checkout.
- Database per service.
- JWT authentication and role-based access.
- React 18 with TypeScript, Zustand, TanStack Query, Vitest, and Playwright.

## Current Branch

```txt
feature/demo-data-purchase-flow
```

This branch adds reproducible demonstration data and a real distributed purchase acceptance flow.

## Repository Layout

```txt
backend/
  building-blocks/
  contracts/
  services/
    api-gateway/
    basket-service/
    identity-service/
    catalog-service/
    inventory-service/
    ordering-service/
    payment-service/
    review-service/
    notification-service/
frontend/
  web/
docs/
docker-compose.yml
```

## Complete Local Stack

Create local development variables and start every component with:

```powershell
Copy-Item .env.example .env
docker compose up --build -d
docker compose --profile demo build demo-seed
docker compose --profile demo run --rm demo-seed
```

The storefront runs at http://localhost:5173 and the API Gateway at http://localhost:5162. Check coordinated readiness at http://localhost:5162/health/ready.

Exposed tools:

- RabbitMQ Management: http://localhost:15672
- MailHog: http://localhost:8025
- SQL Server: localhost,1433
- PostgreSQL: localhost,5432
- MySQL: localhost,3307
- Redis: localhost,6379

MongoDB is optional because the simplified MVP has no Shipping Service. Start it with the `optional` Compose profile when needed.

## Backend

The backend solution is:

```txt
backend/Ecommerce.slnx
```

Build it with:

```powershell
dotnet build backend/Ecommerce.slnx
```

## Frontend

```powershell
cd frontend/web
pnpm install
pnpm dev
```

The web app runs at http://localhost:5173 and uses the API Gateway at http://localhost:5162.

## Implemented Services

- Identity Service: registration, email confirmation, login, JWT, roles, admin seed, and an Outbox publisher.
- Notification Service: RabbitMQ consumer, Inbox deduplication, persistent email queue, SMTP retries, and MailHog delivery.
- Catalog Service: categories, product lifecycle, image uploads, admin authorization, filtering, sorting, and pagination.
- Inventory Service: SQL Server stock, idempotent reservations, optimistic concurrency, Outbox events, release, and commit flows.
- Basket Service: authenticated Redis carts, Catalog price snapshots, distributed update locks, expiration, and resilient HTTP calls.
- Ordering and Payment: PostgreSQL orders, MySQL simulated payments, Inbox/Outbox delivery, and an event-driven checkout Saga.
- Review Service: delivered-order eligibility, one review per purchased product, public ratings, Inbox, and Outbox.
- Purchase Notifications: local customer contact projection, paid/cancelled/shipped/delivered emails, Inbox deduplication, and authenticated history.
- API Gateway: YARP routing, JWT pre-authorization, rate limiting, CORS, correlation IDs, and aggregate readiness checks.
- React Web App: responsive catalog, authentication, basket, checkout, orders, reviews, notifications, and Admin operations.
- End-to-End Tests: deterministic Playwright journeys plus an optional API Gateway full-stack smoke profile.
- Full-Stack Compose: container images, internal service discovery, health-aware startup and persistent local volumes.
- Continuous Integration: .NET, Vitest, Playwright and real Docker stack validation with failure artifacts.
- Demo Acceptance Flow: generated product photography and a browser journey from registration through review notification.

See:

- `docs/identity-service.md`
- `docs/user-registration-notifications.md`
- `docs/catalog-service.md`
- `docs/inventory-service.md`
- `docs/basket-service.md`
- `docs/ordering-payment-saga.md`
- `docs/review-service.md`
- `docs/order-notifications.md`
- `docs/api-gateway.md`
- `docs/react-web-app.md`
- `docs/end-to-end-testing.md`
- `docs/full-stack-compose.md`
- `docs/continuous-integration.md`
- `docs/demo-data-purchase-flow.md`
