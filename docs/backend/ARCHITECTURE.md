# Backend architecture (approved direction; not built)

Approved (D-A53–D-A56, D-A97): ASP.NET Core Web API, ASP.NET Identity, PostgreSQL via EF Core Npgsql (PostGIS for points), REST under `/api/v1` described by OpenAPI, generated typed Dart and TypeScript clients, RFC 9457 Problem Details with stable codes, SignalR for foreground events, FCM/APNs as "re-read" hints, a lightweight transactional outbox and idempotent business commands. No mandatory CQRS or microservices.

## Proposed module layout (one deployable)

| Module | Owns (schemas) |
|---|---|
| Identity & Sessions | `auth.*`, `accounts.user_profiles` |
| Accounts | `accounts.merchants`, `merchant_pickup_locations`, `captains` |
| Catalogue & Pricing | `reference.*`, `pricing.*` |
| Orders | `orders.*` (state machine, arrival, cancellation, scheduled commitments) |
| Dispatch | `dispatch.*` + a background worker (batches, expiry, Admin hand-off) |
| Tracking | `tracking.*` (latest sample only) |
| Finance | `finance.*` (commission setting, wallets, recharges, ledger) |
| Platform | `system.*` (idempotency, outbox, audit) |

Rules: sensitive transitions are POST **business commands** (accept, arrive, pick up, start, complete, cancel, confirm commitment, start commitment, recharge, rate); ordinary data uses resource GET/PATCH. The server clock stamps every business time. Each command runs in one transaction with the locks described in [`../database/BUSINESS_TRANSACTIONS.md`](../database/BUSINESS_TRANSACTIONS.md).

The repository's `shahem/shahem_backend` console project is the intended starting point only if the owner confirms it; converting it is a separate task (it is an untracked nested repository today).
