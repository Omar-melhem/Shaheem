# Backend documentation

**There is no running backend.** Read [`IMPLEMENTATION_STATUS.md`](IMPLEMENTATION_STATUS.md) first. The other files separate the **approved direction** from **proposed contracts**; none describes implemented behaviour.

| File | Content |
|---|---|
| [`IMPLEMENTATION_STATUS.md`](IMPLEMENTATION_STATUS.md) | What exists in `backend/` and `shahem/` (nothing usable yet) |
| [`ARCHITECTURE.md`](ARCHITECTURE.md) | Approved stack and module layout proposal |
| [`API_CONTRACTS.md`](API_CONTRACTS.md) | Proposed resources and business commands, errors, DTO separation per role |
| [`AUTHORIZATION_AND_SESSIONS.md`](AUTHORIZATION_AND_SESSIONS.md) | Permission matrix, identity, sessions |
| [`REALTIME_AND_BACKGROUND_JOBS.md`](REALTIME_AND_BACKGROUND_JOBS.md) | SignalR, push, outbox, dispatch worker, tracking privacy |

Data design: [`../database/`](../database/README.md). Decisions: [`../decisions/INDEX.md`](../decisions/INDEX.md).
