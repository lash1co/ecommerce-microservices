# Demo Data and Distributed Purchase Flow

## Demonstration catalog

The idempotent seeder in `frontend/web/scripts/seed-demo-data.mjs` acts as an external Admin client. It never writes directly to a database.

It creates:

| SKU | Product | Category | Stock |
| --- | --- | --- | ---: |
| `DEMO-AURORA-HEADPHONES` | Audifonos Aurora | Audio | 25 |
| `DEMO-TERRA-MUG` | Taza termica Terra | Hogar y oficina | 40 |
| `DEMO-LUMA-LAMP` | Lampara de escritorio Luma | Hogar y oficina | 18 |

Each product is created through Catalog, receives a generated catalog image through the multipart upload endpoint, is published, and receives stock through Inventory. Existing products are reused by SKU, so rerunning the seeder does not create duplicates.

Run it locally against an active stack:

```powershell
docker compose --profile demo build demo-seed
docker compose --profile demo run --rm demo-seed
```

## Real browser acceptance flow

`frontend/web/e2e/purchase-flow.spec.ts` uses no API mocks. It verifies:

1. Customer registration through Identity.
2. Identity Outbox publication through RabbitMQ.
3. Notification Inbox and confirmation email delivery to MailHog.
4. Email confirmation and JWT login.
5. Redis basket and order creation.
6. Inventory reservation.
7. Simulated payment and Saga continuation.
8. Inventory commit and simplified shipment.
9. Customer delivery confirmation.
10. Review eligibility projection and review creation.
11. Review Outbox consumption and customer notification.

Run only the real acceptance scenarios with:

```powershell
cd frontend/web
$env:E2E_REAL_API='true'
pnpm test:e2e --grep '@stack'
```

Review creation retries only the temporary eligibility conflict caused by event propagation. Validation errors and duplicate reviews are not retried.
