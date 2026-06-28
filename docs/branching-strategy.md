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
```

## Current First Branch

```txt
feature/sprint-1-foundations
```

This branch will contain the initial monorepo structure, Docker Compose, shared building blocks, API Gateway foundation, Identity Service, and Notification Service bootstrap.
