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
