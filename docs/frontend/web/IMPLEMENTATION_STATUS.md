# Web implementation status (2026-12-02)

Branch `feat/decision-alignment-2026-12-02`. Verification: `npm test` → **660 passed** (baseline before the task: 647); `npm run build` (tsc incl. tests + vite) → passed. Coverage gate not re-run in this task (see [`../../quality/VERIFICATION.md`](../../quality/VERIFICATION.md)).

## Changed on 2026-12-02

- Wallet: hold removed (`heldCommission`, «عمولة محجوزة», Captain hold line); resulting-balance recharge cap; headroom column; demo 2-JOD threshold removed (and dropped from saved data).
- Captain simulator: no «رفض»; «وصلت للمتجر» before «تم الاستلام»; customer leg without map; optional customer name/notes; phone hint; wallet = balance + lifetime cards + 7-day debits; account shows the rating; scheduled commitments with «بدء الذهاب للاستلام».
- Admin: cancel at any stage except delivered; scheduled orders confirmed as commitments; rating audit and approved visibility text; dispatch policy text 3/10 km.
- Merchant: optional name/notes; first-name-only Captain; no Captain phone; cancel before arrival.
- Tests: new `tests/unit/application/decisions-2026-12-02.test.ts`; superseded assertions updated in place.

## Still prototype-only (needs the server)

Atomic locks, authorization, idempotency across tabs/devices, real time/clock, SignalR privacy, push. localStorage is not a financial system.

## Follow-ups

F-1 optional customer pin, F-4 City layer, F-5 pricing/coverage wording re-check, F-6 Admin-managed governorates — see [`../../decisions/IMPLEMENTATION_ALIGNMENT.md`](../../decisions/IMPLEMENTATION_ALIGNMENT.md#follow-ups-not-done-with-reason).
