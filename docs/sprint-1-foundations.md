# Sprint 1: Foundations

## Goal

Create the base monorepo structure and infrastructure needed to build the ecommerce microservices MVP.

## Scope

- Git branch strategy.
- .NET 10 backend solution.
- Shared building blocks.
- API Gateway bootstrap.
- Identity Service bootstrap.
- Notification Service bootstrap.
- Docker Compose infrastructure.
- Initial architecture documentation.

## Created Projects

```txt
backend/Ecommerce.slnx
backend/building-blocks/Ecommerce.BuildingBlocks.Abstractions
backend/building-blocks/Ecommerce.BuildingBlocks.Messaging
backend/services/api-gateway/src/Ecommerce.ApiGateway
backend/services/identity-service/src/Ecommerce.Identity.Api
backend/services/identity-service/src/Ecommerce.Identity.Application
backend/services/identity-service/src/Ecommerce.Identity.Domain
backend/services/identity-service/src/Ecommerce.Identity.Infrastructure
backend/services/notification-service/src/Ecommerce.Notification.Api
backend/services/notification-service/src/Ecommerce.Notification.Application
backend/services/notification-service/src/Ecommerce.Notification.Domain
backend/services/notification-service/src/Ecommerce.Notification.Infrastructure
```

## Initial Shared Contracts

- `IIntegrationEvent`
- `IntegrationEvent`
- `OutboxMessage`
- `IMessageBus`
- `NoOpMessageBus`
- `UserRegisteredIntegrationEvent`

## Next Implementation Step

Add the real Identity Service implementation:

- ASP.NET Identity.
- EF Core SQL Server.
- JWT issuing.
- Customer registration.
- Admin/customer roles.
- Email confirmation token generation.
- Outbox record for `UserRegisteredIntegrationEvent`.

See `docs/identity-service.md` for the first implementation pass.
