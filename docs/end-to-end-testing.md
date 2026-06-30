# End-to-End Testing

The React application uses Playwright with Chromium. The default suite is deterministic: it runs the real browser and frontend while intercepting calls at the API Gateway boundary with typed business fixtures.

## Install the browser

```powershell
cd frontend/web
pnpm test:e2e:install
```

## Fast suite

```powershell
pnpm test:e2e
```

Playwright starts Vite through its JavaScript API on `http://127.0.0.1:4173` and closes it after the run. Tests cover:

- Catalog rendering and product search.
- Anonymous purchase redirect.
- Mobile navigation.
- Login return path, basket quantity and order creation.
- Customer and Admin route authorization.

API fixtures live in `frontend/web/e2e/support/mock-api.ts`. Unknown API calls return `404` so new frontend dependencies cannot silently pass.

## Full-stack smoke test

Start the infrastructure, Catalog Service and API Gateway, then run:

```powershell
$env:E2E_REAL_API='true'
pnpm test:e2e --grep '@stack'
```

This profile does not intercept HTTP. After loading the demo catalog, it verifies product images through the Gateway and completes registration, MailHog confirmation, login, basket, stock reservation, simulated payment, shipment, delivery and review creation.

Saga compensations run separately so inventory mutations cannot race with the successful purchase:

```powershell
$env:E2E_REAL_API='true'
pnpm test:e2e --grep '@compensation'
```

They verify cancellation without a reservation when stock is insufficient, plus stock release after a rejected payment. GitHub Actions executes the successful flow first and the compensation suite second.

Messaging reliability has its own real-stack scenario:

```powershell
$env:E2E_REAL_API='true'
pnpm test:e2e --grep '@messaging'
```

It registers a customer through Identity's Outbox, waits for the confirmation delivered through RabbitMQ, and then publishes the same cancellation event twice through RabbitMQ Management. A single notification and email prove that the consumer Inbox makes processing idempotent.

Failure artifacts are written to `test-results`; the HTML report is written to `playwright-report`. Both directories are ignored by Git.
