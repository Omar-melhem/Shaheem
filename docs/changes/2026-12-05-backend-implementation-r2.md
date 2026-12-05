# 2026-12-05 — Backend R2: Catalogue, Merchants, coverage/pricing, Captain administration

Source: owner task `SHAHM_IMPLEMENT_BACKEND_AND_POSTGRESQL_FOR_CLAUDE.md`.

- Scope: code, migrations, tests and documentation.
- Nothing is committed, pushed or deployed. No remote database was touched.
- All data is synthetic and lives in disposable local databases.

> **Status: partial.** Slices 1 and 2 are implemented and verified locally. Slices 3–6 are **not started** in this change (see [Not done](#not-done-in-this-change)).

## 1. Baseline (before any change)

| Item | Value |
|---|---|
| Branch / `HEAD` | `merge/yousef-omar` / `488c579` ("Backend Create & Update", contains Auth R1) |
| Uncommitted work kept unchanged | **Staging:** `TeamAccess.cs`, `appsettings.Staging.json`, Dockerfile, runtime grants, token script, Staging/TeamAccess tests, plus edits to 6 source files. **Docs alignment:** [`2026-12-05-backend-docs-alignment.md`](2026-12-05-backend-docs-alignment.md). **Diagrams:** [`2026-12-05-backend-diagrams.md`](2026-12-05-backend-diagrams.md) |
| Nested `shahem/` repository | Untracked, unchanged, out of scope |
| Migrations | One: `20261204204606_AuthIdentityR1` (16 application tables + history) |
| Implemented routes | Auth R1: login, refresh, logout, me, Admin create Captain, password reset, account status |
| Tests at baseline | **78 passed / 0 failed / 0 skipped** (66 `[Fact]`/`[Theory]`), run against the PostGIS test target below in 6.4 s |
| The two existing PostgreSQL instances | Port 5432 (not ours) and the owner's cluster on `127.0.0.1:55432` (`shahm_local`, 1 Admin). **Neither was touched** |

### PostGIS test target (owner-approved 2026-12-05)

| Item | Value |
|---|---|
| Image | `postgis/postgis:18-3.6` |
| Digest | `sha256:4a43e3c3e5d55b9208240fc71db543b79c638766280c625a425bd0a2390989c4` |
| Platform | `linux/amd64` (emulated on Apple Silicon); `--platform linux/amd64` used for both pull and run |
| Container | `shahm-pg-postgis-test`, bound to `127.0.0.1:55433` → 5432, superuser `shahm_test`, trust authentication (loopback only) |
| Versions | PostgreSQL 18.6 (Debian), PostGIS 3.6.4; extensions `unaccent` 1.1 and `btree_gist` 1.8 also available |
| PostGIS check | `CREATE EXTENSION postgis` succeeded in a scratch database; `ST_Distance` between two Amman points returned about 3045 m |
| Test environment | `SHAHM_TEST_POSTGRES="Host=127.0.0.1;Port=55433;Username=shahm_test;Database=postgres"`. Each test class creates and drops its own `shahm_it_<random>` database |

The Homebrew cluster from `local-postgres.sh` has no PostGIS. Local runtime setup is documented in [`../backend/LOCAL_DEVELOPMENT.md`](../backend/LOCAL_DEVELOPMENT.md#postgis-test-target-docker).

### Sources

- Approvals register `mobile_frontend/docs/decisions/ARCHITECTURAL_DECISIONS.md`: D-A53–D-A56, D-A62, D-A86, D-A87, D-A94, D-A95, D-A97, D-A100, D-A101, plus the open D-P items.
- R4.1 package `backend/shahm/docs/`: `schema.json`, `reference/API_CATALOG.md` and `reference/AREA_NAME_NORMALIZATION_R4_1.md`.
- Web domain files, used for behavioural parity only and not changed: `web_frontend/src/domain/{types,regions,phone}.ts` and `web_frontend/src/features/merchants/categories.ts`.
- The owner-designated conversation link **could not be read** (empty "Shared chat" page). The local handoff and register were used instead, as in the previous tasks.

## 2. Conventions: target design → source

R4.1 names controllers and a `CommandExecutor`. The repository uses Minimal API endpoint classes and `IdempotentCommandRunner` (finding c), and this change extends those.

| R4.1 target | Implemented as |
|---|---|
| `AdminCatalogueController`, `AdminAreasController` | `Modules/Catalogue/Features/CatalogueEndpoints.cs` (class `CatalogueEndpoints`: governorates, areas, categories) and `AreaBundleEndpoints.cs`; shared name logic in `Modules/Catalogue/Infrastructure/AreaNames.cs` |
| `AdminMerchantsController`, `MerchantAccountController` | `Modules/Accounts/Features/Merchants/MerchantEndpoints.cs` (classes `AdminMerchantEndpoints`, `MerchantAccountEndpoint`) |
| `PricingController` | `Modules/Pricing/Features/PricingEndpoints.cs` (class `PricingEndpoints`: `MapAdmin` for pricing, coverage and copy; `MapMerchant` for destinations) |
| `AdminCaptainsController` (read/update/rating) | `Modules/Accounts/Features/Captains/CaptainEndpoints.cs` (class `AdminCaptainEndpoints`; the existing `CreateCaptainEndpoint` is unchanged) |
| `CaptainProfileController` | Same file, class `CaptainProfileEndpoint` |
| `CommandExecutor` | `Platform/Idempotency/IdempotentCommandRunner` (one transaction, idempotency record, replay header) |
| Merchant identity creation | `Modules/Identity/Contracts/IAccountProvisioning` (writes `auth.username_reservations`) |
| `PageResult<T>` | Plain JSON arrays for these small Admin lists. Pagination is deferred until volumes need it (recorded difference) |
| `idempotency_payload_mismatch` | Kept as R1 `409 idempotency_conflict` (finding d) |

## 3. Prioritized implementation matrix

Status legend:
- **done**: implemented and tested in this change.
- **guarded**: deliberately blocked by an open decision.
- **not started**: outside what this change reached.

Path notes:
- All routes are under `/api/v1`.
- **Mig** gives the migration a route depends on:
  - R1 = `20261204204606_AuthIdentityR1`;
  - R2 = `20261205130632_CatalogueMerchantsPricingR2`.

### Slice 1: Catalogue, Merchant provisioning, coverage and prices

| # | Operation | Decisions | Module | Endpoint / DTO | Tables and constraints | Mig | Acceptance check | Blocking open decision | Status |
|---|---|---|---|---|---|---|---|---|---|
| 1.1 | List, get, create and update governorates | D-A94 | Catalogue | `GET/POST /admin/governorates`, `GET/PATCH /admin/governorates/{id}` → `GovernorateDto` | `reference.governorates` (`ck_governorates_name_not_blank`) | R2 | Admin only; audited create/update; deactivation keeps history | — | done |
| 1.2 | List, get, create and update areas and subdivisions (aliases, notes) | D-A94, D-A95 | Catalogue | `GET /admin/areas?governorateId=`, `GET/PATCH /admin/areas/{id}`, `POST /admin/areas` → `AdminAreaDto` | `reference.areas`: generated `normalized_name` via `reference.normalize_area_name`; E1 `uq_areas_scoped_normalized_name` (NULLS NOT DISTINCT); E3 `uq_areas_id_governorate` + `fk_areas_parent_within_governorate`; `ck_areas_not_own_parent`; one level enforced by trigger `trg_areas_single_level` | R2 | Sibling-scoped duplicate → `409 area_name_conflict`; alias collisions refused; subdivision of a subdivision refused | E2 (diacritics/tatweel) stays open: the key keeps them | done |
| 1.3 | Area bundle preview and confirm | D-A100 | Catalogue | `POST /admin/areas/bundles/preview` → `AreaBundlePlan`; `POST /admin/areas/bundles` → `AreaBundleReceipt` | Same as 1.2; one transaction | R2 | Preview writes nothing; confirm re-validates and writes all or nothing; changed catalogue → `409 preview_outdated`; reuse unchanged; alias-only, ambiguous, repeated and blank entries are errors | — | done |
| 1.4 | Merchant categories: seed and read | Owner rule 2026-11-27 (web source; no register ID) | Catalogue | `GET /admin/merchant-categories` → `MerchantCategoryDto[]` | `reference.merchant_categories` (code PK, `uq_merchant_categories_sort_order`); four selectable codes seeded in order, six legacy codes seeded as not selectable | R2 | Idempotent seed (`ON CONFLICT DO NOTHING`); create/edit refuses non-selectable codes; existing legacy code and null preserved on unrelated edits | Category create/edit routes stay **design-only** | done (read only) |
| 1.5 | Create Merchant (identity + Merchant + pickup) | D-A53, D-A94, D-A97 | Accounts (+ Identity port) | `POST /admin/merchants` → `AdminMerchantDto`, `Location` → `GET /admin/merchants/{id}` | `accounts.merchants` (`uq_merchants_user`, `fk_merchants_category`, `ck_merchants_store_phone`); `accounts.merchant_pickup_locations` (`geography(Point,4326)`, `ck_merchant_pickups_not_null_island`, `ck_merchant_pickups_coordinates`, `uq_merchant_pickups_merchant`, E4 `uq_merchant_pickups_id_merchant`); `auth.username_reservations` | R2 | One transaction; gated like Captain creation except under the `staging` profile, where it is never mapped (the Staging authorization covers Captains only); reserved username → 409; (0,0) refused; inactive area refused | D-P45 (reservation mechanism) stays open; gate and scopes unchanged | done |
| 1.6 | List, get and update Merchants; update pickup | D-A94 | Accounts | `GET /admin/merchants`, `GET/PATCH /admin/merchants/{id}`, `PATCH /admin/merchants/{id}/pickup` | as 1.5 | R2 | Merchant activity separate from login activity; legacy category kept unless explicitly replaced by a selectable one | — | done |
| 1.7 | Merchant reads its own account | D-A53, D-A94 | Accounts | `GET /merchant/account` → `MerchantAccountDto` | as 1.5 | R2 | Ownership from the session's user id only; Admin/Captain → 403 | — | done |
| 1.8 | Pricing view and set price | D-A95 | Pricing | `GET /admin/merchants/{id}/pricing` → `MerchantPricingView`; `PUT /admin/merchants/{id}/pricing/{areaId}` → `PricingRowDto` | `pricing.merchant_area_prices` (PK merchant+area, `ck_merchant_area_prices_fee_positive`, `ck_merchant_area_prices_fee_step` = multiple of 500 fils) | R2 | Unified counters; price independent of coverage; no subdivision inheritance | — | done |
| 1.9 | Coverage: enable/disable, select all, clear all | D-A95 | Pricing | `PUT /admin/merchants/{id}/coverage` → `CoverageReceipt` | `pricing.merchant_area_coverage` (PK merchant+area) | R2 | Select all = every active catalogue destination, adds no prices; clear all keeps prices | — | done |
| 1.10 | Price copy preview and confirm | D-A95 | Pricing | `POST /admin/merchants/{targetId}/pricing/copy/preview` → `PricingCopyPlan`; `POST .../pricing/copy` → `PricingCopyReceipt` | as 1.8 | R2 | Source ≠ target; preview writes nothing; confirm checks the plan version; independent rows; coverage never changed; audited | — | done |
| 1.11 | Merchant orderable destinations | D-A95, D-A87 | Pricing | `GET /merchant/destinations` → `MerchantDestinations` | reads 1.2, 1.5, 1.8, 1.9 | R2 | Needs active Merchant, valid active pickup, active area chain, coverage and an active positive price; blockers computed, never stored | — | done |

### Slice 2: Captain administration and own profile

| # | Operation | Decisions | Module | Endpoint / DTO | Tables | Mig | Acceptance check | Blocking open decision | Status |
|---|---|---|---|---|---|---|---|---|---|
| 2.1 | Admin Captain list and detail (`Location` target) | D-A86, D-A101 | Accounts | `GET /admin/captains`, `GET /admin/captains/{id}` → `AdminCaptainDto` / `AdminCaptainDetailDto` | R1 tables | R1 | Detail resolves the create `Location`; no credential fields; notes only on the Admin detail | — | done |
| 2.2 | Edit Captain profile (name, phone, username) without password | D-A101, D-A97 | Accounts (+ Identity) | `PATCH /admin/captains/{captainId}` → `AdminCaptainDetailDto` | `auth.users`, `auth.username_reservations`, `accounts.user_profiles`, `accounts.captains` | R1 | Rename keeps the old reservation and reserves the new name atomically; another user's reserved name → 409; password never read or written | D-P45 stays open | done |
| 2.3 | Set rating and notes | D-A86, D-A101 | Accounts | `PUT /admin/captains/{captainId}/rating` → `AdminCaptainDetailDto` | `accounts.captains` (`numeric(3,2)`, R1 checks) | R1 | 0 is a value; `ratedAt`/`ratedBy` change only when the value changes; notes-only change audited without the text | — | done |
| 2.4 | Captain reads own profile | D-A86, D-A87 | Accounts | `GET /captain/profile` → `CaptainProfileDto` | R1 tables | R1 | Shows the rating, never the notes; Captain only | — | done |
| 2.5 | `work_governorate_id` | R4.1 (needs confirmation) | Accounts | — | `accounts.captains.work_governorate_id` | — | — | Requirement not confirmed (R4.1 note) | **guarded**: stays deferred |

### Slices 3–6

| # | Operation | Decisions | Module | Tables | Blocking open decision | Status |
|---|---|---|---|---|---|---|
| 3.x | Merchant order create, own list and detail, cancel; scheduled commitments | D-A56, D-A61, D-A91, D-A92, D-A95 | Orders | `orders.orders`, `orders.order_assignments`, `orders.order_status_history`, `system.idempotency_records.target_order_id` | C6 (price reconfirmation API), D-P49 (commitment edge cases), E5 exposure | not started |
| 4.x | Availability, location ingest, dispatch rounds, offers and acceptance, tracking | D-A57, D-A60, D-A93, D-A96, D-A98 | Tracking, Dispatch | `tracking.captain_latest_locations`, `dispatch.*` | D-P46 (round parameters), E8/C7 (late samples), private offer duration check | not started |
| 5.x | Recharge, completion with commission debit, wallet entries | D-A84, D-A85, D-A56 | Finance | `finance.wallet_entries`, `finance.recharges`, commission snapshot | **D-P47 gates the first commission-snapshot write**; D-P48 (delivered corrections) | not started |
| 6.x | Outbox, SignalR, FCM, generated clients | D-A55, D-A72 | Platform | `system.outbox_messages` (E7 lease pair) | D-P52 (Admin alerts) | not started |

## 4. Carry-forward findings (a–e)

| Finding | Outcome |
|---|---|
| **(a) Bootstrap reservation wording** | Fixed in [`AUTHORIZATION_AND_SESSIONS.md`](../backend/AUTHORIZATION_AND_SESSIONS.md#configured-values-per-environment) (§4 table), [`IMPLEMENTATION_STATUS.md`](../backend/IMPLEMENTATION_STATUS.md#capabilities), [`STAGING_RENDER.md`](../backend/STAGING_RENDER.md), the D-P45 row of [`OPEN_QUESTIONS.md`](../decisions/OPEN_QUESTIONS.md) and [`diagrams/README.md`](../backend/diagrams/README.md). They now separate three paths. (1) The offline `bootstrap-admin` command always writes one reservation, in every profile. (2) HTTP Captain creation is gated: `local-test`, Staging only with the provisioning authorization, elsewhere only with the D-P45 reference. (3) HTTP Merchant creation is gated the same way, except that it is **never mapped under the `staging` profile**. Captain renames keep the old reservation and reserve the new one. Regression test: `PlatformTests` asserts the bootstrap writes exactly one reservation. **Scope fix found during the docs sync:** the first R2 draft mapped `POST /admin/merchants` whenever the account provisioning switch was on, so the Captain-only `StagingProvisioningAuthorization` would also have enabled Merchant creation in Staging. That widened a documented scope. `AuthOptions.MerchantProvisioningEnabled` now excludes the `staging` profile. Tests: `StagingPolicyValidatorTests` (option values) and `StagingProvisioningScopeTests` (real Staging host with the authorization: Captain `post` present, Merchant `post` absent). The gate values and the authorization scopes are otherwise unchanged |
| **(b) Merchant categories** | Seeded idempotently in order: 4 selectable codes, then 6 legacy codes marked not selectable. Read: `GET /admin/merchant-categories` (Admin). Legacy codes and NULL are preserved on edits that leave the category unchanged; a new value must be selectable. No effect on pricing, dispatch or eligibility. Create/edit stays design-only. The dated source (owner, 2026-11-27, `web_frontend/src/domain/types.ts`) and the register discrepancy are recorded in [`OPEN_QUESTIONS.md` → Register discrepancies](../decisions/OPEN_QUESTIONS.md#register-discrepancies-recorded-not-decisions), without a decision ID |
| **(c) Conventions** | Minimal API endpoint classes and `IdempotentCommandRunner` (mapping in §2). Merchant creation and Captain renames go through the Identity-owned `IAccountProvisioning` (new `RenameAsync`, `SetFullNameAsync`) and `auth.username_reservations`. A rename keeps the old reservation and reserves the new name in the same transaction (`CaptainAdminTests`). D-P45 stays open |
| **(d) Errors and `Location`** | `409 idempotency_conflict` kept. `GET /admin/captains/{captainId}` now resolves the create `Location`. It returns no credentials. Notes appear only on that Admin detail, never in the list or the Captain's own profile (`CaptainAdminTests`) |
| **(e) ERD precision** | The generator reads `format_type`. The R1 diagram was regenerated from an R1-only database; the diff is exactly one cell (`admin_rating : numeric` → `numeric(3,2)`). The new R2 diagram was generated the same way |

## 5. Implementation notes

**Migration** `20261205130632_CatalogueMerchantsPricingR2` (additive; R1 migration and SQL untouched):
- Schemas `reference` and `pricing`.
- The `postgis` extension.
- Functions `reference.normalize_area_name` (R4.1 normalization; IMMUTABLE, backs the stored generated `normalized_name`) and `reference.areas_enforce_single_level` with trigger `trg_areas_single_level`.
- 7 tables, 14 FKs (all RESTRICT), and the category seed.
- Down drops everything it created (tested).
- Reviewed SQL: `backend/shahm/Platform/Persistence/Migrations/sql/CatalogueMerchantsPricingR2.idempotent.sql`, generated with `dotnet ef migrations script AuthIdentityR1 CatalogueMerchantsPricingR2 --idempotent` (BOM stripped).
- Schema docs: [`SCHEMA.md`](../database/SCHEMA.md#implemented-subset--migration-cataloguemerchantspricingr2-2026-12-05-localtest), [`DATA_DICTIONARY.md`](../database/DATA_DICTIONARY.md#implemented-r2-cataloguemerchantspricingr2--differences-from-the-design), [`RELATIONSHIPS_AND_CONSTRAINTS.md`](../database/RELATIONSHIPS_AND_CONSTRAINTS.md#implemented-r2-cataloguemerchantspricingr2), [`EVOLUTION.md`](../database/EVOLUTION.md).
- Diagrams: [implemented R1 + R2 ERD](../database/erd/SHAHM_DATABASE_IMPLEMENTED_2026-12-05_R2-catalogue.drawio) and Class Diagram page 126 (see [`diagrams/README.md`](../backend/diagrams/README.md)).

**Concurrency:**
- Area writes take a per-governorate advisory lock and re-plan under it. Merchant-scoped commands lock the merchant row; price copy locks both merchants in id order.
- Remaining races hit named constraints. These are mapped in `ShahmExceptionHandler` to `409 area_name_conflict` or `409 concurrent_update`.

**API:**
- New Problem codes `409 area_name_conflict` and `409 preview_outdated` (the design draft's `plan_changed`).
- Contract: [`API_CONTRACTS.md` → R2](../backend/API_CONTRACTS.md#implemented--catalogue-merchants-pricing-and-captain-administration-r2).
- With provisioning off, `POST /admin/captains` now answers `405` (not `404`), because `GET /admin/captains` exists; OpenAPI shows no `post`.

**Staging grants:**
- `backend/deploy/staging/runtime-grants.sql` was extended for R2. The only `DELETE` is on `pricing.merchant_area_coverage`.
- Verified locally: a runtime role performed the R2 writes in a rolled-back transaction and was denied `DELETE` on areas and `INSERT` into categories.
- The Staging runbook now applies the R2 SQL after R1 and checks PostGIS first.

**Verification** (PostGIS target in §1; details in [`VERIFICATION.md`](../quality/VERIFICATION.md)):
- Full integration suite: **102 passed, 0 failed, 0 skipped** (78 at baseline + 24 new):
  - `CatalogueTests` 6, `MerchantTests` 5, `PricingTests` 5, `CaptainAdminTests` 4;
  - `MigrationTests` 3: upgrade from R1 with fixture rows; down to R1 and up again; reviewed SQL equals the migrator's script;
  - `StagingProvisioningScopeTests` 1.
  - Several existing tests were updated where they encoded "no Merchant route" or the exact route list.
- Database checks run directly against PostgreSQL:
  - clean migrate; reviewed SQL applied twice to an R1 database (idempotent);
  - `pg_dump --schema-only` parity between the SQL-upgraded and EF-migrated databases (only function-body whitespace and pg_dump's random `\restrict` tokens differ);
  - `dotnet ef migrations has-pending-model-changes`: none;
  - the normalization function matches the R4.1 examples (`ام اذينه`, `amman`, `ος`, `i̇stanbul`).

**Test coverage the brief asked for, and what is not yet possible:**
- Covered:
  - role and cross-branch isolation (`Merchant_signs_in_and_reads_only_its_own_branch`, Admin-only routes);
  - idempotent replay and conflict;
  - concurrent writes (`Concurrent_set_price_requests_…`, `Concurrent_renames_…`);
  - legacy category preservation;
  - migration upgrade and parity.
- Not testable until slices 3–5 exist: first-winner acceptance, arrival/cancel races, simultaneous recharges, completion retries, revoked or late location access.

**Code documentation:** every new C# type and every public or internal member added by this change has an English XML doc comment, or `<inheritdoc />` where it implements a documented interface member (`IAccountProvisioning`, `IEntityTypeConfiguration`). This was checked with a script over the new files and the added diff lines. Each new test class has a summary; test methods are self-describing names.

## Not done in this change

| Item | Why | Smallest decision or step needed |
|---|---|---|
| Slice 3: orders, ownership, scheduled commitments | Not started (time and order of work). Price reconfirmation at order time is governed by **C6**; commitment edge cases by **D-P49**; E5 exposure open | C6: whether the Merchant must reconfirm a changed fee, and the response shape |
| Slice 4: tracking and dispatch | Not started. Round parameters **D-P46**; late samples **E8/C7** | D-P46 values (batch size, radii, windows) |
| Slice 5: finance and completion | Not started. **D-P47 gates the first commission-snapshot write**; **D-P48** governs delivered-order corrections; D-P38/D-P41 balances | D-P47: the moment the commission snapshot is taken |
| Slice 6: outbox, realtime, background jobs, generated clients | Not started; depends on 3–5. Admin alerts **D-P52** | — |
| 2.5 `accounts.captains.work_governorate_id` | **Guarded**: no approved rule for who sets it, whether it is required, or what it restricts | Owner rule: required or optional, and whether it limits dispatch |
| Merchant creation in Staging | Not mapped under the `staging` profile; the existing Staging provisioning authorization covers Captains only | A separate owner authorization for synthetic Merchant accounts in Staging (and a matching config switch) |
| Category create/edit | Design-only by instruction | — |
| Pagination of Admin lists | Deferred; whole arrays returned | Revisit with real volumes |
| `ambiguous_match` in bundles | Kept as a defensive code. With the sibling-scoped unique index it cannot normally occur | — |
| Hosted Staging, remote migrations, frontend integration, commits | Out of scope | Separate instructions |

Open decisions untouched: D-P44, D-P45, D-P53, D-P38, D-P39, D-P41, D-P46–D-P52, D-P54; C4, C6, E2, E5 exposure, E8/C7. The approvals register was not changed (no new owner approval exists).
