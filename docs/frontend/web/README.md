# Web portals (`web_frontend/`)

A client-facing **prototype** of the Admin and Merchant portals. It is Arabic-first and RTL, and keeps its data in `localStorage`. A Zustand store stands in for the backend; it is not one. Rules for agents: [`web_frontend/CLAUDE.md`](../../../web_frontend/CLAUDE.md) (updated 2026-12-02). Quality rules: [`.claude/FRONTEND_QUALITY.md`](../../../.claude/FRONTEND_QUALITY.md).

| File | Content |
|---|---|
| [`ARCHITECTURE.md`](ARCHITECTURE.md) | Layers, composition root, persistence and migration |
| [`ADMIN_PORTAL.md`](ADMIN_PORTAL.md) | Admin pages, their files, data sources, actions |
| [`MERCHANT_PORTAL.md`](MERCHANT_PORTAL.md) | Merchant pages, privacy, cancellation |
| [`SHARED_CONTRACTS.md`](SHARED_CONTRACTS.md) | Domain rules shared by both portals (and the Captain simulator) |
| [`IMPLEMENTATION_STATUS.md`](IMPLEMENTATION_STATUS.md) | What changed on 2026-12-02, what is still prototype-only, follow-ups |

Run (from `web_frontend/`): `npm install`, `npm run dev`, `npm test`, `npm run build`, `npm run coverage`.
