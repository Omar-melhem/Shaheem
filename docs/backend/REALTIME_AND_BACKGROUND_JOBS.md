# Realtime and background jobs (proposed; approved direction D-A55, D-A72)

- **SignalR** (foreground) and **FCM/APNs** (mobile) only tell a client to re-read; REST/PostgreSQL stay authoritative. A push never grants the right to accept.
- **Transactional outbox** rows are written in the same transaction as the business change, for: assignment/acceptance, arrival, pickup, start, delivery (+ commission), cancellation, commitment confirmation/start, recharge, Admin changes. **Not** for GPS samples.
- **Dispatch worker**: persists attempts/batches in PostgreSQL, resumes after restart, starts at 3 km, never beyond 10 km, sends small bounded batches, then hands off to the Admin queue (values open, D-P46). Broadcast OFF withdraws open public offers and stops further batches without touching accepted work; ON does not re-broadcast the Admin queue.
- **Offer expiry** is server time; an expired offer is an operational event, never a cancellation or a debit.

## Tracking privacy (D-A96)

- Location is stored as the **latest sample** per Captain (`tracking.captain_latest_locations`), no archive.
- A Merchant subscription is authorized per order + live assignment and only while `accepted`/`heading_to_pickup`. On `picked_up`, cancellation, completion, reassignment or loss of authorization the server stops sending to that Merchant group and drops queued/late messages for the old assignment.
- Reconnect re-runs the authorization and returns a fresh snapshot; cached or late location data for a withheld state is never re-sent. A group name is not a permission.
- Admin tracking is a separate permission and continues after pickup. GPS loss never cancels an active trip.
