# Backend implementation status (verified 2026-12-04)

| Location | What it actually is |
|---|---|
| `backend/shahm/` | The single ASP.NET Core Web project (`net10.0`). It implements **authentication and Admin account lifecycle (R1)**: Identity in schema `auth`, sessions, refresh rotation, the RFC 9457 error contract, idempotent Admin commands, audit, health checks, OpenAPI (Development/Testing), and the offline `bootstrap-admin` command. Untracked in the outer repository (not committed) |
| `backend/shahm/Modules/{Identity,Accounts,Finance,Tracking,Orders}/` | R1 code. Identity owns users, sessions and tokens. Accounts implements Create Captain. Finance and Tracking provide only the "create wallet / availability for a new Captain" ports. Orders provides only the active-delivery guard port. See [`ARCHITECTURE.md`](ARCHITECTURE.md) |
| `backend/shahm/Modules/{Catalogue,Pricing,Dispatch}/` | Folders only (`.gitkeep`) |
| `backend/shahm/Platform/` | Persistence (`ShahmDbContext`, migration `AuthIdentityR1`, reviewed idempotent SQL in `Persistence/Migrations/sql/`), problems, idempotency, audit, hosting, CLI |
| `backend/tests/Integration/` | `Shahm.IntegrationTests` (xUnit v3 on Microsoft.Testing.Platform): **62 tests** against real disposable PostgreSQL. Each test class gets a fresh migrated database |
| `backend/tests/Architecture/` | Empty (`.gitkeep`); boundary tests are not written yet |
| `backend/shahm/docs/` | R4.1 design handoff package (reference only) |
| `shahem/` | A separate Git repository (console project). Preserved unchanged; not the backend starting point |

## Capabilities

| Capability | Approved direction | Implemented |
|---|---|---|
| ASP.NET Identity, shared for all roles; no public registration | D-A53, D-A97 | **Yes (R1)**: schema `auth`, one role per user, no Identity UI or API routes |
| JWT 15 min + server-side session check + refresh rotation and reuse detection | D-A53, D-A97 | **Yes (R1)** |
| Session length | D-P44 open | **Local/test proposal only**: fixed 30 days. Other profiles refuse to start without the decision |
| Password policy | D-P53 open | **Local/test proposal only**: 15–128 code points, local blocklist |
| Never reuse usernames | D-P45 open (mechanism) | **Local/test proposal only**: `auth.username_reservations`. Provisioning is unmapped elsewhere |
| One device session per Captain | D-A97 | **Yes (R1)**, enforced by a partial unique index |
| Admin create Captain / reset password / suspend-activate | D-A53 | **Yes (R1)** |
| Admin create Merchant | D-A53 | **No**: needs Catalogue (categories, governorates, areas) and pickup points |
| REST `/api/v1`, OpenAPI | D-A53, D-A54 | **Partial**: auth routes; OpenAPI served in Development/Testing |
| Generated typed Dart/TS clients | D-A54 | No |
| RFC 9457 Problem Details with stable codes | D-A53 | **Yes (R1)** ([matrix](API_CONTRACTS.md#error-code-matrix)) |
| Idempotent commands | D-A56 | **Yes** for Admin account commands (`system.idempotency_records`) |
| Audit | Approved | **Yes** for sign-in, refresh reuse, logout and Admin account actions (`system.audit_events`) |
| PostgreSQL + EF Core Npgsql, migrations | Yes | **Yes (R1)**: 16 tables. PostGIS is not used yet |
| Transactional outbox, SignalR, push | D-A55, D-A72 | No |
| Orders, Dispatch, Pricing, Catalogue, Finance ledger | Approved | No |
| Architecture tests | Proposed | No |
| Production deployment, production migration, production secrets | — | **No**: these need separate instructions |

## Local run (Development)

Runbook: [`LOCAL_DEVELOPMENT.md`](LOCAL_DEVELOPMENT.md). It covers the reproducible PostgreSQL in `backend/.local/` (`backend/scripts/local-postgres.sh`), user secrets, the Admin bootstrap (repeated after the database is recreated), the API on `http://localhost:5147`, browser rules, tests and `Network:TrustedProxies`. Nothing secret is checked in. `appsettings.json` sets no policy profile, so the app does not start until one is configured. `appsettings.Development.json` selects `local-test`.
