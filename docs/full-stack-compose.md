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

## Architecture inside Compose

Every ASP.NET process listens on port `8080` inside its container. Compose DNS names replace host-only `localhost` addresses:

```txt
web -> gateway -> identity, catalog, basket, inventory,
                  ordering, payment, reviews, notifications
```

Database migrations execute during each owning service startup. Compose waits for database and broker health before starting dependent services. The Gateway starts only after every downstream API reports healthy, and the web container starts after the Gateway.

Catalog images are persisted in the `catalog-images` volume. Database, Redis and RabbitMQ data also use named volumes.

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

`docker compose down --volumes` also deletes databases, queues and uploaded catalog images. Use it only when a full local reset is intended.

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
