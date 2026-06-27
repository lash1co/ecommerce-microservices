# Catalog Service

Catalog Service owns the commercial description of products. Inventory quantities, carts, payments, orders, and reviews belong to other services.

## Responsibilities

- Manage categories.
- Create and update product drafts.
- Upload up to eight JPEG, PNG, or WebP images per product.
- Publish and archive products.
- Expose public product search with filters, sorting, and pagination.
- Restrict management operations to the `Admin` role.

## Database

Catalog Service owns the `ecommerce_catalog` PostgreSQL database. It applies its EF Core migrations on startup.

## Product Lifecycle

```text
Draft -> Published -> Archived
```

A product requires at least one image before publication. Archived products cannot be edited or republished.

## Images

The application depends on `IProductImageStorage`. The local implementation stores files below the API content root and exposes them through `/catalog-images`. This keeps the use cases independent from storage and allows a later replacement with S3 or MinIO.

## Public Endpoints

```text
GET /api/catalog/categories
GET /api/catalog/products
GET /api/catalog/products/{productId}
```

Product search supports `search`, `categoryId`, `minimumPrice`, `maximumPrice`, `sortBy`, `page`, and `pageSize`. Public requests only see published products.

## Admin Endpoints

```text
POST   /api/catalog/categories
POST   /api/catalog/products
PUT    /api/catalog/products/{productId}
POST   /api/catalog/products/{productId}/publish
POST   /api/catalog/products/{productId}/archive
POST   /api/catalog/products/{productId}/images
DELETE /api/catalog/products/{productId}/images/{imageId}
```

All management endpoints require a valid JWT containing the `Admin` role.
