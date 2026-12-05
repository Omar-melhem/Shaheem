# Project status (2026-12-04)

| Component | State | Detail |
|---|---|---|
| Web portals | Prototype, browser-only data; aligned with the 2026-12-02 decisions except the follow-ups | [`../frontend/web/IMPLEMENTATION_STATUS.md`](../frontend/web/IMPLEMENTATION_STATUS.md) |
| Captain app | Client implemented with placeholders/demo; arrival added, decline path removed | [`../frontend/mobile/INTEGRATION_AND_STATUS.md`](../frontend/mobile/INTEGRATION_AND_STATUS.md) |
| Backend | **R1 authentication only** (2026-12-04, local/test): Identity, sessions, refresh rotation, Admin create Captain / reset / suspend, migration `AuthIdentityR1`, 62 integration tests. No business modules; no deployment. Console stub in separate `shahem/` | [`../backend/IMPLEMENTATION_STATUS.md`](../backend/IMPLEMENTATION_STATUS.md) |
| Database | Proposed design (R3); R1 subset implemented as migration `AuthIdentityR1` (16 tables, local/test databases only) | [`../database/README.md`](../database/README.md) |
| Open decisions | 13 items (D-P38, D-P41, D-P44–D-P53, transfer reference) | [`../decisions/OPEN_QUESTIONS.md`](../decisions/OPEN_QUESTIONS.md) |

Latest verification: [`../quality/VERIFICATION.md`](../quality/VERIFICATION.md). Not done in this task: deployment, push, merge to `main` (forbidden by the assignment).
