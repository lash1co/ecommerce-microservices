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
feature/inventory-service
```

This branch implements stock and reservation ownership.

## Repository Layout

```txt
backend/
  building-blocks/
  contracts/
  services/
    api-gateway/
    identity-service/
    catalog-service/
    inventory-service/
    notification-service/
docs/
docker-compose.yml
```

## Local Infrastructure

Start the local infrastructure with:

```powershell
docker compose up -d
```

Exposed tools:

- RabbitMQ Management: http://localhost:15672
- MailHog: http://localhost:8025
- SQL Server: localhost,1433
- PostgreSQL: localhost,5432
- MySQL: localhost,3306
- MongoDB: localhost,27017
- Redis: localhost,6379

## Backend

The backend solution is:

```txt
backend/Ecommerce.slnx
```

Build it with:

```powershell
dotnet build backend/Ecommerce.slnx
```

## Implemented Services

- Identity Service: registration, email confirmation, login, JWT, roles, admin seed, and an Outbox publisher.
- Notification Service: RabbitMQ consumer, Inbox deduplication, persistent email queue, SMTP retries, and MailHog delivery.
- Catalog Service: categories, product lifecycle, image uploads, admin authorization, filtering, sorting, and pagination.
- Inventory Service: SQL Server stock, idempotent reservations, optimistic concurrency, Outbox events, release, and commit flows.

See:

- `docs/identity-service.md`
- `docs/user-registration-notifications.md`
- `docs/catalog-service.md`
- `docs/inventory-service.md`
