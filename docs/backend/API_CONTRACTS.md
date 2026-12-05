# API contracts

**Implemented (R1, 2026-12-04, local/test):** the authentication and Admin account routes in the next section. **Everything after it is still a proposal.**

## Implemented — authentication and Admin accounts (R1)

Source of truth at runtime: the OpenAPI document at `/openapi/v1.json` (Development/Testing only). Each operation lists the exact codes it can return under its own `x-shahm-error-codes` (the full catalog is under `info.x-shahm-error-codes`). All bodies are JSON (`application/json`), at most 16 KiB. Every error is `application/problem+json` (RFC 9457) carrying `type` (`urn:shahm:problem:<code-with-hyphens>`), `title`, `status`, `code`, `traceId` and, for field errors, `errors: { field: [code] }`. Auth responses send `Cache-Control: no-store`.

| Route | Who | Request | Success |
|---|---|---|---|
| `POST /api/v1/auth/login` | anonymous (rate-limited per client IP and per username; the IP is the TCP peer unless it is a [trusted proxy](LOCAL_DEVELOPMENT.md#reverse-proxies-networktrustedproxies)) | `{username, password, clientType}`, where `clientType` is `admin_web`, `merchant_web` or `captain_mobile` and must match the account's role | `200` `{tokenType:"Bearer", accessToken, accessTokenExpiresAt, sessionExpiresAt, refreshToken?, user}`. `refreshToken` is sent only to `captain_mobile`; browsers get the cookie |
| `POST /api/v1/auth/refresh` | anonymous (rate-limited) | Browser: cookie + `X-Shahm-Csrf: 1`, body optional. Native: `{refreshToken}` | `200`, same shape as login; the old refresh credential stops working |
| `POST /api/v1/auth/logout` | signed in (Bearer) | Checked against the session's client type **before** anything changes. Browser session: allow-listed `Origin` + `X-Shahm-Csrf: 1` (else `403 csrf_failed`), cookie sent with `credentials: 'include'`. Native session: Bearer only, no `Origin` (else `400 invalid_request`). A rejected logout revokes nothing | `200` `{userId, changedAt}`; the session and its refresh tokens are revoked. Browser: `Set-Cookie` expires `__Host-shahm_refresh`. Native: no cookie |
| `GET /api/v1/auth/me` | signed in | — | `200` `{userId, username, role, fullName, clientType, sessionExpiresAt}` |
| `POST /api/v1/admin/captains` | Admin; requires `Idempotency-Key` (UUID). **Mapped only when provisioning is enabled** (`local-test` profile, or D-P45 configured) | `{username, password, fullName, phoneNumber}`. The phone must be 10 digits after normalization | `201` + `Location`: `AdminCaptainDto {userId, username, fullName, phoneNumber, isActive:true, isAvailable:false, walletBalanceFils:0, rating:null, ratedAt:null, createdAt}`. The same transaction creates the wallet and availability rows |
| `POST /api/v1/admin/accounts/{userId}/password-reset` | Admin; `Idempotency-Key` | `{newPassword}` | `200` `{userId, changedAt, revokedSessions}`. Never returns either password |
| `POST /api/v1/admin/accounts/{userId}/status` | Admin; `Idempotency-Key` | `{isActive, reason?}` | `200` `{userId, isActive, changed, changedAt, revokedSessions}`. Repeating the current state returns `changed:false` |

The two account routes act only on Merchant or Captain accounts. An Admin or unknown target returns `404 account_not_found`.

**Not implemented:** `POST /api/v1/admin/merchants`. It depends on Catalogue tables (merchant categories, governorates, areas) and on pickup-point storage that do not exist yet. It stays unmapped (404) until that slice is built.

**Idempotency** (Admin commands): the key is scoped per actor and command. A repeat with the same key and the same body returns the stored status, body and `Location` with `Idempotent-Replayed: true`. The same key with a different body returns `409 idempotency_conflict`. A missing or non-UUID key returns `400 invalid_idempotency_key`. Passwords are not stored in the record: requests are fingerprinted with HMAC-SHA256 under a separate key.

### Error-code matrix

| Status | `code` | When |
|---|---|---|
| 400 | `invalid_request` | Malformed JSON, wrong JSON types, an `Origin` header sent by a native client, an unparseable route id |
| 400 | `validation_failed` | Field codes: `username_required`, `username_length`, `username_characters`, `password_required`, `client_type_invalid`, `full_name_required`, `full_name_too_long`, `phone_invalid`, `is_active_required`, … |
| 400 | `invalid_idempotency_key` | Missing or non-UUID `Idempotency-Key` |
| 401 | `invalid_credentials` | Any failed sign-in (one uniform body) |
| 401 | `authentication_required` | No bearer token |
| 401 | `invalid_session` | Token expired, signature invalid, or session/user revoked or inactive |
| 401 | `invalid_refresh_token` | Unknown, expired, revoked or reused refresh credential |
| 403 | `forbidden` | Signed in without the required role |
| 403 | `csrf_failed` | A browser client without an allowed `Origin` or the `X-Shahm-Csrf` header |
| 404 | `account_not_found` / `not_found` | Target is not a Merchant/Captain / unknown route |
| 405 | `method_not_allowed` | Wrong HTTP method |
| 409 | `username_unavailable` | Name is taken or reserved (D-P45) |
| 409 | `idempotency_conflict` | Same key, different request |
| 409 | `account_has_active_delivery` | Suspending a Captain with an active delivery |
| 409 | `concurrent_update` | A lost race; retry |
| 413 | `payload_too_large` | Body over 16 KiB |
| 415 | `unsupported_media_type` | Body not sent as `application/json` |
| 422 | `password_policy_violation` | Field codes: `password_too_short`, `password_too_long`, `password_too_common`, `password_contains_username` |
| 429 | `rate_limited` | With `Retry-After` |
| 500 | `internal_error` | Unexpected; no details |
| 503 | `service_unavailable` | Database unavailable (also during the per-request session check) |

Client recovery for each code: [`AUTHORIZATION_AND_SESSIONS.md`](AUTHORIZATION_AND_SESSIONS.md#recovery-rules-for-clients).

## Proposed business commands (not implemented)

Paths and names below are proposals for review, written so the clients can be wired once an OpenAPI document exists. No client code calls them today. All commands require `Idempotency-Key` (UUID) and return Problem Details (`type`, `title`, `status`, stable `code`) on failure. The actor always comes from the session.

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
