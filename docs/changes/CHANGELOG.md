# Changelog

Every change records: what changed, the decision (if any), the owning document, implementation status and verification. Database changes also update [`../database/EVOLUTION.md`](../database/EVOLUTION.md).

<<<<<<< HEAD
## 2026-12-02 — local web startup restored

Resolved committed merge conflicts that prevented Vite from loading the web app. Confirmed the Admin areas page in Chrome at `http://localhost:5173/`. [Task record](2026-12-02-local-web-startup.md) · [Web status](../frontend/web/IMPLEMENTATION_STATUS.md).
=======
## 2026-12-04 — authentication and Admin account lifecycle (R1)

Task record: **[`2026-12-04-auth-identity.md`](2026-12-04-auth-identity.md)**. Branch `merge/yousef-omar` (`e417ea9`); local changes only, not committed, not deployed.

- **Backend:**
  - Identity in schema `auth`, JWT and server-side session check, refresh rotation with reuse detection, one Captain device session, RFC 9457 errors.
  - Admin create Captain, password reset and suspend/activate, all idempotent and audited.
  - Offline `bootstrap-admin` command.
  - Admin create Merchant is **not** built (Catalogue dependency).
- **Database:** first migration `AuthIdentityR1` (16 tables, local/test databases only) and the reviewed SQL. `auth.username_reservations` added as a D-P45 proposal. Two designed columns deferred. See [`../database/EVOLUTION.md`](../database/EVOLUTION.md) and the implemented R1 ERD in [`../database/erd/`](../database/erd/README.md).
- **Docs:** `backend/{AUTHORIZATION_AND_SESSIONS,API_CONTRACTS,ARCHITECTURE,IMPLEMENTATION_STATUS}.md`; database `SCHEMA`, `DATA_DICTIONARY`, `RELATIONSHIPS_AND_CONSTRAINTS`, `EVOLUTION`, `README`; project indexes; the frontend impact table in the task record.
- **Decisions:** none recorded. D-P44, D-P53 and D-P45 values run only under the `local-test` profile as proposals; the D-A65 vs 15-character minimum conflict and Admin MFA are open for the owner.
- **Pre-commit review (2026-12-05):**
  - Forwarded headers are trusted only from configured proxy IPs (ignored by default).
  - Browser logout enforces Origin + CSRF (`403 csrf_failed`), and native logout rejects an Origin.
  - Each route publishes its own `x-shahm-error-codes`.
  - Added `backend/scripts/local-postgres.sh` and [`../backend/LOCAL_DEVELOPMENT.md`](../backend/LOCAL_DEVELOPMENT.md).
  - The local API endpoint is corrected to `http://localhost:5147`.
- **Verification:** 62/62 integration tests on a fresh PostgreSQL 18.4 cluster; the 6 behaviour regressions fail against the pre-fix code; real Chrome browser flow; migration applied twice — [`../quality/VERIFICATION.md`](../quality/VERIFICATION.md).

## 2026-12-04 — backend folder structure

Task record: **[`2026-12-04-backend-folder-structure.md`](2026-12-04-backend-folder-structure.md)**. Branch `merge/yousef-omar` (`e417ea9`); local changes only, not committed.

- **Backend:** module folders in the existing Web project `backend/shahm/` (`Modules/{Identity,Accounts,Catalogue,Pricing,Orders,Dispatch,Tracking,Finance}`, `Catalogue/{Contracts,Domain,Features,Infrastructure,Queries}`, `Platform/`) and `backend/tests/{Architecture,Integration}`; `.gitkeep` placeholders, no code. New `backend/.gitignore` (`bin/`, `obj/`).
- **Docs:** [`../backend/ARCHITECTURE.md`](../backend/ARCHITECTURE.md) and [`../backend/IMPLEMENTATION_STATUS.md`](../backend/IMPLEMENTATION_STATUS.md); stale "backend is empty" statements corrected in the current indexes.
- **Decisions:** none added or changed.
- **Verification:** scaffold build passed; ignore rules and placeholders checked — [`../quality/VERIFICATION.md`](../quality/VERIFICATION.md).
>>>>>>> origin/merge/yousef-omar

## 2026-12-02 — area bundles and Captain admin actions (D-A100–D-A102)

Task record: **[`2026-12-02-areas-and-captains.md`](2026-12-02-areas-and-captains.md)**. Branch `feat/area-bundles-2026-12-02` → fast-forwarded into `merge/yousef-omar`; not pushed, not merged, not deployed.

- **Web** (`fe88bed` + docs commit):
  - «إضافة حزمة مناطق» with «مراجعة حزمة المناطق», all-or-nothing commit, `plan_changed` refresh and draft protection. The textarea import was removed.
  - «تفرع» wording.
  - Captain edit without password, plus a separate reset.
  - Rating 0 vs «لم يُقيَّم», with a «0» option; rating metadata changes only with the value; notes audited without text.
  - Truthful status dialog.
- **Database docs:** R3 editable ERD stored at [`../database/erd/`](../database/erd/README.md) (checksums OK); +0 columns; bundle and Captain commands added to `BUSINESS_TRANSACTIONS.md`.
- **Decisions:** register §1.7 (D-A100, D-A101, D-A102, D-P54); stale D-A88/D-A94 statuses corrected.
- **Verification:**
  - Web: 672 tests, build and coverage pass.
  - Runtime evidence at 375/768/1280/1920 px: [`../quality/evidence/2026-12-02/`](../quality/evidence/2026-12-02/README.md).

## 2026-12-02 — follow-up: runtime review, rating, City removal (F-1, F-2, F-4, F-5)

- **Flutter** (`c0f0493`): `CaptainRating` is the Admin's current value (`value`, `ratedAt`); 0, unrated and failed read are distinct; no average or count.
- **Web** (`d905f2a`): Governorate → Area → Subdivision without a City layer; no customer pin in the Merchant form (the Merchant pickup point is kept).
- **Web** (`11e8ec8`): review findings fixed — area wording, an import preview (later replaced by D-A100), and copy-pricing text saying coverage is not enabled.
- **Runtime review:** the first web walkthrough (evidence 01–15) and the Flutter launch on the iOS Simulator.

## 2026-12-02 — owner decision alignment (D-A84–D-A99)

Branch `merge/yousef-omar`; not pushed, not merged, not deployed.

**Web (`web_frontend/`)** — commits `362bbc5`, `8617b8c`
- No commission hold; resulting-balance recharge cap (5.000 JOD) with headroom; demo wallet threshold removed (saved key dropped by migration); lifetime net earnings with missing-snapshot handling.
- Dispatch: 3 km start, 10 km max, bounded batches (simulation values labelled).
- Captain simulator: no reject; «وصلت للمتجر» before pickup; no customer-leg map; wallet = balance + two lifetime cards + 7-day debits; rating on account; scheduled commitments with «بدء الذهاب للاستلام».
- Admin: cancel at any stage except delivered; scheduled commitment confirmation; audited rating with approved visibility text.
- Merchant: optional customer name and delivery notes; Captain first name only, no phone; cancel before arrival.
- Docs: [`../frontend/web/IMPLEMENTATION_STATUS.md`](../frontend/web/IMPLEMENTATION_STATUS.md); rules in `web_frontend/CLAUDE.md`.

**Flutter (`mobile_frontend/`)** — commit `38eb777`
- «وصلت للمتجر» arrival command/state/UI; decline command path removed; earnings/rating sources documented.
- Docs: `mobile_frontend/docs/project/PROJECT_STATUS.md` §0.4; decisions register §1.6; PIN/Decline wording superseded across instructions and architecture docs.

**Documentation** — this commit
- New repository-root [`docs/`](../README.md) (project, decisions index/alignment/open questions, database, backend, web, mobile index, quality, changelog).
- Database: R2 baseline copied; dictionary/ERD generated; +3 proposed columns; constraints, transactions and read models documented. No SQL/migrations exist.

**Verification:** [`../quality/VERIFICATION.md`](../quality/VERIFICATION.md).
