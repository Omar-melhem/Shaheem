# Decisions — where to find them

There is **one approvals register**: [`mobile_frontend/docs/decisions/ARCHITECTURAL_DECISIONS.md`](../../mobile_frontend/docs/decisions/ARCHITECTURAL_DECISIONS.md). Despite its location it covers SHAHM as a whole (Flutter, web portals and server interfaces). This folder only indexes it and tracks implementation.

| Need | Go to |
|---|---|
| Is a rule approved, pending or rejected? | Register §1 (Approved, latest first: §1.6 = 2026-12-02), §2 (Rejected), §3 (resolution ledger) |
| What the 2026-12-02 decisions changed in code | [`IMPLEMENTATION_ALIGNMENT.md`](IMPLEMENTATION_ALIGNMENT.md) |
| What is still undecided and what it blocks | [`OPEN_QUESTIONS.md`](OPEN_QUESTIONS.md) |
| Current business rules in prose | [`mobile_frontend/docs/project/PRODUCT_OVERVIEW.md`](../../mobile_frontend/docs/project/PRODUCT_OVERVIEW.md) |
| Web prototype's own rule list | [`web_frontend/CLAUDE.md`](../../web_frontend/CLAUDE.md) (updated to 2026-12-02) |
| R2 database decisions (baseline input) | [`../database/baseline-R2-2026-12-01/DECISIONS_AND_SCOPE_R2.txt`](../database/baseline-R2-2026-12-01/DECISIONS_AND_SCOPE_R2.txt) |

## Precedence

1. The latest explicit owner decision, within its stated scope (currently the 2026-12-02 assignment → register §1.6).
2. Earlier approvals that it did not supersede (register §1.5 back to §1).
3. Code and screenshots show what exists; they never cancel a newer decision.
4. Proposals, prototype assumptions and R2 technical details are not approvals.

A file's modification date alone never decides precedence. Superseded rows keep their text with a **Superseded** prefix; nothing is deleted.

## Main supersessions of 2026-12-02

| Old | New |
|---|---|
| Pickup PIN (D-A67, D-A81 verification, D-A83 mention) | No PIN (D-A89) |
| New-offer sheet keeps Decline (D-A82 exception) | No Captain decline/reject anywhere (D-A91) |
| Dispatch 5 km → 10 km → whole city (D-A60, D-P33) | 3 km start, 10 km max, small batches, then Admin (D-A93) |
| Admin geofence for merchant pickup (D-A62, D-P31) | No mandatory polygons/geofences; pickup must be valid and ≠ (0,0) (D-A94) |
| Governorate → City → Area (web CR v1.4 §1) | Governorate → Area → Subdivision (D-A94) |
| Earnings formula open (D-P36) | Net = fees − locked commissions (D-A84) |
| Rating source open; web "rating internal" (D-P37, O-033) | Admin current rating, shown to Captain; notes internal (D-A86) |
| Web: Admin cancels pre-acceptance only (O-029) | Merchant before first arrival; Admin any stage (D-A91) |
| Web: recharge ≤ 5 JOD per transaction | Resulting balance ≤ 5 JOD (D-A75, D-A84 note) |
| Web: no customer-name field | Optional name and delivery notes (D-A88) |
| 90-day refresh inactivity (D-A53) | "One month", fixed vs sliding open (D-P44) |
