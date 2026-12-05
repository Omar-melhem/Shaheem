# Repository map (verified 2026-12-02; backend rows 2026-12-04)

| Path | What it is | Entry points |
|---|---|---|
| `web_frontend/` | React/Vite prototype of the Admin and Merchant portals (+ simulated Captain phone) | `src/main.tsx`, `src/app/App.tsx`; `npm run dev/test/build` |
| `mobile_frontend/` | Flutter Captain app | `lib/main.dart`; `flutter analyze`, `flutter test`; demo: `flutter run --debug --dart-define=SHAHM_DEMO=true` |
| `mobile_frontend/docs/` | Canonical Flutter docs **and** the project-wide approvals register | `docs/README.md` |
| `docs/` | Repository-level docs (this folder): project, decisions index, database, backend, web, quality, changelog | `docs/README.md` |
| `backend/shahm/` | ASP.NET Core Web project (`net10.0`): R1 authentication and Admin account endpoints, EF Core migration `AuthIdentityR1`, `bootstrap-admin` CLI; module folders; R4.1 design package in `docs/` | `shahm.csproj`, `Program.cs` |
| `backend/tests/` | `Integration/`: `Shahm.IntegrationTests` (78 tests, real disposable PostgreSQL); `Architecture/` still empty | `Integration/Shahm.IntegrationTests.csproj` |
| `shahem/` | **Separate nested Git repository** (no commits, files staged; untracked by the outer repository) with `shahem.sln` and `shahem_backend/` | — |
| `shahem/shahem_backend/` | .NET 10 console app printing "Hello, World!" — not a Web API | `Program.cs` |
| `src/` (root) | Stray folder tree with **no files** (`src/shared/components/layout`, `src/shared/hooks`); not used by any project | — |
| `.claude/` | Agent rules (`FRONTEND_QUALITY.md`), project skills and third-party agents | — |
| `docs/database/baseline-R2-2026-12-01/` | Owner's R2 database reference (dated input) | — |

Nothing was moved to match the documentation structure.
