# Verification log

Record actual runs only, with the date, the command and the result. Planned checks are labelled as planned.

## 2026-12-05 — authentication R1 pre-commit review (task [`../changes/2026-12-04-auth-identity.md`](../changes/2026-12-04-auth-identity.md#pre-commit-review-follow-up-2026-12-05))

Environment:
- macOS (Darwin 25.6), .NET SDK 10.0.403.
- **Fresh PostgreSQL 18.4 cluster** created by `backend/scripts/local-postgres.sh up` in `backend/.local/postgres` on `127.0.0.1:55432`. The earlier scratchpad cluster was stopped first. Port 5432 was not touched.
- Google Chrome 158.0.8127.108. The Claude in Chrome extension was not connected, so installed Chrome ran headless with a throwaway profile.

| Scope | Command | Result | Notes |
|---|---|---|---|
| Local DB from clean | `local-postgres.sh up` (twice), `secrets`, `migrate` (twice), `status` | Cluster initialized, `shahm_local` created, `AuthIdentityR1` applied, then a no-op; `admins: 0` | `backend/.local/` is git-ignored (`backend/.gitignore:6`) |
| Builds | `dotnet build` of `shahm.csproj` and `Shahm.IntegrationTests.csproj` | 0 warnings, 0 errors (both) | — |
| Integration suite | `eval "$(backend/scripts/local-postgres.sh test-env)"; cd backend && dotnet test --project tests/Integration/Shahm.IntegrationTests.csproj` | **total 62, failed 0, succeeded 62, skipped 0**; 4 runs after the last code change, all on the fresh cluster (1 right after it was created, 3 in the final gate) | 9 new tests: 5 forwarded-header, 4 logout (3 CSRF variants + native); the old logout test was rewritten as the browser success case. OpenAPI contract test extended. 0 test databases left |
| Regressions catch the defects | Pre-fix behaviour restored temporarily (middleware always on with empty trust lists; logout without checks), suite run, code restored | **6 failed** (both no-proxy forwarded tests, the 3 CSRF logout variants, native logout with Origin); 56 passed | The untrusted-peer test passes either way, as expected: the old code was correct once a proxy was configured |
| Model drift / SQL | `has-pending-model-changes`; regenerated idempotent script vs the committed one | No changes; byte-identical | No schema change in this follow-up |
| Real browser, documented endpoint | Page `http://localhost:5173` (allowed Origin) → API `http://localhost:5147` (`--launch-profile http`, Development), verification DB with a throwaway bootstrapped Admin | login 200 (no refresh token in the body; cookie not visible to JS) → me 200 → refresh 200 → logout without CSRF **403 `csrf_failed`** → me 200 and refresh 200 (still usable) → logout with CSRF 200 → me 401 `invalid_session` → refresh 401 `invalid_refresh_token` | The `Secure` `__Host-` cookie works on `http://localhost` in Chrome. The API log contained no password, bearer token or cookie value. Verification DB and password file deleted |
| Real browser, cross-site host | Same page → API `http://127.0.0.1:5147` | Login 200, but every refresh 401 `invalid_refresh_token` | `SameSite=Strict` cookie withheld across `localhost`/`127.0.0.1`. Runbook updated to use `localhost` |
| Whitespace / preserved work | `git diff --check`; `git status`; `git -C shahem status` | Clean; `LoginBrand.tsx` and `shahem/` unchanged | — |

Not run: other browsers (Safari/Firefox); the HTTPS launch profile; Docker; architecture tests; production anything.

## 2026-12-04 — authentication R1 (task [`../changes/2026-12-04-auth-identity.md`](../changes/2026-12-04-auth-identity.md))

Environment:
- macOS (Darwin 25.6), .NET SDK 10.0.403 (runtime 10.0.14).
- **PostgreSQL 18.4 (Homebrew)**: a disposable cluster created for this task on `127.0.0.1:55432` (trust auth, local only), not the user's instance on 5432. Docker was not used.
- Branch `merge/yousef-omar` at `e417ea9`.

| Scope | Command | Result | Notes |
|---|---|---|---|
| Web project build | `dotnet build backend/shahm/shahm.csproj` | **Build succeeded**, 0 warnings, 0 errors | `TreatWarningsAsErrors` and XML docs enabled |
| Test project build | `dotnet build backend/tests/Integration/Shahm.IntegrationTests.csproj` | **Build succeeded**, 0 warnings, 0 errors | — |
| Integration suite | `cd backend && SHAHM_TEST_POSTGRES="Host=127.0.0.1;Port=55432;Username=shahm_dev;Database=postgres" dotnet test --project tests/Integration/Shahm.IntegrationTests.csproj` | **total 53, failed 0, succeeded 53, skipped 0** (≈ 8 s) | Run 5 times after the last code change, all green. Each test class creates, migrates and drops its own database; 0 left behind after a clean run |
| Model drift | `dotnet ef migrations has-pending-model-changes` | "No changes have been made to the model since the last migration." | — |
| Reviewed SQL matches the migration | `dotnet ef migrations script --idempotent` vs the committed file | Byte-identical | Saved without a BOM |
| SQL applies and is idempotent | `psql -v ON_ERROR_STOP=1 -f AuthIdentityR1.idempotent.sql`, twice, on an empty database | Both runs succeed; 16 tables | Scratch database dropped afterwards |
| Migration via EF | `dotnet ef database update --connection …shahm_local` | Applied `20261204204606_AuthIdentityR1`; a second run was a no-op | `shahm_local` kept for the owner, without an Admin |
| Bootstrap (real CLI) | `bootstrap-admin --username … --database shahm_handover_check --password-stdin`, run 3× plus a different username and a wrong database | Exit 0 "created", then exit 0 "already bootstrapped; password not modified" twice. A different username was refused (exit 7, conflict). A wrong `--database` was refused (exit 4). Exactly 1 Admin | Generated password, never printed. Output and logs searched for it: 0 matches |
| Live Admin flow (real API, Development) | Python `urllib` against `http://127.0.0.1:5199` | login 200 (cookie `__Host-shahm_refresh`, no refresh token in the body, `no-store`) → me 200 → refresh 200 (rotated) → refresh without CSRF 403 `csrf_failed` → sign-in with the "repeat" password 401 → logout 200 → me 401 `invalid_session` → refresh 401 `invalid_refresh_token` → `POST /auth/register` 404 | API log searched for the password, bearer tokens and cookie values: 0 matches. Check database dropped afterwards |
| Whitespace | `git diff --check` | No issues | — |
| Preserved work | `git status`; `git -C shahem status` | `LoginBrand.tsx` edit and `shahem/` staged files unchanged | Frontend folders not modified |

Not run: Docker/Testcontainers (not used); architecture tests (none exist); production anything.

## 2026-12-04 — backend folder structure (task [`../changes/2026-12-04-backend-folder-structure.md`](../changes/2026-12-04-backend-folder-structure.md))

Environment: macOS (Darwin 25.6), .NET SDK 10.0.403. Branch `merge/yousef-omar` at `e417ea9`.

| Scope | Command (repository root) | Result | Notes |
|---|---|---|---|
| Web scaffold build | `dotnet build backend/shahm/shahm.csproj --nologo --disable-build-servers -p:UseSharedCompilation=false` | **Build succeeded**, 0 warnings, 0 errors | Run before and after the docs changes; template code only |
| Ignore rules | `git check-ignore -v -- backend/shahm/bin/ backend/shahm/obj/` | Ignored by `backend/.gitignore:2` (`[Bb]in/`) and `:3` (`[Oo]bj/`) | Also confirmed for `backend/tests/Integration/bin/` and `backend/tests/Architecture/obj/`; `bin/`/`obj/` no longer listed as untracked |
| Placeholders | `find backend/shahm/Modules backend/shahm/Platform backend/tests -name .gitkeep` | 15 files, one per requested leaf folder | — |
| Whitespace | `git diff --check` | No issues | Untracked new files checked separately with `grep` for trailing spaces: none |
| Preserved work | `git status`; `git -C shahem status` | `LoginBrand.tsx` edit and `shahem/` staged files unchanged | — |
| Backend tests | — | **None exist** | No test project yet; nothing run |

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
