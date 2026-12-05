# Backend documentation

**Only the R1 authentication slice is implemented** (sign-in, sessions, refresh, Admin create Captain / reset / suspend; local/test policy profile; no production deployment). No order, dispatch, pricing or finance behaviour exists. Read [`IMPLEMENTATION_STATUS.md`](IMPLEMENTATION_STATUS.md) first. Each file marks clearly what is **implemented** and what is still **proposed**.

| File | Content |
|---|---|
| [`IMPLEMENTATION_STATUS.md`](IMPLEMENTATION_STATUS.md) | What exists in `backend/` and `shahem/` (R1 authentication) |
| [`LOCAL_DEVELOPMENT.md`](LOCAL_DEVELOPMENT.md) | Local PostgreSQL script, secrets, Admin bootstrap, running the API, browser rules, tests, trusted proxies |
| [`ARCHITECTURE.md`](ARCHITECTURE.md) | Approved stack, project path, folder tree and module responsibilities |
| [`API_CONTRACTS.md`](API_CONTRACTS.md) | Implemented auth routes and error-code matrix; proposed business commands and DTO separation per role |
| [`AUTHORIZATION_AND_SESSIONS.md`](AUTHORIZATION_AND_SESSIONS.md) | Permission matrix, identity, sessions; implemented R1 rules, cookie/CSRF transport and client recovery |
| [`REALTIME_AND_BACKGROUND_JOBS.md`](REALTIME_AND_BACKGROUND_JOBS.md) | SignalR, push, outbox, dispatch worker, tracking privacy |

Data design: [`../database/`](../database/README.md). Decisions: [`../decisions/INDEX.md`](../decisions/INDEX.md).
