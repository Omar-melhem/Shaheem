# Backend diagrams in the documentation — 2026-12-05

Scope: documentation only. Source baseline: 488c579, with working-tree Staging changes. References: [project conversation](https://chatgpt.com/s/cx_6b13fc20a7e88191924234057a56680b), [owner decision register](../../mobile_frontend/docs/decisions/ARCHITECTURAL_DECISIONS.md), and [backend diagram index](../backend/diagrams/README.md).

| Artifact | Change |
|---|---|
| [Database ERD](../backend/diagrams/SHAHM_DATABASE_ERD_2026-12-05_R4_1_AUTH_R1.drawio) | Retained the R4.1 design, clarified the D-P45 note, added an Auth R1 scope page and embedded the separate catalog-generated AuthIdentityR1 ERD. |
| [Backend Class Diagram](../backend/diagrams/SHAHM_BACKEND_CLASS_DIAGRAM_2026-12-05_R4_1_AUTH_R1.drawio) | Corrected the cover's implementation status and added a source view for Auth R1 endpoint registration, session and account handling, and the locally prepared Staging gate. |
| Documentation indexes | Linked both diagrams from the backend index and the new bundle from the database ERD index. |

Decisions: no new product decision. D-A65 and D-A97 are reflected in the Auth R1 view. D-P44, D-P45 and D-P53 remain open. The design diagrams retain the existing business model, proposed external dependencies and pending decisions. No application code, migration or deployment changed.

Verification: XML was parsed and compared with the source diagrams. Page IDs, internal page links, graph references, and coordinates of new cells were validated. The Auth R1 graph matches the source graph exactly. Its 16 table names were checked against the migration, and its 94 columns and 21 foreign keys were counted. The R4.1 master still has 63 relationship edges. The 14 C# classes or interfaces named in the new view were checked against the current source. The published ERD has 14 pages and the Class Diagram has 125 pages. A visual check in the draw.io editor was outside this verification.
