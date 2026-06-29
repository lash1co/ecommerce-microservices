# React Web App

The storefront lives in `frontend/web` and uses React 18, TypeScript, Vite, TanStack Query, Zustand, React Hook Form, Zod and Lucide icons.

## Run

```powershell
cd frontend/web
pnpm install
pnpm dev
```

The application runs at `http://localhost:5173` and calls the API Gateway at `http://localhost:5162`. Override that origin with `VITE_API_URL` when needed.

## Customer flows

- Registration, email confirmation and JWT login.
- Product search, category and price filters, sorting and pagination.
- Product details, image gallery and verified-purchase reviews.
- Redis basket with quantity editing and checkout.
- Order status polling, simulated payment, delivery confirmation and review creation.
- Purchase notification history and read state.

## Administration

The Admin role exposes a compact operational workspace for category creation, product creation, image upload, publishing and SQL Server inventory updates.

Server state is owned by TanStack Query. Zustand persists only the authenticated session and role information. Components never store server entities as a second client-side source of truth.

Run unit tests and the production build with:

```powershell
pnpm test
pnpm build
pnpm test:e2e:install
pnpm test:e2e
```

See `docs/end-to-end-testing.md` for the deterministic browser suite and the optional full-stack smoke profile.
