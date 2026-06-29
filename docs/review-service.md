# Review Service

Review Service owns product ratings and comments in PostgreSQL. It does not call Ordering during review creation.

Ordering publishes `ordering.review-enabled.v1` only after the customer confirms delivery. Review consumes that event through RabbitMQ and stores one eligibility record for every product in the delivered order. Inbox deduplication makes event redelivery harmless.

`POST /api/reviews` requires JWT ownership of the matching eligibility. The same order and product can be reviewed only once. Creating a review marks the eligibility as used and stores `review.created.v1` in the Outbox in the same database transaction.

Product reviews are public through `GET /api/reviews/products/{productId}` and include the average rating, total count, and paginated comments. Customers can list their own reviews through `GET /api/reviews/me`.

Notification consumes `review.created.v1` from its durable purchase-status queue and sends the customer a confirmation. This gives the Review Outbox a real downstream consumer instead of leaving an unroutable event pending forever.
