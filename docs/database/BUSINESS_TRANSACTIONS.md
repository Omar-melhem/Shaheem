# Business transactions (proposed server contract)

Every command below is one PostgreSQL transaction, authorized from the session (never from a client-supplied role or id), carrying an `Idempotency-Key`. Same key + same payload → the stored result; same key + different payload → rejected (`409`, Problem Details). Financial effects also carry a stable `financial_effect_id`, so a different key can never repeat a debit. The browser prototype mirrors the rules in one store update; **that proves the rules, not the locks** — concurrency must be tested against the real server.

| Command (actor) | Lock | Checks | Writes |
|---|---|---|---|
| **AcceptOffer** (Captain) | `SELECT … FOR UPDATE` on the order; Captain row | Offer open, not expired, addressed to this Captain; order still offerable; Captain eligible now (account, availability, fresh location, no live assignment); broadcast/withdrawal state | Offer `accepted`; competing offers `withdrawn`; assignment row; order `accepted`; commission snapshot if the approved moment is acceptance (D-P47); event; outbox |
| **ArriveAtPickup** (Captain) | Order row | Caller owns the live assignment; status `accepted`/`heading_to_pickup`; not cancelled | If `pickup_arrived_at IS NULL`: set it to `now()` (server clock) + `pickup_arrived` event with assignment and actor; otherwise return the existing value (idempotent) |
| **MerchantCancel** (Merchant) | **Same order row** | Session user = `merchants.user_id` of the order; order not final, not picked up; `pickup_arrived_at IS NULL` | Order `cancelled`, `cancelled_at`; end live assignment / commitment; withdraw offers; event with reason; outbox. No ledger row |
| **AdminCancel** (Admin) | Order row | Not already final. A `delivered` order is refused until D-P48 decides its financial correction | As above; never touches `delivered_at` or the ledger |
| **ConfirmPickup** (Captain) | Order row | Live assignment owner; arrival recorded; status on the pickup leg | `picked_up`; event. No PIN |
| **StartDelivery** (Captain) | Order row | `picked_up` | `on_the_way`; event |
| **CompleteDelivery** (Captain) | Order row, then wallet row | `on_the_way`; live assignment owner | `delivered`, `delivered_at`; end assignment (`end_reason = delivered`); **one** `commission_debit` = −snapshot (if a snapshot exists; never from a live rate); wallet balance updated; event; outbox — all in one commit |
| **ConfirmScheduledCommitment** (Admin) | Order row | Scheduled, not final, Captain account active | End any previous unstarted commitment; new commitment row; commission snapshot if that is the approved moment (D-P47); event |
| **StartScheduledPickup** (Captain) | Order row, then the Captain's assignment scope | Caller owns the current, unstarted commitment; no live assignment for this Captain (unique partial index backs it); order not final | Assignment row; `activated_assignment_id`; order `heading_to_pickup`; `scheduled_captain_started` event — one commit; a repeat returns the same result |
| **RechargeWallet** (Admin) | Wallet row `FOR UPDATE` | Amount > 0; **current balance + amount ≤ 5,000 fils**; external verification confirmed; unique transfer reference policy (open) | `wallet_recharges` row; `recharge_credit` entry; balance; audit |
| **SetCaptainRating** (Admin) | Captain row | 0 ≤ value ≤ 5 or NULL (0 is a real rating, distinct from NULL) | Only when the value changes: `admin_rating`, `rated_by_user_id`, `rated_at`; `audit_events` with `changes = {before, after}` (never notes). A notes-only edit writes `admin_notes` and may audit "notes changed" without the text; rating metadata unchanged (D-A101) |
| **UpdateCaptainProfile** (Admin) | Captain row, user row | Username syntax; `normalized_username` unique | Name, phone, username only. Never reads, returns or writes the password hash (D-A101) |
| **ResetAccountPassword** (Admin) | User row | Explicit separate action; password policy | New Identity hash; security stamp rotated; audit without the password (D-A101) |
| **CreateAreaBundle** (Admin) | Governorate's top-level areas (e.g. advisory lock per governorate) | Re-plan under the lock: names matched only among siblings (roots in the governorate, subdivisions under their matched parent); alias-only/ambiguous/repeated/blank → reject; plan fingerprint equals the one reviewed, else `409 plan_changed` with the fresh plan | Ordinary `reference.areas` rows (roots, then subdivisions with `parent_area_id`); existing rows never modified; no coverage or prices; one `audit_events` row with counts; `idempotency_records` (`target_order_id = NULL`) — all or nothing (D-A100) |
| **CopyMerchantPricing** (Admin) | Target merchant's price rows | Source ≠ target; preview hash matches | Upserts prices only (never coverage); audit with mode and per-area before/after |
| **SetCoverage / SelectAll** (Admin) | Merchant | Areas active | Coverage rows only; never prices; audited |

## Race outcomes that must hold

- Arrival vs Merchant cancel: both lock the same order row; whichever commits first decides the other (cancel first → arrival refused; arrival first → Merchant cancel refused). A repeated arrival never changes the time.
- Two acceptances: the partial unique indexes on assignments plus the order lock let exactly one succeed.
- Two recharges: the wallet row lock serializes them; the second sees the first's balance.
- Completion retried with a lost response: the same key returns the stored receipt; the unique debit index blocks a second debit even with a new key.
