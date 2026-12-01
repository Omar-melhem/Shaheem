# SHAHM | شهم — project documentation

Repository-level documentation (English; UI strings stay Arabic). Start here.

| Folder | Purpose |
|---|---|
| [`project/`](project/OVERVIEW.md) | [Overview](project/OVERVIEW.md), [repository map](project/REPOSITORY_MAP.md), [status](project/STATUS.md) |
| [`decisions/`](decisions/INDEX.md) | [Where decisions live](decisions/INDEX.md), [implementation alignment 2026-12-02](decisions/IMPLEMENTATION_ALIGNMENT.md), [open questions](decisions/OPEN_QUESTIONS.md) |
| [`database/`](database/README.md) | Proposed PostgreSQL design: schema, dictionary, constraints, transactions, read models, evolution, ERD, R2 baseline |
| [`backend/`](backend/README.md) | What exists (nothing runnable), approved architecture, proposed API contracts, authorization/sessions, realtime |
| [`frontend/`](frontend/README.md) | [Web portals](frontend/web/README.md) and the [Captain app index](frontend/mobile/README.md) |
| [`quality/`](quality/VERIFICATION.md) | Verification log (commands and results) |
| [`changes/`](changes/CHANGELOG.md) | Changelog |

## Single-reference policy (D-A99)

- The **only approvals register** is [`mobile_frontend/docs/decisions/ARCHITECTURAL_DECISIONS.md`](../mobile_frontend/docs/decisions/ARCHITECTURAL_DECISIONS.md). It covers the whole project.
- Flutter docs stay in [`mobile_frontend/docs/`](../mobile_frontend/docs/README.md). They are not copied here.
- Each change updates, in the same task: the decision (when one changes), the owning document, the implementation status, [`changes/CHANGELOG.md`](changes/CHANGELOG.md) and [`quality/VERIFICATION.md`](quality/VERIFICATION.md). Database changes also update [`database/EVOLUTION.md`](database/EVOLUTION.md) and the dictionary/ERD.
- Record Planned / Implemented / Verified / Blocked separately. Never describe an old run as a new test.
