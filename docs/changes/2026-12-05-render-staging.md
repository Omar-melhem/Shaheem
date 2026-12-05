# 2026-12-05 — Shared Staging preparation (Render Free + Neon Free)

Source: owner brief `SHAHM_RENDER_FREE_STAGING_FOR_CLAUDE.md`. Baseline `488c579` on `merge/yousef-omar`. Local changes only: **not committed, not pushed, not deployed.** Runbook: [`../backend/STAGING_RENDER.md`](../backend/STAGING_RENDER.md).

## What changed

- **Staging environment and `staging` policy profile.**
  - The profile is accepted only when `ASPNETCORE_ENVIRONMENT=Staging`, and it needs `Auth:Approvals:StagingScopeAuthorization`, the owner's Staging-scoped authorization of the values in `appsettings.Staging.json`.
  - Captain provisioning in Staging needs a separate `StagingProvisioningAuthorization`.
  - Product decision fields are neither used nor satisfied, and no decision ID was invented.
  - The validator was not removed or relaxed, and the hosted process does not run as Development or Testing.
  - The API and `bootstrap-admin` share one policy check (`AuthOptionsValidator.PolicyErrors`).
- **Explicit policy values everywhere.**
  - `Auth:Session:Mode`, `LifetimeDays` and `Auth:Password:MinCodePoints`/`MaxCodePoints` no longer have code defaults. Every profile must set them, or startup is refused.
  - Development already set them; the test host now sets `Mode`.
- **Team access gate** (`Platform/Hosting/TeamAccess.cs`):
  - It is mandatory in Staging, and optional elsewhere through `TeamAccess:Enabled`.
  - It sits before routing, CORS, rate limiting and authentication, and covers everything except `/health/live` and `/health/ready`, including login, refresh and OpenAPI.
  - Each developer has a separate random token. Only SHA-256 digests are configured, and the comparison is constant-time across all entries.
  - Multiple entries allow rotation, and the header is removed after the check.
  - New problem code `403 team_access_denied`. It is 403 rather than 401 so that clients' session recovery does not trigger.
- **OpenAPI** is served in Staging, protected by the gate.
- **Container:**
  - `backend/Dockerfile` with SDK 10.0.404 / ASP.NET 10.0.15, pinned by tag and digest, non-root `app`, port 10000.
  - `backend/.dockerignore`.
  - `appsettings.Development.json` is excluded from publish output.
- **Fail-closed process exit.** As PID 1 in a container, an unhandled startup exception left the process hanging "up", because the abort signal is ignored for PID 1. `Program.cs` now exits with status 1 and the validation message there. Tests and local runs are unchanged.
- **Database:** `backend/deploy/staging/runtime-grants.sql`, least privilege for the runtime login: no DDL, no DELETE, audit INSERT-only, no migration history.
- **Operator tooling:** `backend/scripts/team-access-token.sh`.
- **Tests:** 16 new, 78 in total.
  - Team access: no/wrong/empty token on every route class, health open, session and role still enforced, rotation, OpenAPI, no token in logs.
  - Staging host: gated, provisioning off without its authorization, startup refused without team tokens or authorization, and `local-test` refused in Staging.
  - Validator unit tests.

## Forwarded headers and HTTPS on Render

Unchanged rules. Render's immediate proxy addresses are not verifiable, so `Network:TrustedProxies` stays empty. The per-IP limits then key on Render's proxy address, which the two testers share. HTTPS terminates at Render, and the redirect from `http://` must be checked after the first deploy (runbook §5).

## Decision states (unchanged)

D-P44, D-P45, D-P53 and Admin MFA keep their current states. Nothing was recorded in the approvals register. The Staging values are **proposals awaiting the owner's Staging-scoped authorization**. Merchant provisioning and production deployment remain separate tasks.

## Owner actions still needed

1. Authorize the Staging values for the Staging scope, and say whether Captain provisioning is included.
2. Authorize pushing a reviewed `staging` branch.
3. Create the Neon project and the Render service in your own accounts, and enter the credentials there (runbook §2–§4).
4. Run the two-developer checks on the real URL (runbook §5). Record the evidence here and in `VERIFICATION.md`.
