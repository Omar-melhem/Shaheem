# Web architecture

```
src/
  domain/          pure rules (no React/browser): types, money (fils), wallet, commission, cancellation,
                   merchantPrivacy, dispatch, eligibility, orderStatus, regions, geo, time, phone
  application/     use cases over AppData: store.ts (vanilla Zustand + Immer; every action returns Result),
                   walletLedger, dispatchRounds, captainQueries, queries, pricingCopy, dashboard…
  infrastructure/  browserState (localStorage + migrateAppData), session, seed (test fixture), placeSearch
  app/             composition root (state.ts, session.ts), routing
  features/        admin/*, merchant/*, captain/* (simulated phone), orders/ (shared cancel dialog), auth, demo
  shared/          UI kit (components/ui, one component per file), layout, map, hooks
```

- Layering: `domain` ← `application` ← `features`. UI never owns pricing, dispatch, wallet or transition rules.
- Each store action runs in one Immer draft and is persisted before subscribers are notified; that is the prototype's unit of work only. Real atomicity, locks and authorization belong to the server ([`../../database/BUSINESS_TRANSACTIONS.md`](../../database/BUSINESS_TRANSACTIONS.md)).
- Persistence: `STORAGE_KEY = shahm-demo-v10`. `migrateAppData` upgrades saved data in place (2026-12-02: drops only the removed `demo.walletThreshold`; orders and ledger untouched). The live site starts empty; `createSeedData` is the test fixture only.
- Demo-only controls live in the demo tools drawer and are labelled as simulation.
