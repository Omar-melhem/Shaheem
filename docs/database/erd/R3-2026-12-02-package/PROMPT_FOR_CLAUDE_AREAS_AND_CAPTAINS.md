# SHAHM — implement area bundles and align Admin area/Captain actions

Date: **2026-12-02**, Asia/Amman. Instructions are English; product labels remain Arabic and RTL.

Owner follow-up: save the change record as an actual Markdown file under project `docs/`, find the ERD under `docs/database/erd/`, and make documentation review and decision updates a standing workflow for this and future requested changes.

## 1. Outcome and authorized scope

Implement the owner's new structured **«إضافة حزمة مناطق»** flow in the Admin delivery-areas page. Admin selects one **Governorate**, enters one or more top-level areas, optionally adds subdivisions under each, reviews a summary, then confirms creation. The owner's word «المحفظة» in that sentence means «المحافظة» in this geographical context, not a Captain wallet.

Preserve and verify the existing add-subdivision and edit-area actions. Review the Captain edit, recharge, rating and account-status actions against the previously approved rules and the seven supplied screenshots. Fix the concrete inconsistencies described below; preserve working behavior and the current design system.

The deliverable from this assignment is working frontend code, focused verification, and synchronized documentation. The accompanying R3 ERD is a **proposed database design**, not an implemented database. This assignment does not request a production Backend, deployment, a full application redesign, or a general audit of unrelated screens.

The area-bundle interaction is the new owner decision. Most Captain requirements below reaffirm existing approvals; the screenshots show current UI and are not authority to revive older conflicting rules. Product details such as an edit/review state machine and stable draft row IDs are implementation choices within this request.

The owner has authorized replacing the old textarea import UI with this structured flow and making the scoped alignment fixes below. Do not ask again for permission to perform those replacements. Keep unrelated changes and legacy records intact.

## 2. Inspect before editing

Expected checkout: `/Users/yousef_hamdan/Documents/GitHub/Shaheem`.

At preparation time, the checkout was on `merge/yousef-omar`, HEAD `d905f2a5919b133ba3a9a78415099a898760cfc1`, with pre-existing untracked `shahem/`. Recheck the current state; do not assume this snapshot is still current or change that nested folder.

Read applicable `AGENTS.md`, `web_frontend/CLAUDE.md`, `.claude/FRONTEND_QUALITY.md`, and:

- `docs/README.md` and `mobile_frontend/docs/README.md`.
- `mobile_frontend/docs/decisions/ARCHITECTURAL_DECISIONS.md`, especially D-A84–D-A99 and their supersessions.
- `docs/database/SCHEMA.md`, `DATA_DICTIONARY.md`, `RELATIONSHIPS_AND_CONSTRAINTS.md`, `BUSINESS_TRANSACTIONS.md`, `EVOLUTION.md`.
- `docs/frontend/web/ADMIN_PORTAL.md`, `IMPLEMENTATION_STATUS.md`, and `docs/quality/VERIFICATION.md`.
- The current editable ERD under **`docs/database/erd/`**, the location specified by the owner. Inspect the actual file and revision there; the supplied revision is `SHAHM_DATABASE_ERD_2026-12-02_R3.drawio`.

Use the current working branch as the base for an isolated feature branch according to repository rules. Do not reset to an old branch named in historical instructions. No push, merge to main, deployment or storage wipe is requested. Do not lower coverage thresholds or add a new library merely to build repeated form rows.

The latest owner decision takes precedence over old import wording and old required-City instructions. The existing fixed governorate source is a separate known implementation limitation: use the existing source/repository for this task and document its limitation; do not invent an official geography dataset or silently expand this into an entire governorate-management feature.

### Standing documentation workflow — this task and future owner requests

This is a continuing owner requirement, not a one-time check for this assignment:

1. **Before every implementation task or follow-up that changes behavior**, read the current documentation index, relevant owning documents, canonical decision registry and applicable project instructions. Re-read affected rules when the owner changes the request or another task updates the code/docs. Use the current files, not memory or an earlier chat summary alone.
2. Identify the rules that govern the requested change and their current status. Implement consistently with them. A new explicit owner instruction supersedes an older rule within its stated scope; stale documentation is not a reason to refuse or repeatedly seek approval for the change already requested.
3. **Whenever the owner requests a rule change**, record it in `mobile_frontend/docs/decisions/ARCHITECTURAL_DECISIONS.md` in the same task. Include the date, source/summary of the owner's request, previous rule, new rule, affected scope, and the decision identifiers superseded. Keep the historical entry identifiable as superseded rather than erasing it. Use the next available identifier when needed.
4. Keep proposals, implementation choices and open questions distinct from owner-approved business rules. Do not silently promote a suggestion to an approval. If a consequential point is genuinely ambiguous, document it and ask about that point while continuing independent work; do not reopen settled decisions.
5. Update the affected technical/product documentation, implementation status, changelog and verification evidence together with the code. For database changes, synchronize the schema, dictionary, constraints, ERD under `docs/database/erd/`, and evolution notes. For changes affecting mobile, update its owning documents as well; always record relevant project impact/links in `mobile_frontend/docs/project/PROJECT_STATUS.md`.
6. Save an actual `.md` change record under **lowercase `docs/`**. This repository uses `docs/`; the owner's word “Docs” does not mean creating a second uppercase `Docs/` or `DOCS/` tree. A chat reply alone does not satisfy the record requirement.
7. Persist this standing workflow in the applicable existing project instruction files and the documentation maintenance policy so later Claude tasks can discover it without this prompt. Update existing instructions rather than creating a competing approvals registry. Keep the canonical registry at its current path and link to it from root docs.

For **this assignment**, create and maintain exactly this task record:

**`docs/changes/2026-12-02-areas-and-captains.md`**

Start it with the owner's requested changes and applicable decisions; finish it with the actual result. Include:

- Request date, scope, relevant decision IDs, and the new bundle interaction.
- Before/after behavior, including any changed rule and its supersession link.
- Changed source/document files and the ERD path/revision used.
- What was implemented, what was verified, and what remains planned or blocked.
- Actual test commands/results and runtime evidence; never copy historical checks as fresh results.
- Remaining questions or integration limitations, without presenting them as approved policies.

Link this record from `docs/changes/CHANGELOG.md` and the relevant documentation index/status. Keep it updated through follow-ups to this task; future distinct tasks receive their own dated Markdown record under `docs/changes/`.

## 3. Screenshot map and confirmed source observations

All images are supplied in `references/` beside this file:

| Image | Current surface | Use in this task |
|---|---|---|
| `01-area-subdivision.png` | «تقسيم جديد» under an existing area such as خلدا | Preserve adding multiple sibling subdivisions, aliases and notes |
| `02-area-edit.png` | Edit governorate/name/aliases/notes | Preserve identity and relationships while editing |
| `03-old-area-import.png` | Governorate + multiline text + immediate import | Replace with structured bundle editor and review-before-create |
| `04-captain-edit.png` | Name, phone, username and password in edit dialog | Separate ordinary editing from explicit credential reset |
| `05-wallet-recharge.png` | Amount and resulting-balance headroom | Retain shared recharge review/confirmation behavior |
| `06-captain-rating.png` | Current stars and internal notes | Retain current Admin rating and internal-note privacy |
| `07-captain-status.png` | Confirm account deactivation | Retain pending-offer withdrawal and truthful active-trip guard |

The screenshots' sample names and phone numbers are examples, not new fixtures or production records to create.

Observed in the inspected source, not inferred solely from the screenshots:

- `AreaImportDialog.tsx` calls `importAreas({ governorateId, lines })` immediately. No preview step exists there.
- `ServiceAreasPage.tsx` still says «المحافظة ← المدينة ← المنطقة ← الأقسام» although the current model no longer requires City.
- `AreaTreeTable.tsx` still has the header «المحافظة › المدينة» while rendering the governorate only.
- `CaptainFormDialog.tsx` pre-fills its edit password from `captain.password`; the update input requires credentials even for an ordinary profile edit.
- `CaptainsPage.tsx` renders rating with a truthiness check, so a legitimate rating `0` appears as absent.
- `RechargeDialog.tsx` already has amount → review → receipt confirmation and a stable operation ID. Preserve/reuse this component rather than building a second recharge implementation.
- `setCaptainStatus` currently refuses deactivation when the Captain has an active delivery. Do not silently remove this guard or invent a new active-trip suspension policy.

Recheck all these points against current HEAD and implement only what remains necessary.

## 4. Delivery areas: existing actions

### 4.1 Add a subdivision to an existing area

- Keep the row action on top-level areas. Its accessible label must identify its parent, for example «إضافة تفرع إلى خلدا».
- Show the governorate and parent area as read-only context. The child belongs to its parent's governorate.
- Required field: «اسم التفرع». Preserve optional «أسماء بديلة / تهجئات» and «ملاحظات داخلية».
- Adding a subdivision adds a child row; it does not delete, disable, rename or replace the parent. Existing orders, merchant pickup references, prices and coverage remain attached to their existing IDs.
- Allow several children of one parent. Keep the approved depth: Governorate → Area → Subdivision. Do not add subdivisions under subdivisions.
- New subdivisions have their own coverage and prices; no automatic inheritance from their parent. Retain clear Arabic helper text explaining this.
- Keep the tree table expandable. A search match on a subdivision keeps its parent visible. Editing must be available for both roots and children.

### 4.2 Edit an area or subdivision

- Preserve the existing record ID. Save name, aliases and internal notes through the application command.
- A subdivision's parent/governorate remains its existing context; do not add drag/drop or a new reparenting feature.
- Retain the existing guards on changing the governorate of a root with children, merchant pickup references or legacy route references. Show the reason inline. Do not instruct Admin to delete historical records to bypass a guard.
- Renaming does not rewrite historical order snapshots or pricing/coverage references.
- Check duplicates in the correct governorate and parent context, excluding the edited record itself.
- Replace stale City labels/comments on these touched surfaces. Use «المحافظة» for the table column and the explicit levels «المحافظة / المنطقة / التفرع» in explanatory copy. Keep other names consistent across the touched forms.

## 5. Replace import with «إضافة حزمة مناطق»

### 5.1 Entry and layout

Rename the page action and dialog title to exactly **«إضافة حزمة مناطق»**. Keep the separate «منطقة جديدة» action for one-off creation.

The dialog starts with a required **«المحافظة»** selector and one blank top-level area card. It is a structured form, not a textarea requiring slash-separated lines.

Each area card contains:

1. Required «اسم المنطقة».
2. Optional aliases and internal notes, consistent with the single-area form; these may be in a collapsible «تفاصيل إضافية» section.
3. A visibly nested list of subdivision rows, initially empty. Each row has required «اسم التفرع» and can expose the same optional details.
4. A modest secondary button below that card's fields, labelled **«إضافة تفرع من هذه المنطقة»**. It adds a draft child only to that card.
5. Accessible removal actions for draft rows/cards. Removing a draft parent clearly removes its unsaved children; it never deletes stored records.

Below all area cards place a **larger, full-width «إضافة منطقة جديدة»** button. Its size and placement must distinguish adding a new root from adding a child. Avoid competing filled primary buttons: reserve the main filled treatment for the footer action.

Footer: «إلغاء» and **«إنشاء»**. The first «إنشاء» action validates and opens the summary; **it must not write any catalogue records**.

For example, this is draft input only, not seed data:

```text
المحافظة: عمّان

المنطقة 1: خلدا
  التفرع 1: الحي الشرقي
  التفرع 2: الحي الغربي
  [إضافة تفرع من هذه المنطقة]

المنطقة 2: تلاع العلي
  [إضافة تفرع من هذه المنطقة]

[        إضافة منطقة جديدة        ]
[إلغاء]                       [إنشاء]
```

The names remain editable. Do not pre-populate those examples as real input.

### 5.2 Review before creation

The summary is titled **«مراجعة حزمة المناطق»**. Show:

- Selected governorate.
- A readable parent/child tree with all entered names, and any entered aliases/notes available for review.
- Separate counts for new main areas, new subdivisions, and existing records that will be reused/skipped. Do not count a referenced parent once per child.
- Existing matches explicitly marked **«موجودة مسبقاً — لن تُنشأ مجدداً»**.
- A short reminder: **«إضافة المناطق لا تفعّل تغطيتها للتجار ولا تضيف أسعار توصيل.»**

Footer: **«رجوع للتعديل»** and **«تأكيد الإنشاء»**. Going back preserves every field. Changing any draft field, governorate, or removal invalidates the old preview; the next «إنشاء» computes a fresh preview.

Only **«تأكيد الإنشاء»** commits. Show a pending state and disable duplicate submission. On success, show actual created/skipped counts, return to the updated table, and make the newly created roots/subdivisions discoverable (select the chosen governorate, clear an incompatible search with visible feedback, and expand relevant roots). If every record already exists, show a clear no-op outcome and do not claim new records were created.

### 5.3 Validation and duplicate semantics

- One governorate per bundle. Every root and child has a nonblank trimmed name. A child cannot exist without its root.
- Use the project's existing normalization rules consistently in preview and commit. Preserve original display spelling. Do not introduce aggressive new Arabic normalization or fuzzy merging.
- Scope root matches to `(governorate, root name)` and children to `(governorate, parent identity, child name)`. Same names under different parents/governorates are not automatically duplicates.
- For an unambiguous normalized canonical-name match with a stored record, retain its ID and mark it existing. A new child can be attached to a matched existing parent. Do not overwrite existing aliases, notes, activation, prices or coverage as a side effect of creation.
- Alias-only matches, several possible matches, or an alias/name collision require an explicit inline resolution; do not guess or merge records silently. Repeated root/child paths inside the draft should be highlighted for correction rather than producing duplicate records or inflated counts.
- Existing inactive records stay inactive. Show their state; never reactivate them while skipping a duplicate. Preserve applicable current creation guards.
- Reject malformed rows with errors beside their fields and focus the first error. Blank extra rows must be filled or removed; do not silently discard user-entered children.
- Validate the whole draft before writing. Recheck on confirmation against current catalogue state. If new conflicts or an altered created/skipped plan appear since preview, return an updated summary and require confirmation of that new result. Do not partially create the valid prefix and then fail.
- Repeated confirmation/retry of the same operation must not create a second set. Client pending guards and application-level duplicate handling are required; production transaction/idempotency guarantees remain server work and must be documented honestly.

### 5.4 Implementation shape

Use a structured draft, with stable client-only row keys and typed children. Those keys are not persistent area IDs. Keep draft state local to the flow. No database `area_bundles`, `imports`, `subdivisions` or per-screen table is needed.

Keep preview pure and write-free. Reuse the same domain validation/matching logic for preview and commit. Commit one validated plan through the existing application/repository boundary. The current store's `run` operation is a suitable place for one logical prototype mutation; do not invoke an independent `createZone` once for every UI row and leave partial writes on failure.

Do not keep both an old textarea importer and a second competing catalogue workflow in the visible UI. An internal compatibility helper can remain if tests or callers need it. Do not parse a new structured form by converting it back to lossy slash-separated strings: names/aliases/notes must stay structured.

Closing/cancelling before confirmation creates no records. Protect a nonempty unsaved draft using the existing dialog/discard conventions. Async failure preserves input and provides retry; success alone clears the draft.

## 6. Captain actions

### 6.1 Edit identity/profile and reset credentials

- Preserve full name and phone editing. Phone remains a normalized string and uses the existing validated phone field. Do not infer phone uniqueness from a screenshot.
- Show the current username as appropriate to Admin account management. Apply existing global case-insensitive uniqueness checks across roles, including inactive accounts. The permanent never-reuse rule remains binding; if the prototype cannot enforce reservation after rename/delete, document that specific integration gap rather than claiming uniqueness alone solves it.
- Ordinary editing must not load an existing password or password hash into the form. Do not copy `captain.password` to React form state or a details/read DTO.
- Separate an explicit **«إعادة تعيين كلمة المرور»** interaction from ordinary profile saving. The new password field begins empty. Leaving it untouched keeps credentials unchanged. Mask/reveal can apply to the newly typed value only.
- Distinguish create input, profile update input and explicit credential reset in the existing architecture so saving a name/phone does not require or overwrite a password. Retain existing validation; do not silently settle D-P53's production password-policy question.
- Audit the occurrence and outcome of credential reset without recording password values/hashes. Do not log secrets. The current browser credential adapter remains a prototype; do not claim a frontend change creates real ASP.NET Identity security or add a full auth backend in this task.
- Do not introduce vehicle, identity-document, bank-account or birth-date fields; none were requested by these screenshots.

### 6.2 Recharge

Reuse the existing shared `RechargeDialog` from both Captain rows and Wallets. Keep amount → review → external-receipt confirmation → one credit.

The ceiling applies to **resulting balance**, not the transfer amount. Validation, explanatory text, review and application command must agree:

| Current balance | Credit | Expected |
|---|---|---|
| 4.000 JOD | 1.000 JOD | Allowed: 5.000 |
| 4.000 JOD | 1.001 JOD | Refused |
| −1.000 JOD | 6.000 JOD | Allowed by the ceiling: 5.000 |
| Above 5.000 JOD already | Any positive credit | Refused; display existing balance faithfully |

Use integer fils and shared parsers/formatters. Review must show the Captain, current balance, credit and resulting balance. The final confirmation remains disabled until Admin confirms receipt outside SHAHM. Recheck against the latest balance on commit; preserve exactly one financial effect on repeat. Do not add a Captain recharge-request feature or impose price-step rules on recharge amounts.

### 6.3 Rating and internal notes

- One current Admin-assigned rating out of 5. Preserve the current rating UI and clear feedback; do not calculate an average or invent `ratings_count`.
- A rating of `0`, no rating, and failed/unavailable loading are distinct. Replace truthiness-based display checks where necessary and display an explicit numeric value alongside stars. Do not truncate a valid existing value merely because the widget renders stars.
- `admin_rating`, `rated_by_user_id`, `rated_at` describe the last actual rating change. Notes-only edits must not fabricate a new rating or change the rating timestamp.
- The Captain may read the current rating; Merchant cannot read administrative details. `admin_notes` remains Admin-only and is never returned to Captain/Merchant or copied into rating audit payloads.
- Record rating changes with actor, timestamp, previous and new value. Notes-only edits may record that notes changed without their text. Use existing audit infrastructure; no separate per-trip rating table.
- Preserve keyboard-operable rating controls, clear selection state and save/loading/error feedback.

### 6.4 Account activation/deactivation

- Account activity, availability, offer eligibility and an active delivery remain distinct.
- Deactivation withdraws unaccepted offers and prevents new offers, according to the existing application command. It does not erase money/history or invent a delivery cancellation.
- Preserve the inspected active-trip refusal guard unless a newer explicit owner decision changes it. Make the dialog truthfully explain that refusal; do not silently force-complete/cancel/reassign an active trip.
- Activation does not automatically make the Captain Available. New Captains start unavailable and with a zero balance, without a fake deposit.
- No new `is_suspended`, `is_available`, `balance`, `password` or `completed_count` copy is required in `accounts.captains`. Use existing owners of those facts.

## 7. Current file map

Recheck names before editing:

| Responsibility | Repository path |
|---|---|
| Areas page, tree, single editor, current importer | `web_frontend/src/features/admin/service-areas/{ServiceAreasPage,AreaTreeTable,ZoneDialog,AreaImportDialog,GovernorateSelect}.tsx` |
| Hierarchy / matching | `web_frontend/src/domain/regions.ts`, related application helpers used by `duplicateZone` and `zoneParent` |
| Commands | `web_frontend/src/application/store.ts`: `createZone`, `updateZone`, `importAreas`, `updateCaptain`, `rateCaptain`, `setCaptainStatus` |
| Captain forms/actions | `web_frontend/src/features/admin/captains/{CaptainsPage,CaptainFormDialog,CaptainRatingForm,CaptainStatusDialog,CaptainDetailDrawer}.tsx` |
| Shared credentials | `web_frontend/src/features/admin/AccountCredentialsFields.tsx` |
| Recharge | `web_frontend/src/features/admin/wallets/RechargeDialog.tsx`, `domain/wallet.ts`, `application/walletLedger.ts` |
| Domain types / persistence | `web_frontend/src/domain/types.ts`, `infrastructure/browserState.ts` through existing composition root |

Suggested focused components: `AreaBundleDialog`, a repeated area-card component, and `AreaBundleReview`, with shared pure planning/validation. Names are implementation suggestions, not new required architectural layers. Preserve React/TypeScript/Tailwind and the existing Result/toast/UI primitives.

## 8. R3 schema alignment and documentation

**Find the editable ERD in the project at `docs/database/erd/`.** The expected supplied file is `docs/database/erd/SHAHM_DATABASE_ERD_2026-12-02_R3.drawio`. Inspect the file actually present and its revision before using it; do not silently substitute an older Desktop or R2 baseline file. If the filename differs, identify the current revision from its contents and record its exact path in the task report.

The matching file included in this handoff package is the supplied R3 copy. Its `schema.json` and `DATA_DICTIONARY_R3.md` describe the same fields, and `CHANGELOG_R3.md` distinguishes changes from the owner's old R1 file and additions after R2. These package files support reconciliation; the owner-designated project location for the editable ERD is **`docs/database/erd/`**.

**R3 keeps 32 physical tables, 63 FK relationships and 6 derived read models.** It adds only these three columns to R2:

| Table | Column | Type / nullability |
|---|---|---|
| `reference.areas` | `aliases` | `text[] NOT NULL DEFAULT '{}'` |
| `reference.areas` | `admin_notes` | `text NULL` |
| `accounts.captains` | `admin_notes` | `text NULL` |

R2 already includes `areas.governorate_id`, `areas.parent_area_id`, Captain rating metadata, `merchants.user_id`, first pickup arrival and `audit_events.changes`. Do not add them twice. Name/phone/username editing, recharge, current availability and deactivation map to existing tables as documented in the changelog.

Bundle creation writes ordinary `areas` rows and audited metadata. A production command can use existing `idempotency_records` with `target_order_id = NULL`; its command key/fingerprint and audit correlation do not require a persistent bundle table. Do not claim an ERD alone implements transactions, composite FKs, privacy or exactly-once financial effects.

In the same implementation task:

1. Register the new structured bundle decision in the single canonical approvals registry using the next available identifier. Record that it supersedes the textarea/slash-list UI, while retaining hierarchy, scoped duplicate handling and independent coverage/pricing.
2. Save the actual Markdown task record at `docs/changes/2026-12-02-areas-and-captains.md`. Update owning web Admin docs, implementation status, root changelog and verification evidence; add impact/links in `mobile_frontend/docs/project/PROJECT_STATUS.md`.
3. Use the current editable ERD in `docs/database/erd/` and keep its revision/links synchronized with database docs. Preserve the dated `baseline-R2-2026-12-01` and original R1 files as historical references. Reconcile the current schema/dictionary/ERD/evolution docs against the supplied R3; the three additions already exist in root documentation, so avoid duplicate additions or false claims that they are new business decisions today. Link existing indexes or text diagrams to the current editable file; do not create another competing ERD location.
4. Record remaining open policies without changing them: permanent username reservation mechanism, fixed/sliding monthly sessions, commission snapshot timing, dispatch policy parameters/history, delivered-order financial correction, retention, and active-trip account management where unresolved.
5. Persist the standing documentation workflow from section 2 in existing project instructions. Whenever a later owner request changes a rule, update its approval/supersession record and all affected docs in that same task.

## 9. Verification and acceptance

Write meaningful focused tests for the new bundle's planning/commit behavior and the actual Captain fixes. Existing tests for unchanged recharge/status behavior should be reused. Cover:

| Scenario | Required result |
|---|---|
| Two roots and several children | Correct hierarchy and separate counts |
| Click «إنشاء», then cancel/back | No persistent records; edits preserved on back |
| Confirm once, double-click, retry | One logical creation, stable IDs/results |
| Existing root plus a new child | Parent reused, only child created, old metadata preserved |
| Same child name under different roots | Allowed according to scoped matching |
| Repeated path / alias ambiguity / blank child | Visible errors, no partial writes |
| Catalogue changes between review and confirmation | Revalidation; fresh preview before changed plan commits |
| Create a subdivision | No inherited merchant coverage or price, parent preserved |
| Rename an existing area | Stable ID/references and historical order snapshots |
| Edit Captain name/phone only | No old password loaded, no accidental credential reset |
| Explicit new-password reset | Separate intentional action, no secrets in read data/audit |
| Rating `0` vs absent; notes-only edit | Distinct display and unchanged rating metadata for notes-only |
| Recharge ceiling/retry | Existing financial behavior preserved |
| Deactivate active-trip Captain; reactivate inactive Captain | Existing refusal retained; activation does not imply availability |

Inspect actual `package.json` scripts. At the recorded snapshot the available commands, from `web_frontend`, were:

```bash
npm run typecheck
npm test
npm run build
npm run coverage
```

There was no `lint` script. Run it if it now exists; otherwise report its absence rather than claiming it passed or adding tooling as unrelated work.

Perform a real isolated local runtime review on an unused port and a separate browser profile/context/storage origin. Do not stop the owner's server on 5173 or reset their browser data. Walk through the new bundle and all four Captain dialogs. Check 375px, 768px, 1280px and 1920px; validate RTL, long Arabic names, nested rows, focus, keyboard actions, scrolling and reachable footers. Save screenshots of input, review, successful tree and relevant fixed Captain states. Tests/build are not a substitute for this walkthrough. Stop only processes you started.

If runtime or a check is blocked, record the exact error and unverified scope, continue independent work, and do not report a visual pass that did not happen.

## 10. Completion report

Before reporting completion, verify that `docs/changes/2026-12-02-areas-and-captains.md` exists on disk, contains the actual results, and is linked from the changelog; verify that the current ERD path under `docs/database/erd/` and any changed-rule registry entries are recorded correctly. Verify that the standing documentation workflow has been saved in the applicable existing project instructions. Documentation is part of completion, not an optional final suggestion.

Report the implemented behavior, changed files, relevant tests/results, actual runtime URL/viewports/evidence, synchronized docs and remaining blockers. Include links to the saved Markdown task record, changed decision entries and the exact ERD file used. Separate Implemented from Verified. Do not describe this prototype or R3 proposal as production-ready or claim database migrations were executed.
