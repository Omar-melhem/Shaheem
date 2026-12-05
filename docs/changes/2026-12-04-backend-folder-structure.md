# 2026-12-04 — Backend folder structure

## Request

| Item | Value |
|---|---|
| Date | 2026-12-04 (Asia/Amman) |
| Source | Owner task file `SHAHM_BACKEND_FOLDER_SETUP_FOR_CLAUDE.md` |
| Scope | Create module folders in the existing Web project, add backend build-output ignore rules, update docs, run checks. No business endpoints, new projects or packages, migrations, or moving/deleting the console scaffold |
| Branch | `merge/yousef-omar` at `e417ea9`, working tree with untracked `backend/` and `shahem/`. Nothing committed, pushed or merged |
| Decisions | Applicable: D-A53–D-A56, D-A88, D-A95, D-A97, D-A100, D-A102. No decision added or changed. Pending items (D-P44–D-P54, C4, C6, E2, E5, E8) stay open |
| Design reference | `backend/shahm/docs/02_CLASS_DIAGRAM_R4_1.md` (R4.1) for module names and boundaries |

## What changed

- **Project path.** The backend is the existing Web project `backend/shahm/shahm.csproj` (`Microsoft.NET.Sdk.Web`, `net10.0`, `Program.cs`). Unchanged by this task.
- **Folders created** (each with `.gitkeep`):
  - `backend/shahm/Modules/{Identity,Accounts,Pricing,Orders,Dispatch,Tracking,Finance}/`
  - `backend/shahm/Modules/Catalogue/{Contracts,Domain,Features,Infrastructure,Queries}/` — Catalogue is the candidate first slice
  - `backend/shahm/Platform/`
  - `backend/tests/{Architecture,Integration}/` — outside the Web project's source tree
- **Ignore rules.** New `backend/.gitignore` with `[Bb]in/` and `[Oo]bj/`, covering the Web project and future test projects.
- **Docs.** [`../backend/ARCHITECTURE.md`](../backend/ARCHITECTURE.md) (project path, tree, module responsibilities; Catalogue and Pricing as separate folders in one deployable), [`../backend/IMPLEMENTATION_STATUS.md`](../backend/IMPLEMENTATION_STATUS.md), and stale "backend is empty / no Web API" statements in [`../README.md`](../README.md), [`../backend/README.md`](../backend/README.md), [`../project/REPOSITORY_MAP.md`](../project/REPOSITORY_MAP.md), [`../project/STATUS.md`](../project/STATUS.md), [`../database/README.md`](../database/README.md) and [`../database/EVOLUTION.md`](../database/EVOLUTION.md). Historical verification records are unchanged.

## Preserved

- `shahem/` (separate repository, staged files, `.idea/`, `.DS_Store`) — untouched.
- `web_frontend/src/features/auth/components/LoginBrand.tsx` local edit — untouched.
- `backend/shahm/docs/` design package — untouched. Adopting the ERD/class diagram into canonical locations is a separate task.
- `mobile_frontend/` and `web_frontend/` — read only.

## Implementation status

Planned → **Implemented** (folders, ignore rules, docs). **Verified**: scaffold build, ignore rules, placeholders — see [`../quality/VERIFICATION.md`](../quality/VERIFICATION.md) (entry dated 2026-12-04). No backend capability changed status; all business capabilities remain not implemented.
