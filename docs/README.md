<<<<<<< HEAD
# SHAHM (شهم) — Interactive Prototype

> **Project documentation:** [`docs/README.md`](docs/README.md) — project status, decisions index and implementation alignment (owner decisions of 2026-12-02), database design, backend status and contracts, and web/mobile docs. The Captain app's canonical docs and the single approvals register live in [`mobile_frontend/docs/`](mobile_frontend/docs/README.md). The tables below describe the web prototype; where they conflict with `docs/`, `docs/` is current.

Client-facing prototype of the SHAHM B2B delivery operations platform, built from
**SHAHM-SRS-001 v1.0** (§19 Prototype Requirements). Arabic-first, RTL, using the
official SHAHM logo and brand palette.

> **Prototype, not production.** All data, coordinates, place-search results and
> wallet transactions are simulated and labelled as such in the UI.

## Run

The React web project lives in `web_frontend/`; the Flutter captain app lives in
`mobile_frontend/`. Run web commands from `web_frontend/`.

The web test tools require Node.js 22.22.2+, 24.15.0+, or 26+ (supported release lines).

```bash
cd web_frontend
npm install
npm run dev        # http://localhost:5173
npm test           # Vitest business-rule and component tests
npm run coverage   # tests with coverage thresholds
npm run build      # type-check (src + tests) + production build
```

## What it demonstrates

| Surface | Route | Highlights |
|---|---|---|
| Login | `/login` | Minimal username/password sign-in (validation, show/hide password, loading state) with a faint logo watermark; labelled demo-accounts shortcut for presenters |
| Admin Web | `/admin/*` | Dashboard (Overview: 8 KPI cards, latest orders with View details / Cancel, then alerts), Dispatch Center (60 s × 3 public rounds → Admin queue, private assignment), Captain-only Live Map with Captain details, Orders, Merchants, Captains, Delivery Zones (Governorate → Area polygons + origin → destination routes), Merchant Pricing (merchant cards → that merchant's zone prices), Wallet recharge + ledger, Support contacts, **Settings** (`/admin/settings`) |
| Merchant Portal | `/merchant` | Single screen: Request Captain (searchable destination list + map pin → detected zone → fixed, read-only fee; required order value; optional customer name and phone), active orders, history |
| Merchant Settings | `/merchant/settings` | Read-only profile, business category, pickup location, zone prices, account, SHAHM support |
| Captain App (simulated phone) | `/captain` | Availability, eligible offers with countdown, accept (no reject), scheduled commitments with «بدء الذهاب للاستلام», staged delivery with «وصلت للمتجر», simulated trip GPS, history, wallet, support |

Demo credentials: `admin / admin1234`, `merchant1…merchant6 / demo1234`, `captain1…captain8 / demo1234`.
Each browser tab keeps its own sign-in (sessionStorage), so Admin, Merchant and Captain can be open side by side.

### Pricing model (Merchant Zone-Based Pricing Spec)

Admin maintains one central list of delivery zones (with aliases, no duplicates) and,
per merchant, enables zones with a fixed full delivery fee. The merchant searches for
the customer's place (OpenStreetMap) or taps the map; the zone is detected from the pin
using the zone boundaries, and the fee is shown read-only and locked onto the order at
confirmation (`pricingSnapshotAt`). Pricing is never distance-based.
If the fee changes while the form is open, the merchant must re-confirm the new fee.

The floating **أدوات العرض** (demo tools) button holds presenter-only controls:
reset data, offer policy, wallet threshold, GPS loss/reconnect, moving a Captain,
and the demo scenarios.

Open Admin, Merchant and Captain in **separate tabs of the same browser** — state
syncs between them via `localStorage`. It does not sync across devices.

## Architecture (SRS §13)

```
src/
  domain/          Pure entities & rules: types, geo (point-in-polygon, haversine),
                   money (integer fils), order state machine, eligibility, dispatch ranking
  application/     Use cases (Zustand + Immer store standing in for the backend),
                   queries (merchant + zone → fixed fee), session, hooks
  infrastructure/  Seed data
  shared/          UI primitives (one per file in components/ui/), logo & watermark, map components, formatting
  features/        auth / admin / merchant / merchants (category) / captain / support / demo
  app/             Routing and shell
```

UI components never own pricing, dispatch, wallet or transition rules — they call
use cases that return `Result` values. In production each use case becomes an
authenticated, server-validated API call (shared DB, PostGIS, realtime, push).

## Demo assumptions for open decisions

Each is labelled in the UI with its SRS decision ID and none is an approved rule:

| Decision | Prototype behaviour |
|---|---|
| O-001 pre-trip Captain location | Seeded/presenter-set "demo" positions, never shown as live |
| O-004 distance method | Straight-line (haversine) to the Merchant pickup |
| Dispatch (D-A93, 2026-12-02) | Starts at 3 km, never beyond 10 km, bounded batches, then the Admin queue. Batch size (3), three batches and 60 s are simulation values (open, D-P46) |
| O-006 private offer timeout | Configurable, default 60 s |
| FU §14.5–14.7 routes & area catalogue | Routes are records only (no pricing effect); governorates = Jordan's 12 |
| O-009 concurrent deliveries | One active delivery per Captain |
| Customer location | Place search (OpenStreetMap/Photon, O-018 provider open) or map tap; exact pin saved on the order; zone detected from the pin |
| Wallet eligibility | No wallet condition and no demo threshold (D-A85, 2026-12-02); negative floor open (D-P41) |
| Captain commission (D-A84) | 20% (Admin-editable) of the delivery fee, snapshotted per order, **no hold**, debited once at delivery in the browser demo ledger; recharge refused when the resulting balance would exceed 5.000 JOD. Production needs the server ([`docs/database/BUSINESS_TRANSACTIONS.md`](docs/database/BUSINESS_TRANSACTIONS.md)) |
| Cancellation (D-A91) | Merchant before the Captain's first arrival; Admin at any stage except delivered; never the Captain; no financial effect |
| O-032 broadcast disabled | Outstanding public offers withdrawn, orders return to queue |
| Rating (D-A86) | Admin's current rating /5, shown to the Captain, audited; notes internal |
| Delivery stages (D-A90) | Heading to pickup → «وصلت للمتجر» → «تم الاستلام» (no PIN) → «بدء التوصيل» → «تم التسليم»; the Captain has no reject/cancel |
| OPEN-FE-07 business categories | Proposed list (restaurant, café, retail, grocery, pharmacy, bakery, other); classification only; legacy records show «غير مصنّف» |
| OPEN-FE-03 / 05 / 06 | No password reset; Merchant settings are read-only; only Admin sets a Merchant's category |

Support contacts start **empty**: official details are pending from the Product Owner.
Typography uses Tajawal as a placeholder until the brand typography is supplied.
=======
# SHAHM | شهم — project documentation

Repository-level documentation (English; UI strings stay Arabic). Start here.

| Folder | Purpose |
|---|---|
| [`project/`](project/OVERVIEW.md) | [Overview](project/OVERVIEW.md), [repository map](project/REPOSITORY_MAP.md), [status](project/STATUS.md) |
| [`decisions/`](decisions/INDEX.md) | [Where decisions live](decisions/INDEX.md), [implementation alignment 2026-12-02](decisions/IMPLEMENTATION_ALIGNMENT.md), [open questions](decisions/OPEN_QUESTIONS.md) |
| [`database/`](database/README.md) | Proposed PostgreSQL design: schema, dictionary, constraints, transactions, read models, evolution, text ERD, **editable ERD R3 in [`database/erd/`](database/erd/README.md)**, R2 baseline |
| [`backend/`](backend/README.md) | What exists (nothing runnable), approved architecture, proposed API contracts, authorization/sessions, realtime |
| [`frontend/`](frontend/README.md) | [Web portals](frontend/web/README.md) and the [Captain app index](frontend/mobile/README.md) |
| [`quality/`](quality/VERIFICATION.md) | Verification log (commands and results) |
| [`changes/`](changes/CHANGELOG.md) | Changelog and one dated task record per task (latest: [areas and captains](changes/2026-12-02-areas-and-captains.md)) |

## Single-reference policy (D-A99)

- The **only approvals register** is [`mobile_frontend/docs/decisions/ARCHITECTURAL_DECISIONS.md`](../mobile_frontend/docs/decisions/ARCHITECTURAL_DECISIONS.md). It covers the whole project.
- Flutter docs stay in [`mobile_frontend/docs/`](../mobile_frontend/docs/README.md). They are not copied here.
- Each change updates, in the same task: the decision (when one changes), the owning document, the implementation status, [`changes/CHANGELOG.md`](changes/CHANGELOG.md) and [`quality/VERIFICATION.md`](quality/VERIFICATION.md). Database changes also update [`database/EVOLUTION.md`](database/EVOLUTION.md) and the dictionary/ERD.
- Record Planned / Implemented / Verified / Blocked separately. Never describe an old run as a new test.

## Standing documentation workflow (D-A102, owner 2026-12-02)

1. **Before every behaviour-changing task** read this index, the owning documents, the approvals register and the applicable project instructions (`web_frontend/CLAUDE.md`, `mobile_frontend/CLAUDE.md`). Use the current files, not memory or an earlier summary.
2. Identify the governing rules and their status. A new explicit owner instruction supersedes an older rule within its scope; stale docs are not a reason to refuse it.
3. **Every owner rule change** is recorded in the register in the same task: date, source, previous rule, new rule, scope, superseded IDs. Keep the old entry, marked superseded. Use the next free ID.
4. Keep proposals, implementation choices and open questions separate from approvals.
5. Update the owning docs, implementation status, changelog and verification evidence with the code. Database changes also sync schema, dictionary, constraints, the editable ERD in [`database/erd/`](database/erd/README.md) and [`database/EVOLUTION.md`](database/EVOLUTION.md). Record mobile impact in [`mobile_frontend/docs/project/PROJECT_STATUS.md`](../mobile_frontend/docs/project/PROJECT_STATUS.md).
6. Save one actual dated `.md` task record per task under this lowercase `docs/changes/` folder (never a second `Docs/` tree) and link it from the changelog. A chat reply is not a record.
>>>>>>> 7fd2e890ccddfe98185d709525baf6a62bdd15fd
