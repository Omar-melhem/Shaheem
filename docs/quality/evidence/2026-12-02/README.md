# Runtime evidence — 2026-12-02

Actual runs in running apps. No passwords, tokens or secrets appear in these files: the review password reset used a random value that was never written down, and the audit was checked to confirm it does not contain it.

## Environment

| Item | Value |
|---|---|
| Web app | `web_frontend` dev server, `npx vite --host 127.0.0.1 --port 5199 --strictPort` → <http://127.0.0.1:5199/> (a separate port from the owner's own 5173 server, which was not touched) |
| Browser | Headless Chrome 158 with an isolated, throwaway profile, driven over the DevTools protocol (port 9333). The owner's browser profile and data were not used |
| Data | The empty live starting state (`createEmptyData`) of that isolated origin; every record below was created through the UI during the review. No localStorage wipe of any other origin; the ledger was not reset |
| Flutter | iOS Simulator iPhone 17 Pro, `flutter run --debug --dart-define=SHAHM_DEMO=true`. Only the launch screen could be captured: the simulator cannot be tapped from this session (macOS assistive access is not granted to `osascript`) |
| Viewports | 375×812, 768×1024, 1280×900 (and 1366 when the window was not overridden), 1920×1080 |

## Web scenarios

| # | Scenario and steps | Expected | Actual | Evidence |
|---|---|---|---|---|
| 1 | Sign in as the Admin | Admin dashboard | As expected | `web/01-login.png` |
| 2 | Areas page with no data | Empty state, no crash | As expected | `web/02-areas-empty.png` |
| 3–5 | Textarea import with duplicates and an invalid line (**before** D-A100) | Preview; existing skipped; invalid blocks import | As expected. This dialog was then **removed** by D-A100 | `web/03…05-*.png` (historical) |
| 6–8 | Create a Merchant: Governorate → Area → pickup point (no City) | Saved; no coverage granted | As expected | `web/06…08-*.png` |
| 9–10 | «تحديد جميع المناطق» for the Merchant | Confirmation; every active destination covered; **no price added** | 5/5 covered, prices 0 | `web/09…10-*.png` |
| 11 | Price the area and one subdivision separately | Independent prices, no inheritance | As expected | `web/11-prices-area-and-subdivision.png` |
| 12–14 | Copy pricing to a second Merchant | Preview, confirmation, 2 prices copied, coverage **not** enabled, audit entry | As expected (coverage 0, audit 1) | `web/12…14-*.png` |
| 15 | Create a Captain | Starts unavailable, balance 0, no ledger entry | As expected | `web/15-captain-created.png` |
| 16 | Areas page after D-A100 at 1280 | Action «إضافة حزمة مناطق», column «تفرعات», levels «المحافظة / المنطقة / التفرع» | As expected; no textarea import anywhere | `web/16-areas-1280.png` |
| 17 | Open «إضافة حزمة مناطق» | Governorate, one area card, «إضافة تفرع من هذه المنطقة», full-width «إضافة منطقة جديدة», footer «إلغاء» / «إنشاء» | As expected | `web/17-bundle-empty.png` |
| 18 | Press «إنشاء» on the empty draft | Stays on the editor; «اختر المحافظة», «الاسم مطلوب»; nothing written | As expected («صحّح 2 من الأخطاء») | `web/18-bundle-errors.png` |
| 19 | Fill: Amman; خلدا (existing) + «الحي الشمالي»; دابوق (new) + «الحي الأول» | Draft editable | As expected | `web/19-bundle-filled.png` |
| 20 | Press «إنشاء» | «مراجعة حزمة المناطق»; counts new areas 1 / new subdivisions 2 / reused 1; خلدا marked «موجودة مسبقاً — لن تُنشأ مجدداً»; reminder about coverage/prices; **area count unchanged** | Counts 1 / 2 / 1; stored areas stayed at 5 | `web/20-bundle-review.png` |
| 20b | «رجوع للتعديل» | Back to the editor with every value kept; nothing written | Values خلدا, الحي الشمالي, دابوق, الحي الأول kept; areas still 5 | (checked by script) |
| 21 | «إنشاء» again → «تأكيد الإنشاء» | 3 records created at once; dialog closes; governorate Amman selected; new rows visible; new rows have no Merchant coverage | Areas 5 → 8; filter = عمّان; new rows show 0 merchants covering | `web/21-bundle-created.png` |
| 22 | Same area name twice in one bundle at 375, 768 and 1920; long subdivision name | Error «مكرر في هذه الحزمة»; review blocked; long text wraps; no horizontal scroll | As expected; `scrollWidth` = viewport width at all three | `web/22-bundle-errors-{375,768,1920}.png` |
| 23 | «إلغاء» with an unsaved draft, then «تجاهل المسودة» | Confirmation «تجاهل الحزمة؟»; after discard no dialog and nothing written | As expected; areas stayed at 8 | `web/23-bundle-discard-{375,768,1920}.png` |
| 24 | Captains list, unrated Captain | «لم يُقيَّم» | As expected | `web/24-captains-unrated.png` |
| 25 | «تعديل البيانات» | Name, phone, username; **no password field**; separate «إعادة تعيين كلمة المرور» | 0 password inputs in the dialog | `web/25-captain-edit-no-password.png` |
| 26 | Open the reset, enter 3 characters, «تعيين كلمة المرور» | Field starts empty; refused «كلمة المرور 6 أحرف على الأقل» | As expected | `web/26-captain-reset-too-short.png` |
| 27 | Enter a valid random value, «تعيين كلمة المرور», then «حفظ» the profile | Password changed; audit `password_reset` without the value; profile save leaves the password unchanged | changed: true; audit contains value: false; unchanged by save: true | `web/27-captain-reset-done.png` |
| 28–30 | «تقييم الكابتن» → choose «0» → «حفظ التقييم» | Shown «لم يُقيَّم بعد» before; `0/5` selected; saved rating 0 with time and author; list shows `☆☆☆☆☆ 0/5`; audit `captain_rating` next 0 | As expected | `web/28…30-*.png` |
| 30b | Rating dialog: edit notes only, save | Rating metadata unchanged; audit `captain_notes`; notes text absent from audit | audit kind `captain_notes`; text in audit: false | (checked by script) |
| 31 | «إيقاف الحساب» for an idle Captain | Says offers are withdrawn and nothing financial/historical is erased | As expected (cancelled with «تراجع») | `web/31-captain-deactivate-idle.png` |
| 32–33 | Shared recharge dialog: 6.000 then 5.000 on a 0 balance | 6 refused «الرصيد بعد الشحن يتجاوز الحد الأقصى 5.000 د.أ»; 5 reaches the review; nothing credited without confirmation | As expected; wallet transactions 0 | `web/32…33-*.png` |

Not exercised at runtime in this review (covered by unit/component tests only): a Captain with an **active delivery** in the status dialog (the review data had no orders — test `areas-captains-2026-12-02.test.tsx`), the `plan_changed` refresh (needs a concurrent write — same test file), orders with optional fields, arrival → pickup → start, Merchant cancel before/after arrival and scheduled commitments (store and component tests in `decisions-2026-12-02.test.ts`).

## Flutter

| # | Scenario | Expected | Actual | Evidence |
|---|---|---|---|---|
| F1 | Launch the demo build on the iOS Simulator | Demo sign-in screen, RTL | As expected | `flutter/01-launch.png` |
| F2 | Rating on «حسابي» and «وصلت للمتجر» on the device | — | **Not performed on a device**: no input can be sent to the simulator from this session. Covered by widget/Cubit tests (`flutter test`) | — |
