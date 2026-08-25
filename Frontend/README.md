# Retail and Wholesale Frontend

Vue 3 + Vite dashboard for retail and wholesale operations. It provides inventory, stores, customers, stock transfers, sales orders, reports, and authentication workflows.

## Requirements

- Node.js 20 or newer
- npm
- The Backend API running locally on `http://localhost:5210`

## Setup

```powershell
cd "D:\Full Stack Developer\Frontend"
npm install
npm run dev
```

Open the URL printed by Vite. Requests beginning with `/api` are proxied to the backend by `vite.config.js`. Change the proxy target if the backend uses another port.

## Production build

```powershell
npm run build
npm run preview
```

The build output is written to `dist/` and is excluded from Git.

## Application routes

| Route              | Purpose                             | Access        |
| ------------------ | ----------------------------------- | ------------- |
| `/login`           | Local, Google, and Facebook sign-in | Public        |
| `/forgot-password` | Request OTP and reset a password    | Public        |
| `/dashboard`       | Stock dashboard                     | Authenticated |
| `/stores`          | Store management                    | Authenticated |
| `/customers`       | Customer management                 | Authenticated |
| `/items`           | Item and pricing management         | Authenticated |
| `/transfers`       | Stock transfers                     | Authenticated |
| `/sales`           | Sales orders                        | Authenticated |
| `/reports`         | Customer ledger reports             | Authenticated |
| `/change-password` | Change the current password         | Authenticated |

## Frontend architecture

- `src/views` - route-level pages and workflows
- `src/layouts` - shared authenticated application shell
- `src/components` - reusable UI components
- `src/stores` - Pinia state and authentication actions
- `src/router` - route definitions and authentication guard
- `src/style.css` - Tailwind theme and shared utility classes
- `src/assets` and `public` - static application assets

Axios is configured in `src/stores/appStore.js`. It adds the JWT from `localStorage` to API requests and redirects to `/login` when the backend returns `401`.

## Authentication workflows

- Login stores the backend JWT in `localStorage` and redirects to the dashboard.
- Logout calls the backend and clears the local JWT even if the request fails.
- Change password is available from the authenticated header.
- Forgot password requests a six-digit OTP, then verifies the OTP before saving the new password.
- Google and Facebook buttons require provider OAuth client IDs and a browser SDK/callback that supplies an access token to the backend.

## CRUD behavior

Store, customer, and item tables load data from the API. Their `Edit` and `Delete` actions are always visible, not hover-only. Item pricing can be managed while editing an item.

## Troubleshooting

- `Network Error`: start the backend and confirm the Vite proxy target matches its port.
- `401 Unauthorized`: sign in again; the Axios interceptor clears expired tokens.
- Database or OTP errors: check the Backend README and backend console output.
