# 2026-12-05 — Backend documentation aligned with project decisions

Source: owner task `SHAHM_BACKEND_DOCUMENTATION_ALIGNMENT_FOR_CLAUDE.md`. This was a documentation-only task. No application code, configuration, migration, deployment or Git history was changed, and nothing was committed or pushed.

## Reviewed baseline

- **Branch:** `merge/yousef-omar`, `HEAD` `488c579` ("Backend Create & Update"; it contains authentication R1).
- **Uncommitted Staging work, kept unchanged:** `TeamAccess.cs`, `appsettings.Staging.json`, Dockerfile, runtime grants, the team token script, Staging/TeamAccess tests and edits to six source files and the test infrastructure. Task: [`2026-12-05-render-staging.md`](2026-12-05-render-staging.md).
- **Nested `shahem/` repository:** untracked and unchanged.

## Sources

| Source | How it was used |
|---|---|
| [Owner-designated conversation](https://chatgpt.com/s/cx_6b13fc20a7e88191924234057a56680b) | **Could not be read.** The shared page returned only the heading "Shared chat" (no content) on 2026-12-05 |
| Local handoff `SHAHM_COMPLETE_CONVERSATION_HANDOFF_2026-12-02.md` (owner's Codex workspace) | Used instead: §5 (decision register), §11 (open items). Reconciled with the later register rows D-A100–D-A102 and D-P54 |
| Approvals register `mobile_frontend/docs/decisions/ARCHITECTURAL_DECISIONS.md` §1.1, §1.6, §1.7, §3 | Rule wording and status (D-A53–D-A68, D-A65 supplement, D-A72–D-A78, D-A84–D-A102, D-P38/39/41/44–54) |
| `docs/README.md`, `docs/decisions/{INDEX,OPEN_QUESTIONS,IMPLEMENTATION_ALIGNMENT}.md`, `web_frontend/CLAUDE.md`, `mobile_frontend/CLAUDE.md`, `mobile_frontend/docs/README.md`, `PRODUCT_OVERVIEW.md`, `PROJECT_STATUS.md` | Precedence, workflow (D-A99, D-A102), client state |
| Source: `LoginHandler.cs`, `RefreshHandler.cs`, `SessionEndpoints.cs`, `AdminAccountEndpoints.cs`, `CreateCaptainEndpoint.cs`, `AuthOptions.cs`, `ShahmApplication.cs`, `ApiProblems.cs`, `ShahmExceptionHandler.cs`, `IdempotentCommandRunner.cs`, `BrowserRequestGuard.cs`, `TeamAccess.cs`, `PasswordPolicy.cs`, `UsernameRules.cs`, appsettings files, `launchSettings.json`, `local-postgres.sh`, the migration SQL, the test factory and test files | Implementation facts |
| R4.1 package `backend/shahm/docs/` (00–07, `reference/API_CATALOG.md`, `DESIGN_DECISIONS_R4.md`, `CLASS_CATALOG.md`) | Proposed design for later slices; C4/C6/E2/E5/E8 dispositions |
| `docs/quality/VERIFICATION.md`, the R1 and Staging task records | Dated test and runtime evidence (not re-run) |

## Corrections

### `docs/backend/README.md`

Rewritten as the entry point. It links:
- the conversation (marked unreadable), the handoff fallback and the register;
- the status, the implemented API and database references and the runbooks;
- the R4.1 design and research.

It separates approved rule, proposed design, implemented source, local runtime evidence and hosted verification.

### `ARCHITECTURE.md`

- Catalogue citation corrected from **D-A88 to D-A94**.
- The claim that every business command, including *rate*, is POST was replaced with the D-A54 rule and a source table:
  - R1 uses POST.
  - The R4.1 catalog uses **PUT** for set-value resources (rating, price, coverage, availability, location, push registration), PATCH for profile edits, and POST for read-only previews.
- Module table marks each module **implemented** (Identity), **partial** (Accounts), **port only** (Finance, Tracking, Orders) or **placeholder** (Catalogue, Pricing, Dispatch).
- The scoped transaction is described.
- The R4.1 read/write boundary, outbox leases and workers are marked as design material.
- Cost and capacity figures now carry their dates and assumptions; the withdrawn $308 HA example is noted.

### `API_CONTRACTS.md`

- **OpenAPI environments** corrected to Development, Testing **and Staging** (behind the gate).
- **Create-Captain registration** documented per profile. The old text said "`local-test`, or D-P45 configured" and missed the Staging provisioning authorization.
- **Route-id error corrected:** an unparseable `{userId}` returns `400 validation_failed` with `user_id_invalid`, not `invalid_request`.
- Added:
  - per-route error lists matching `WithProblems`;
  - field codes `password_too_long` at login (400), `reason_too_long` and `user_id_invalid`;
  - the refresh cookie+body rule;
  - the in-flight idempotent request `409 concurrent_update`;
  - precise `Cache-Control` scope;
  - CORS headers;
  - the `Location` target (`GET /admin/captains/{id}`), which is not implemented.
- `team_access_denied` gets a documented-vs-current table (global middleware, not in per-operation codes; no client handles it yet).
- **Proposed section:**
  - Reads, lookups and previews are separated from commands.
  - Catalog-only business areas are linked to their rules.
  - [Differences from the R4.1 catalog](../backend/API_CONTRACTS.md#differences-from-the-r41-catalog) are listed without choosing a new contract.

### `AUTHORIZATION_AND_SESSIONS.md`

- The approved role matrix now has a column for what R1 enforces (no ownership checks exist yet).
- Credential rules are split into three layers:
  - Flutter client validation: 8–128 characters, D-A65.
  - R1 API sign-in: non-empty and ≤ 128 code points plus hash check, with no minimum or blocklist (D-A65 supplement).
  - Admin create/reset policy: configured; D-P53 open.
- The conflicting statements "proposals run only under `local-test`" and "provisioning only under `local-test`" were replaced with a verified profile table (`local-test` / `staging` / other) and a per-environment values table separating approved (15-minute token) from proposed values.
- Added sections: revocation vs product deletion (D-P39/D-P50); active-order continuity on sign-out and device switch (D-A97, D-A73); Admin actions traced to D-A86, D-A101 and D-P54.

### `IMPLEMENTATION_STATUS.md`

- The stale claim that `backend/shahm/` is untracked was corrected: R1 is tracked in `488c579`, and the Staging files are uncommitted.
- Added:
  - the 16-table count;
  - the missing Merchant route and its dependencies, and why Merchant sign-in is untestable;
  - no frontend integration;
  - dated test evidence (53 → 62 → 78).

### `LOCAL_DEVELOPMENT.md`

- **Target-check gap documented:** `secrets` keeps an existing `ConnectionStrings:Shahm`, so the API and bootstrap can target a different database from `migrate`. The fix is described.
- Development `AllowedOrigins` corrected: it also includes the `5199` origins.
- Added pgAdmin guidance (127.0.0.1:55432, `shahm_dev`, `shahm_local`, the identifying SQL; a 5432 server is a different instance) and the `--password-stdin` mode.
- Sections are split into one-time setup, repeatable operation and destructive reset. Browser evidence is marked (Chrome 158 only).

### `REALTIME_AND_BACKGROUND_JOBS.md`

Expanded and traced:
- REST authority and hints (D-A55, D-A72);
- coalesced recovery (D-A73, D-P30);
- outbox and token-fenced lease semantics (R4.1 design);
- dispatch (D-A93, D-P46), the broadcast switch (D-A60), offer expiry (D-A91), private offer duration and scheduled timing (D-A61, D-A92, D-P49);
- GPS (D-A57, E8/C7) and privacy/revocation (D-A96);
- retained operational alerts and Admin alerts (D-P52);
- the measured-scale approach.

Status: nothing implemented.

### `STAGING_RENDER.md`

- The wording that one reference covers both startup and Captain creation was replaced with **two distinct authorizations**, each with its own reference and scope.
- Added:
  - a related-files list;
  - local rehearsal vs pending hosted verification;
  - expected transport behaviour (TLS at Render, cookie always `Secure`, no app HSTS expected);
  - expected (not observed) shared per-IP buckets.
- Postman checks now come in two paths: **A** (startup authorization only: health, gate, Admin login/refresh/logout/me, provisioning 404) and **B** (with provisioning: Captain creation and Captain sign-in, which needs an authorized synthetic account).

### Directly affected rows elsewhere

- `docs/decisions/OPEN_QUESTIONS.md`: current-handling cells for D-P44, D-P45, D-P53 and D-P54 now state the backend R1 handling. Questions and decided parts are unchanged.
- `docs/project/STATUS.md`: backend row (committed R1, uncommitted Staging, no client integration).
- `docs/README.md`: backend row and latest-task link.
- `mobile_frontend/docs/project/PROJECT_STATUS.md`: "`backend/` is empty" / "no backend implemented" updated; the password-length-unit item notes that R1 counts code points.
- `docs/changes/CHANGELOG.md`, `docs/quality/VERIFICATION.md`: entries for this task.

**No decision changed**, so the approvals register was not edited. These are wording and status corrections (D-A102).

## Intentionally pending (not settled here)

- **Product decisions:** D-P38, D-P39, D-P41, D-P44–D-P54; R4.1 items C4, C6, E2, E5 (storage proposed; public format and visibility open), E8/C7.
- **Staging:** the owner's two authorizations, pushing a `staging` branch, the Render/Neon resources, and hosted verification.
- **Production** profile, deployment and migration.
- **Private one-Captain offer duration:** D-A60 says two minutes; the handoff warns of possible conflicting durations. To check before Dispatch.

## Conflicts recorded

| Topic | Source A | Source B | Handling |
|---|---|---|---|
| Password minimum | D-A65 Flutter: 8–128 | R1 configured: 15–128 (`local-test`, Staging) | D-P53 open; documented in three layers |
| Idempotency mismatch code | R1: `idempotency_conflict` | R4.1 catalog and earlier proposed recharge row: `idempotency_payload_mismatch` | Listed; align before the next slice's OpenAPI |
| Admin cancel scope | Register D-A91: across stages | R4.1 rules: across non-final stages | Same effect while delivered stays blocked (D-P48); noted |
| `mobile_frontend/CLAUDE.md` says "No backend yet" | R1 exists | — | Outside this task's write scope (project instructions); listed for the owner |

## Mismatches for a future versioned artifact

The R4.1 package and its checksums were left intact. Items to fold into a future R4.2 or a repository ERD update:

1. R1 implements `auth.username_reservations`, which R4.1 keeps as candidate C10 outside the schema, plus the 4 Identity framework tables.
2. R1 deferred `accounts.captains.work_governorate_id` and `system.idempotency_records.target_order_id`.
3. The catalog's generic error names (`idempotency_payload_mismatch`, "503 unresolved required policy") vs the implemented R1 catalog.
4. R1's `Location` header points at `GET /api/v1/admin/captains/{id}` (catalog-proposed, not implemented).
5. The repository canonical ERD is still R3. The proposed `docs/backend/diagrams/` destination for the class bundle is not agreed.

## Checks performed (documentation checks only; no runtime work)

- Read the current branch, status and diffs; preserved all pre-existing changes.
- Compared each edited route and policy statement with the source files listed above, including:
  - registration conditions;
  - `WithProblems` lists;
  - validator rules;
  - appsettings values;
  - cookie flags;
  - the 16 tables in the migration SQL.
- Counted test attributes (66 `[Fact]`/`[Theory]` across 7 files); this is consistent with the recorded 78 cases. **Tests were not re-run.**
- `shasum -a 256 -c backend/shahm/docs/SHA256SUMS.txt`: all OK (R4.1 package unchanged).
- Relative-link and anchor check (script) over every edited Markdown file and the R1 record that links into them: no broken links after fixes.
- Cited file paths: all exist.
- `git diff --check`: clean (see [`../quality/VERIFICATION.md`](../quality/VERIFICATION.md)).

**Unverified:** the conversation link itself (the local handoff was used), anything on Render or Neon, and browsers other than Chrome.
