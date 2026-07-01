# Final validation

Validation completed on 2026-07-01 against the local Docker Compose stack.

## Environment

- .NET 10 SDK and runtime
- React 18 production build
- Docker Compose services and infrastructure reported healthy
- Chromium installed through the Playwright version pinned by the lockfile

## Results

| Check | Result |
| --- | --- |
| Docker image rebuild and health checks | Passed |
| .NET Release build | Passed with 0 warnings and 0 errors |
| .NET unit and contract tests | 77 passed |
| Vitest component and store tests | 5 passed |
| React production build | Passed |
| Playwright real-stack acceptance tests | 6 passed |

The real-stack suite covers the catalog through the API Gateway, the complete
purchase and review flow, RabbitMQ delivery with Inbox deduplication, bounded
retries with DLQ routing, and both Saga compensation paths.

## Reproduce

```powershell
docker compose up --detach --build --wait --wait-timeout 300

dotnet restore backend/Ecommerce.slnx --configfile NuGet.config
dotnet build backend/Ecommerce.slnx --configuration Release --no-restore
dotnet test backend/Ecommerce.slnx --configuration Release --no-build

cd frontend/web
pnpm install --frozen-lockfile
pnpm test
pnpm build
pnpm exec playwright install chromium
$env:E2E_REAL_API = "true"
pnpm exec playwright test --grep "@stack" --workers=1
```

The real-stack acceptance suite intentionally uses one worker because its
scenarios share the same infrastructure and exercise API rate limiting. Unit
and isolated browser tests can continue to run in parallel.
