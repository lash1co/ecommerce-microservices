# Purchase Notifications

Notification Service keeps a local customer contact projection from `identity.user-registered.v1`. Purchase events therefore do not require a synchronous call to Identity.

## Consumed events

- `ordering.order-paid.v1`
- `ordering.order-cancelled.v1`
- `ordering.order-shipped.v1`
- `ordering.order-delivered.v1`

Each message creates an Inbox record, a persistent email and a customer notification in the same PostgreSQL transaction. The RabbitMQ delivery is acknowledged only after that transaction succeeds. Malformed events go to `notification.purchase-status.dlq`; transient failures are requeued.

The email dispatcher sends pending messages through SMTP and applies exponential backoff when delivery fails. MailHog remains the local SMTP target.

Authenticated customers can use `GET /api/notifications` and `POST /api/notifications/{notificationId}/read`. Ownership comes exclusively from the JWT `NameIdentifier` claim.

Existing environments need an event replay or contact backfill for users registered before this projection was introduced. New installations and new users are populated automatically.
