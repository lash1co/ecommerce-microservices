# Catalog Service

Catalog Service owns the commercial description of products. Inventory quantities, carts, payments, orders, and reviews belong to other services.

## Responsibilities

- Manage categories.
- Create and update product drafts.
- Upload up to eight JPEG, PNG, or WebP images per product.
- Publish, archive, restore, and permanently delete products.
- Expose public product search with filters, sorting, and pagination.
- Restrict management operations to the `Admin` role.

## Database

Catalog Service owns the `ecommerce_catalog` PostgreSQL database. It applies its EF Core migrations on startup.

## Product Lifecycle

```text
Draft -> Published -> Archived -> Draft (restore)
```

A product requires at least one image before publication and must retain an image while published. Archived products must be restored to draft before they can be edited or republished.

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
POST   /api/catalog/products/{productId}/restore
DELETE /api/catalog/products/{productId}
POST   /api/catalog/products/{productId}/images
DELETE /api/catalog/products/{productId}/images/{imageId}
```

All management endpoints require a valid JWT containing the `Admin` role.

## Permanent Deletion

Permanent deletion is restricted to archived products and requires explicit
confirmation in the administration UI. Catalog deletes and verifies every
physical image before removing the PostgreSQL aggregate. A storage failure
keeps the product record and returns an error instead of leaving orphan files.

Ordering and Review retain historical product identifiers and commercial
snapshots because those records belong to their own services. New checkout
operations resolve products through Catalog, so archived or deleted products
cannot be purchased again.
