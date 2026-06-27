# Inventory Service

Inventory Service owns physical stock and reservations. Catalog owns commercial product information and never writes inventory tables.

## Database

The service owns the `Ecommerce.Inventory` SQL Server database and applies EF Core migrations at startup.

## Quantities

- `QuantityOnHand`: physical units currently owned.
- `QuantityReserved`: units held by active checkout operations.
- `QuantityAvailable`: `QuantityOnHand - QuantityReserved`.

`rowversion` provides optimistic concurrency protection when multiple checkouts attempt to reserve the same product.

## Reservation Lifecycle

```text
Active -> Released
Active -> Committed
```

- Reserving moves units from available to reserved without changing on-hand stock.
- Releasing returns reserved units to availability after checkout or payment failure.
- Committing deducts reserved units from on-hand stock after payment succeeds.
- `OrderId` is unique and makes repeated reservation requests idempotent.

## Events

Inventory writes these events to its Outbox in the same transaction as stock changes:

- `inventory.stock-reserved.v1`
- `inventory.stock-reservation-rejected.v1`
- `inventory.stock-released.v1`
- `inventory.stock-committed.v1`

The Outbox worker publishes persistent messages to RabbitMQ and marks them processed only after publisher confirmation.

Until Ordering Service declares and binds its inventory-event queue, mandatory publication remains pending and retries instead of silently dropping events. Once the consumer exists, the same stored events will be delivered.

## Endpoints

```text
GET  /api/inventory/products/{productId}
PUT  /api/inventory/products/{productId}
POST /api/inventory/reservations
GET  /api/inventory/reservations/{orderId}
POST /api/inventory/reservations/{orderId}/release
POST /api/inventory/reservations/{orderId}/commit
```

Stock management and reservation endpoints currently require the `Admin` role. Ordering will later invoke the same use cases through RabbitMQ events during the checkout Saga.
