# User Registration Notifications

This feature is the first end-to-end asynchronous flow between two independently persisted microservices.

## Flow

```text
Client
  -> Identity API
  -> SQL Server transaction: User + OutboxMessage
  -> OutboxPublisherWorker
  -> RabbitMQ topic exchange: ecommerce.events
  -> queue: notification.user-registered
  -> PostgreSQL: InboxMessage + EmailMessage
  -> EmailDispatcherWorker
  -> SMTP
  -> MailHog
```

The event routing key is versioned as `identity.user-registered.v1`. Its public schema lives in `Ecommerce.Identity.Contracts`, so consumers do not reference Identity internals.

## Reliability

- Identity commits the user and Outbox message in the same SQL Server transaction.
- RabbitMQ messages are persistent and publication waits for a publisher confirm.
- Notification Service uses manual acknowledgements.
- Invalid JSON is rejected to `notification.user-registered.dlq`.
- An Inbox row keyed by event ID prevents duplicate notification jobs.
- The email job is persisted before RabbitMQ is acknowledged.
- SMTP failures are retried with exponential backoff, capped at five minutes.

The flow provides at-least-once delivery. A process failure after SMTP accepts a message but before the database marks it sent can still produce a duplicate email. This is an inherent distributed systems boundary and is preferable to silently losing confirmation emails.

## Local Services

```powershell
docker compose up -d sqlserver postgres rabbitmq mailhog
```

- RabbitMQ Management: `http://localhost:15672` (`ecommerce` / `ecommerce`)
- MailHog: `http://localhost:8025`
- Identity API: see its launch profile
- Notification API: see its launch profile

Both APIs apply their own EF Core migrations at startup.
