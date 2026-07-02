# Catalog Administration Lifecycle

The React administration console supports editing product details, uploading
and removing images, publishing drafts, archiving active products, restoring
archived products to draft, and permanent deletion.

Permanent deletion requires both an archived state and an explicit browser
confirmation. The Catalog application deletes every stored image before
removing the database aggregate. Missing files are treated as already deleted;
invalid paths or files that remain on disk abort the operation.

## Validation

- Domain tests cover restoration, deletion eligibility, and published-image invariants.
- Deterministic Playwright tests cover the complete administration UI.
- The real-stack Playwright scenario uploads an actual PNG through the Gateway,
  exercises every state transition, deletes the product, and verifies `404`
  responses for both the image URL and product endpoint.
- The complete distributed suite continues to cover purchase, Saga compensation,
  RabbitMQ Inbox deduplication, bounded retries, and DLQ routing.
