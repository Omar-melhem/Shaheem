# Frontend documentation

| Client | Project | Docs |
|---|---|---|
| Admin + Merchant web portals (and a simulated Captain phone for demos) | `web_frontend/` — React 18, TypeScript, Vite, Tailwind, Zustand | [`web/`](web/README.md) |
| Captain mobile app | `mobile_frontend/` — Flutter, flutter_bloc, go_router | [`mobile/`](mobile/README.md) → canonical Flutter docs in `mobile_frontend/docs` |

Neither client talks to a server today: the web keeps all data in the browser; Flutter uses "not configured" placeholders and a debug-only demo. See [`../backend/IMPLEMENTATION_STATUS.md`](../backend/IMPLEMENTATION_STATUS.md).
