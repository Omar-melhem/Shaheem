# Backend implementation status (verified 2026-12-02)

| Location | What it actually is |
|---|---|
| `backend/` | Empty directory (tracked in the outer repository as an empty folder) |
| `shahem/` | A **separate, untracked Git repository** (its own `.git`, no commits) holding `shahem.sln` and `shahem_backend/` |
| `shahem/shahem_backend/` | .NET console project (`net10.0`, `OutputType Exe`); `Program.cs` is `Console.WriteLine("Hello, World!");` — no Web API, Identity, EF Core, controllers or tests |

Consequences:

- No endpoint, database, authentication, SignalR hub or push sender exists. The web prototype runs entirely in the browser (Zustand store + localStorage); the Flutter app uses "not configured" placeholders (and a debug-only demo).
- No client calls an invented API. Contracts in [`API_CONTRACTS.md`](API_CONTRACTS.md) are **proposals**.
- Backend tests: none exist; nothing was run for the backend in this task. The console project was not built or modified.

| Capability | Approved direction | Implemented |
|---|---|---|
| ASP.NET Core Web API, REST `/api/v1`, OpenAPI, typed Dart/TS clients | Yes (D-A53, D-A54) | No |
| ASP.NET Identity (shared for all roles), JWT 15 min, refresh rotation | Yes (D-A53, D-A97; session length D-P44) | No |
| PostgreSQL + EF Core Npgsql + PostGIS | Yes | No |
| SignalR + FCM/APNs hints | Yes (D-A55, D-A72) | No |
| Transactional outbox, idempotency | Yes (D-A55, D-A56) | No |
