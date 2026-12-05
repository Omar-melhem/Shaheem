# R4.1 transaction and migration reference

This page resolves references from the class specification to the transaction and migration documents in this package.

- [Business rules and lock/transaction matrix](../03_BUSINESS_RULES_AND_TRANSACTIONS.md) for the commands and their write scope, including pricing, acceptance, arrival/cancel, delivery, recharge and Outbox.
- [ERD walkthrough](../01_ERD_R4_1.md), [constraint register](CONSTRAINTS_R4.md) and [data dictionary](DATA_DICTIONARY_R4_1.md) for the physical table design, Identity reconciliation, partial indexes, money types and FK boundaries.
- [Decision register](../05_DECISIONS_AND_REVIEWS.md) for gaps that depend on owner approval, including permanent usernames, delivery settlement, retention, capture timing and dispatch policy.
- [Readiness plan](../06_IMPLEMENTATION_READINESS.md) for slice selection, target PostgreSQL checks, rollback, race and replay tests, and deployment proof after approval.
