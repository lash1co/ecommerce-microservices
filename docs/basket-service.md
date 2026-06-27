# Basket Service

Basket Service owns each authenticated customer's temporary shopping cart. Redis is its only persistence store.

## Responsibilities

- Get the current customer's basket.
- Add, update, and remove products.
- Clear a basket after checkout.
- Keep basket data for 30 days.
- Refresh product title, price, currency, and image from Catalog during item writes.

## Redis Model

Each basket is stored as JSON under:

```text
ecommerce:basket:{customerId}
```

Mutations acquire a short Redis lock under `ecommerce:basket-lock:{customerId}`. This prevents concurrent requests from reading the same basket and overwriting each other's changes.

## Catalog Communication

Basket calls Catalog synchronously only when the customer is waiting for an add or update response. `HttpClientFactory` applies retries, attempt timeouts, a total timeout, and a circuit breaker through the standard .NET resilience handler.

The stored price is a UI snapshot, not a checkout guarantee. Ordering will revalidate prices and Inventory will reserve stock when checkout begins.

## Rules

- A line quantity must be between 1 and 99.
- All basket lines use the same currency.
- Only published products returned by Catalog can be added.
- Basket identity always comes from the JWT, never from request data.

## Endpoints

```text
GET    /api/basket
POST   /api/basket/items
PUT    /api/basket/items/{productId}
DELETE /api/basket/items/{productId}
DELETE /api/basket
```

All endpoints require a valid JWT.
