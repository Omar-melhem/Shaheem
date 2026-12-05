# Backend architecture (approved direction; R1 authentication implemented)

Approved (D-A53–D-A56, D-A97): ASP.NET Core Web API, ASP.NET Identity, PostgreSQL via EF Core Npgsql (PostGIS for points), REST under `/api/v1` described by OpenAPI, generated typed Dart and TypeScript clients, RFC 9457 Problem Details with stable codes, SignalR for foreground events, FCM/APNs as "re-read" hints, a lightweight transactional outbox and idempotent business commands. No mandatory CQRS or microservices.

## Project and folder layout (one deployable)

The backend is **one ASP.NET Core Web project** at [`backend/shahm/shahm.csproj`](../../backend/shahm/shahm.csproj) (`Microsoft.NET.Sdk.Web`, `net10.0`, entry point `backend/shahm/Program.cs`). Code is organized by business module inside that project, following the R4.1 class design ([`backend/shahm/docs/02_CLASS_DIAGRAM_R4_1.md`](../../backend/shahm/docs/02_CLASS_DIAGRAM_R4_1.md)). Folders were created on 2026-12-04 ([task record](../changes/2026-12-04-backend-folder-structure.md)). The R1 authentication slice ([task record](../changes/2026-12-04-auth-identity.md)) added code to `Identity`, `Accounts`, `Finance`, `Tracking`, `Orders` and `Platform`. `Catalogue`, `Pricing` and `Dispatch` are still placeholders.

```text
backend/
├── .gitignore              # bin/ and obj/ for every backend project
├── shahm/                  # the single Web project (deployable)
│   ├── Program.cs          # API host; `bootstrap-admin` runs the offline CLI instead
│   ├── shahm.csproj
│   ├── appsettings*.json   # no secrets; Development selects the local-test policy profile
│   ├── docs/               # R4.1 design handoff package (ERD, class diagram, catalogs)
│   ├── Modules/
│   │   ├── Identity/
│   │   ├── Accounts/
│   │   ├── Catalogue/
│   │   │   ├── Contracts/        # interfaces other modules may use
│   │   │   ├── Domain/           # entities and rules, no ASP.NET/EF references
│   │   │   ├── Features/         # one folder per use case: Features/<UseCase>/
│   │   │   ├── Infrastructure/   # EF configuration and owned stores
│   │   │   └── Queries/          # read-only projections for display
│   │   ├── Pricing/
│   │   ├── Orders/
│   │   ├── Dispatch/
│   │   ├── Tracking/
│   │   └── Finance/
│   └── Platform/           # Persistence (DbContext, migrations, SQL), Problems, Idempotency,
│                           # Audit, Hosting (pipeline, health, OpenAPI), Cli (bootstrap-admin)
├── .local/                 # git-ignored: local PostgreSQL cluster (scripts/local-postgres.sh)
├── scripts/local-postgres.sh  # reproducible local PostgreSQL: up / secrets / migrate / status / down / reset
├── dotnet-tools.json       # dotnet-ef 10.0.15 (local tool)
├── global.json             # dotnet test uses Microsoft.Testing.Platform
└── tests/                  # test sources outside the Web project's source tree
    ├── Architecture/       # boundary checks (planned)
    └── Integration/        # Shahm.IntegrationTests: real disposable PostgreSQL (R1)
```

Modules get the subfolders (`Contracts/`, `Domain/`, `Features/<UseCase>/`, `Infrastructure/`, `Queries/`) when their first use case needs them. R1 uses `Identity/{Contracts,Domain,Features/{Sessions,AdminAccounts,BootstrapAdmin},Infrastructure,Security}` and `Accounts/{Domain,Features/CreateCaptain,Infrastructure}`.

### Cross-module rules in R1

- **One `ShahmDbContext`** for all modules. Each module contributes its own `IEntityTypeConfiguration` classes and owns its schema. A command runs in one database transaction opened by the feature handler (or by `IdempotentCommandRunner`), so the identity, role, profile, reservation, Captain, wallet, availability, audit and idempotency rows commit or roll back together.
- Other modules are reached only through `Contracts/` ports. `IAccountProvisioning` belongs to Identity. Finance owns `ICaptainWalletProvisioner`, Tracking owns `ICaptainAvailabilityProvisioner`, and Orders owns `ICaptainActiveDeliveryReader`. The Orders implementation returns "no active delivery" only while the orders tables do not exist, and throws (fails closed) if they appear without a real implementation.
- Every endpoint inside `/api/v1` requires authentication unless it is explicitly `AllowAnonymous` (login and refresh). The `/api/v1/admin` group requires the Admin role.
- `ShahmExceptionHandler` maps named database constraints and PostgreSQL error codes to stable problem codes, and maps an unavailable database to 503. Logs never contain request bodies, passwords, tokens, cookies, `Authorization` headers or connection strings.

## Module responsibilities

| Module (folder) | Owns (schemas) | Notes |
|---|---|---|
| `Modules/Identity` | `auth.*`, `accounts.user_profiles` | Users, sessions, refresh rotation, push registrations, credential reset. No order-ownership logic |
| `Modules/Accounts` | `accounts.merchants`, `merchant_pickup_locations`, `captains` | Merchant branches, pickup points, Captain business data |
| `Modules/Catalogue` | `reference.*` | Governorate → Area → Subdivision (one child level, D-A88), merchant categories, aliases/notes, area bundles (D-A100) |
| `Modules/Pricing` | `pricing.*` | Per-merchant destination price and coverage as two independent facts; copy pricing (D-A95). Separate folder from `Catalogue`, same deployable |
| `Modules/Orders` | `orders.*` | State machine, arrival, cancellation, scheduled commitments |
| `Modules/Dispatch` | `dispatch.*` | Offers, attempts, batches, Admin hand-off, background worker |
| `Modules/Tracking` | `tracking.*` | Availability and latest valid sample only |
| `Modules/Finance` | `finance.*` | Commission setting, wallets, recharges, ledger. Finance owns financial writes |
| `Platform/` | `system.*` | Unit of work, idempotency, outbox, audit, realtime transport, health, observability. Business rules stay in the owning module |

Rules: sensitive transitions are POST **business commands** (accept, arrive, pick up, start, complete, cancel, confirm commitment, start commitment, recharge, rate); ordinary data uses resource GET/PATCH. The server clock stamps every business time. Each command runs in one transaction with the locks described in [`../database/BUSINESS_TRANSACTIONS.md`](../database/BUSINESS_TRANSACTIONS.md). Other modules use a module only through its `Contracts/`.

Pending product decisions (D-P44–D-P54, C4, C6, E2, E5, E8) stay open; the folder layout does not settle any of them.

The separate `shahem/` repository (console project `shahem_backend`) is preserved as is. It is not the backend starting point; its fate is a separate owner decision.
