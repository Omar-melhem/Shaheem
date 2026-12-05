# 2026-12-04 — Authentication and Admin account lifecycle (R1)

Source: owner task `SHAHM_AUTH_IMPLEMENTATION_FOR_CLAUDE.md`. Branch `merge/yousef-omar` (`e417ea9`). Local changes only: **not committed, not pushed, not deployed**.

## What was built

- **Web project** `backend/shahm/`:
  - ASP.NET Core Identity in schema `auth`.
  - JWT access tokens (15 min) with a database check on every request.
  - Opaque refresh tokens: rotated, hashed, with reuse detection.
  - One device session per Captain.
  - RFC 9457 error contract with stable codes.
  - Idempotent Admin commands and audit.
  - Health checks (`/health/live`, `/health/ready`) and OpenAPI (Development/Testing).
- **Routes:** login, refresh, logout and me under `/api/v1/auth`; `POST /api/v1/admin/captains`; `POST /api/v1/admin/accounts/{userId}/password-reset` and `/status`. Contract: [`../backend/API_CONTRACTS.md`](../backend/API_CONTRACTS.md). Rules: [`../backend/AUTHORIZATION_AND_SESSIONS.md`](../backend/AUTHORIZATION_AND_SESSIONS.md).
- **Not built:** `POST /api/v1/admin/merchants`. It needs Catalogue tables (categories, governorates, areas) and pickup points, which are a separate slice, so it is unmapped.
- **Offline command** `bootstrap-admin` creates the first Admin only. It shows the target database and requires `--database` to match it, and it reads the password from a hidden prompt (entered twice) or stdin, never from an argument. It is safe to repeat: the same username gives "already bootstrapped" and no change; a different username is refused, and passwords and roles are never changed. There is no HTTP route, and it never runs at startup.
- **Database:** EF Core migration `20261204204606_AuthIdentityR1` (16 tables) and the reviewed idempotent SQL in `backend/shahm/Platform/Persistence/Migrations/sql/`. Database docs: [`../database/EVOLUTION.md`](../database/EVOLUTION.md), [`SCHEMA.md`](../database/SCHEMA.md), [`DATA_DICTIONARY.md`](../database/DATA_DICTIONARY.md), [`RELATIONSHIPS_AND_CONSTRAINTS.md`](../database/RELATIONSHIPS_AND_CONSTRAINTS.md), and the editable diagram [`../database/erd/SHAHM_DATABASE_IMPLEMENTED_2026-12-04_R1-auth.drawio`](../database/erd/SHAHM_DATABASE_IMPLEMENTED_2026-12-04_R1-auth.drawio).
- **Tests:** `backend/tests/Integration/Shahm.IntegrationTests` has 62 tests against real disposable PostgreSQL: 53 initially, plus 9 regressions from the pre-commit review. See [`../quality/VERIFICATION.md`](../quality/VERIFICATION.md).
- **Local tooling:** `backend/scripts/local-postgres.sh` and the runbook [`../backend/LOCAL_DEVELOPMENT.md`](../backend/LOCAL_DEVELOPMENT.md).

## Proposals in effect only under the `local-test` profile (owner decision needed)

| Open item | Local/test value | Outside local/test |
|---|---|---|
| D-P44 session length | Fixed 30 days from sign-in; refresh never extends it | Startup refused until `Auth:Approvals:SessionPolicyDecision` and the session settings are configured |
| D-P53 password policy | 15–128 code points, local blocklist (113 entries plus repeat rules), must not contain the username, no composition rules | Startup refused until `Auth:Approvals:PasswordPolicyDecision` is configured. **Conflict to resolve:** D-A65 (Flutter) uses 8–128 |
| D-P45 never reuse usernames | `auth.username_reservations`, written with every account and never deleted | Account provisioning (create Captain) stays unmapped until `Auth:Approvals:UsernameReservationDecision` is configured |
| Admin MFA | Not implemented | To decide before production |

Nothing was recorded in the approvals register: none of these is approved.

## Defects found and fixed during local verification

- `bootstrap-admin` ignored `ASPNETCORE_ENVIRONMENT`, because a generic host reads only `DOTNET_ENVIRONMENT`. It therefore ran as Production and refused to run, which is the fail-closed outcome. It now resolves the environment the same way as the API.
- `DummyPasswordHash` (a singleton) depended on the scoped Identity hasher. Development's scope validation stopped the API from starting. It now builds its own stateless hasher from the singleton options. The test host now validates scopes too (`ValidateScopes`, `ValidateOnBuild`), so this kind of defect fails the suite.
- Idempotent replays used PascalCase JSON. They now use web (camelCase) serialization.
- The unused problem code `invalid_account_details` was removed. Name and phone errors are `400 validation_failed` field codes.

## Frontend impact (frontend folders were not changed)

| Client | Current behaviour | Backend R1 contract | Action when wiring |
|---|---|---|---|
| Web (`web_frontend/src/domain/account.ts`) | `USERNAME_PATTERN = /^[a-zA-Z0-9._-]{3,30}$/` | `^[A-Za-z0-9_.]{4,30}$` (D-A65): no hyphen, at least 4 characters | Align the pattern, or show the server's `username_characters` / `username_length` |
| Web | `PASSWORD_MIN_LENGTH = 6` (create) / any non-empty (sign-in) | Local/test: 15–128 (D-P53 open) | Show the server's `password_policy_violation` field codes; follow D-P53 once decided |
| Web | Session in the browser store and `localStorage` (prototype) | Access token in memory only; refresh in the `__Host-shahm_refresh` cookie; send `Origin` and `X-Shahm-Csrf: 1` on refresh and logout; `credentials: 'include'` | Replace the prototype session; never store tokens in `localStorage` |
| Captain app (`mobile_frontend`) | Validates 8–128 passwords, usernames per D-A65; `AccountBlockedException` → `SignInAccountBlocked` | Sign-in never reveals blocked, inactive or locked status: every failure is `401 invalid_credentials`. Suspension shows up as `401 invalid_session` / `invalid_refresh_token` on later calls | Map sign-in failures to the generic message. The blocked path at sign-in will not occur. Keep the refresh token in secure storage and follow the recovery table |
| Both | — | Error `code` values in the [matrix](../backend/API_CONTRACTS.md#error-code-matrix); 503 means "keep the session, retry later" | Map codes to Arabic copy |

## Pre-commit review follow-up (2026-12-05)

Source: owner review `SHAHM_AUTH_R1_PRE_COMMIT_REVIEW_FOR_CLAUDE.md`.

1. **Forwarded headers were trusted from any peer when `Network:TrustedProxies` was empty.** Both of ASP.NET Core's trust lists were cleared and nothing was added, so `X-Forwarded-For` could change the address used by the login/refresh limiter. **Fix:**
   - With no trusted proxy, the middleware is not added, and the options process nothing (which also covers `ASPNETCORE_FORWARDEDHEADERS_ENABLED`).
   - With proxies configured, only those exact IPs are trusted, with `ForwardLimit = 1`.
   - Invalid entries (host names, ranges) stop startup.
   - The middleware stays first in the pipeline.
   - Code: `Platform/Hosting/TrustedProxies.cs`.
   - Regression tests cover direct clients, an untrusted peer, the trusted proxy, and invalid configuration.
2. **Browser logout did not enforce the documented Origin/CSRF contract.** **Fix:**
   - The contract is checked against the session's stored client type before the transaction opens.
   - Browser: allow-listed `Origin` + `X-Shahm-Csrf: 1`, else `403 csrf_failed`, with nothing revoked.
   - Native: Bearer only; an `Origin` header returns `400 invalid_request`.
   - Every route now publishes its own `x-shahm-error-codes` in OpenAPI (from `WithProblems(ProblemKind…)` metadata), and logout lists `csrf_failed`. Before this, only the document-level catalog existed, contrary to what the contract doc said.
   - Tests: browser success (cookie expired), three rejected variants (session and refresh still usable), and native logout.
3. **Real-browser check:** Google Chrome 158 (headless, throwaway profile) with page `http://localhost:5173` → API `http://localhost:5147`. Login, refresh, CSRF-rejected logout, logout and refresh after logout all behaved as specified, and the cookie was not visible to JavaScript. **Runbook correction:** the earlier handover said to start the API on `127.0.0.1:5199`. From a `localhost` page, refresh then fails, because the browser withholds the `SameSite=Strict` cookie across sites. The documented endpoint is now `http://localhost:5147` (launch profile `http`). HTTPS is not needed in Chrome.
4. **Reproducible local PostgreSQL:** `backend/scripts/local-postgres.sh` (`up`, `secrets`, `migrate`, `status`, `test-env`, `down`, `reset --yes`), with data in git-ignored `backend/.local/postgres` on `127.0.0.1:55432`, refusing 5432. Tested from a clean state: the earlier scratchpad cluster was stopped and replaced.

The decision states are unchanged: D-P44, D-P45 and D-P53 remain local/test proposals, and Admin MFA remains open. Merchant provisioning and production deployment remain separate tasks.

## Local handover

- **PostgreSQL 18.4** from `backend/scripts/local-postgres.sh` on `127.0.0.1:55432`, with data in `backend/.local/postgres` (git-ignored; it survives reboots, and the script restarts it with `up`). This is not the PostgreSQL on port 5432.
- **Database `shahm_local`** is migrated (`AuthIdentityR1`) and contains **no Admin**.
- **Secrets** are in .NET user secrets: connection string, signing key, fingerprint key. Nothing secret is in the repository.
- **Create the Admin** (interactive; the password is typed twice and never echoed). Repeat this after the database is recreated (`reset --yes`, deleting `backend/.local/`, or dropping `shahm_local`):

  ```bash
  ASPNETCORE_ENVIRONMENT=Development dotnet run --project backend/shahm/shahm.csproj --no-launch-profile -- bootstrap-admin --username shahm_admin --database shahm_local
  ```

- **Run the API** on `http://localhost:5147`. Use the hostname `localhost` for browser pages too:

  ```bash
  dotnet run --project backend/shahm/shahm.csproj --launch-profile http
  ```

Full runbook: [`../backend/LOCAL_DEVELOPMENT.md`](../backend/LOCAL_DEVELOPMENT.md).

## Follow-up

Shared Staging preparation: [`2026-12-05-render-staging.md`](2026-12-05-render-staging.md).

## Not done (needs separate instructions)

Production deployment, production migration and production secrets; Merchant creation; any business module; commit or push.
