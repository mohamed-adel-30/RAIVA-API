# RAIVA API — Endpoint Contract Index

This document defines the API surface and error contract that later steps implement.

## Surfaces & Authentication

| Surface | Prefix | Auth | Rate Limiting |
| --- | --- | --- | --- |
| Storefront | `/api/store/*` | Anonymous | Rate limited |
| Admin / Dashboard | `/api/admin/*` | JWT bearer with role `Owner` or `Operator` (except `/api/admin/auth/login`) | Standard |

## Error Format

Every error response uses RFC 7807 `application/problem+json` and includes a machine-readable extension field `"code"`:

```json
{
  "type": "about:blank",
  "title": "Out of stock",
  "status": 409,
  "detail": "Requested quantity exceeds available stock.",
  "code": "out_of_stock"
}
```

### Error Codes

| Code | HTTP Status | Description |
| --- | --- | --- |
| `validation_failed` | `400` | Request payload or query parameters failed validation. |
| `unauthenticated` | `401` | Missing, invalid, or expired JWT authentication. |
| `forbidden` | `403` | Authenticated user lacks the required role (`Owner` or `Operator`). |
| `not_found` | `404` | Requested resource was not found. |
| `out_of_stock` | `409` | Requested variant quantity is not available in stock. |
| `invalid_transition` | `409` | Order status transition is not allowed by `OrderStateMachine`. |
| `concurrency_conflict` | `409` | Optimistic concurrency conflict (`rowversion` mismatch) on update. |
| `zone_unavailable` | `422` | Shipping zone is inactive or does not have a valid tariff. |
| `rate_limited` | `429` | Client exceeded the storefront rate limit. |

## Endpoints

### System

| Method | Path | Purpose |
| --- | --- | --- |
| `GET` | `/health` | Returns service health status (`{"status":"ok","service":"raiva-api"}`). |

### Storefront (`/api/store/*`)

| Method | Path | Purpose |
| --- | --- | --- |
| `GET` | `/api/store/products` | List published products for the storefront. |
| `GET` | `/api/store/products/{slug}` | Retrieve a single product detail by its URL slug. |
| `GET` | `/api/store/shipping-zones` | List active shipping zones with their delivery fees. |
| `POST` | `/api/store/orders` | Place a guest cash-on-delivery order. |
| `GET` | `/api/store/orders/{orderNumber}` | Look up a customer order status by order number and phone verification. |

### Admin / Dashboard (`/api/admin/*`)

| Method | Path | Purpose |
| --- | --- | --- |
| `POST` | `/api/admin/auth/login` | Authenticate an `Owner` or `Operator` and issue a JWT. |
| `GET` | `/api/admin/orders` | List and filter orders for the dashboard. |
| `GET` | `/api/admin/orders/{id}` | Retrieve full details of a single order. |
| `PATCH` | `/api/admin/orders/{id}/status` | Transition an order status via `OrderStateMachine`. |
| `POST` | `/api/admin/orders/{id}/shipment` | Create a Bosta shipment for an order. |
| `GET` | `/api/admin/orders/{id}/shipment/tracking` | Fetch shipment tracking status from the shipping provider. |
| `POST` | `/api/admin/orders/{id}/notes` | Add an internal staff note to an order. |
| `POST` | `/api/admin/products` | Create a new product. |
| `PUT` | `/api/admin/products/{id}` | Update an existing product's metadata. |
| `POST` | `/api/admin/products/{id}/variants` | Add a size/colour variant to a product. |
| `PUT` | `/api/admin/variants/{variantId}/stock` | Set `on hand` / `reserved` stock quantities for a variant. |
| `POST` | `/api/admin/products/{id}/images` | Add an image to a product. |
| `GET` | `/api/admin/shipping-zones` | List all shipping zones (active and inactive). |
| `PUT` | `/api/admin/shipping-zones/{id}` | Update a shipping zone's active flag and tariff. |
| `GET` | `/api/admin/reports/sales` | Retrieve sales summary report data. |
| `GET` | `/api/admin/settings` | Read store configuration settings. |
| `PUT` | `/api/admin/settings` | Update store configuration settings. |
