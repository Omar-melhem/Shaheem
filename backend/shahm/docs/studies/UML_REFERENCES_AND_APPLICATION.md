# UML references studied and applied

Reviewed on **2026-12-02**. The three requested pages inform notation and readability. They do not decide SHAHM business rules, database policy or the .NET stack.

| Reference | Relevant guidance taken | Application here |
|---|---|---|
| [Agile Modeling — UML Class Diagram Guidelines](https://agilemodeling.com/style/classdiagram.htm) | Separate analysis from implementation detail; give classes clear responsibilities, typed design members and language-appropriate names; distinguish interfaces from implementations. | PascalCase C# types, I-prefixed ports, named async operations, module responsibility notes, separate Domain/Contract/Adapter stereotypes. |
| [Visual Paradigm — UML Class Diagram Tutorial](https://www.visual-paradigm.com/guide/uml-unified-modeling-language/uml-class-diagram-tutorial/) | Use name/attribute/operation compartments and visibility; distinguish association, dependency, inheritance, realization and whole/part relationships. | Three editable member compartments; +/−/# visibility; hollow triangles for inheritance/realization; filled diamonds only for owned drafts; associations for persistent references. |
| [Creately — UML Class Diagram Cheat Sheet](https://creately.com/guides/uml-class-diagram-cheat-sheet/) | Keep relationship meanings and multiplicities consistent; name recursive roles and preserve readable diagrams. | Area→Area names ParentAreaId, optionality is explicit, related pages use linked references, and long members are wrapped rather than silently omitted. |

## Decisions made specifically for this package

1. An ERD is not automatically a backend class diagram. The domain mapping is supplemented with use-case services, HTTP contracts/controllers, policies, stores, workers and provider adapters.
2. Database FKs are modeled as associations. They do not imply object ownership or cascading database deletion. User/role inheritance is limited to actual ASP.NET Identity base types.
3. External APIs and libraries are shown as external boundaries/artifacts. `GoogleRoutesClient` is a C# adapter; `GoogleRoutesApi` is a remote system. A NuGet package is not a domain class.
4. A complete system on one giant canvas is difficult to read. The file has a linked index, architecture page, member pages grouped by module, relationship pages and dependency-manifest pages. Reference cards are views of existing types, not new classes.
5. The class catalog contains all modeled members and responsibilities. Basic constructors/generated accessors and vendor internals are intentionally outside the design surface, explicitly stated rather than hidden behind ellipses.
6. Generic C# type notation is retained in signatures. The diagram is a design model, not source code; it does not claim to compile or implement the business rules by itself.

## Official technical documentation also checked

- [.NET release support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) — choice of a supported LTS baseline.
- [Identity EF model customization](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/customize-identity-model?view=aspnetcore-10.0) — inherited account types and framework persistence reconciliation.
- [ASP.NET Core OpenAPI](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/overview?view=aspnetcore-10.0) — generated contract direction.
- [SignalR authentication/authorization](https://learn.microsoft.com/en-us/aspnet/core/signalr/authn-and-authz?view=aspnetcore-10.0) — connection identity and application revocation checks.
- [EF Core transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions) — atomic command boundaries.
- [ASP.NET hosted services](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-10.0) — worker lifecycle and scopes.
- [Npgsql NetTopologySuite mapping](https://www.npgsql.org/efcore/mapping/nts.html) — PostgreSQL/PostGIS spatial integration.
- [HTTP resilience](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience) — provider timeouts and bounded retries.
- [Firebase Admin setup](https://firebase.google.com/docs/admin/setup), [FCM HTTP v1](https://firebase.google.com/docs/cloud-messaging/send/v1-api), [Apple client configuration](https://firebase.google.com/docs/cloud-messaging/ios/get-started) — server/client notification boundaries.
- [Google Routes compute](https://developers.google.com/maps/documentation/routes/compute_route_directions), [traffic preferences](https://developers.google.com/maps/documentation/routes/config_trade_offs), [field masks](https://developers.google.com/maps/documentation/routes/choose_fields) — pickup route adapter.
- [OpenAPI Generator Dart](https://openapi-generator.tech/docs/generators/dart/), [TypeScript fetch](https://openapi-generator.tech/docs/generators/typescript-fetch/) — proposed client generation.
- [Testcontainers PostgreSQL](https://dotnet.testcontainers.org/modules/postgres/), [xUnit v3](https://xunit.net/docs/getting-started/v3/getting-started) — proposed test tools.

These links support the technology choices, not a claim that packages were restored, providers authenticated or backend integration tests passed. Exact compatibility is verified at implementation time.
