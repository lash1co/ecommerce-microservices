# Resilience

The MVP applies resilience at both synchronous and asynchronous boundaries.

## HTTP calls

Catalog calls from Basket and Ordering use the .NET standard resilience handler with:

- A 2-second timeout per attempt and 5-second total timeout.
- Two retries with jitter.
- A circuit breaker that opens for 15 seconds when at least half of five requests fail in a 10-second sampling window.

Gateway readiness probes use a smaller equivalent policy: one retry, a 3-second total timeout and a 10-second circuit break. Business HTTP requests through YARP are not automatically retried because repeating non-idempotent commands can duplicate side effects.

## RabbitMQ consumers

All business consumers use `RabbitMqRetryPolicy`:

1. A transient failure republishes the persistent message to `<exchange>.retry` and acknowledges the original only after publisher confirmation.
2. The retry queue holds it for three seconds and dead-letters it back to its original exchange and routing key.
3. The `x-retry-count` header is incremented while message identity, type, correlation and OpenTelemetry headers are preserved.
4. After three failed retries, the message is published to `ecommerce.events.dlx` and stored in `<queue>.dlq`.
5. Malformed messages bypass retry and go directly to DLQ.

This avoids hot requeue loops and keeps one poison message from consuming a worker indefinitely.

## Operations

Inspect retry queues and DLQs at `http://localhost:15672` using the local RabbitMQ credentials. Before replaying a dead letter, fix the underlying data or code problem, then republish it to `ecommerce.events` with its original routing key. Inbox idempotency protects consumers when a previously processed message is replayed.

The real-stack test verifies the policy with an event that references a nonexistent customer:

```powershell
$env:E2E_REAL_API='true'
pnpm --dir frontend/web test:e2e --grep '@resilience'
```
