# Contributing

Thank you for helping improve this reference project.

## Workflow

1. Create a branch from `main` using `feature/<scope>` or `fix/<scope>`.
2. Keep each change focused and preserve the service boundaries described in
   `docs/architecture.md`.
3. Add or update tests for behavior that changes.
4. Open a pull request and wait for the Continuous Integration workflow.

Do not commit `.env` files, local database data, generated test reports, build
output, or credentials. Local values belong in an untracked `.env` created
from `.env.example`.

## Local checks

```powershell
dotnet restore backend/Ecommerce.slnx --configfile NuGet.config
dotnet build backend/Ecommerce.slnx --configuration Release --no-restore
dotnet test backend/Ecommerce.slnx --configuration Release --no-build

cd frontend/web
pnpm install --frozen-lockfile
pnpm test
pnpm build
pnpm test:e2e
```

Changes to distributed workflows should also be checked against the real
stack as documented in `docs/final-validation.md`.

