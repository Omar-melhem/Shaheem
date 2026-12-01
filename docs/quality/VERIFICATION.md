# Verification log

Record actual runs only, with the date, the command and the result. Planned checks are labelled as planned.

## 2026-12-02 — decision alignment (branch `feat/decision-alignment-2026-12-02`)

Environment: macOS (Darwin 25.6), Node v24.14.1, Flutter SDK as installed locally.

| Scope | Command (directory) | Result | Notes |
|---|---|---|---|
| Web baseline (before changes) | `npm test` (`web_frontend/`) | 647 passed (33 files) | — |
| Flutter baseline (before changes) | `flutter analyze`; `flutter test` (`mobile_frontend/`) | No issues; 1,079 passed | — |
| Web after changes | `npm test` | **660 passed** (34 files) | +`tests/unit/application/decisions-2026-12-02.test.ts`; superseded assertions updated in place (hold, per-transaction cap, wallet threshold, 5 km rounds, reject, pre-acceptance cancel, no-name rule) |
| Web after changes | `npm run build` (tsc incl. tests + vite build) | Passed | Pre-existing chunk-size warning only |
| Web coverage gate | `npm run coverage` | **Not run in this task** | Floors in `vitest.config.ts` untouched |
| Flutter after changes | `flutter gen-l10n`; `flutter analyze` | No issues found | — |
| Flutter after changes | `flutter test` | **1,070 passed, 0 failed** | −11 decline-only tests removed with the command; +2 arrival Cubit tests; demo e2e taps «وصلت للمتجر» first |
| Backend | — | **Nothing to run** | No Web API project or tests exist |
| Visual check (browser / device) | — | **Not performed** | No browser or device walkthrough was done; RTL/LTR and responsive behaviour were not re-checked visually |

### What these tests prove — and what they do not

- Web tests prove the prototype's **rules** (resulting-balance cap examples, no hold, net earnings incl. missing snapshot, arrival idempotency, Merchant/Admin cancellation rights and the arrival-vs-cancel ordering inside one store update, scheduled start/busy check, rating audit, Merchant first-name projection, migration keeping records).
- They do **not** prove PostgreSQL locks, cross-device concurrency, server authorization, SignalR/cache privacy or push behaviour. Those need the backend ([`../database/BUSINESS_TRANSACTIONS.md`](../database/BUSINESS_TRANSACTIONS.md)).
- Flutter tests use fakes and the debug demo; no real backend, map key or device was used.
