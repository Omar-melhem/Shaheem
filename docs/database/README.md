# Database documentation

> **No database exists in this repository.** `backend/` is empty and `shahem/shahem_backend/` is a console "Hello, World!" project (see [`../backend/IMPLEMENTATION_STATUS.md`](../backend/IMPLEMENTATION_STATUS.md)). Everything here is a **proposed** PostgreSQL design for the approved stack (ASP.NET Core Identity + EF Core Npgsql + PostGIS), derived from the owner's R2 baseline. **The current editable ERD is R3 (2026-12-02) in [`erd/`](erd/README.md)**, the owner-designated location.

| File | What it answers |
|---|---|
| [`SCHEMA.md`](SCHEMA.md) | The table list by schema, what is stored vs derived, the counts |
| [`DATA_DICTIONARY.md`](DATA_DICTIONARY.md) | Every column: type, null, keys/constraints, meaning (generated from the R2 JSON + marked additions) |
| [`RELATIONSHIPS_AND_CONSTRAINTS.md`](RELATIONSHIPS_AND_CONSTRAINTS.md) | All 63 FKs, delete/update rules, uniques, checks, partial indexes |
| [`BUSINESS_TRANSACTIONS.md`](BUSINESS_TRANSACTIONS.md) | Accept, arrive, cancel, pick up, start, complete, recharge, scheduled start: locks, checks, writes, idempotency |
| [`READ_MODELS.md`](READ_MODELS.md) | The 6 derived reads and the screen → source map |
| [`EVOLUTION.md`](EVOLUTION.md) | Changes from the R2 baseline and the change log of this design |
| [`diagrams/ERD.md`](diagrams/ERD.md) | Text (Mermaid) ERD generated from the baseline + additions |
| [`erd/`](erd/README.md) | **Current editable draw.io ERD (R3, 2026-12-02)** and the unmodified R3 package |
| [`baseline-R2-2026-12-01/`](baseline-R2-2026-12-01/README.md) | The dated R2 input files (historical) |

Ground rules used throughout: money in integer fils (`bigint`), time as `timestamptz` in UTC shown in Asia/Amman, server time for business events, coordinates as `geography(Point,4326)` and never (0,0), append-only history and ledger, no `ON DELETE CASCADE` that touches money or history.

**Maintenance:** any change updates `EVOLUTION.md`, the affected dictionary rows, the editable ERD in [`erd/`](erd/README.md) (new dated revision), the text ERD, the transaction/read-model docs and [`../changes/CHANGELOG.md`](../changes/CHANGELOG.md) in the same task. Regenerate the dictionary/ERD with the generator described in `EVOLUTION.md`, then re-apply hand edits.
