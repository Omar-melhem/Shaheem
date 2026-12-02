# SHAHM ERD R3 — scope and changes

Date: 2026-12-02, Asia/Amman. **Proposed design only; no SQL or application code changed by preparing this package.**

## Baseline

The supplied Desktop `.drawio` was confirmed byte-for-byte identical to archived R1: 33 storage tables, 245 stored columns, 63 FKs, 6 read models with 55 fields, 11 pages.

This R3 revision is generated from the existing R2 structured baseline, with the three additions already recorded in the project's 2026-12-02 database documentation and the owner's new area-bundle interaction. The Desktop original and historical R2 are preserved.

| Revision | Storage tables | Stored columns | Read models | Read fields | Total fields | FKs |
|---|---:|---:|---:|---:|---:|---:|
| R1 supplied | 33 | 245 | 6 | 55 | 300 | 63 |
| R2 baseline | 32 | 247 | 6 | 52 | 299 | 63 |
| R3 current | 32 | 250 | 6 | 52 | 302 | 63 |

## Structural changes already in R2, carried into R3

- Replace the proposed mandatory `reference.cities` layer with `reference.governorates`; add `areas.governorate_id` and `parent_area_id`. Root areas and subdivisions share one table. Same-governorate parentage and approved depth require enforcement.
- Remove the proposed `accounts.merchant_users` link table and add `accounts.merchants.user_id UNIQUE NOT NULL`, linked to shared Identity. Each branch is independent.
- Make `merchant_pickup_locations.merchant_id` unique for one current pickup point per independent branch. Historical order snapshots remain independent.
- Replace Captain's proposed `work_city_id` with optional `work_governorate_id`; this does not approve a new geographical eligibility restriction.
- Add `captains.admin_rating`, `rated_by_user_id`, `rated_at`. All are absent before rating and populated together for a value; zero is valid and differs from absent. No per-trip rating table.
- Add `orders.pickup_arrived_at`; the first arrival is retained across reassignment and ends Merchant cancellation rights. Arrival events carry actor and assignment.
- Add `system.audit_events.changes` for sanitized before/after values.
- Update read models: current rating instead of average/count, net delivery earnings, one Merchant login, first-name-only Merchant Captain projection and pickup-only location access.
- Preserve no-PIN, no-hold, once-at-delivery commission debit, resulting-balance recharge ceiling, scheduled button start and immutable history rules.

These are changes to the design, not instructions to delete historical City/boundary/assignment/financial data from a running system.

## Three columns added after R2

| Table | Field | Type | Null | Purpose |
|---|---|---|---|---|
| `reference.areas` | `aliases` | `text[]` | No; default empty array | Alternate names/spellings for search and contextual collision checks; not the English translation |
| `reference.areas` | `admin_notes` | `text` | Yes | Internal area/subdivision notes |
| `accounts.captains` | `admin_notes` | `text` | Yes | Internal Captain notes; never Captain/Merchant read data or rating audit payload |

These columns were already proposed in root database docs. R3 synchronizes the editable drawing and JSON with those docs. They add no new FK.

## New owner request: area bundle

One governorate → repeated root-area cards → optional subdivisions → «إنشاء» opens review → «تأكيد الإنشاء» writes records. Replace the old visible textarea import workflow with «إضافة حزمة مناطق».

The bundle is an operation and an unsaved UI draft, not a stored business entity. It creates ordinary `reference.areas` rows. Confirmed existing matches are reused without overwriting existing metadata. Creation does not add Merchant coverage or pricing. Subdivision does not remove its parent or reassign its history.

R3 adds notes to `areas`, `audit_events` and `idempotency_records` documenting this operation. Full UI and validation acceptance criteria are in the Claude prompt. Preview is write-free; confirmation rechecks the plan, preserves atomic behavior and uses a stable operation identity.

## Screenshot-to-storage mapping

| Screen / fact | Existing owner | ERD consequence |
|---|---|---|
| Governorate | `reference.governorates` | Reuse catalogue |
| Root area / subdivision | `reference.areas`, `parent_area_id` | One self-related table, no table per level |
| Area aliases / notes | `areas.aliases`, `areas.admin_notes` | Three-column update above includes these two |
| Area activation | `areas.is_active` | Existing column |
| Counts of children / merchants / orders | Queries over areas / coverage / orders | Derived; no counters added as independent facts |
| Captain full name | `accounts.user_profiles.full_name` | No duplicate full name column in captains |
| Captain phone | `accounts.captains.phone_number` | Existing text column |
| Username and password handling | `auth.users.username`, normalized name, Identity hash | No password column in captains; existing password is never returned to edit form |
| Captain account activation | `auth.users.is_active` plus audit/session handling | No duplicate suspension flag; active-trip policy remains separate |
| Availability / latest location | `tracking.captain_availability`, `captain_latest_locations` | Existing records; no full path archive |
| Current rating / Admin notes | `accounts.captains` plus `system.audit_events` | R2 rating metadata plus R3 notes |
| Balance / recharge | `finance.wallets`, `wallet_recharges`, `wallet_entries` | Existing transaction model; no table per entry-point dialog |
| Completed deliveries / earnings | Orders, completing assignments, saved commission snapshots | Derived reads; no editable Captain totals |

## Constraints and remaining design work

Business ownership checks, same-governorate composite relationships, no hierarchy cycles, one live assignment per order/Captain, one debit per completion and one credit per recharge remain required. The 63 drawn FK relationships summarize the baseline; they do not replace composite constraints or transaction specifications.

The area-name normalization/index implementation still needs reconciliation when producing migrations: root constraints documentation mentions a normalized generated name, while the baseline dictionary does not yet declare that physical column. R3 does not silently add a fourth column or claim executable SQL completeness. Scoped duplicate checks and same-parent name matching remain mandatory.

Permanent username never-reuse is approved, but its storage mechanism is still open. Monthly fixed/sliding expiry, dispatch historical-policy snapshots/parameters, commission snapshot timing, financial correction of delivered orders and retention remain open. No new tables were invented to settle these policies.

The current prototype refuses Captain deactivation during an active delivery. The Claude prompt preserves and explains that behavior instead of inventing an operational exception. Screenshot 7 by itself does not settle all active-trip suspension rules.

## Reproduce and inspect

Run `python3 build_drawio.py` in this directory to regenerate the same editable diagram from `schema.json`. The generator updates all repeated table definitions and emits `verification.json`. Use `validate_delivery.py` for additional consistency checks.

Tables, fields and connectors are native editable draw.io objects. Audit FKs are present on a layer hidden by default. REF tables on detail pages are references to the same table, not additional storage. Layout and verification limits are recorded in `verification.json` and `README.md`.
