# Identity Service

Identity Service owns authentication, registration, roles, JWT issuing, and email confirmation.

## Responsibilities

- Register customers.
- Confirm customer email addresses.
- Authenticate users.
- Issue JWT access tokens.
- Seed development roles and an admin user.
- Persist `UserRegisteredIntegrationEvent` in the outbox.

## Database

Identity Service uses SQL Server.

Default local connection string:

```txt
Server=localhost,1433;Database=Ecommerce.Identity;User Id=sa;Password=Your_strong_password123!;TrustServerCertificate=True
```

The service applies EF Core migrations on startup through `IdentityDatabaseInitializer`.

## Default Roles

- `Admin`
- `Customer`

## Development Admin

```txt
Email: admin@ecommerce.local
Password: Admin12345!
```

## Endpoints

```txt
POST /api/auth/register
GET  /api/auth/confirm-email
POST /api/auth/login
GET  /api/auth/me
```

## Registration Flow

1. Customer submits email, password, full name, and confirmation base URL.
2. Identity creates the user with role `Customer`.
3. Identity generates an email confirmation token.
4. Identity stores `UserRegisteredIntegrationEvent` in the outbox.
5. Notification Service will later consume this event and send the confirmation email.

For local development, the register response includes `confirmationUrl` so the flow can be tested before the Notification Service consumes RabbitMQ events.

## Current Outbox Status

Implemented:

- Outbox table.
- Outbox message persistence during customer registration.

Pending:

- Background publisher.
- RabbitMQ exchange/queue conventions.
- Notification Service consumer.
