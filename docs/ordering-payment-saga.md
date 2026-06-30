# Ordering and Payment Saga

Ordering Service orchestrates checkout and owns order state in PostgreSQL. Payment Service owns simulated payments in MySQL. Inventory remains the authority for stock in SQL Server.

## Flow

```txt
Order PendingStock
  -> StockReservationRequested
  -> StockReserved | StockReservationRejected
  -> PaymentRequested
  -> Payment Succeeded | Failed
  -> StockCommitted | StockReleased
  -> Shipped | Cancelled
  -> customer confirms delivery
  -> Delivered + ReviewEnabled
```

Every service publishes through an Outbox. RabbitMQ consumers store the incoming message ID in an Inbox so a redelivery does not repeat a business transition.

Payment is intentionally manual: `POST /api/payments/{orderId}/complete` simulates approval and `/fail` simulates rejection. A future payment provider replaces these endpoints without moving payment ownership into Ordering.

There is no Shipping Service in the MVP. Successful stock commitment marks the order as `Shipped`; the customer later calls `POST /api/orders/{orderId}/confirm-delivery`.

## Compensations

The distributed acceptance tests exercise both negative paths against the real stack:

- Insufficient stock publishes `StockReservationRejected`, cancels the order and does not create a reservation.
- A rejected payment publishes `PaymentFailed`; Ordering cancels the order and requests `StockReleased`, which restores the available quantity and marks the reservation as `Released`.

The tests poll observable API state because event delivery is eventually consistent. They use separate demo products and restore their original stock even when an assertion fails.
