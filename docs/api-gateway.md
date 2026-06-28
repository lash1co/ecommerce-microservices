# API Gateway

The API Gateway is the only backend origin the React application needs. It runs on `http://localhost:5162` and uses YARP to preserve the public API paths while forwarding requests to the owning service.

## Routes

| Path | Service | Gateway authorization |
| --- | --- | --- |
| `/api/auth/**` | Identity | Public, strict auth rate limit |
| `/api/catalog/**`, `/catalog-images/**` | Catalog | Mixed; downstream enforces Admin writes |
| `/api/basket/**` | Basket | Authenticated |
| `/api/inventory/**` | Inventory | Mixed; downstream enforces Admin writes |
| `/api/orders/**` | Ordering | Authenticated |
| `/api/payments/**` | Payment | Authenticated |
| `/api/reviews/**` | Review | Mixed; downstream protects writes |
| `/api/notifications/**` | Notification | Authenticated |

JWT validation at the Gateway rejects clearly private traffic early. Every microservice still validates the token and owns resource and role authorization; the Gateway is not the sole security boundary.

`X-Correlation-ID` is accepted when it is a valid GUID or generated otherwise, then forwarded and returned to the client. CORS currently allows the Vite development origin `http://localhost:5173`.

`GET /health` is the Gateway liveness endpoint. `GET /health/ready` probes all eight downstream services and returns `503` when at least one is unreachable.
