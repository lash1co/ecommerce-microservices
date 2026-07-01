# Security and quality checks

This project is intended to run locally for learning and portfolio review. The Docker Compose stack uses development defaults so the system can be started without cloud secrets, but real deployments must provide strong values through environment variables or a secret manager.

## Automated checks

The CI workflow runs:

- `dotnet list backend/Ecommerce.slnx package --vulnerable --include-transitive --config NuGet.config`
- `pnpm audit --audit-level moderate`
- backend build and tests
- frontend unit tests, production build, and Playwright tests
- Docker Compose model validation and full-stack smoke tests

## Local secret handling

- `.env` and `.env.*` are ignored.
- `.env.example` contains placeholders only.
- Docker Compose development defaults are acceptable only for local demos.
- `Jwt__Secret`, `MSSQL_SA_PASSWORD`, `MYSQL_PASSWORD`, and RabbitMQ credentials must be changed outside local development.
- The repository uses `pnpm-lock.yaml`; accidental `package-lock.json` files are ignored.

## Current audit baseline

- .NET packages: no known vulnerable packages from NuGet advisory data.
- Frontend packages: no known vulnerabilities at `moderate` or higher after upgrading Vite, Vitest, React Router, and forcing patched Vite/esbuild resolutions through pnpm overrides.
