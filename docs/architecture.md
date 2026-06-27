# Architecture

## MVP Services

| Service | Responsibility | Database |
| --- | --- | --- |
| API Gateway | Single entry point for frontend traffic | None |
| Identity Service | Users, roles, registration, email confirmation, JWT | SQL Server |
| Catalog Service | Products, images, prices, filters | PostgreSQL |
| Inventory Service | Stock, reservations, releases, committed units | SQL Server |
| Basket Service | Customer shopping cart | Redis |
| Ordering Service | Orders, checkout state, saga orchestration | SQL Server or PostgreSQL |
| Payment Service | Simulated payments | MySQL |
| Notification Service | Email notifications and notification history | PostgreSQL or MongoDB |
| Review Service | Product ratings and comments | PostgreSQL |

## Service Architecture

Each service follows Clean Architecture:

```txt
Service.Api
Service.Application
Service.Domain
Service.Infrastructure
```

- `Api`: HTTP endpoints, authentication, health checks, hosting.
- `Application`: commands, queries, handlers, validation, use cases.
- `Domain`: entities, value objects, domain events, business rules.
- `Infrastructure`: persistence, messaging, email, external integrations.

## Communication

Synchronous communication should be used only where the user is waiting for an immediate response.

Asynchronous communication uses RabbitMQ integration events:

```txt
Ordering -> Inventory -> Payment -> Ordering -> Notification
```

## Outbox Pattern

Services that publish business-critical events persist an outbox message in the same transaction as the aggregate change.

Initial target services:

- Identity Service: `UserRegisteredIntegrationEvent`
- Ordering Service: `OrderCreatedIntegrationEvent`, `OrderPaidIntegrationEvent`
- Payment Service: `PaymentSucceededIntegrationEvent`, `PaymentFailedIntegrationEvent`
- Inventory Service: `StockReservedIntegrationEvent`, `StockReservationRejectedIntegrationEvent`, `StockReleasedIntegrationEvent`, `StockCommittedIntegrationEvent`

## Checkout Saga

The first saga will be orchestrated by Ordering Service:

```txt
OrderCreated
StockReservationRequested
StockReserved or StockRejected
PaymentRequested
PaymentSucceeded or PaymentFailed
StockCommitted or StockReleased
OrderShipped
OrderDelivered
ReviewEnabled
```

This keeps the MVP understandable while still showing distributed consistency and compensating behavior.

## Simplified Delivery

The MVP does not include a dedicated Shipping Service or logistics tracking. After the simulated payment succeeds and inventory is committed, Ordering marks the order as `Shipped`. The customer can then confirm receipt, changing it to `Delivered` and enabling product reviews and ratings.
