# R4.1 constraint register

Editable review design. Compound keys are named separately from column badges. The reviewed SQL body is in [Area name normalization](AREA_NAME_NORMALIZATION_R4_1.md).

| Review item | Owner table | Constraint | Expression | Status |
|---|---|---|---|---|
| E1 | `reference.areas` | `uq_areas_scoped_normalized_name` | `UNIQUE NULLS NOT DISTINCT (governorate_id, parent_area_id, normalized_name)` | Design correction |
| E1 | `reference.areas` | `normalize_area_name` | `reference.normalize_area_name(text) RETURNS text LANGUAGE sql IMMUTABLE STRICT PARALLEL SAFE` | Design correction |
| E1 | `reference.areas` | `normalized_name_generation` | `normalized_name text COLLATE pg_catalog."C" GENERATED ALWAYS AS (reference.normalize_area_name(name_ar)) STORED NOT NULL` | Design correction |
| E3 | `reference.areas` | `uq_areas_id_governorate` | `UNIQUE (id, governorate_id)` | Design correction |
| E3 | `reference.areas` | `fk_areas_parent_within_governorate` | `FOREIGN KEY (parent_area_id, governorate_id) REFERENCES reference.areas (id, governorate_id)` | Design correction |
| E4 | `accounts.merchant_pickup_locations` | `uq_merchant_pickups_id_merchant` | `UNIQUE (id, merchant_id)` | Technical proposal in R4 |
| E4 | `orders.orders` | `fk_orders_pickup_for_merchant` | `FOREIGN KEY (pickup_location_id, merchant_id) REFERENCES accounts.merchant_pickup_locations (id, merchant_id)` | Technical proposal in R4 |
| E5 | `orders.orders` | `uq_orders_order_number` | `order_number bigint GENERATED ALWAYS AS IDENTITY; UNIQUE (order_number)` | Technical proposal in R4 |
| E6 | `orders.orders` | `ck_orders_status` | `CHECK (status IN ('pending_dispatch', 'awaiting_captain', 'offered_privately', 'accepted', 'heading_to_pickup', 'picked_up', 'on_the_way', 'delivered', 'cancelled', 'dispatch_expired'))` | Design correction |
| E6 | `orders.orders` | `ck_orders_kind` | `CHECK (order_kind IN ('instant', 'scheduled'))` | Design correction |
| E6 | `orders.orders` | `ck_orders_scheduled_time` | `CHECK (order_kind <> 'scheduled' OR scheduled_pickup_at IS NOT NULL)` | Design correction |
| E6 | `orders.orders` | `ck_orders_delivery_time` | `CHECK ((status = 'delivered') = (delivered_at IS NOT NULL))` | Design correction |
| E6 | `orders.orders` | `ck_orders_cancel_time` | `CHECK ((status = 'cancelled') = (cancelled_at IS NOT NULL))` | Design correction |
| E6 | `orders.orders` | `ck_orders_optional_phone` | `CHECK (customer_phone IS NULL OR customer_phone ~ '^07[0-9]{8}$')` | Design correction |
| E6 | `orders.orders` | `ck_orders_fee_increment` | `CHECK (delivery_fee_fils >= 0 AND delivery_fee_fils % 500 = 0)` | Design correction |
| E7 | `system.outbox_messages` | `ck_outbox_lease_pair` | `CHECK ((lease_token IS NULL) = (lease_until IS NULL))` | Design correction |
| E7 | `system.outbox_messages` | `ix_outbox_pending_due` | `INDEX (next_attempt_at, id) WHERE processed_at IS NULL` | Design correction |
| E9 | `finance.wallet_entries` | `ck_wallet_entries_kind_details` | `CHECK ((entry_type = 'commission_debit' AND order_id IS NOT NULL AND delta_fils <= 0) OR (entry_type = 'recharge_credit' AND recharge_id IS NOT NULL AND delta_fils > 0) OR (entry_type = 'manual_adjustment' AND actor_user_id IS NOT NULL AND NULLIF(btrim(reason), '') IS NOT NULL AND delta_fils <> 0))` | Design correction |
| E9 | `finance.wallet_entries` | `uq_wallet_order_commission` | `UNIQUE INDEX (order_id) WHERE entry_type = 'commission_debit'` | Design correction |
| E9 | `finance.wallet_entries` | `uq_wallet_recharge_credit` | `UNIQUE INDEX (recharge_id) WHERE entry_type = 'recharge_credit'` | Design correction |
| E10 | `auth.user_sessions` | `uq_captain_unrevoked_mobile_session` | `UNIQUE INDEX (user_id) WHERE client_type = 'captain_mobile' AND revoked_at IS NULL` | Technical proposal in R4 |
| R3-FIX | `dispatch.batches` | `uq_dispatch_batch_attempt_number` | `UNIQUE (attempt_id, batch_number)` | Design correction |
| R3-FIX | `system.idempotency_records` | `uq_idempotency_actor_command_key` | `UNIQUE (actor_user_id, command_type, operation_key)` | Design correction |

## Transaction and policy notes

- **uq_areas_scoped_normalized_name** — Use PostgreSQL 15+ for this form. Generated expression uses an immutable function whose normalization agrees with the current web examples. E2 is excluded.
- **normalize_area_name** — See AREA_NAME_NORMALIZATION_R4_1.md for the full function. ECMAScript whitespace, ICU-root lowercase, existing Arabic mappings. E2 remains open.
- **normalized_name_generation** — Compare the generated key exactly. Validate the target ICU version and parity fixtures before adoption.
- **fk_areas_parent_within_governorate** — MATCH SIMPLE permits a NULL parent for a root. Rule preventing self-reference and maximum depth remain.
- **fk_orders_pickup_for_merchant** — Independent merchant and audit references are retained.
- **uq_orders_order_number** — Sequence gaps are allowed. Public format and possible volume exposure are review decisions.
- **ck_orders_fee_increment** — R3 allows zero in stored history; creation still requires a positive active fee under D-A95.
- **ix_outbox_pending_due** — Claim only due unfinished rows without an active lease. Clear both fields on success or retry after matching the current token.
- **ck_wallet_entries_kind_details** — Recorded manual entries need actor and reason; this does not authorize an adjustment endpoint. One unpartitioned ledger preserves global uniqueness.
- **uq_captain_unrevoked_mobile_session** — Under the user lock, revoke all preceding unrevoked Captain sessions, including expired ones, before inserting the new session. Captain role/session kind is server-determined. No change to D-P44.
- **uq_dispatch_batch_attempt_number** — R3 already intended a composite key; the drawing must not show uniqueness on a single component.
- **uq_idempotency_actor_command_key** — R3 already intended a composite key; the drawing must not show uniqueness on a single component.

## Pending changes outside the active schema

- **E2 · Area normalization** — Diacritics/tatweel removal can create new duplicates. Keep existing normalization until approval.
- **E8 / C7 · GPS age** — estimated_captured_at and sentAt remain a candidate. Server receipt, valid fix, ≤100 m and current session checks remain; decide clock/transit uncertainty and late sample behavior first.
- **E11 / C9 · D-P47** — No delivered-state snapshot CHECK or new capture point. Keep snapshot pair and existing historical nullability.
- **C4 · Completion receipt** — Replay on a different key for the historical completing Captain is proposed; model separately from current endpoint behavior.
- **C6 · Price reconfirmation** — ExpectedFeeFils and API failure/idem semantics are proposed; current price is read server-side.
- **C10 / C11 · D-P45 / D-P46** — Username reservation and dispatch policy snapshot remain proposals with no R4 storage.
- **C12 · D-A55** — Keep existing SignalR channel and FCM/APNs pending device evidence.

[PostgreSQL constraints](https://www.postgresql.org/docs/current/ddl-constraints.html) · [Generated columns](https://www.postgresql.org/docs/current/ddl-generated-columns.html) · [Locks](https://www.postgresql.org/docs/current/sql-select.html#SQL-FOR-UPDATE-SHARE)
