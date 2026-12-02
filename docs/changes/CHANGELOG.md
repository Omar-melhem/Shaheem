# Changelog

Every change records: what changed, the decision (if any), the owning document, implementation status and verification. Database changes also update [`../database/EVOLUTION.md`](../database/EVOLUTION.md).

## 2026-12-02 — local web startup restored

Resolved committed merge conflicts that prevented Vite from loading the web app. Confirmed the Admin areas page in Chrome at `http://localhost:5173/`. [Task record](2026-12-02-local-web-startup.md) · [Web status](../frontend/web/IMPLEMENTATION_STATUS.md).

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
