# Verification log

Record actual runs only, with the date, the command and the result. Planned checks are labelled as planned.

## 2026-12-02 — area bundles and Captain admin actions (task [`../changes/2026-12-02-areas-and-captains.md`](../changes/2026-12-02-areas-and-captains.md))

| Scope | Command (directory) | Result | Notes |
|---|---|---|---|
| Web types | `npm run typecheck` (`web_frontend/`) | Passed | — |
| Web tests | `npm test` | **672 passed** (37 files) | +`area-bundle.test.ts`, `captain-admin-2026-12-02.test.ts`, `areas-captains-2026-12-02.test.tsx`; `area-import.test.ts` removed with the feature |
| Web build | `npm run build` | Passed | Chunk-size warning only (pre-existing) |
| Web coverage | `npm run coverage` | **Passed** — 95.86 / 93.31 / 96.16 / 97.71 (stmt / branch / func / lines) | Floors in `vitest.config.ts` unchanged |
| Web lint | — | **No lint script exists** | — |
| Flutter | `flutter analyze`; `flutter test` (`mobile_frontend/`) | No issues; **1,069 passed** | No Flutter code changed in this task |
| Web runtime | Vite on 127.0.0.1:5199 + isolated headless Chrome | Scenarios 16–33 as expected | Steps, expected and actual results: [`evidence/2026-12-02/README.md`](evidence/2026-12-02/README.md) — 375/768/1280/1920 px |
| Flutter runtime | `flutter run` on the iOS Simulator (demo) | Launch only | No input can be sent to the simulator from this session |

## 2026-12-02 — follow-up runtime review (F-1, F-2, F-4, F-5)

| Scope | Command | Result |
|---|---|---|
| Web after `d905f2a`/`11e8ec8` | `npm test`; `npm run build`; `npm run coverage` | 645 passed; passed; passed (95.6 / 93.16 / 95.98 / 97.57) |
| Flutter after `c0f0493` | `flutter analyze`; `flutter test` | No issues; 1,069 passed |
| Web runtime | Isolated browser, port 5199 | Evidence 01–15 (import, Merchant with Governorate → Area, select-all without prices, independent subdivision price, copy pricing without coverage, new Captain unavailable at 0) |
| Flutter runtime | iOS Simulator | Native launch screen (`evidence/2026-12-02/flutter/01-launch.png`) |

## 2026-12-02 — decision alignment (branch `merge/yousef-omar`)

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
