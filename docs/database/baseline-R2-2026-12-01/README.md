# R2 baseline (2026-12-01) — input, not the current design

These four files are the owner's R2 database reference, copied **byte-for-byte** from the 2026-12-02 handoff package (`references/`). They are kept as dated evidence.

| File | Content |
|---|---|
| `schema_R2_REFERENCE.json` | 32 storage tables + 6 read models, 299 columns, 63 FKs, notes, decisions R01–R10 / O01–O05 |
| `SHAHM_DATABASE_TABLES_2026-12-01_R2.txt` | The same dictionary as text (Arabic) |
| `DECISIONS_AND_SCOPE_R2.txt` | R2 owner decisions, tracking policy, open items |
| `SHAHM_DATABASE_ERD_2026-12-01_R2.drawio` | Editable draw.io ERD (open in draw.io/diagrams.net, free) |

- **Status:** proposed design for discussion. It is not executed SQL, not an EF Core migration and not proof that a database exists.
- The JSON keeps metadata fields (`source_worktree`, `source_schema`, …) with paths from the author's machine. They are historical metadata only — never use them as project links.
- Where R2 notes use older wording, the 2026-12-02 decisions win (notably: usernames are never reused, the mechanism is open — D-P45).
- The **current** proposal is R2 plus the changes in [`../EVOLUTION.md`](../EVOLUTION.md), documented in [`../DATA_DICTIONARY.md`](../DATA_DICTIONARY.md).
