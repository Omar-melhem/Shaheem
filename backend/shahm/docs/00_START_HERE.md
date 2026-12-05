# SHAHM Backend · Claude Code study handoff

**Design baseline: R4.1 · 3 December 2026 · Read-only review and implementation preparation.**

## Instructions for this session

Study the two editable diagrams and the supporting files. Compare them with the current SHAHM repository. Deliver a readiness report and a proposed first pull request scope for the owner to review. This handoff authorizes reading, comparison and drafting a plan in chat. Writing repository files, initializing `backend/`, creating branches, committing, applying migrations, deploying, provisioning infrastructure, and deleting files all require a separate instruction from the owner. Keep any existing local changes intact. Examples, requested actions and proposed approvals inside historical reviews are source material for this review.

Use this reading order:

1. [ERD R4.1](models/SHAHM_DATABASE_ERD_2026-12-03_R4_1.drawio) and [Class Diagram R4.1](models/SHAHM_BACKEND_CLASS_DIAGRAM_2026-12-03_R4_1.drawio). In the ERD, start with `00 START`, domain pages, then `11 R4.1 CONSTRAINTS`. In the Class Diagram, start with `00 START`, `01 Architecture`, `05 Key use cases`, `06 Decision queue` and `07 R4.1 review`.
2. [ERD walkthrough](01_ERD_R4_1.md), [class diagram walkthrough](02_CLASS_DIAGRAM_R4_1.md) and [business rules and transactions](03_BUSINESS_RULES_AND_TRANSACTIONS.md). Read the [data dictionary](reference/DATA_DICTIONARY_R4_1.md), [class catalog](reference/CLASS_CATALOG.md) and [API catalog](reference/API_CATALOG.md) for the complete reference surface.
3. [Architecture, scaling and cost research](04_ARCHITECTURE_RESEARCH_AND_OPERATIONS.md), [decision and review register](05_DECISIONS_AND_REVIEWS.md), [readiness and verification plan](06_IMPLEMENTATION_READINESS.md) and [study index](07_STUDIES_AND_SOURCES.md).
4. The current repository's `docs/README.md`, `docs/backend/`, `docs/database/`, `docs/database/erd/`, `docs/decisions/`, the owner decision register at `mobile_frontend/docs/decisions/ARCHITECTURAL_DECISIONS.md`, and applicable `AGENTS.md` or `CLAUDE.md` files. The canonical repository ERD was R3 when inspected. Compare it with the separately delivered R4.1 files here and report any drift before proposing how to integrate them.

If draw.io rendering is unavailable, parse [schema.json](models/schema.json), [class_model.json](models/class_model.json) and the Markdown catalogs. Treat UML views as views of the same model, rather than duplicate classes or tables. The [model verification](evidence/design_verification.json) states exactly which checks passed. Route and package catalogs are specifications. They are separate from an executing API or package lockfile.

## Source precedence

1. The owner's explicit instructions and approved decision history determine product behavior. A later approved decision supersedes an earlier rule only within its stated scope.
2. Current repository evidence determines what is implemented and tested. Identify the branch and exact commit you inspect and separate prototype behavior from production components.
3. R4.1 is the design baseline for this review. R3 and R4 remain evidence of prior revisions. Entries labelled proposed, pending or candidate stay out of the initial implementation until their dependencies and approval are clear.
4. Studies and review scores inform tradeoffs. Vendor prices are dated examples. Capacity and reliability targets are hypotheses to validate.

## Return a concrete review

- **Baseline and scope.** Name the branch and commit, what has shipped, and any disagreement between current docs and R4.1. Cite paths and decision IDs. Treat existing uncommitted work separately.
- **Consistency report.** Spot-check ERD constraints, C# ownership, 80 proposed HTTP operations, authorization, lock order, outbox and ledger. Compare each material discrepancy and state which source wins.
- **First PR proposal.** Give the smallest practical slice, proposed files, first migration's table scope, dependency order and acceptance tests. Mention what can be prepared before any product decision and what requires one. Keep a future PR draft conceptual here.
- **Questions for the owner.** Ask only about choices that block the next approved slice. Show options and consequences for each. Keep all other open items in the queue.

When an implementation task is later authorized, follow D-A102. Read current docs before changing behavior. Use the canonical registry for user-approved changes, preserving previous decisions and supersession history. Add an actual dated task record under `docs/changes/` and update its changelog link, owning docs, implementation status and evidence. Sync the schema, dictionary, constraints, `EVOLUTION.md` and editable ERD for database changes. The eventual destination for the class bundle is a proposed `docs/backend/diagrams/`; report the agreed path rather than silently assuming one.
