# Full-Stack Docker Compose

The complete MVP can run in Linux containers with one Docker Compose project. It includes the React application, API Gateway, eight business services and their infrastructure dependencies.

## Start

Create the local environment file once:

```powershell
Copy-Item .env.example .env
```

Build and start the stack:

```powershell
docker compose up --build -d
docker compose ps
```

Open:

- Storefront: `http://localhost:5173`
- API Gateway: `http://localhost:5162`
- Gateway readiness: `http://localhost:5162/health/ready`
- RabbitMQ Management: `http://localhost:15672`
- MailHog: `http://localhost:8025`

The development Admin credentials come from `.env`. Their defaults are `admin@ecommerce.local` and `Admin12345!`.

Load the idempotent demonstration catalog after the stack starts:

```powershell
docker compose --profile demo build demo-seed
docker compose --profile demo run --rm demo-seed
```

This creates two categories and three published products with catalog photography and SQL Server inventory. Running it again repairs missing demo images or stock without duplicating products.

## Architecture inside Compose

Every ASP.NET process listens on port `8080` inside its container. Compose DNS names replace host-only `localhost` addresses:

```txt
web -> gateway -> identity, catalog, basket, inventory,
                  ordering, payment, reviews, notifications
```

Database migrations execute during each owning service startup. Compose waits for database and broker health before starting dependent services. The Gateway starts only after every downstream API reports healthy, and the web container starts after the Gateway.

Catalog images use a bind mount at `backend/services/catalog-service/src/Ecommerce.Catalog.Api/storage/catalog-images`. This intentionally shares uploaded files between direct `dotnet run` development and Docker Compose. The directory is ignored by Git. Database, Redis and RabbitMQ data use named volumes.

## Operations

Inspect status and logs:

```powershell
docker compose ps
docker compose logs -f gateway
docker compose logs -f ordering payment inventory
```

Restart one service after a code change:

```powershell
docker compose up --build -d ordering
```

Stop containers while preserving data:

```powershell
docker compose down
```

`docker compose down --volumes` deletes databases and queues. Uploaded catalog images remain in the bind-mounted development directory and can be removed separately when a full local reset is intended.

## Optional MongoDB

MongoDB is not used by the simplified delivery MVP. Start it only for experiments or a future logistics service:

```powershell
docker compose --profile optional up -d mongodb
```

## Full-stack browser smoke

With the stack healthy, run the real API Gateway smoke test:

```powershell
cd frontend/web
$env:E2E_REAL_API='true'
pnpm test:e2e --grep '@stack'
```

The regular Playwright suite remains isolated and uses deterministic API fixtures.
