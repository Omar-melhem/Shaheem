# Local web startup restored

Vite runs from `web_frontend/` at `http://localhost:5173/`. Conflict markers committed in the application store and the pricing-copy dialog prevented Vite from compiling them. The resolution retains the pricing-copy flow that matches the existing store action and keeps the imports used by area bundles and Captain delivery statistics.

Chrome loaded the Admin areas page from the local URL. Vitest reported 503 passing tests and one failing suite in `tests/logic.test.ts`. The production build stopped at type errors in `PricingCopyPreviewTable.tsx`, the pricing-copy test fixtures, and Node type resolution for `vite.config.ts`.
