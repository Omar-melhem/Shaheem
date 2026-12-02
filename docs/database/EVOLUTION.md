# Evolution of the database design

Nothing here has been executed: there is no SQL, no EF Core migration and no database. Each entry changes the **proposal**.

## 2026-12-02 — alignment with the owner decisions (this repository's first database docs)

Baseline: R2 of 2026-12-01 ([`baseline-R2-2026-12-01/`](baseline-R2-2026-12-01/README.md)): 32 storage tables, 6 read models, 299 columns, 63 FKs.

| Change | Reason |
|---|---|
| **Added** `accounts.captains.admin_notes text NULL` | The Admin UI already stores internal notes; they must stay internal (D-A86) and never enter Captain/Merchant DTOs or audit `changes` |
| **Added** `reference.areas.aliases text[] NOT NULL DEFAULT '{}'` | The Admin areas UI keeps aliases/spellings for search and duplicate checks (D-A95). `text[]` is the simple option; a separate table is only justified if indexed alias search or per-alias constraints are proven necessary |
| **Added** `reference.areas.admin_notes text NULL` | Internal notes shown in the areas UI |
| **Clarified** `finance.wallet_recharges`: ceiling = resulting balance ≤ 5,000 fils, checked under the wallet lock; no table CHECK | D-A84 binding examples; existing over-cap balances stay valid |
| **Clarified** partial unique indexes for live assignments, commitments, commission debits and recharge credits | Concurrency guarantees cannot rely on the UI ([`RELATIONSHIPS_AND_CONSTRAINTS.md`](RELATIONSHIPS_AND_CONSTRAINTS.md)) |
| **Clarified** `orders.pickup_arrived_at` is set once under the order lock and never cleared | D-A90/D-A91 race rule |
| **Clarified** `readmodels.captain_delivery_statistics.earnings_fils` is net and NULL when a snapshot is missing | D-A84 (resolves D-P36) |
| **Unchanged, flagged** `auth.users.normalized_username UNIQUE` does not reserve names forever | D-P45 |
| **Unchanged, flagged** commission snapshot write point | D-P47 |
| **No table added or removed.** Count stays 32 + 6 | No proven need |

R2 → this version, net: +3 columns, 0 tables.

### How the generated docs were produced

`DATA_DICTIONARY.md` and `diagrams/ERD.md` were generated from `baseline-R2-2026-12-01/schema_R2_REFERENCE.json` with the additions listed above (a small Python script run once in this task; the additions table lives in the script's `ADDITIONS` map). When the design changes, update the additions/JSON-derived content and the ERD together, then record the change here.

## 2026-12-02 (later) — R3 editable ERD adopted; area bundles

Source: owner handoff `SHAHM_AREAS_CAPTAINS_2026-12-02` (R3). Stored at [`erd/`](erd/README.md) (owner-designated location; checksums verified).

| Change | Reason |
|---|---|
| **Adopted** `erd/SHAHM_DATABASE_ERD_2026-12-02_R3.drawio` as the current editable ERD | Owner designation; R2 stays as history |
| **Reconciled, no change** — R3's three additions (`areas.aliases`, `areas.admin_notes`, `captains.admin_notes`) were already in this design | Not new business decisions; counts unchanged (32 + 6, 63 FKs, 302 fields) |
| **Documented** «إضافة حزمة مناطق» (D-A100): ordinary `reference.areas` rows + one audit event; command idempotency via `idempotency_records` (`target_order_id = NULL`) and a plan fingerprint | No bundle table needed ([`BUSINESS_TRANSACTIONS.md`](BUSINESS_TRANSACTIONS.md)) |
| **Clarified** `captains.rated_by_user_id` / `rated_at` change only when the rating value changes; a notes-only edit may write an audit event "notes changed" without the text | D-A101 |

Net: +0 columns, 0 tables.

## Implementation status

| Item | Status |
|---|---|
| PostgreSQL schema / migrations | Not started (no Web API project) |
| Seed/reference data | None; the owner enters governorates/areas manually (no official list invented) |
| Legacy data migration (web prototype localStorage → DB) | Not applicable yet; the prototype's saved data is browser-only demo data |
