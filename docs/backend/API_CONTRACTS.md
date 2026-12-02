# API contracts — PROPOSED (nothing is implemented)

Paths and names below are proposals for review, written so the clients can be wired once an OpenAPI document exists. No client code calls them today. All commands require `Idempotency-Key` (UUID) and return Problem Details (`type`, `title`, `status`, stable `code`) on failure. The actor always comes from the session.

## Business commands

| Command | Proposed path | Actor | Success | Stable error codes (proposed) |
|---|---|---|---|---|
| Accept offer | `POST /api/v1/captain/offers/{offerId}/accept` | Captain | `200` active order | `offer_unavailable`, `not_eligible`, `already_assigned` |
| Arrive at pickup | `POST /api/v1/captain/orders/{orderId}/arrival` | Captain (live assignment) | `200` order with `pickupArrivedAt` (same value on repeat) | `not_assigned`, `order_cancelled`, `invalid_stage` |
| Confirm pickup | `POST /api/v1/captain/orders/{orderId}/pickup` | Captain | `200` order `picked_up` | `arrival_required`, `invalid_stage` |
| Start delivery | `POST /api/v1/captain/orders/{orderId}/start-delivery` | Captain | `200` order `on_the_way` | `invalid_stage` |
| Complete delivery | `POST /api/v1/captain/orders/{orderId}/complete` | Captain | `200` receipt `{orderId, deliveredAt}` | `invalid_stage` |
| Order outcome lookup | `GET /api/v1/captain/orders/{orderId}/outcome` | Captain (own) | `active` / `delivered` / `cancelled` / `reassigned` / `unresolved` | — |
| Start scheduled commitment | `POST /api/v1/captain/commitments/{commitmentId}/start` | Captain (own) | `200` active order `heading_to_pickup` | `busy`, `commitment_not_current` |
| Merchant cancel | `POST /api/v1/merchant/orders/{orderId}/cancel` | Merchant (own branch) | `200` | `captain_arrived`, `order_final`, `not_found` (also for other branches) |
| Admin cancel | `POST /api/v1/admin/orders/{orderId}/cancel` | Admin | `200` | `order_final`, `delivered_settlement_undecided` |
| Confirm scheduled commitment | `POST /api/v1/admin/orders/{orderId}/commitment` | Admin | `200` | `not_scheduled`, `captain_inactive` |
| Recharge wallet | `POST /api/v1/admin/captains/{captainId}/recharges` | Admin | `201` recharge + new balance | `amount_invalid`, `balance_ceiling_exceeded`, `idempotency_payload_mismatch` |
| Set Captain rating | `PUT /api/v1/admin/captains/{captainId}/rating` | Admin | `200` | `rating_out_of_range` |
| Copy merchant pricing | `POST /api/v1/admin/merchants/{targetId}/pricing/copy` | Admin | `200` changed rows | `same_merchant`, `preview_stale` |

There is **no** Captain decline/reject/cancel command and **no** pickup PIN endpoint (D-A89, D-A91).

## Role-separated read DTOs (privacy is enforced by the DTO, not by hiding columns in a UI)

| DTO | Includes | Never includes |
|---|---|---|
| `AdminOrderDto` | Everything operational, full Captain identity, arrival time, cancel actor, assignment history | Password data, tokens |
| `MerchantOrderDto` | Own-branch order data, statuses, Captain **first name**, `canCancel` | Captain phone, full name, user/session ids, wallet, rating; any location after `picked_up` |
| `MerchantTrackingDto` | Location fields only while `accepted`/`heading_to_pickup` with a live assignment | Location for unstarted commitments or after pickup |
| `CaptainActiveOrderDto` | Stage, `pickupArrivedAt`, merchant + pickup point, area, optional customer name/phone/notes, full fee | Other Captains' data |
| `CaptainWalletDto` / `CaptainStatisticsDto` | Balance; debits in the 7-day window; lifetime `deliveredCount`, net `earningsFils` (nullable) | Recharge history (Admin-only) |
| `CaptainRatingDto` | `ratingValue` (0–5, nullable), `ratedAt` | Admin notes, Admin identity |

Events (SignalR/push) are separate from read DTOs and carry identifiers only ([`REALTIME_AND_BACKGROUND_JOBS.md`](REALTIME_AND_BACKGROUND_JOBS.md)).
