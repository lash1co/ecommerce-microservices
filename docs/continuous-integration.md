# Continuous Integration

GitHub Actions runs `.github/workflows/ci.yml` for pushes to `main` and feature branches, pull requests targeting `main`, and manual dispatches.

## Jobs

### Backend build and tests

- Restores `backend/Ecommerce.slnx` with .NET 10.
- Audits direct and transitive NuGet dependencies for known vulnerabilities.
- Builds every service in Release mode.
- Runs all xUnit projects without rebuilding.
- Uploads TRX results for seven days, including failed runs.

### Frontend build and tests

- Installs the pinned pnpm lockfile on Node.js 22.
- Audits frontend dependencies at `moderate` severity or higher.
- Runs Vitest and the production TypeScript/Vite build.
- Installs Chromium and runs the deterministic Playwright suite.
- Uploads Playwright reports, traces and screenshots when available.

### Docker full-stack smoke

This job starts only after backend and frontend jobs pass. It limits parallel Compose builds to reduce runner memory pressure, then:

1. Validates the Compose model.
2. Builds all application images.
3. Starts the stack and waits for healthchecks.
4. Loads the idempotent demonstration catalog.
5. Checks Gateway readiness and the seeded Admin login.
6. Runs the Playwright `@stack` scenarios without API mocks, including the distributed purchase flow.
7. Uploads container state and logs even after a failure.
8. Removes containers and volumes unconditionally.

## Local equivalents

Backend:

```powershell
dotnet restore backend/Ecommerce.slnx --configfile NuGet.config
dotnet list backend/Ecommerce.slnx package --vulnerable --include-transitive --config NuGet.config
dotnet build backend/Ecommerce.slnx --configuration Release --no-restore
dotnet test backend/Ecommerce.slnx --configuration Release --no-build
```

Frontend:

```powershell
cd frontend/web
pnpm install --frozen-lockfile
pnpm audit --audit-level moderate
pnpm test
pnpm build
pnpm test:e2e
```

Full stack:

```powershell
docker compose up --build -d --wait
cd frontend/web
$env:E2E_REAL_API='true'
pnpm test:e2e --grep '@stack'
```

No production credentials are stored in the workflow. The values used by the stack are the documented local-development defaults from Compose.
