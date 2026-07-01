# Branching Strategy

This repository uses one branch per feature or delivery stage.

## Main Branch

- `main`: stable branch. It should contain only reviewed and working milestones.

## Feature Branches

Feature branches use this convention:

```txt
feature/<scope>
```

Examples:

```txt
feature/sprint-1-foundations
feature/identity-service
feature/catalog-service
feature/inventory-service
feature/basket-service
feature/ordering-payment-saga
feature/review-service
feature/order-notifications
feature/api-gateway-routing
feature/react-web-app
feature/e2e-tests
feature/observability
feature/resilience-retries-dlq
feature/security-quality-checks
feature/final-documentation
```

## Finalization Branches

The final local-only delivery uses three closing branches:

- `feature/final-documentation`
- `feature/final-validation`
- `feature/github-publication`

Cloud deployment branches are intentionally out of scope for this MVP.
