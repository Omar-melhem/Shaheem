# SHAHM backend diagrams · R4.1 revision notes

**2026-12-03 · Design artifacts for review.** The repository's R3 ERD and earlier class model are the sources. The 32 domain-table design maps 253 stored fields and retains six read projections. Stock ASP.NET Identity's technical tables remain a documented reconciliation item outside that count.

## R4.1 · Response to the four review points

| Review point | Design change and verification |
|---|---|
| Three Identity-internal dependencies | Orders checks ownership locally against `Accounts.Contracts.IMerchantOwnershipReader`, using the order locked for cancellation. Platform's `ShahmHub` uses `Identity.Contracts.IActiveSessionReader` and its own subscription policy, which reads public order access facts. The old cross-module `ResourceAuthorizer` is removed. The comparable constructor scan finds three business-module internal references in R4 and zero in R4.1. |
| Generated area-name key | Page 11 identifies the `IMMUTABLE` function and links by filename to the [complete SQL candidate and mapping examples](AREA_NAME_NORMALIZATION_R4_1.md). The current behavior preserves diacritics and tatweel. Node compared 103 fixtures against the original TypeScript expression. Starting temporary PostgreSQL was blocked at shared-memory allocation, so target SQL execution is still outstanding. |
| Eligibility fan-in | `Dispatch.Contracts.ICaptainOfferEligibility` captures a coherent decision. AcceptOffer locks the order before the Captain scope and rechecks live eligibility. DispatchEngine uses bounded set reads to filter batches without locking each candidate. Each consumer now holds seven dependencies, down from ten. Counts remain review signals. |
| Ledger amount provenance | `ILedger.PostCommissionDebitAsync` takes `commissionSnapshotFils` sourced from the already-locked order's stored `commission_amount_fils_snapshot`. The caller cannot use the current commission rate as the posting amount. No new capture point or fallback rate is selected. |

The 23 original review items keep their R4 dispositions below. R4.1 adds no stored field or endpoint.

## ERD changes

| Review item | R4 change | Scope |
|---|---|---|
| E1 | Add generated `areas.normalized_name` and scoped, null-aware uniqueness. | Preserve the existing normalization. R4 targets PostgreSQL 15+ for the shown uniqueness syntax. Verify comparable fixtures for TypeScript and the future server/database normalization. |
| E3 | Compound self-FK `(parent_area_id, governorate_id)` to `(id, governorate_id)` and target unique key. | A root has no parent. The link now shows both columns, with the existing one-child-level rule retained. |
| E4 | Compound Order-to-pickup FK `(pickup_location_id, merchant_id)` to `(id, merchant_id)`. | Technical proposal in R4. Separate merchant association remains; the order cannot point to another merchant's pickup. |
| E5 | Add generated unique `orders.order_number`. | Technical proposal for an operational reference. Public formatting and visibility are a separate choice. Authorization still uses the actual order and owning session. |
| E6 | Name the checks for documented order states, kinds, timestamps, optional phone and fee increments. | Preserve R3 storage allowance for a historical zero fee. New orders still require a positive active price. D-P47-specific constraints are outside this change. |
| E7 / C5 | Add `outbox_messages.lease_token`, paired lease fields, and the partial due index. | Both processing-success and retry updates match the current token and clear the lease fields. `OutboxMessage.Id` is the stable hint `EventId` through retries. |
| E9 | Document entry type, sign, required order/recharge references, audited manual adjustments and the existing effect uniqueness. | Ledger stays unpartitioned. A manual adjustment constraint does not grant or design a public adjustment action. |
| E10 | Partial unique index for one unrevoked `captain_mobile` row per user. | Technical proposal. Under the user lock, revoke all preceding unrevoked sessions, including expired rows, before insertion. Session-month semantics remain D-P44. |
| R3 drawing corrections | Group `(attempt_id, batch_number)` and `(actor_user_id, command_type, operation_key)` and use `UQc` in the drawing. | No scalar unique flags for `batch_number` or `operation_key`. |

See the [exact R4 constraint register](CONSTRAINTS_R4.md) and [ERD-to-C# mapping](ERD_MAPPING.md). The constraints and index specifications are documentation for a later implementation; no migration was written or applied.

## Class design changes

- **C1–C3.** Replace the broad Orders, Dispatch, Accounts and Tracking services with feature-sized handlers inside one ASP.NET Core deployable. Public adapters deal in contracts and immutable facts. Orders owns order and assignment writes through `IOrderAssignmentWriter`. Dispatch owns offers via `IDispatchOfferControl`. Finance owns the wallet and ledger via `ILedger`. Accounts and Tracking expose only the facts or operations other modules need. Do not treat a C# class count as a quality requirement; review high fan-in with its operation and responsibility.
- **C5.** `IOutboxStore` returns `OutboxLease`. Claim only due, unfinished rows without a current lease; release/mark only with the token. An older worker returns `false` once the row belongs to a newer attempt. External delivery remains at-least-once. Replayed hints use the same `EventId`; commission uniqueness lives in PostgreSQL, independently of delivery.
- **C8.** Six named R3 read projections are now typed `IReadRow` projections. Query adapters read via `IReadDb`. Use an internal read context and a read-only principal, including for parameterized SQL. Operational screens and authorization that cannot tolerate lag must use an appropriate consistent source. Command guards read the primary via owner contracts in the scoped write unit of work.
- **C12.** SignalR foreground and FCM/APNs mobile stay in the design under D-A55. The Flutter carrier comparison remains an evidence-gated review item. REST/PostgreSQL are authoritative; the location view is limited by D-A96 per order and live assignment.

Open the linked front pages of the editable class workbook first. `05 Key use cases` shows the reduced paths for create, accept and complete. `06 Decision queue` contains alternatives. Full member and relationship sheets are kept as a reference, alongside searchable catalogs. The 80 HTTP operations are still proposed and their method/path pairs are preserved. [Current API catalog](API_CATALOG.md)

## Candidates awaiting an explicit choice

| Item | What stays out of the working schema or endpoint |
|---|---|
| E2 | Removing Arabic diacritics/tatweel. Check collisions in actual data and agree what counts as an equal name. |
| E8 / C7 | `estimated_captured_at`, required `sentAt` and a revised sampling clock. Capture-to-send difference alone cannot bound transport delay. Evaluate clock jumps, delayed delivery, current session, sequence resets and the 89 + 89 second example. Current decision still requires server receipt, valid fix and acceptable accuracy. |
| E11 / C9 · D-P47 | New compulsory snapshot check and capture time. Show Orders-owned timing policy separately and read the rate through Finance. Existing nullable legacy snapshot fields remain identifiable; NULL is never zero commission. |
| C4 | Whether a new key on an already delivered order returns the historical receipt to the actual finishing Captain. Same key + same payload is still a replay. Access to another Captain's order remains rejected. |
| C6 | Exact `expectedFeeFils` payload and `409 fee_changed` / `422 not_orderable` contract. Candidate shows a new key after explicit price reconfirmation. The active request shape preserves the R3 baseline while still requiring the authoritative server fee. |
| C10 · D-P45 | `auth.username_reservations`. Proposed append-only table remains separate from R4 and from the write context. The rule against reusing usernames remains approved. |
| C11 · D-P46 | `dispatch.attempts.policy_snapshot`. Candidate may preserve historical policy; no active field or invented production batch settings. |
| C12 | Replace Captain foreground SignalR with push only if the owner approves a change after representative device tests. |

## Future verification required before adoption

- State, fee, area normalization, pickup ownership and session lifecycle rules on the actual PostgreSQL/PostGIS version and migration SQL.
- Competing acceptance, arrival vs cancellation, two wallet recharges and duplicate completion with different keys. Inject a fault after a database write but before commit and verify a clean rollback.
- Two outbox workers, lease turnover, crash after send and before marking, and a repeated notification with the original id.
- Tenant isolation, cancellation/receipt authorization and removal of merchant location after pickup. Test active session revocation through both REST and the realtime path.

**Reading sources:** [PostgreSQL constraints](https://www.postgresql.org/docs/current/ddl-constraints.html), [PostgreSQL generated columns](https://www.postgresql.org/docs/current/ddl-generated-columns.html), [PostgreSQL worker locking](https://www.postgresql.org/docs/current/sql-select.html#SQL-FOR-UPDATE-SHARE), [EF Core no-tracking reads](https://learn.microsoft.com/en-us/ef/core/querying/tracking). These sources support design mechanics. They do not establish that migration SQL or the service has been tested.
