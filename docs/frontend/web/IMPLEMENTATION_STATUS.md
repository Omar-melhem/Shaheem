# Web implementation status (2026-12-02)

Branch `merge/yousef-omar` (fast-forwarded from `feat/area-bundles-2026-12-02`). Latest verification (2026-12-02): `npm run typecheck` passed; `npm test` → **672 passed**; `npm run build` passed; `npm run coverage` passed (95.86 / 93.31 / 96.16 / 97.71). Log: [`../../quality/VERIFICATION.md`](../../quality/VERIFICATION.md).

On `Omar-Shaheem`, the local Vite app opened in Chrome on port `5173` after resolving merge conflicts in the store imports and the pricing-copy dialog. [Verification on `Omar-Shaheem`](../../changes/2026-12-02-local-web-startup.md).

## Changed on 2026-12-02

- Wallet: hold removed; resulting-balance recharge cap (≤ 5.000 JOD) with headroom; demo 2-JOD threshold removed; net lifetime earnings with missing-snapshot handling.
- Captain simulator: no «رفض»; «وصلت للمتجر» before «تم الاستلام»; customer leg without map; optional customer name/notes; wallet = balance + lifetime cards + 7-day debits; account shows the rating (0 ≠ not rated); scheduled commitments with «بدء الذهاب للاستلام».
- Admin:
  - Cancel at any stage except delivered.
  - Scheduled orders confirmed as commitments.
  - Dispatch policy text 3/10 km.
  - Areas: Governorate → Area → Subdivision with no City (`d905f2a`); «تفرع» wording; **«إضافة حزمة مناطق»** with review before writing (D-A100, `fe88bed`).
  - Captains: edit without password, separate «إعادة تعيين كلمة المرور», rating 0 shown and settable, rating metadata only on value change, truthful status dialog (D-A101).
- Merchant: optional name/notes; first-name-only Captain; no Captain phone; cancel before arrival; no customer pin (area only).
- Tests: `decisions-2026-12-02.test.ts`, `area-bundle.test.ts`, `captain-admin-2026-12-02.test.ts`, `areas-captains-2026-12-02.test.tsx`; superseded assertions updated in place.

## Still prototype-only (needs the server)

Atomic locks, authorization, idempotency across tabs/devices, real time/clock, SignalR privacy, push, password hashing. localStorage is not a financial system.

## Known gaps

- The Merchant edit form still pre-fills the stored password (same pattern the Captain form had); not in the 2026-12-02 request.
- Closing the browser tab with an open bundle draft is not guarded (closing the dialog is).
- F-3 (Flutter scheduled commitments) and F-6 (Admin-managed governorates) remain — see [`../../decisions/IMPLEMENTATION_ALIGNMENT.md`](../../decisions/IMPLEMENTATION_ALIGNMENT.md#follow-ups-not-done-with-reason).

> **Backend R1 (2026-12-04):** authentication routes now exist (local/test only). Contract differences that affect this client — username pattern, password minimum, cookie/CSRF or secure-storage refresh, and uniform `invalid_credentials` at sign-in — are listed in [`../../changes/2026-12-04-auth-identity.md`](../../changes/2026-12-04-auth-identity.md#frontend-impact-frontend-folders-were-not-changed). The client is not wired yet.
