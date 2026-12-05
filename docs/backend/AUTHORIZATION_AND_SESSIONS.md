# Authorization and sessions (proposed; approved direction D-A53, D-A97)

## Permission matrix

| Action | Admin | Merchant (branch owner) | Captain (assignment/record owner) |
|---|---|---|---|
| Create/suspend/reset Merchant and Captain accounts | ✔ | — | — |
| Manage governorates, areas, coverage, prices, copy pricing, import | ✔ | read own coverage/prices | — |
| Create order | — | ✔ own branch | — |
| Cancel order | ✔ any stage except delivered (D-P48) | ✔ own order, before first arrival | ✘ never |
| Confirm scheduled commitment | ✔ | — | — |
| Accept offer / start commitment / arrive / pick up / start / complete | — | — | ✔ own offer / own commitment / live assignment |
| Reject/decline an offer | — | — | ✘ (no such command) |
| Recharge wallet, view recharge history | ✔ | — | — |
| View own wallet, debits, lifetime statistics, rating | — | — | ✔ |
| Set Captain rating, write internal notes | ✔ | — | — |
| See Captain location | ✔ operational | own order, pickup leg only | own |
| Change commission %, broadcast switch | ✔ | — | — |

Ownership is resolved on the server from the session (`merchants.user_id`, live assignment, record owner) — never from an id sent by the browser alone.

## Identity

- One ASP.NET Identity user store for all roles (`auth.users` + `auth.user_roles`); no Admin table, no per-role user database; no public registration.
- Username unique across roles, case-insensitive (`normalized_username`); never reused, mechanism open (D-P45).
- Passwords hashed by Identity; never returned to any UI, audit or log. "Login data" in Admin details means the username only; a reset issues a new password and never reveals the previous one.
- Password policy: Flutter enforces 8–128 characters; the web prototype accepts any non-empty value (prototype only) — unification open (D-P53).

## Sessions

- Access token 15 minutes; rotated, hashed refresh tokens.
- Session lifetime "one month": fixed vs sliding is **open (D-P44)**; the older "90-day inactivity" wording is superseded, not replaced.
- One device session per Captain: a new sign-in revokes the previous session but never cancels an active order. Suspension or credential reset revokes sessions immediately (server-side check of user + session state, not only the JWT signature).
- Account deletion request (Flutter) reports honest Pending/Completed only from the server; retention/anonymisation open (D-P39, D-P50).

## Implemented in R1 (2026-12-04, local/test only)

Code: `backend/shahm/Modules/Identity/` and `Platform/`. Migration `AuthIdentityR1`. Task record: [`../changes/2026-12-04-auth-identity.md`](../changes/2026-12-04-auth-identity.md). Values marked **proposal** run only under the `local-test` policy profile (Development/Testing). Any other profile refuses to start until the owner records the decision in configuration (`Auth:Approvals:*`).

### Identity store

- ASP.NET Core Identity (`IdentityDbContext`, schema version 1) in schema `auth`. Email, phone and two-factor columns are not mapped. Exactly one role per user (`uq_user_roles_single_role`). Roles are `Admin`, `Merchant`, `Captain`, seeded with fixed IDs.
- Public Identity endpoints (`MapIdentityApi`, registration, confirmation, external logins) are **not mapped**. `POST /api/v1/auth/register` returns 404.
- Accounts are created only by an Admin (`POST /api/v1/admin/captains`) or by the offline `bootstrap-admin` command, which creates only the first Admin. No endpoint creates an Admin.
- Usernames are trimmed. A 10-character all-digit value is normalized to Latin digits, accepting Arabic-Indic and Extended Arabic-Indic. The format is `^[A-Za-z0-9_.]{4,30}$` (D-A65), compared case-insensitively through `normalized_username = lower(username)`, which a CHECK enforces.
- Never reusing a name (**proposal D-P45**): every provisioned name is written to `auth.username_reservations` in the same transaction. A reservation cannot be deleted through any API, and hard deletion of users is not implemented. Outside `local-test`, account provisioning stays unmapped until the decision is configured.
- Passwords (**proposal D-P53**) must be 15–128 Unicode code points, compared exactly with no trimming or normalization. They are checked against an embedded local blocklist, which also rejects a single repeated character, a repeated blocked word, and passwords that contain the username. There are no composition rules, and passwords are never sent to an external service. The minimum of 15 conflicts with D-A65's Flutter rule of 8–128; the owner decides.
- Lockout: 10 failures lock the account for 15 minutes in Development (the tests use 5). Unknown, inactive, locked, wrong-password and wrong-portal attempts all return the same `401 invalid_credentials`, and each runs a dummy hash so the timing is comparable. The audit records the real reason without any secret.

### Sessions and tokens

- **Access token**: JWT HS256, 15 minutes, claims `sub`, `sid`, `role`, `jti`. Every authenticated request re-checks in PostgreSQL that the user is active and the session is unrevoked and unexpired. If that check cannot run, the request fails closed with 503.
- **Session** (**proposal D-P44**): a fixed 30 days from sign-in (`auth.user_sessions.expires_at`). Refreshing never extends it.
- **Refresh token**: 32 random bytes in base64url, stored only as a SHA-256 hash, valid for one use only. Rotation runs in one transaction with locks taken in a fixed order (user → session → token). Reusing a used token revokes the whole session (`refresh_reuse`).
- **Captain**: one live `captain_mobile` session at a time, enforced by the partial unique index `uq_captain_unrevoked_mobile_session`. A new sign-in revokes the previous session (`replaced_by_new_device`) and does not touch orders.
- **Password reset or suspension** revokes all of the user's sessions and refresh tokens, and rotates the security stamp, in the same transaction. Suspension is refused with `409 account_has_active_delivery` when the Orders port reports an active delivery. Until the orders tables exist, the port reports "none", and it fails closed if the table appears without an implementation.

### Transport per client

| Client (`clientType`) | Refresh credential | Required on login / refresh / logout |
|---|---|---|
| `admin_web`, `merchant_web` | Cookie `__Host-shahm_refresh` with `HttpOnly; Secure; SameSite=Strict; Path=/` and no `Domain`. Its value never appears in a body | `Origin` exactly in `Auth:Browser:AllowedOrigins`. Refresh and logout also need the header `X-Shahm-Csrf: 1`. Otherwise `403 csrf_failed`, and nothing is revoked or rotated. Logout is checked against the session's stored client type, not a value the request sends |
| `captain_mobile` | `refreshToken` in the login/refresh body, kept in platform secure storage | No `Origin` header on login, refresh or logout (one that is sent is rejected with `400 invalid_request`). Logout uses the Bearer token only |

Browser clients keep the access token in memory only. Neither client may put tokens in `localStorage`, URLs or logs. Locally, the page and the API must share the hostname `localhost` (a `SameSite=Strict` cookie is not sent from `localhost` to `127.0.0.1`); see [`LOCAL_DEVELOPMENT.md`](LOCAL_DEVELOPMENT.md#browser-portals-use-the-hostname-localhost-for-both-the-page-and-the-api).

### Client address for rate limits

The per-IP login and refresh limits use the TCP peer address. `X-Forwarded-For` and `X-Forwarded-Proto` are honoured only when the peer is listed in `Network:TrustedProxies` (exact IPs; empty by default, so they are ignored). Details: [`LOCAL_DEVELOPMENT.md`](LOCAL_DEVELOPMENT.md#reverse-proxies-networktrustedproxies).

### Recovery rules for clients

| Situation | Client action |
|---|---|
| `401 invalid_session` / `authentication_required` on an API call | Call refresh once. If refresh succeeds, retry the call once |
| `401 invalid_refresh_token` | Sign out locally and show the login screen. Do not retry |
| Network failure or 5xx **during refresh** | Keep the refresh credential and retry later. The server may already have rotated it: if the next refresh returns `invalid_refresh_token`, sign out (this is a reuse revocation) |
| Network failure **during an Admin command** | Repeat it with the **same** `Idempotency-Key`. The server replays the original result (`Idempotent-Replayed: true`) |
| `429 rate_limited` | Wait for `Retry-After` |
| `503 service_unavailable` | Keep the session and retry later. Never treat 503 as a sign-out |
