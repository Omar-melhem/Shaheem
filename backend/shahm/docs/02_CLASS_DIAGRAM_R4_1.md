# Class Diagram R4.1 · Responsibilities and contract boundaries

The editable workbook contains **440 declared application types and selected framework/integration boundaries, 573 declared relationships, 80 proposed REST operations and 124 pages**. Some visual pages repeat linked class cards and edges for navigation; counts in the machine-readable model identify the actual declarations. The class model describes one ASP.NET Core deployment organized by business module. It is a C# design surface, with parameters, operations, state and dependencies, rather than a mechanically generated copy of PostgreSQL. [Editable diagram](models/SHAHM_BACKEND_CLASS_DIAGRAM_2026-12-03_R4_1.drawio) · [Full class catalog](reference/CLASS_CATALOG.md) · [80 HTTP proposals](reference/API_CATALOG.md)

Start in `00 START`. Use `05 Key use cases` for the overall command flow, `06 Decision queue` for proposals and `07 R4.1 review` for the four refinements. Use searchable [class_model.json](models/class_model.json) for exhaustive review. Full detail pages have native editable member compartments and separate relationship views.

## Code ownership and deployment shape

Organize a single ASP.NET Core project by business module with feature folders such as `Modules/Orders/Features/CreateOrder/`. Domain entities and rules avoid ASP.NET/EF references. Feature handlers coordinate authorization, transactions and use cases. Owned stores satisfy application ports. Modules expose intentionally narrow `Contracts/` with facts, IDs, input/output models and named capabilities. Infrastructure and host composition provide EF, Identity, workers, adapters and configuration. A later split into projects can follow proven module boundaries. A separate worker deployment can be evaluated without first creating separate services or transactions.

| Module | Owns | Representative boundaries |
|---|---|---|
| Identity | Users, profile, sessions, refresh, registrations, credential reset | `IIdentityGateway`, `IActiveSessionReader`, `ISessionLifecycle`, profile readers/writers. Identity has no order-ownership logic. |
| Accounts | Merchants, pickups, Captains and local business profile | `IMerchantOrderContextReader` for creating orders, `IMerchantOwnershipReader` for identity of the owner, `IAccountDispatchReader` for Captain account facts. |
| Catalogue | Governorates, areas, category, name and hierarchy matching | `IAreaCatalogueReader`; `AreaBundlePlanner`; ordered locks around catalogue writes. |
| Pricing | Coverage, prices and copy plans | `IDeliveryFeeQuote`; price-copy planner and scoped consistency. |
| Orders | Order, assignment, milestones, commitment and access context | `IOrderAssignmentWriter`, `IOrderAccessReader`, `IOrderTrackingReader`, `IOrderDispatchReader`; order-state validation. |
| Dispatch | Offers, attempts, scheduling of batches, broadcast and queue | `IDispatchOfferControl`, `ICaptainOfferEligibility`, `DispatchEngine` and worker paths. |
| Tracking | Latest valid sample, availability and pickup-route handling | `ITrackingEligibilityReader`, `ICaptainSpatialCandidateReader`, `IRouteProvider`; privacy rules. |
| Finance | Wallet, rate, recharge and ledger | `ILedger`, `ICommissionRate`, `ICaptainWalletProvisioner`; Finance owns financial writes. |
| Platform / Host | Unit of work, reliable delivery, realtime transport, operation context, health and observability | `CommandExecutor`, `IReadDb`, `IOutboxStore`, `ShahmHub`, `OrderSubscriptionAuthorizer`, `OperationContextFactory`, `CompositionRoot`. |

For a command, pass the **same scoped write context/transaction** through participating owned adapters. Do not insert a second connection or independent save into `ILedger` or assigned-order writes. For display queries, use `IReadDb` with read-only projections and a candidate read-only principal. The read context has no write API and stays outside feature-command invariant checks. Use the primary or another explicitly consistent path for resource access, session revocation, immediate post-write responses and private tracking. The absence of a direct private dependency in the class model is an architectural check; eventual source-level tests should guard layers, writable context access and owner-private types.

R4.1 addresses the last three tracked private dependencies. `MerchantCancelHandler` consumes merchant ownership through Accounts and checks it against the locked order in Orders. `ShahmHub` consumes Identity's public session contract and its local `OrderSubscriptionAuthorizer`, which uses public Orders access facts. It does not rely on a foreign internal authorizer or on a SignalR group as proof of permission. `AcceptOfferHandler` and `DispatchEngine` both moved from 10 held dependencies to 7 by using `ICaptainOfferEligibility`. Its locked acceptance path and bounded batch read path remain distinct. Review high dependency counts in context; a hard maximum would reward indirection without clarifying responsibilities.

## Core command and read boundaries

| Path | Ownership and effect | Typical collaborators |
|---|---|---|
| Create order | Orders resolves the authenticated merchant, verifies eligible destination and current fee, snapshots data, saves order/event/outbox in one transaction | `CreateOrderHandler` → merchant context, pricing quote, order store, dispatch control, outbox. `ExpectedFeeFils` is pending C6. |
| Accept offer | Dispatch coordinates the first valid accept; Orders owns assignment and order state | `AcceptOfferHandler` → lock order, evaluate Captain with current session/location, call assignment writer, update owned offer state, withdraw competing offers. |
| Merchant cancel | Orders owns cancel and first-arrival guard; Dispatch withdraws offers | `MerchantCancelHandler` → lock order and verify merchant user through `IMerchantOwnershipReader`; no creation-only pickup or price precondition. |
| Complete delivery | Orders ends assigned work; Finance posts the existing immutable amount | `CompleteDeliveryHandler` → Order/assignment guards, `ILedger.PostCommissionDebitAsync(... commissionSnapshotFils ...)`, ledger, events and Outbox. Same transaction. Current commission rate is never sampled when posting the debit. D-P47 still governs capture timing. |
| Read role-specific state | Query adapter returns an authorized DTO built from projections | `EfOrderQueries`, catalogue/account/finance/tracking query adapters using read-only data. Members in underlying rows may be private. |
| Deliver hints | Platform leases a durable event, resolves currently authorized recipients and sends after commit | `IOutboxStore` returns `OutboxLease`; conditional success/retry with token; stable `InvalidationHint.EventId`, SignalR and FCM/APNs. |

The `controller` boxes group related HTTP operations. They do not prescribe injection of every route's handlers into one controller. Give each normal entry point only the collaborators it actually uses. Candidate route details will be frozen in an actual OpenAPI document after review. Pending C4 affects receipt replay with a different key; same-key replay and double-debit protection are separate invariants.

## UML notation and what it communicates

- Three boxes show the classifier name, attributes and operations. Visibility markers reflect C# design. `«reference»` cards link to the complete card.
- Generalization uses a solid line and hollow triangle for true inheritance, such as an Identity base. Realization uses a dashed hollow-triangle line for an adapter that implements an interface. Dependency indicates use; an association indicates a held relationship or FK mapping.
- Multiplicity comes from the associated data constraint. Whole/part composition is reserved for owned in-memory drafts such as an area bundle and its nested rows. It implies no database cascade.
- An external API is an integration boundary, while its C# adapter carries the calling methods. Framework/library internals are represented only as far as this design consumes them. [UML study](studies/UML_REFERENCES_AND_APPLICATION.md)

## Technology and external adapters

The currently proposed baseline is .NET 10 LTS / ASP.NET Core 10, with aligned EF Core and Npgsql major versions, PostGIS through NetTopologySuite, ASP.NET Identity, JWT Bearer, first-party OpenAPI, in-process SignalR and hosted services. At implementation time confirm exact compatible patches and resolve credentials from the deployment environment. FCM server delivery uses Firebase Admin and Google credentials; Apple delivery is through APNs as configured in Firebase. Google Routes computes merchant pickup only. Testcontainers/PostGIS and an ASP.NET test host are future integration tools; OpenAPI Generator is build-time for Dart/TypeScript clients. The [library catalog](reference/LIBRARIES_AND_EXTERNAL_APIS.md) is the complete proposed dependency list and [manifest](models/library_manifest.json) is its structured equivalent. [SignalR scaling](https://learn.microsoft.com/en-us/aspnet/core/signalr/scale?view=aspnetcore-10.0) · [Identity model](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/customize-identity-model?view=aspnetcore-10.0) · [Npgsql spatial mapping](https://www.npgsql.org/efcore/mapping/nts.html)
