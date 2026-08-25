# Retail and Wholesale Frontend

Vue 3 dashboard for retail and wholesale operations. It provides inventory, stores, customers, stock transfers, sales orders, reports, and authentication workflows.

## Requirements

- Node.js 20 or newer
- The Backend API running locally on `http://localhost:5210`

## Setup

```bash
npm install
npm run dev
```

Open the URL printed by Vite. Requests to `/api` are proxied to the backend by `vite.config.js`.

## Production build

```bash
npm run build
npm run preview
```

## Routes

- `/login` - username/password and provider sign-in
- `/forgot-password` - request and verify a password-reset OTP
- `/dashboard` - stock dashboard
- `/stores`, `/customers`, `/items` - master data management
- `/transfers`, `/sales`, `/reports` - operations and reporting
- `/change-password` - authenticated password change

Google and Facebook sign-in require provider OAuth client configuration and a browser SDK/callback that supplies an access token to the backend.
