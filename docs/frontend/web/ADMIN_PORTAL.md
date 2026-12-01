# Admin portal (`/admin/*`)

| Route | Page / main files | Data (prototype source) | Key actions and rules |
|---|---|---|---|
| `/admin` | `features/admin/dashboard/*` | `application/dashboard.ts` | KPIs, «أرباح شهم» = realised commission debits only; latest orders with cancel (any stage except delivered) |
| `/admin/dispatch` | `features/admin/dispatch/*`, `PrivateAssignDialog.tsx` | `application/dispatchQueues.ts`, `dispatchRounds.ts` | Publish, private offer (instant), **confirm scheduled commitment** (scheduled: no Captain acceptance); policy text: 3 km start, 10 km max, small batches (simulation values labelled) |
| `/admin/map` | `features/admin/live-map/*` | `liveMapPresence` | Admin operational tracking; stale GPS labelled |
| `/admin/orders` | `OrdersPage.tsx`, `OrderDetailDrawer.tsx`, `OrderActions.tsx` | store `orders` | Details show optional customer name, delivery notes, arrival time, who cancelled |
| `/admin/merchants` | `MerchantsPage.tsx`, `merchants/*` | store `merchants` | Independent branch accounts; pickup = map/search point ≠ (0,0), never polygon-gated |
| `/admin/captains` | `captains/*` (`CaptainDetailDrawer`, `CaptainRatingForm`, `CaptainTripHistory`) | `captainQueries.ts` | Rating /5 (audited, shown to Captain), internal notes (Admin-only), eligibility reasons without any wallet reason, today/yesterday/day-before |
| `/admin/areas` | `service-areas/*` (`ZoneDialog`, `AreaImportDialog`, `AreaTreeTable`) | `domain/regions.ts` | Catalogue with aliases/notes and import. **Still Governorate → City → Area** (City removal = follow-up F-4) |
| `/admin/pricing`, `/admin/pricing/:id`, `/admin/merchants/:id/zones` | `merchant-pricing/*` (`CopyMerchantPricingDialog`) | `queries.ts`, `pricingCopy.ts` | Coverage ≠ price; select-all covers active catalogue; copy changes prices only, audited |
| `/admin/wallets` | `WalletsPage.tsx`, `wallets/RechargeDialog.tsx` | `domain/wallet.ts`, `walletLedger.ts` | One balance; «المتبقي حتى حد الرصيد»; recharge refused if the resulting balance > 5.000 JOD; no hold column |
| `/admin/settings` | `AdminSettingsPage.tsx`, `settings/*` | store `settings`, `adminAudit` | Commission % (confirmed, audited, later snapshots only); broadcast; password reset (never shows the old password) |
