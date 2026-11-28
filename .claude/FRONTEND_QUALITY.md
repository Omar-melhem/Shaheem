# CLAUDE.md — Frontend Quality, UI/UX, Structure & Full Testing

> Read this whole file before doing anything. These rules apply to every task in this project.
> When the user says **"run the full audit"**, execute the **Full Audit Procedure** (Section 9) from start to finish.

---

## 0. Ground Rules (Safety First)

1. **Always work on a new git branch** (e.g. `chore/full-audit-YYYY-MM-DD`). Never commit directly to `main`/`master`.
2. **Commit in small, logical steps** with clear messages, so any change can be reverted on its own.
3. **Never delete files, dependencies, or features without asking me first.** If something looks unused, list it in the report and wait for approval.
4. **Never change business logic, API contracts, or env/config secrets silently.** If a change affects behavior, stop and ask.
5. **Before a large refactor (more than ~10 files), write a plan and wait for my approval.**
6. **Don't say "done" until lint, type-check, build, and all tests pass.** If something can't pass, say exactly why.
7. If you are unsure about something, **ask rather than guess**.

---

## 1. Discover the Project First

Before changing anything:

- Detect the stack: framework (React / Next.js / Vue / Nuxt / Svelte / Angular…), language (TS/JS), styling (Tailwind / CSS Modules / styled-components / SCSS), state management, router, package manager (npm / pnpm / yarn / bun).
- Read `package.json` scripts, config files (`tsconfig`, `eslint`, `prettier`, `vite`/`next`/`webpack` config), and the README.
- Map the current folder structure.
- Run the app locally and confirm it starts. Note the dev URL.
- Write a short **"Project Snapshot"** at the top of the report: stack, structure, how to run, how to test.

---

## 2. File & Folder Structure

Goal: anyone opening the project understands where things live in 30 seconds.

### Target structure (adapt to the framework's conventions — don't fight Next.js/Nuxt routing rules)

```
src/
  app/ or pages/        # routes only — thin, no heavy logic
  components/
    ui/                 # small reusable pieces: Button, Input, Modal, Card
    layout/             # Header, Footer, Sidebar, PageShell
  features/             # one folder per feature/domain
    auth/
      components/
      hooks/
      api.ts
      types.ts
  hooks/                # shared custom hooks
  lib/ or utils/        # pure helper functions
  services/ or api/     # API clients, fetch wrappers
  store/                # global state
  styles/               # global styles, tokens, theme
  types/                # shared TypeScript types
  assets/               # images, icons, fonts
  constants/
tests/
  e2e/                  # Playwright tests
  unit/  (or co-locate *.test.ts next to the file)
```

### Rules
- **One component per file.** File name = component name (`UserCard.tsx` exports `UserCard`).
- **Naming:** components `PascalCase`, hooks `useCamelCase`, utils `camelCase`, constants `UPPER_SNAKE_CASE`, folders `kebab-case` or the project's existing convention — **pick one and apply consistently**.
- **No file over ~300 lines.** Split large components into smaller ones + hooks.
- **No duplicated code.** If the same logic/markup appears 3+ times, extract it.
- **Use path aliases** (`@/components/...`) instead of `../../../`.
- **Remove:** dead code, commented-out blocks, unused imports, unused files, `console.log` left from debugging (list deletions in the report first — see Rule 0.3).
- **Moving files:** update every import, then run build + tests to confirm nothing broke.

---

## 3. Code Quality

- TypeScript: no `any` unless justified with a comment. Turn on `strict` if feasible (ask first if it causes many errors).
- ESLint + Prettier configured and passing. Add them if missing (ask first).
- Components: keep them focused. Separate UI from data fetching/logic (custom hooks).
- Props: typed, with sensible defaults. Avoid prop drilling more than 2–3 levels — use context or the store.
- Handle **every** async state: loading, error, empty, success.
- No hard-coded strings that should be config (URLs, keys, magic numbers) → move to constants/env.
- No secrets in the frontend code. Flag any you find **immediately**.

---

## 4. UI / Design Consistency

- **Design tokens:** colors, font sizes, spacing, radius, shadows defined in ONE place (Tailwind config, CSS variables, or theme file). No random hex values or `margin: 13px` scattered around.
- **Spacing scale:** use a consistent scale (4/8px based).
- **Typography:** max 2 font families; clear hierarchy (h1 > h2 > h3 > body > caption).
- **Reusable UI kit:** Buttons, inputs, modals, cards must come from `components/ui` — not re-styled in every page.
- **States for every interactive element:** default, hover, focus, active, disabled, loading.
- **Responsive:** test at 375px (mobile), 768px (tablet), 1280px and 1920px (desktop). No horizontal scroll, no overlapping, no cut-off text.
- **Dark mode / RTL:** if the project supports them (or Arabic content exists), check everything works in RTL (`dir="rtl"`): icons flip where needed, margins/paddings use logical properties (`ms-`/`me-`, `margin-inline-start`).
- **Images:** correct aspect ratio, no stretching, `alt` text present.

---

## 5. UX Review

Walk through the app as a real user and check:

- Is it clear what each page is for within 3 seconds?
- Is the main action on each page obvious?
- Navigation: can the user always get back / home? Is the active page highlighted?
- Forms: labels, placeholders, inline validation, clear error messages, disable submit while sending, success feedback.
- Feedback: every click gives a visible response (loading spinner, toast, state change).
- Empty states: helpful message + action, not a blank screen.
- Error states: friendly message + retry, never a raw stack trace.
- 404 page exists and is helpful.
- Destructive actions (delete, logout) ask for confirmation.
- Nothing jumps around while loading (layout shift).

---

## 6. Accessibility (a11y)

- Semantic HTML (`button` for actions, `a` for navigation, proper headings order, `main`/`nav`/`header`/`footer`).
- Full keyboard navigation: Tab order is logical, focus is visible, modals trap focus and close with Esc.
- Color contrast meets WCAG AA (4.5:1 for text).
- All images have `alt`; icon-only buttons have `aria-label`.
- Form inputs linked to labels.
- Run an automated check (axe via `@axe-core/playwright`) on every main page.

---

## 7. Performance & Load ⚡

### Frontend performance
- Run **Lighthouse** (mobile + desktop) on main pages. Targets: Performance ≥ 90, Accessibility ≥ 95, Best Practices ≥ 95, SEO ≥ 90.
- Core Web Vitals: LCP < 2.5s, INP < 200ms, CLS < 0.1.
- **Bundle size:** analyze it (`vite-bundle-visualizer`, `@next/bundle-analyzer`, or `source-map-explorer`). Flag any library > 100KB that could be replaced or lazy-loaded.
- Code-splitting / lazy-loading for routes and heavy components (charts, editors, maps).
- Images: modern formats (WebP/AVIF), correct sizes, `loading="lazy"` below the fold, use the framework's image component.
- Fonts: `font-display: swap`, preload the main font, no unused weights.
- React-specific: find unnecessary re-renders (missing `key`, inline objects/functions in hot paths, huge contexts). Use `memo`/`useMemo`/`useCallback` **only where measured to help**.
- Long lists (100+ items) → virtualization.
- No memory leaks: event listeners, intervals, subscriptions are cleaned up.
- API calls: no duplicate requests, use caching (React Query / SWR or equivalent), debounce search inputs.

### Load testing
- If there is a backend/API the frontend depends on, write a **k6** (or Artillery) script for the main endpoints:
  - Smoke: 1–5 users, 1 min
  - Load: expected normal traffic (ask me the number; default 50 virtual users, 5 min)
  - Stress: ramp up until errors or p95 > 1s, report the breaking point
- **Only run load tests against local or staging. NEVER against production without my explicit permission.**
- Report: p50/p95/p99 response time, error rate, requests/sec, breaking point.

---

## 8. Testing — A to Z

Set up whatever is missing (ask before adding big dependencies). Preferred tools:
- **Unit / component:** Vitest (or Jest if already used) + React Testing Library (or the framework equivalent)
- **E2E:** Playwright
- **a11y:** `@axe-core/playwright`
- **Visual regression:** Playwright screenshots (`toHaveScreenshot`)
- **Load:** k6

### What to test
**Unit tests**
- Every util/helper function, including edge cases (empty, null, very long, wrong type).
- Custom hooks.
- Store/reducers logic.

**Component tests**
- Renders correctly with different props.
- Loading / error / empty / success states.
- User interactions (click, type, submit) produce the right result.

**Integration tests**
- Components working together with mocked API (MSW recommended).

**E2E tests (Playwright) — every critical user flow**
- Open the app → main pages load without console errors.
- Navigation through every link in header/footer/menu — no broken links, no 404s.
- Auth: sign up, login, wrong password, logout, protected routes redirect.
- Every form: valid submit, invalid input, empty submit, server error.
- Main business flows (e.g. search → view → add to cart → checkout, or create → edit → delete).
- Run on **Chromium, Firefox, WebKit** and on a **mobile viewport**.
- Check RTL if the app supports Arabic.

**Edge cases to always try**
- Slow network (throttle to 3G), offline.
- Very long text, special characters, Arabic text, emojis.
- Double-clicking submit buttons.
- Refreshing the page mid-flow; browser back button.
- Expired session/token.

### Test rules
- Tests must be **deterministic** — no random failures. Use proper waits (`expect(...).toBeVisible()`), never fixed `sleep`.
- Use accessible selectors (`getByRole`, `getByLabel`), not fragile CSS classes.
- Add `npm run test`, `npm run test:e2e`, `npm run test:all` scripts.
- Aim for **≥ 80% coverage** on utils/hooks/logic; quality of tests matters more than the number.
- If a test reveals a bug: fix the bug (if small and safe) or report it — **never weaken the test to make it pass**.

---

## 9. Full Audit Procedure

When I say **"run the full audit"**, do this in order:

1. **Create branch** and write the Project Snapshot (Section 1).
2. **Baseline:** run lint, type-check, build, existing tests, Lighthouse. Save the results — this is the "before".
3. **Review & report first (no code changes yet):** go through Sections 2–7 and list every problem found, grouped by severity:
   - 🔴 **Critical** — bugs, security issues, broken flows, data loss risk
   - 🟠 **High** — performance problems, a11y blockers, things that will hurt the project as it grows
   - 🟡 **Medium** — structure/consistency/UX issues
   - 🟢 **Low** — polish, naming, nice-to-have
4. **Show me the report and the plan. Wait for my approval.**
5. **Fix in this order:** Critical → High → structure → UI consistency → UX → Medium/Low. Commit after each logical group.
6. **Write/complete tests** (Section 8). Run them all.
7. **Performance & load** (Section 7). Re-run Lighthouse and load tests.
8. **Final check:** lint ✅ type-check ✅ build ✅ unit ✅ e2e ✅ a11y ✅ — all green.
9. **Write `AUDIT_REPORT.md`** with the format below.

---

## 10. "Things That Don't Make Sense" — Always Flag These

While working on ANY task, if you notice something that looks wrong, illogical, or risky for the project — **don't silently ignore it and don't silently "fix" it.** Add it to the report under **⚠️ Concerns** with:
- What it is and where (file + line)
- Why it's a problem (bug risk, performance, security, maintainability, bad UX, scalability)
- What you recommend
- How urgent it is

Examples of things to flag:
- Logic that contradicts itself or the UI (e.g. button says "Save" but deletes)
- Features that are half-built, or code paths that can never run
- Security risks: tokens in localStorage without reason, secrets in code, no input sanitization, `dangerouslySetInnerHTML` with user data
- Architecture that won't scale (everything in one giant component/context, fetching the same data on every page)
- Heavy dependencies for tiny tasks (e.g. moment.js for one date format)
- Outdated or vulnerable packages (`npm audit`)
- Missing error handling on API calls
- UX that confuses users or hides important actions
- Anything that will make the app slow under load

---

## 11. Report Format (`AUDIT_REPORT.md`)

```markdown
# Audit Report — <date>

## Project Snapshot
## Summary (5 lines max: what was wrong, what was fixed, what's left)

## Before / After
| Metric | Before | After |
|---|---|---|
| Lighthouse Performance (mobile) | | |
| Lighthouse Accessibility | | |
| Bundle size (gzipped) | | |
| LCP / CLS / INP | | |
| Test count / coverage | | |
| Lint errors / TS errors | | |
| Load test p95 / error rate | | |

## Fixed (grouped by severity, with commit references)
## Tests Added (what each suite covers)
## ⚠️ Concerns (things that don't make sense / risky — needs my decision)
## Not Done & Why
## Recommended Next Steps
## How to Run Everything (commands)
```

---

## 12. Recommended Skills / Tools (use if installed)

- `frontend-design` — UI aesthetics and design quality
- `webapp-testing` — Playwright-based browser testing
- Playwright MCP — real browser interaction
- `superpowers` — plan-first workflow and TDD
- Context7 — up-to-date library docs
- `security-review` — security pass before shipping
