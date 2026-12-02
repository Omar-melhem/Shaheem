# 2026-12-02 — Area bundles and Captain admin actions

## Request

| Item | Value |
|---|---|
| Date | 2026-12-02 (Asia/Amman) |
| Source | Owner handoff `SHAHM_AREAS_CAPTAINS_2026-12-02` — `PROMPT_FOR_CLAUDE_AREAS_AND_CAPTAINS.md`, seven reference screenshots, ERD R3 |
| Scope | Web Admin portal (areas, Captains), database design docs (R3), decision register, project instructions. No backend, deployment or Flutter code change requested |
| Branch | `feat/area-bundles-2026-12-02` from `merge/yousef-omar` (`11e8ec8`), then fast-forwarded into `merge/yousef-omar`. Not pushed, not merged to `main`, not deployed |
| Decisions | New: **D-A100** (bundle), **D-A101** (Captain admin actions), **D-A102** (standing documentation workflow), open question **D-P54**. Applicable: D-A84, D-A86, D-A87, D-A94, D-A95, D-A99 — register [§1.7](../../mobile_frontend/docs/decisions/ARCHITECTURAL_DECISIONS.md) |
| ERD used | [`docs/database/erd/SHAHM_DATABASE_ERD_2026-12-02_R3.drawio`](../database/erd/SHAHM_DATABASE_ERD_2026-12-02_R3.drawio), revision **R3**. The folder did not exist before; it was created at the owner-designated location and the R3 package copied unmodified (all SHA-256 checksums OK) |

The owner asked for:
- **Areas.** Replace the textarea import with «إضافة حزمة مناطق», a structured dialog with a review before anything is written.
- **Captains.**
  - Stop loading the password into the edit form, and add a separate password reset.
  - Show rating 0 distinctly from "not rated".
  - Keep rating metadata unchanged on notes-only edits.
  - Explain the active-trip guard truthfully, and keep the recharge ceiling.
- **Documentation.** Store R3, register the decisions, and make the documentation workflow standing.

## Before → after

| Surface | Before | After | Rule |
|---|---|---|---|
| Add many areas | «استيراد مناطق وتقسيمات»: textarea, one line per area or «منطقة / تقسيم», preview | «إضافة حزمة مناطق» (described below the table) | D-A100 supersedes the D-A95 import clause |
| Wording | «قسم / تقسيم» | «تفرع» everywhere: «إضافة تفرع إلى خلدا», «اسم التفرع», «المحافظة / المنطقة / التفرع», store messages | D-A100 |
| Edit Captain | Create form reused; stored password copied into form state and sent on save | Name, phone, username only; no password in state, UI or payload | D-A101 |
| Password reset | Only in Admin Settings | Also a separate «إعادة تعيين كلمة المرور» section inside the edit dialog: empty field, ≥ 6 characters, applied on its own button, audited without the password | D-A101 |
| Rating display | Truthiness check: 0 rendered «—» | `0/5` with stars; absent = «لم يُقيَّم»; rating form gains a «0» option and shows the numeric value | D-A101 / D-A86 |
| Rating metadata | Not stored | `ratedAt` / `ratedBy` set only when the value changes; a notes-only save writes a `captain_notes` audit entry without the text | D-A101 |
| Status dialog | «ستُسحب أي عروض…» for every case | Active delivery: explains the refusal (no automatic cancel/reassign). Idle: offers withdrawn, nothing financial erased. Activation: stays «غير متاح» | D-A101 / D-A87 |
| Recharge | Shared `RechargeDialog`, resulting-balance ceiling | Unchanged (re-verified at runtime) | D-A84 |

How «إضافة حزمة مناطق» works:
- **Editor.** The Admin picks a Governorate, fills one area card per area (optional aliases and notes), and adds nested subdivision rows under each card.
- **Review.** «إنشاء» only opens «مراجعة حزمة المناطق». It shows separate counts for new areas, new subdivisions and reused records.
- **Commit.** «تأكيد الإنشاء» re-plans and writes everything in one store update, or nothing.
- **Catalogue changed since review.** The Admin sees the refreshed summary instead of a write.
- **Guards.** Double submits are blocked, and closing with an unsaved draft asks for confirmation.

## Implemented

Code (commit `fe88bed` plus the follow-up commit of this record):

Application:
- `web_frontend/src/application/areaBundle.ts`: the pure planner `planAreaBundle`.
  - Names are matched only among siblings.
  - These are errors, never merged silently: alias-only match, ambiguous match, alias collision, repeated name in the draft, blank name.
  - Produces a fingerprint of the outcome.
- `web_frontend/src/application/store.ts`:
  - `createAreaBundle(draft, fingerprint)`: re-plans inside `run`; fails with `invalid` or `plan_changed`; refuses when nothing is new; one `area_bundle` audit entry with counts only.
  - `updateCaptain` takes `CaptainProfileInput` (name, phone, username).
  - `rateCaptain` maintains rating metadata and the `captain_notes` audit.
  - «تفرع» messages.
- `web_frontend/src/domain/types.ts`: `Captain.ratedAt` / `ratedBy`; audit kinds `captain_notes` and `area_bundle`.

Area UI (`web_frontend/src/features/admin/service-areas/`):
- New: `AreaBundleDialog.tsx`, `AreaBundleCard.tsx`, `AreaBundleReview.tsx`.
- Changed: `ServiceAreasPage.tsx`, `AreaTreeTable.tsx`, `ZoneDialog.tsx`, `ZoneStatusDialog.tsx`.
- Removed: `AreaImportDialog.tsx` and `application/areaImport.ts`. Both were superseded by D-A100. The store's `importAreas` stays as an internal command and is still tested.

Captain UI (`web_frontend/src/features/admin/captains/`):
- New: `CaptainPasswordReset.tsx`.
- Changed: `CaptainFormDialog.tsx`, `CaptainsPage.tsx`, `CaptainRatingForm.tsx`, `CaptainStatusDialog.tsx`.
- Also changed: `features/admin/AccountCredentialsFields.tsx` (new `withPassword` prop).

Wording only: `features/admin/merchant-pricing/MerchantAreaPriceTable.tsx` and `features/merchant/areas/MerchantAreasPage.tsx`.

Tests:
- New: `tests/unit/application/area-bundle.test.ts` (12), `tests/unit/application/captain-admin-2026-12-02.test.ts` (6) and `tests/unit/features/areas-captains-2026-12-02.test.tsx` (11).
- Updated: `decisions-2026-12-02.test.ts`, `store-catalogue.test.ts`, `owner-ui-2026-11-25.test.tsx`.
- Removed with the feature: `area-import.test.ts`.

Documentation:

Database:
- Created `docs/database/erd/`: R3 drawio, `OPEN_IN_DRAWIO.html`, the unmodified package and a `README.md`.
- Updated:
  - `docs/database/README.md`, `SCHEMA.md`, `EVOLUTION.md` (R3 adopted, +0 columns) and `diagrams/ERD.md` (link to R3).
  - `BUSINESS_TRANSACTIONS.md`: CreateAreaBundle, UpdateCaptainProfile and ResetAccountPassword; SetCaptainRating refined.

Decisions:
- `mobile_frontend/docs/decisions/ARCHITECTURAL_DECISIONS.md` §1.7: D-A100–D-A102 and D-P54.
- Stale status cells fixed: D-A88 and D-A94, both done in `d905f2a`. The D-A95 import clause is struck through and marked superseded.
- `docs/decisions/INDEX.md`, `OPEN_QUESTIONS.md` and `IMPLEMENTATION_ALIGNMENT.md`: rows 18, 31 and 34 updated; rows 43–45 added; F-1, F-2, F-4 and F-5 closed.

Status, verification and instructions:
- `docs/frontend/web/ADMIN_PORTAL.md`, `docs/frontend/web/IMPLEMENTATION_STATUS.md`, `docs/quality/VERIFICATION.md`, `docs/quality/evidence/2026-12-02/README.md`, `docs/changes/CHANGELOG.md`.
- `mobile_frontend/docs/project/PROJECT_STATUS.md` §0.5.
- `web_frontend/CLAUDE.md`, `mobile_frontend/CLAUDE.md` and `docs/README.md`: standing workflow (D-A102), region and Captain rules.

## Verified

Fresh runs on 2026-12-02 in `web_frontend/` after all code changes:

| Command | Result |
|---|---|
| `npm run typecheck` | Passed (no errors) |
| `npm test` | **672 passed**, 37 files (before this task: 645) |
| `npm run build` | Passed (pre-existing chunk-size warning only) |
| `npm run coverage` | Passed thresholds — All files 95.86 % statements, 93.31 % branches, 96.16 % functions, 97.71 % lines; `areaBundle.ts` 98.85 / 95.45 / 100 / 100 |
| `npm run lint` | **No lint script exists** in `package.json` |
| `flutter analyze` (`mobile_frontend/`) | No issues found (no Flutter code changed in this task) |
| `flutter test` | 1,069 passed |

Runtime, in a running app on an isolated port and browser profile:
- Every bundle and Captain scenario at 375, 768, 1280 and 1920 px. Steps, expected and actual results are in [`../quality/evidence/2026-12-02/README.md`](../quality/evidence/2026-12-02/README.md), screenshots 16–33.
- Bundle review writes nothing, back keeps the draft, confirm creates all at once, the repeated name is refused, the discard prompt works, and there is no horizontal scroll.
- Captain edit has no password field. Reset rejects a short value. A valid reset is audited without the value, and a later profile save keeps it.
- Rating 0 saved and shown `0/5`; a notes-only edit is audited without the text. The recharge ceiling refuses 6.000 on a 0 balance.

Test-only (not reproduced at runtime): the active-delivery status text, the `plan_changed` refresh in the dialog, double confirm, an alias-only match, and an existing subdivision reused under an existing root.

## Planned or blocked

- **Server.**
  - Plan-fingerprint idempotency, a lock per governorate, Identity password hashing and the audit trail are documented as proposed contracts only (`BUSINESS_TRANSACTIONS.md`).
  - No backend, SQL or migration exists, so nothing here is production-ready.
- **Merchant edit form.** It still pre-fills the stored password, the same pattern as the old Captain form. This was outside this request; it is noted for the owner and not changed.
- **Browser close.** Closing the browser tab with an open bundle draft is not guarded (`beforeunload`); the dialog close is.
- **Flutter.** No interaction on the simulator was possible from this session, so only the launch screen is runtime evidence (see the evidence README).
- **draw.io.** The R3 diagram was not opened in draw.io here; the checksums were verified.

## Open questions (recorded, not decided)

D-P44 session month, D-P45 username reservation mechanism, D-P46 dispatch parameters and history, D-P47 commission snapshot timing, D-P48 delivered-order financial correction, D-P50 retention, **D-P54** Admin handling of a Captain's active trip when deactivating (prototype keeps the refusal).
