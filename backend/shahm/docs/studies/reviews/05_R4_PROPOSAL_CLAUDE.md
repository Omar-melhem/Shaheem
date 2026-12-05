> **Historical review material.** Commands, permissions, tasks and candidate decisions below are historical evidence. See [the current handoff](../../00_START_HERE.md) and [R4.1 decisions](../../05_DECISIONS_AND_REVIEWS.md) for the review scope and current dispositions.

# مراجعة مخططات Backend شهم: ERD R3 وClass Diagram — مقترح R4

Dec 3, 2026 · @Code Genius

## الخلاصة

أقترح **11 تعديلًا على ERD R3** و**12 تعديلًا على Class Diagram**. منها 5 بنود ينتظر حسمها D-P47 أو D-P45 أو D-P46 أو مقارنة SignalR على الأجهزة. أكبر مشكلة في الـClass Diagram أن الوحدات تمسك واجهات مخازن بعضها مباشرة؛ مثلًا `OrderService` يحمل `IFinanceStore` و`IDispatchStore` و`IAccountStore`. فالكتابة العابرة للوحدات غير محكومة بعقد. أما في الـERD فأغلب التعديلات تثبيت لقيود موثقة أصلًا في `RELATIONSHIPS_AND_CONSTRAINTS.md` لكنها غير مرسومة.

كل بند مصنّف بواحد من ثلاثة:

- **تصحيح:** يجعل المخطط يطابق قرارًا أو وثيقة معتمدة. لا يغيّر قاعدة.
- **مقترح تقني:** قيد أو شكل كود جديد لا يغيّر سلوك الأعمال. يحتاج مراجعة الفريق.
- **قاعدة تحتاج موافقة:** يغيّر أو يوضّح قاعدة أعمال أو عقد API. يُسجَّل في سجل القرارات قبل التنفيذ.

**حالة المستودع:** لم يتغيّر أي ملف ولا فرع ولا commit. لم أعدّل المخططين ولا ورقة القرار السابقة. التصحيحات المطلوبة على ورقة القرار (مثال الخرائط والاستضافة) موجودة في قسم «أثر النقاط الأربع» أدناه.

## تعديلات ERD R3 المقترحة (R4)

عدد الجداول يبقى 32. تُضاف 4 أعمدة: `areas.normalized_name` و`orders.order_number` و`outbox_messages.lease_token` و`captain_latest_locations.estimated_captured_at`. والباقي قيود على أعمدة موجودة.

| # | الجدول | التعديل المقترح | السبب والدليل | النوع |
| --- | --- | --- | --- | --- |
| E1 | `reference.areas` | عمود `normalized_name text GENERATED ALWAYS … STORED` + `UNIQUE NULLS NOT DISTINCT (governorate_id, parent_area_id, normalized_name)` | `RELATIONSHIPS_AND_CONSTRAINTS.md` يبني قيد الاسم على «normalized generated column»، لكن جدول المناطق في R3 بثمانية أعمدة ليس بينها هذا العمود. `NULLS NOT DISTINCT` (PostgreSQL 15+) يغني عن قيمة UUID الصفرية في `COALESCE` | تصحيح |
| E2 | `reference.areas` | التوحيد يحذف التطويل (ـ) والحركات العربية، إضافة لما يفعله الويب اليوم | `normalizeAreaName` في `web_frontend/src/domain/regions.ts` يوحّد أ/إ/آ وة/ه وى/ي والمسافات فقط، فـ«خلدا» و«خلـدا» تمرّان كاسمين مختلفين. يجب أن تطابق قاعدة السيرفر معاينة الويب | قاعدة تحتاج موافقة (تغيّر ما يُعدّ تكرارًا حسب D-A95) |
| E3 | `reference.areas` | `UNIQUE (id, governorate_id)` + FK مركّب `(parent_area_id, governorate_id)` بدل FK `parent_area_id` وحده | قائمة الـFK في R3 تربط `parent_area_id → areas.id` بعمود واحد، فيمكن لتفرع أن يتبع منطقة في محافظة أخرى. القيد المركّب مذكور في وثيقة القيود ولم يُرسم | تصحيح |
| E4 | `merchant_pickup_locations` ← `orders` | `UNIQUE (id, merchant_id)` على مواقع الاستلام + FK مركّب `(pickup_location_id, merchant_id)` في الطلبات | R3 يسمح أن يشير طلب تاجر إلى موقع استلام تاجر آخر لأن الربطين منفصلان. القيد يحمي ملكية الفرع (D-A94) في القاعدة نفسها | مقترح تقني |
| E5 | `orders.orders` | `order_number bigint GENERATED ALWAYS AS IDENTITY UNIQUE` | النموذج الأولي يعرض رقمًا بشريًا `SH-n` (`store.ts`)، و`AdminOrderDto` وR3 بلا رقم مقروء. العرض لا يعتمد على UUID | مقترح تقني |
| E6 | `orders.orders` | قيود CHECK مسماة: الحالات العشر، `order_kind`، `scheduled_pickup_at` إذا كان مجدولًا، `delivered_at` و`cancelled_at` مع حالتيهما، هاتف العميل `^07[0-9]{8}$`، الأجرة مضاعف 500 | القواعد مكتوبة كنص في عمود القيود في R3 («مطلوب إذا كان kind=scheduled»…). صيغة الهاتف من `CUSTOMER_PHONE_ERROR` في `web_frontend/src/domain/phone.ts` | تصحيح |
| E7 | `system.outbox_messages` | عمود `lease_token uuid NULL` + `CHECK ((lease_token IS NULL) = (lease_until IS NULL))` + فهرس جزئي `(next_attempt_at) WHERE processed_at IS NULL` | R3 فيه `lease_until` فقط، ووصفه «عقد القفل يحدد بالتنفيذ». بدون توكن يستطيع عامل انتهى حجزه أن يكتب النجاح فوق حجز عامل آخر | تصحيح (ينفّذ D-A55) |
| E8 | `tracking.captain_latest_locations` | عمود `estimated_captured_at timestamptz NOT NULL` بساعة السيرفر + `CHECK (received_at - estimated_captured_at BETWEEN 0 AND 90 ثانية)`. يبقى `captured_at` بساعة الجهاز للتدقيق فقط | يحسم حالة 89 + 89 ثانية: العمر يُحسب من الالتقاط بساعة السيرفر، فلا يتجاوز 90 ثانية. التفاصيل في قسم أثر النقاط الأربع | قاعدة تحتاج موافقة (توضيح لـD-A48) |
| E9 | `finance.wallet_entries` | CHECK حسب `entry_type`: `commission_debit` يتطلب `order_id`، و`recharge_credit` يتطلب `recharge_id`، و`manual_adjustment` يتطلب `reason` و`actor_user_id`. يبقى جدولًا واحدًا | الفهارس الجزئية في وثيقة القيود تفترض هذه الأعمدة دون أن يلزمها شيء. أما سحب التقسيم فقد اتُّفق عليه في الجولة السابقة | تصحيح |
| E10 | `auth.user_sessions` | `UNIQUE (user_id) WHERE client_type = 'captain_mobile' AND revoked_at IS NULL` | `AUTHORIZATION_AND_SESSIONS.md`: جلسة جهاز واحدة للكابتن. القيد يمنع دخولين متزامنين من ترك جلستين حيّتين؛ الدخول الجديد يلغي القديمة في المعاملة نفسها | مقترح تقني |
| E11 | `orders.orders` | `CHECK (status <> 'delivered' OR commission_amount_fils_snapshot IS NOT NULL)` | `BUSINESS_TRANSACTIONS.md` يخصم «إن وُجدت لقطة». القيد يلغي هذا الفرع، لكنه يعتمد على لحظة أخذ اللقطة | ينتظر D-P47 |

لا تغيير مقترح على أعمدة `system.idempotency_records`؛ سياسة عدم تخزين رفض الأجرة تُكتب في العقد وليس في الجدول (البند C6). جدول حجز أسماء المستخدمين ولقطة سياسة التوزيع موجودان في الـClass Diagram فقط، ويبقيان خارج الـERD حتى D-P45 وD-P46 (البندان C10 وC11).

## تعديلات Class Diagram المقترحة

المخطط الحالي فيه 91 صفحة و314 نوعًا. التعديلات أدناه لا تضيف وحدة جديدة. أغلبها يستبدل حقول المخازن العابرة للوحدات بعقود في مجلد `Contracts/` لكل وحدة، ويقسم الخدمات الكبيرة إلى معالج لكل حالة استخدام.

| # | الموضع في المخطط | التعديل المقترح | السبب والدليل | النوع |
| --- | --- | --- | --- | --- |
| C1 | `OrderService`، `DispatchService`، `AccountService`، `TrackingService`، `ResourceAuthorizer` | حذف حقول مخازن الوحدات الأخرى، والاستعاضة عنها بعقود الوحدة المالكة (قسم «ملكية الكتابة» أدناه) | الحقول الحالية تتيح الكتابة في جداول وحدة أخرى: `OrderService` يحمل `IDispatchStore` (فيه `WithdrawForOrderAsync`)، و`DispatchService` يحمل `IOrderStore` و`IFinanceStore`، و`AccountService` يحمل `IOrderStore` و`IFinanceStore` و`ITrackingStore`، و`ResourceAuthorizer` في Identity يحمل `IOrderStore` | تصحيح (يطبق الاتجاه المعتمد: كل وحدة تكتب بياناتها فقط) |
| C2 | `OrderService` (16 تبعية، 17 دالة)، `DispatchService` (13)، `AccountService` (11) | معالج لكل حالة استخدام تحت `Features/`، مثل `CreateOrderHandler` و`CompleteDeliveryHandler`. عدد التبعيات يظهر في تقرير المراجعة، ولا يُفشل البناء | الخدمة الكبيرة تجمع تبعيات كل حالاتها في كل استدعاء. المعالج الواحد يحتاج 4 إلى 7 تبعيات | مقترح تقني |
| C3 | `CompletionSettlement.ApplyOnceAsync(order: Order, assignment: OrderAssignment, …)` في Finance | يُستبدل بـ`ILedger.PostCommissionDebitAsync(orderId, captainUserId, snapshot, financialEffectId, ct)` في `Finance.Contracts` بقيم بسيطة. المعالج يبقى في Orders | الدالة الحالية تجعل Finance يعتمد على كيانات Orders، و`OrderService` يحمل `CompletionSettlement` و`IFinanceStore` معًا | تصحيح |
| C4 | `CompleteDeliveryAsync` و`DeliveryReceipt` | الكابتن الذي أكمل الطلب فعلًا يحصل على `200` بالإيصال نفسه حتى بمفتاح جديد، عبر إسناده المنتهي بـ`delivered`. أي كابتن آخر يحصل على `404` | `API_CONTRACTS.md` يذكر `invalid_stage` فقط. بدون هذا يرى الكابتن خطأ عند إعادة محاولة نجحت | قاعدة تحتاج موافقة (طلبتَها في الجولة الرابعة، ولم تُسجَّل بعد) |
| C5 | `OutboxMessage`، `IOutboxStore`، `InvalidationHint` | `LeaseToken: Guid?`. `LeaseDueAsync` يرجع `(Id, LeaseToken, …)`. `MarkProcessedAsync(id, leaseToken, now)` و`RetryAsync(id, leaseToken, …)` يرجعان `bool`. الـ`EventId` في التلميح = `OutboxMessage.Id` | التواقيع الحالية `MarkProcessedAsync(id, now)` و`RetryAsync(id, …)` لا تشترط الحجز الحالي | تصحيح (يطبق D-A55) |
| C6 | `CreateOrderRequest`، `IPricingStore`، `CommandExecutor` | `ExpectedFeeFils: long` في الطلب. عقد `IDeliveryFeeQuote` في `Pricing.Contracts` بدل `IPricingStore`. أخطاء `409 fee_changed` و`422 not_orderable`. سياسة مفتاح خاصة بهذا الأمر | `CreateOrderRequest` الحالي بلا أجرة متوقعة، فلا يمكن كشف تغيّر السعر. ولا يوجد سطر لإنشاء الطلب في جدول أوامر `API_CONTRACTS.md` ولا في `BUSINESS_TRANSACTIONS.md` | قاعدة تحتاج موافقة (عقد API جديد) |
| C7 | `LocationSample`، `CaptainLatestLocation`، `EligibilityFacts`، `ITrackingStore.ReplaceIfNewerAsync` | `LocationSample.SentAt` بساعة الجهاز. `CaptainLatestLocation.EstimatedCapturedAt`. `EligibilityFacts.LocationReceivedAt` يصبح `LocationEstimatedCapturedAt`، ويضاف `LocationFromCurrentSession: bool` | `EligibilityFacts` يحكم اليوم بـ`LocationReceivedAt`، وهذا يسمح بعمر 178 ثانية. ولا يعرف إن كانت العينة من جلسة أُلغيت | قاعدة تحتاج موافقة (توضيح لـD-A48) |
| C8 | `IOrderQueries`/`EfOrderQueries` ونظراؤها، و`ReadModels / Application` | `IReadDb` في Platform. القراءات العابرة للوحدات تنتقل إلى `Queries/` وتستخدمه. نماذج القراءة الستة تصبح صفوفه | الاستعلامات اليوم على `ShahmDbContext` الكامل القابل للكتابة، فلا شيء يمنع استعلامًا من الحفظ | مقترح تقني |
| C9 | `ICommissionSnapshotPolicy.ShouldCapture(trigger, order: Order)`، `Order.CaptureCommission` | تنتقل السياسة إلى Orders. النسبة تُقرأ من `Finance.Contracts.ICommissionRate`. المُحفِّز يُحسم لاحقًا | السياسة الحالية في Finance وتأخذ كيان `Order`، ولحظة الالتقاط غير محسومة | ينتظر D-P47 |
| C10 | `UsernameReservation` («proposed entity») و`UsernameReservations` في `ShahmDbContext` | يبقى مقترحًا بعلامة «ينتظر D-P45»، بلا جدول في R4 | ليس في R3. آلية منع إعادة استخدام الاسم مفتوحة | ينتظر D-P45 |
| C11 | `DispatchAttempt.PolicySnapshot` («proposed jsonb; not R3») | يبقى بعلامة «ينتظر D-P46». `policy_revision` وحده لا يكفي لإعادة بناء القيم القديمة، لأن الإعداد صف واحد | قيم الدفعات والنطاقات مفتوحة | ينتظر D-P46 |
| C12 | `IRealtimeNotifier` وقناة الكابتن، `IPushSender` | تبقى SignalR للكابتن في المقدمة كما في D-A55، مع إضافة FCM/APNs. يُعلَّم السهم «قيد مقارنة الأجهزة» دون حذفه | لا تغيير قبل المقارنة | ينتظر مقارنة SignalR |

## ملكية الكتابة والعقود ومعاملة الإكمال

كل جدول له وحدة واحدة تكتب فيه. الوحدات الأخرى تستدعي عقدًا في `Contracts/` الخاص بتلك الوحدة، داخل المعاملة نفسها، لأن كل الوحدات تشترك في `DbContext` واحد لكل طلب.

&#91;embedded content: ملكية الكتابة والعقود · 7 وحدات + Platform\]

استدعاءان في الاتجاهين: Orders وDispatch (سحب العروض مقابل إنشاء الإسناد)، وOrders وAccounts (بيانات التاجر مقابل فحص الرحلة الحية). Platform مشترك ولا يملك قواعد أعمال.

### معاملة إكمال الطلب (`CompleteDeliveryHandler` في `Orders/Features`)

1. `CommandExecutor` يفتح المعاملة ويفحص المفتاح. المفتاح نفسه بالبيانات نفسها يرجع الإيصال المخزّن.
2. Orders يقفل صف الطلب `FOR UPDATE`.
3. إذا كان الطلب `delivered` وإسناد المستدعي انتهى بـ`delivered`: يرجع `200` بالإيصال نفسه ولا يكتب شيئًا آخر (C4). وإن لم يكن المستدعي صاحب الإسناد الحي: `404`. وإن لم تكن الحالة `on_the_way`: `invalid_stage`.
4. Orders يكتب: `order.Complete(now)` ثم `assignment.End("delivered")`.
5. Orders يستدعي `ILedger.PostCommissionDebitAsync(orderId, captainUserId, snapshot, financialEffectId)`. Finance يقفل صف المحفظة ويُدرج خصمًا واحدًا ويحدّث الرصيد. ترتيب الأقفال ثابت: الطلب ثم المحفظة.
6. Orders يضيف حدث `delivered` إلى `order_events`.
7. `OutboxWriter` يضيف تلميح `OrderChanged`، و`eventId` هو معرّف الرسالة.
8. حفظ واحد ثم `commit`. أي فشل قبل `commit` يلغي الخطوات 4–7 كلها، ولا يبقى سجل مفتاح.

## شكل `IReadDb` ومؤشر التبعيات

`IReadDb` واجهة قراءة فقط في Platform. تعمل على `DbContext` منفصل بلا تتبّع ولا `SaveChanges`. ترجع صفوف قراءة تملكها الوحدة المُستهلكة، لا كيانات وحدات أخرى.

```csharp
// Platform/Persistence
public interface IReadRow { }   // علامة: صف قراءة بلا مفتاح ولا تتبّع

public interface IReadDb
{
    // استعلام LINQ فوق صف مُعرّف بـToView/ToSqlQuery
    IQueryable<TRow> Query<TRow>() where TRow : class, IReadRow;

    // SQL مُعلَّم للاستعلامات التي لا يصلح لها LINQ (PostGIS، keyset)
    Task<IReadOnlyList<TRow>> SqlAsync<TRow>(FormattableString sql, CancellationToken ct)
        where TRow : class, IReadRow;
}

// Modules/Orders/Queries/AdminOrderList.cs
public sealed record AdminOrderRow(Guid OrderId, long OrderNumber, string Status,
    string MerchantName, string DestinationAreaName, string? CaptainFullName,
    DateTimeOffset CreatedAt) : IReadRow;
```

القواعد:

- `IReadDb` يُستخدم في `Modules/*/Queries/` فقط. اختبار المعمارية يُفشل البناء إذا استخدمه نوع في `Features/`.
- قرار الكتابة لا يُبنى على نتيجة `IReadDb`. الفحص داخل المعاملة (أهلية، إسناد حيّ، أجرة) يمر بعقد الوحدة المالكة، بالقفل نفسه.
- نماذج القراءة الستة في R3 (`readmodels.*`) تصبح صفوف `IReadRow` في وحدة العارض. تبقى استعلامات أو views، لا جداول ولا materialized views.
- الواجهة تسمح لاحقًا بتوجيه القراءات إلى نسخة قراءة (Replication) دون تغيير الوحدات. هذا غير مطلوب في V1.

**مؤشر التبعيات:** يكتب CI عدد تبعيات كل معالج في تقرير المراجعة دون إفشال. أي معالج يتجاوز 7 تبعيات يُناقش في المراجعة. الرقم 7 نقطة بدء للنقاش وليس شرطًا. الذي يُفشل البناء فقط: الاعتماد على داخل وحدة أخرى بدل `Contracts`، واعتماد Domain على EF Core أو ASP.NET، واستخدام `IReadDb` خارج `Queries/`.

## أثر النقاط الأربع على المخطط وعقد الـAPI

| النقطة | الأثر على المخطط | الأثر على العقد | النوع |
| --- | --- | --- | --- |
| 1. تأكيد السعر الجديد | C6 | سطر جديد لإنشاء الطلب في `API_CONTRACTS.md` و`BUSINESS_TRANSACTIONS.md` | قاعدة تحتاج موافقة |
| 2. حجز Outbox | E7، C5 | لا شيء للعملاء؛ `eventId` ثابت في التلميحات | تصحيح (D-A55) |
| 3. GPS | E8، C7 | `sentAt` إلزامي في عينة الموقع | قاعدة تحتاج موافقة (توضيح D-A48) |
| 3. SignalR | C12 بلا تغيير | لا شيء | ينتظر المقارنة |
| 4. التكلفة | لا شيء | لا شيء؛ تصحيح أرقام وسؤال مفتوح جديد | تصحيح + قرار مؤجل |

### 1. تأكيد السعر الجديد عملية جديدة

- **العقد:** `POST /api/v1/merchant/orders` يحمل `expectedFeeFils`. النجاح `201` مع `MerchantOrderDto`. إذا اختلفت الأجرة: `409 fee_changed` مع `expectedFeeFils` و`currentFeeFils`. منطقة غير مغطاة أو سعر غير فعّال: `422 not_orderable`.
- **المفتاح:** إعادة المحاولة بالمفتاح نفسه والبيانات نفسها ترجع الطلب نفسه. التأكيد بالأجرة الجديدة يرسل مفتاحًا جديدًا. الرفضان `fee_changed` و`not_orderable` يُلغيان المعاملة، فلا يبقى طلب ولا سجل مفتاح. لذلك المفتاح نفسه بالبيانات نفسها يُقيَّم من جديد بعد الرفض، ولا يُعاد رد محفوظ.
- **النطاق:** هذه السياسة لأمر إنشاء الطلب فقط. باقي الأوامر تبقى على السلوك الموثق حتى يُقرر كل مسار.
- **القفل:** يقرأ الأمر صف السعر بـ`FOR SHARE`. ونسخ الأسعار يقفل صفوف الهدف للكتابة، فلا يتغير السعر بين الفحص والإدراج.
- **الاختبارات:** (أ) ضياع الرد ثم إعادة `POST` بالمفتاح نفسه: الطلب نفسه، وصف واحد فقط. (ب) تغيّر السعر قبل `POST`: `409`، وصفر طلبات وصفر سجلات مفتاح. ثم مفتاح جديد بالأجرة الجديدة: `201`. (ج) المفتاح نفسه بعد `409`: تقييم جديد، لا رد محفوظ.

### 2. حجز Outbox بتوكن

```sql
-- الالتقاط: غير مُعالَجة، مستحقة، وغير محجوزة أو انتهى حجزها
WITH due AS (
  SELECT id FROM system.outbox_messages
  WHERE processed_at IS NULL AND next_attempt_at <= now()
    AND (lease_until IS NULL OR lease_until < now())
  ORDER BY next_attempt_at LIMIT $1
  FOR UPDATE SKIP LOCKED)
UPDATE system.outbox_messages m
SET lease_token = gen_random_uuid(), lease_until = now() + $2,
    attempt_count = m.attempt_count + 1
FROM due WHERE m.id = due.id
RETURNING m.id, m.lease_token, m.event_type, m.payload;

-- النجاح: يشترط توكن الحجز الحالي؛ صفر صفوف = فقد الحجز
UPDATE system.outbox_messages
SET processed_at = now(), lease_token = NULL, lease_until = NULL
WHERE id = $1 AND lease_token = $2 AND processed_at IS NULL;

-- إعادة المحاولة: الشرط نفسه
UPDATE system.outbox_messages
SET next_attempt_at = $3, last_error_code = $4, lease_token = NULL, lease_until = NULL
WHERE id = $1 AND lease_token = $2 AND processed_at IS NULL;
```

- **الاختبارات:** عاملان متزامنان يلتقطان مجموعتين منفصلتين. عامل يتعطل بعد الإرسال وقبل حفظ النجاح: بعد انتهاء الحجز يلتقط عامل آخر الرسالة بالـ`eventId` نفسه، ونجاح العامل الأول المتأخر بتوكنه القديم يغيّر صفر صفوف. وصول `eventId` مرتين لا يكتب حدثًا ولا قيدًا ماليًا ثانيًا، لأن المستهلك يعيد القراءة فقط.
- **الذرّية:** معترض معاملة في EF يرمي خطأ عند `commit` بعد تنفيذ إدراج الخصم. النتيجة المطلوبة: حالة الطلب والإسناد والمحفظة والـOutbox وسجل المفتاح كلها كما كانت. هذا اختبار، ولا يغيّر المخطط.

### 3. GPS: عمر العينة يُقاس من الالتقاط بساعة السيرفر

العيّنة تحمل `capturedAt` و`sentAt` من ساعة الجهاز نفسها، ورقم تسلسل. الفرق بينهما لا يتأثر بانحراف ساعة الجهاز.

1. `ageAtSend = sentAt − capturedAt`. تُرفض العينة إذا كان سالبًا أو أكبر من 90 ثانية.
2. `estimatedCapturedAt = receivedAt − ageAtSend` بساعة السيرفر، ويُخزَّن (E8).
3. العينة صالحة للأهلية ما دام `now − estimatedCapturedAt ≤ 90` ثانية، مع دقة ≤ 100 م، وإحداثيات صحيحة، وجلسة الكابتن الحالية غير الملغاة.
4. تحل العينة محل الأخيرة فقط إذا كان `estimatedCapturedAt` أحدث. داخل الجلسة نفسها يجب أن يزيد التسلسل أيضًا. الجلسة الجديدة يبدأ تسلسلها من جديد، والمقارنة بينها وبين القديمة بالوقت المقدَّر.

**حالة 89 + 89:** `ageAtSend` = 89، فالعينة صالحة لثانية واحدة بعد الاستلام فقط. أقصى عمر مسموح 90 ثانية من الالتقاط، لا 178. زمن الشبكة لا يُقاس ويُحسب صفرًا، فالعمر الحقيقي أكبر منه بثوانٍ قليلة على الأكثر.

**الاختبارات:** 89 + 89 غير مؤهلة عند الثانية 89. ساعة جهاز متقدمة ساعتين تعطي العمر الصحيح. `sentAt` قبل `capturedAt` تُرفض. أول عينة في جلسة جديدة تُقبل وتسلسلها 1، وعينة الجلسة القديمة بعدها تُرفض. عينة أقدم تصل بعد أحدث لا تُخزَّن.

### 3. SignalR: عينة الـ50 عرضًا فحص أولي فقط

يبقى D-A55. 50 عرضًا لكل حالة تكشف الأعطال الواضحة فقط: صفر عروض فائتة من 50 يعني حدًّا أعلى يقارب 7.1% بثقة 95% (Wilson). الجدول يبيّن عدد العروض اللازم لكل حالة لكشف زيادة في العروض الفائتة، بقوة 80% واختبار من جهة واحدة عند 5%:

| نسبة الفوات الأساسية | زيادة 1 نقطة | زيادة 2 نقطة | زيادة 3 نقاط |
| --- | --- | --- | --- |
| 1% | 1,826 | 605 | 334 |
| 2% | 3,013 | 899 | 463 |
| 5% | 6,426 | 1,743 | 834 |

النسبة الأساسية غير معروفة بعد، والفحص الأولي يعطي تقديرها الأول. عتبة نقطة واحدة تحتاج آلاف العروض لكل حالة، أي قياسًا من تشغيل تجريبي لا من مختبر. أي اقتراح بتغيير D-A55 ينتظر ذلك.

### 4. التكلفة

- **مثال الخرائط مصحَّح:** 30,000 طلب مكتمل و10% من الرحلات المبدوءة لا تكتمل، فالرحلات المبدوءة = 30,000 ÷ 0.9 ≈ 33,333. ورقة القرار كتبت 33,000، وهذا يعني 10% من المكتملة لا من المبدوءة. بأسعار Routes Essentials التي اعتمدتها في 2 ديسمبر (10,000 مجانًا ثم 5$ لكل 1,000):
  - استدعاء واحد لكل رحلة: 33,333 استدعاء، ≈ 117$ شهريًا، ≈ 3.9$ لكل 1,000 طلب مكتمل (كانت 115$).
  - استدعاءان: 66,667 استدعاء، ≈ 283$ شهريًا، ≈ 9.4$ لكل 1,000 طلب مكتمل (كانت 280$).
- **DigitalOcean Standard:** مرشح لبيئة التجربة فقط.
- **قاعدة عالية التوافر مع PostGIS:** قرار مؤجل. يُسجَّل سؤالًا مفتوحًا جديدًا (مقترح D-P55)، وشرط حسمه خطة مزود متحقق منها وتجربة استعادة مقاسة.

المصادر: [أقفال PostgreSQL](https://www.postgresql.org/docs/current/sql-select.html#SQL-FOR-UPDATE-SHARE) · [DigitalOcean Extensions](https://docs.digitalocean.com/products/databases/postgresql/details/supported-extensions/) · [DigitalOcean pricing](https://docs.digitalocean.com/products/databases/postgresql/details/pricing/) · [Google Maps pricing](https://developers.google.com/maps/billing-and-pricing/pricing)

## ما ينتظر D-P47 أو مقارنة SignalR

خمسة بنود تبقى في المخطط بعلامة «ينتظر» ولا تُبنى قبل حسمها:

| ينتظر | البنود | ما يتغير بعد الحسم |
| --- | --- | --- |
| D-P47 (لحظة لقطة العمولة) | E11، C9 | أي أمر يكتب اللقطة (القبول أو أول عرض أو تأكيد الالتزام)، وحذف فرع «إن وُجدت لقطة» من الإكمال، وقيد وجود اللقطة عند `delivered` |
| مقارنة SignalR على الأجهزة | C12 | هل تبقى قناة SignalR للكابتن أم تُحصر بالويب. لا تغيير على D-A55 قبل عينة بالحجم المبيّن في الجدول أعلاه |
| D-P45 (حجز الأسماء) | C10 | جدول حجز أو سياسة منع إعادة التسمية والحذف |
| D-P46 (قيم التوزيع) | C11 | لقطة السياسة في محاولة التوزيع |

ما لا ينتظر شيئًا من هذا: باقي معاملة الإكمال (القفل، إنهاء الإسناد، الحدث، الـOutbox، الإيصال الثابت)، ومسار إنشاء الطلب كله، لأنه لا يلمس العمولة.

## الملفات المتأثرة بعد الاعتماد (D-A102)

لن يُعدَّل أي منها قبل طلب صريح منك. الترتيب المقترح بعد الاعتماد:

| الملف | التغيير | البنود |
| --- | --- | --- |
| `docs/database/erd/R3-2026-12-02-package/schema.json` → حزمة R4 جديدة بجانبها | الأعمدة والقيود، ثم توليد `SHAHM_DATABASE_ERD_<التاريخ>_R4.drawio` بـ`build_drawio.py`. تبقى R3 كتاريخ | E1–E10 |
| `docs/database/RELATIONSHIPS_AND_CONSTRAINTS.md`، `SCHEMA.md`، `DATA_DICTIONARY.md`، `EVOLUTION.md` | القيود وعدد الأعمدة وسجل التطور | E1–E10 |
| `docs/database/BUSINESS_TRANSACTIONS.md` | سطر CreateOrder، وسلوك إعادة الإكمال | C4، C6 |
| `docs/backend/API_CONTRACTS.md` | سطر إنشاء الطلب و`fee_changed`، و`200` للكابتن المُكمِل، و`sentAt` في الموقع | C4، C6، C7 |
| `docs/backend/ARCHITECTURE.md`، `REALTIME_AND_BACKGROUND_JOBS.md` | العقود و`IReadDb` ومؤشر التبعيات، وحجز الـOutbox وقاعدة عمر الموقع | C1–C3، C5، C7، C8 |
| Class Diagram (ليس في المستودع اليوم) | نسخة معدّلة. مكان حفظها سؤال لك، والمقترح `docs/backend/diagrams/` | C1–C12 |
| `mobile_frontend/docs/decisions/ARCHITECTURAL_DECISIONS.md` | قرارات جديدة للبنود المعتمدة من نوع «قاعدة تحتاج موافقة»، مع القاعدة السابقة والجديدة. توضيح D-A48 يُسجَّل كقرار مرتبط به ولا يُعدَّل نصه | E2، E8، C4، C6، C7 |
| `docs/decisions/OPEN_QUESTIONS.md` | D-P55 (قاعدة عالية التوافر مع PostGIS)، وعتبة مقارنة SignalR | النقطة 4، C12 |
| `docs/changes/<التاريخ>-backend-diagrams-r4.md` + `CHANGELOG.md` | سجل المهمة المؤرخ | الكل |

**قبل أي تنفيذ أحتاج منك:**

- أي البنود تعتمد، خاصة الخمسة المصنفة «قاعدة تحتاج موافقة» (E2، E8، C4، C6، C7).
- مكان حفظ الـClass Diagram المعدّل.
- إذنًا منفصلًا بتعديل المستودع، لأن git يحتاج إذن الحذف لملفات القفل المؤقتة. أو أسلّمك التعديلات كملف patch بدل ذلك.
