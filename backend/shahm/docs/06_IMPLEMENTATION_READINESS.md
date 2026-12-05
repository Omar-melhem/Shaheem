# Preparation checklist · First Backend slice

**Study and planning only.** Propose implementation work for owner approval. The proposed order is a runnable infrastructure skeleton, a minimal merchant-to-admin flow, then a measured load and restoration baseline. The detailed review below gives acceptance criteria for later work.

## Establish the repository baseline

At the inspection snapshot, `merge/yousef-omar` was at `e417ea9`. `origin/main` and the working branch differed by 2/21 commits based on the local references. Local `LoginBrand.tsx` edits and the untracked nested `shahem/` repo were visible. `backend/` was not an implemented API; the nested .NET project was a console scaffold. Prototype web tests reported in Claude's review covered local behavior, and Flutter results quoted from project verification were not rerun in that review. Inspect the actual working tree before reporting current status or making a plan. Do not overwrite local edits or treat prototype `localStorage` credentials and workflow state as backend truth.

The design rules for pricing follow D-A95. `de2163a` on `main` was documented as copying coverage and changing the target price set, so the discussion favored a review of selective filter improvements. Use a concrete file/test comparison if integration is in a later task. CI may protect that integration once authorized. Do not infer equivalent content solely because commit histories are combined. [Branch review evidence](studies/reviews/02_DISCUSSION_REPLY_CLAUDE.md) · [Git merge strategy](https://git-scm.com/docs/merge-strategies#_merge_strategies)

## Propose three separately verifiable stages

| Stage | Scope for an approved implementation task | Acceptance evidence |
|---|---|---|
| 1. Runnable skeleton | One project in the agreed backend path, module boundaries, EF Core/Npgsql/Identity wiring for the approved slice, configuration validation, test host, Health and OpenAPI, CI proposal and targeted first migration design. | Real PostgreSQL/PostGIS integration fixture can initialize the migration, verify schema/extension presence and validate key constraints. Architectural checks reject a private cross-module store/foreign tracked entity and separate read/write contexts. No backend endpoint is claimed until tested. |
| 2. First working vertical slice | Seeded Merchant session in an isolated environment → list eligible priced destinations → create an order → persist snapshot → Merchant/Admin read their appropriate view. | 201 from valid creation; wrong merchant gets the project’s protected response; same authorized key/payload after a lost reply gives one order; changing current prices leaves the old receipt unchanged; invalid destination/coverage/price is refused. If C6 is adopted, exercise re-review at a changed price and verify no order exists until new confirmation. |
| 3. Load and recovery baseline | Repeatable mix of reads and writes from the built slice, database restore drill, API/outbox metrics. Later include dispatch, location samples, re-connect fanout, session revocation and wallet races when those are implemented. | Capture timings, throughput, errors, pool wait, query plan evidence, scaling trigger and measured restore time. Compare same load for alternative hosting shapes. Publish a dated evidence record after authorization. |

Choose first migration tables based on the approved runtime scope. The earlier technical sketch includes selected Identity/session tables and stock Identity auxiliaries, profile/merchant/pickup, catalogue, coverage/pricing, orders/events, and the subset of system tables used by the slice. Confirm need and ordering for Outbox. Leave Captain tracking, Dispatch batches, scheduled commitments and Finance tables for their reviewed slices unless a specific dependency requires them. The full 32-table ERD is a design reference, not permission to create all tables in one migration. If the first auth path is real or externally reachable, resolve D-P44/D-P53 before release. D-P45 governs production creation/rename. A local seed-only smoke path can prove database/API wiring without claiming the open identity choices are settled.

## Acceptance matrix for later authorized work

| Risk | Test design | What failure means |
|---|---|---|
| Wrong order/merchant scope | Two tenants, one request via foreign JWT. Include read, cancel and late tracking authorization. | Tenant separation failed even if UI hides the row. |
| Repeated create | Same `Idempotency-Key` and same body on concurrent requests, then same key with changed body. Simulate response lost after commit. | More than one order/replay record, wrong authorization, or same-key mismatch not rejected. |
| Read vs write authority | Read projection must use `IReadDb`; actual orderability uses owner contracts in a scoped command transaction. | A stale snapshot or projection can decide money/authorization. |
| Area key mismatch | Reuse the 103 design fixtures, test Arabic conventions and collision scope across roots/parents, include actual data. Compare PostgreSQL SQL, TypeScript and server implementation. | Duplicate behavior diverges or migration introduces collisions. |
| Financial and state atomicity | PostgreSQL parallel acceptance; arrival vs cancellation; dispatch expiry; completion/recharge races; fault before commit after a SQL write. | Duplicate live assignment, changed first-arrival time, partial order/ledger/outbox, or duplicate financial effect. |
| Outbox claim and replay | Two workers on one set, stale lease completion attempts, crash after send/before mark, retry with same event ID. | Both workers can finish the row, duplicates cause a second business action, or recovery stalls. |
| Session/GPS privacy | Revoke on one API replica while another holds a hub connection. Change assignment or pick up, inject old GPS frames and reconnect. | Unauthorized subscription, post-pickup visibility or stale sample granting eligibility. |
| Ledger reload/settlement | Compare signed ledger sum to wallet; test over-cap legacy state and resulting ceiling; replay completion after key expiration. | Balance drift, a second debit, or improper handling of historical data. |
| Backup and provider failure | Restore a disposable dataset and prove read/create boundary. Route provider outage and FCM/SignalR outage after transaction. | Data or access not recoverable at expected point; unrelated provider failure rolls back business state. |

No full backend integration tests, SQL migrations, or provider credentials were run or verified as part of the diagram work. Structural checks passed, and the separate Node fixture test used the web normalization expression and SQL-derived whitespace/letter rules. The canonical PostgreSQL candidate still needs real execution. See the [verification file](evidence/design_verification.json) and [normalization check](evidence/normalization_verification.json).

## Questions to surface in the readiness reply

- Which repository base and approved worktree approach preserve current local changes? What exact files belong to the first small PR?
- Is the first slice synthetic/internal only, or real sign-in and user data? What unresolved identity/auth rules are truly needed for that environment?
- Is the latest R4.1 design intended for the repository documentation, and where should its diagram package and change record live? Resolve any rule drift with the owner before folding it into canonical docs.
- Can the first slice show an internal operational reference without committing public order-number format? What deliberate request/response contract is chosen if price changes mid-flow?
- Which open decisions block only later slices? Keep D-P46, D-P47, Captain realtime comparison, retention and hosted HA decisions visible without expanding initial scope.
