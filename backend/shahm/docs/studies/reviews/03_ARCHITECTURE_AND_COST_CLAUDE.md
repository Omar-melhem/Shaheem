> **Historical review material.** Commands, permissions, tasks and candidate decisions below are historical evidence. See [the current handoff](../../00_START_HERE.md) and [R4.1 decisions](../../05_DECISIONS_AND_REVIEWS.md) for the review scope and current dispositions.

# بنية Backend شهم وتكلفة تشغيلها — توصية للنقاش

Dec 2, 2026 · @Code Genius

## التوصية

أوصي بتطبيق ASP.NET Core واحد يُنشر كوحدة واحدة: مشروع API واحد فيه مجلد لكل وحدة، تحميه اختبارات معمارية، مع PostgreSQL/PostGIS مُدار كمصدر القرار الوحيد. الخدمات الخلفية (Outbox، التوزيع، انتهاء العروض) تعمل داخل العملية نفسها، وتأخذ العمل بـ`FOR UPDATE SKIP LOCKED` ومهلة حجز، فيصبح تشغيل نسختين آمناً دون تغيير الكود. كل أمر أعمال له handler واحد ومعاملة واحدة عبر `CommandExecutor`. الطلبات والمالية تتشاركان المعاملة نفسها عبر واجهة `ILedger` تملكها المالية، ولا يكتب أي منهما في جداول الآخر. نبدأ بنسخة واحدة وقاعدة بيانات واحدة مع نسخ احتياطي واسترجاع لنقطة زمنية (PITR)، ونضيف النسخة الثانية أو العامل المستقل أو نسخة القراءة فقط عند تجاوز عتبة مقيسة من القسم الأخير. لا Redis ولا sharding ولا Serverless في V1.

**نقطتا الخلاف مع Codex**

أتفق مع مذكرة Codex في معظمها: Modular Monolith، وترتيب التنفيذ، ومواقفها من التقنيات التسع، وأن فصل الـWorker له مؤشر مستقل عن إضافة نسخة API. أختلف معها في نقطتين:

1. **تقسيم المشاريع بالطبقات.** المذكرة تقترح `Shahm.Core` لمجلدات الوحدات و`Shahm.Infrastructure` فيه `Persistence/` و`Messaging/` و`Maps/` لكل الوحدات. بهذا الشكل ميزة واحدة مثل `CompleteDelivery` تُكتب في مشروعين، ومجلدات `Maps` و`Messaging` تصبح بيتاً مشتركاً لقواعد لا مالك لها (متى يُرسل الإشعار ولمن). أقترح مشروعاً واحداً تملك فيه كل وحدة تخزينها وadapters الخاصة بها (Google Routes داخل التتبع)، واختباراً معمارياً يمنع Domain من الإشارة إلى EF Core. الدليل: طلبكم «قرّب الكود الذي يتغير معاً»، ومخطط الكلاسات الذي يضع `GoogleRoutesClient` ضمن Tracking. الفارق قابل للعكس: لو احتجنا عزلاً أقوى، المشاريع تُقسّم حسب الوحدة لا حسب الطبقة.
2. **SignalR لتطبيق الكابتن.** المذكرة تفترض transports لعملاء الويب وFlutter معاً. أقترح في V1 أن يعتمد تطبيق الكابتن على FCM/APNs ثم إعادة القراءة من REST، وأن يبقى SignalR للواجهات الويب فقط. الكباتن أكبر مجموعة اتصالات (حتى 2,000 في السيناريو)، والنظام يغلق WebSocket في الخلفية أصلاً، ومكتبة SignalR لـFlutter ما زالت قراراً مفتوحاً في صفحة المكتبات بمخطط الكلاسات. النتيجة: اتصالات SignalR تنخفض إلى مئات، ونسخة واحدة تتحملها بسهولة. قد يمس هذا نطاق D-A55، فهو سؤال للمالك في آخر المستند.

## المكونات وشجرة الملفات وقواعد الاعتماد

أختار **مشروع API واحد بمجلدات وحدات محمية باختبار معماري** للبدء. المقارنة:

| الشكل | ما تكسبه | التكلفة على فريق صغير | متى يناسب |
| --- | --- | --- | --- |
| مشروع واحد + مجلدات + اختبار معماري (توصيتي) | بناء وتشغيل وتنقّل أبسط، نقل كود بين وحدتين سهل ما دام الحدود تتغير | الحدود تحميها الاختبارات لا المترجم، فاختبار مفقود = حد مفقود | الآن، الفريق صغير والحدود ما زالت تتغير |
| مشروع C# لكل وحدة داخل تطبيق واحد | المترجم يمنع الاعتماد الممنوع، و`internal` حقيقي | 8–16 مشروعاً، ومشاريع Contracts، ومراجع دائرية تظهر مبكراً، وبناء أبطأ | عندما تثبت الحدود ويعمل أكثر من فريق. الانتقال إليه من المجلدات آلي تقريباً |
| API وWorker منفصلان بالنشر | عزل الموارد ودورة نشر مستقلة | نسختان للمراقبة والنشر، وتنسيق migrations بينهما | عند مؤشر مقيس (القسم 4). نفس الكود، مع متغير `SHAHM_ROLE=api\|worker` |

&#91;embedded content: مكونات Backend شهم · 7 وحدات في تطبيق واحد\]

السهم بين التوزيع والطلبات وبين الطلبات والمالية هو الاعتماد الوحيد الذي يكتب بيانات عبر حدود الوحدات، وكلاهما عبر Contracts داخل المعاملة نفسها.

**شجرة الملفات**

```text
backend/
  Shahm.sln
  src/Shahm.Api/
    Program.cs
    Host/            Composition, Auth, RateLimiting, Cors, Health, ProblemDetails, Telemetry
    Platform/
      Persistence/   ShahmDbContext.cs, Migrations/
      Commands/      CommandExecutor.cs, IdempotencyStore.cs
      Outbox/        OutboxWriter.cs, OutboxWorker.cs, PushSender (FCM)
      Audit/         AuditWriter.cs
      Realtime/      ShahmHub.cs, HintPublisher.cs
    Modules/
      Identity/      Features/Login, Refresh, Logout · Domain/ · Persistence/
      Accounts/      Features/CreateMerchant, CreateCaptain, RateCaptain …
      Catalogue/     Features/CreateAreaBundle, SetPrice, CopyPricing … · Contracts/IPriceReader.cs
      Orders/
        Contracts/   IOrderAssignmentWriter.cs, IOrderReader.cs
        Domain/      Order.cs, OrderTransitions.cs, OrderStatus.cs
        Features/
          CreateOrder/       CreateOrderController.cs, CreateOrderHandler.cs, CreateOrderRequest.cs
          TripStages/        Arrive, ConfirmPickup, StartDelivery
          CompleteDelivery/  CompleteDeliveryHandler.cs …
          Cancel/
        Persistence/  OrderConfiguration.cs, OrderStore.cs
        Queries/      MerchantOrderHistoryQuery.cs, AdminOrdersQuery.cs
      Dispatch/      Features/AcceptOffer, PrivateOffer · Engine/DispatchWorker.cs, OfferExpiryWorker.cs
      Tracking/      Features/ReportLocation, MerchantTracking · Integrations/GoogleRoutesClient.cs
      Finance/       Contracts/ILedger.cs, ICommissionPolicy.cs · Features/RechargeWallet …
  tests/
    Shahm.UnitTests/           قواعد الانتقال والعمولة والتطبيع
    Shahm.IntegrationTests/    Testcontainers + PostGIS: القيود والسباقات والـAPI
    Shahm.ArchitectureTests/   قواعد الاعتماد وعدد التبعيات
```

كل ميزة في مجلد يحمل الـcontroller والـhandler والطلب والتحقق معاً، فما يتغير معاً يبقى معاً.

**ملكية الجداول والكتابة فيها**

| المخطط | يكتب فيه | يقرأ منه من خارج الوحدة |
| --- | --- | --- |
| `auth.*`، `accounts.user_profiles` | الهوية | الجميع عبر `OperationContext` فقط |
| `accounts.merchants`، `pickup_locations`، `captains` | الحسابات | الطلبات، التوزيع عبر Contracts |
| `reference.*`، `pricing.*` | المناطق والتسعير | الطلبات عبر `IPriceReader` |
| `orders.*` | الطلبات فقط؛ التوزيع ينشئ الإسناد عبر `IOrderAssignmentWriter` | التتبع عبر `IOrderReader` |
| `dispatch.*` | التوزيع | الأدمن عبر Queries |
| `tracking.*` | التتبع | التوزيع (أقرب كابتن) عبر Contracts |
| `finance.*` | المالية؛ الطلبات تسجّل الخصم عبر `ILedger` | الأدمن، الكابتن |
| `system.*` | Platform فقط (`CommandExecutor`، `OutboxWriter`، `AuditWriter`) | — |

**المعاملة الواحدة بين الطلبات والمالية:** `DbContext` واحد واتصال واحد لكل طلب HTTP. `CommandExecutor` يفتح المعاملة، و`CompleteDeliveryHandler` يستدعي `ILedger.PostCommissionDebit(…)`، فيكتب كود المالية في المعاملة نفسها. لا معاملات موزّعة، ولا رسائل بين الوحدات لأمر يجب أن ينجح أو يفشل كله.

**قواعد يفرضها `Shahm.ArchitectureTests`**

1. وحدة لا تشير إلى وحدة أخرى إلا عبر `Modules.X.Contracts`.
2. لا يستعمل `DbSet` لجدول إلا الوحدة المالكة له، باستثناء مجلدات `Queries` للقراءة فقط (`AsNoTracking`).
3. أي كلاس بأكثر من 6 تبعيات في الـconstructor يُفشل البناء. هذا ما يمنع عودة خدمة بـ 16 تبعية.
4. Domain لا يشير إلى EF Core أو ASP.NET.

**دالة أعمال مقابل Serverless Function:** دالة الأعمال هنا هي `CreateOrderHandler.Handle`: كود داخل التطبيق يعمل في معاملة مع أقفال. Serverless (Azure Functions أو Lambda) طريقة استضافة. لا أنصح بها لأوامر شهم لأنها تفتح اتصالات PostgreSQL بكثرة تحت الضغط، ولا تستضيف SignalR، وفيها بدء بارد. قد تناسب لاحقاً مهمة معزولة لا تلمس المعاملات، مثل تقرير ليلي.

## ثلاثة أوامر: CreateOrder وAcceptOffer وCompleteDelivery

الأوامر الثلاثة تمر بالمسار نفسه: الـcontroller يبني `OperationContext` من الجلسة، ثم `CommandExecutor` يفتح المعاملة ويسجّل مفتاح التكرار، ثم الـhandler يقفل ويتحقق ويكتب، وأخيراً commit. الإشعارات كلها بعد الحفظ من `OutboxWorker`.

|  | CreateOrder (تاجر) | AcceptOffer (كابتن) | CompleteDelivery (كابتن) |
| --- | --- | --- | --- |
| الصلاحية | دور Merchant، والتاجر = `merchants` حيث `user_id` = مستخدم الجلسة، والتاجر وحسابه نشطان | دور Captain، والعرض موجّه لمستخدم الجلسة، والجلسة هي جلسة الجهاز الفعّالة (D-A97) | دور Captain، والمتصل صاحب الإسناد الحي |
| الحالة والقواعد | المنطقة وأصلها مفعّلان، تغطية موجودة، سعر نشط موجب، نقطة استلام تخص التاجر (D-A95). `expectedFeeFils` من العميل يساوي السعر الحالي، وإلا `409 fee_changed` | العرض `open` وغير منتهٍ بساعة السيرفر، الطلب في `awaiting_captain` أو `offered_privately`، الكابتن متاح بموقع عمره 90 ثانية أو أقل ولا إسناد حي له | `order.Complete()` يرفض أي حالة غير `on_the_way`، ويرفض غياب لقطة العمولة بعد حسم D-P47 |
| القفل | لا قفل. الأجرة تُقرأ داخل المعاملة وتُثبّت، وتغيير السعر بعدها لا يمسها | الطلب `FOR UPDATE` ثم صف الكابتن | الطلب `FOR UPDATE` ثم المحفظة `FOR UPDATE` |
| الاستعلامات | التاجر ونقطة الاستلام، ثم `IPriceReader.GetOrderableFee(merchant, area)` في استعلام واحد يجمع المنطقة والتغطية والسعر | العرض، الإتاحة، آخر موقع، وجود إسناد حي | الإسناد الحي، المحفظة |
| داخل المعاملة | الطلب (بلقطات الأجرة والأسماء و`order_number`)، حدث `created` | العرض `accepted`، العروض المنافسة `withdrawn`، الإسناد عبر `IOrderAssignmentWriter`، الطلب `accepted`، لقطة العمولة إذا كانت لحظتها القبول (D-P47)، حدث | الطلب `delivered`، إنهاء الإسناد، `ILedger.PostCommissionDebit`، الرصيد، حدث |
| Idempotency | المفتاح نفسه = الطلب نفسه، وبحمولة مختلفة = `409` | المفتاح نفسه = الطلب النشط نفسه | المفتاح نفسه = الإيصال نفسه، ومفتاح مختلف يصطدم بفهرس الخصم الفريد |
| Outbox (بعد الحفظ) | تلميح للأدمن، والعامل يلتقط الطلب للتوزيع | تلميح للتاجر والأدمن، وPush للكباتن الذين سُحبت عروضهم | تلميح للتاجر والأدمن، بلا أي بيان مالي |
| اختبارات القبول | تاجر آخر يحصل على 404، المفتاح نفسه يعيد النتيجة، تغيير السعر لاحقاً لا يمس الطلب، منطقة غير مغطاة = `422 not_covered` | قبولان متزامنان على نسختي API = إسناد حي واحد، عرض منتهٍ = `409`، جلسة ملغاة = `401`، إيقاف البث يسحب العرض | الاختبارات الخمسة في ردي السابق، ومعها فشل قاعدة البيانات وسط المعاملة = لا شيء مكتوب |

**شكل الكود (مختصر)**

```csharp
// Platform/Commands/CommandExecutor.cs
public async Task<T> ExecuteAsync<T>(OperationContext ctx, string command,
    Func<CancellationToken, Task<T>> action, CancellationToken ct)
{
    await using var tx = await _db.Database.BeginTransactionAsync(ct);
    // INSERT بمفتاح فريد: طلب متزامن بالمفتاح نفسه ينتظر هنا حتى ينتهي الأول
    var existing = await _keys.TryBeginAsync(ctx, command, ct);
    if (existing is { Completed: true }) return existing.Replay<T>(ctx.RequestFingerprint);
    var result = await action(ct);
    await _keys.CompleteAsync(ctx, result, ct);
    await _db.SaveChangesAsync(ct);
    await tx.CommitAsync(ct);
    return result;
}

// Modules/Orders/Features/CompleteDelivery/CompleteDeliveryHandler.cs
public sealed class CompleteDeliveryHandler(
    IOrderStore orders, ILedger ledger, OutboxWriter outbox,
    CommandExecutor executor, TimeProvider clock)
{
    public Task<DeliveryReceipt> Handle(OperationContext ctx, Guid orderId, CancellationToken ct) =>
        executor.ExecuteAsync(ctx, "complete_delivery", async ct =>
        {
            var order = await orders.LockAsync(orderId, ct);                 // FOR UPDATE
            var assignment = await orders.GetLiveAssignmentAsync(orderId, ct)
                ?? throw NotFound.Order();
            if (assignment.CaptainUserId != ctx.ActorUserId) throw NotFound.Order();
            var now = clock.GetUtcNow();
            order.Complete(now);                                              // OrderTransitions
            assignment.End("delivered", now);
            await ledger.PostCommissionDebit(order.Id, assignment.CaptainUserId,
                order.CommissionAmountFilsSnapshot!.Value, ctx.OperationId, ct); // فهرس فريد
            orders.AddEvent(OrderEvent.Delivered(order, assignment, ctx));
            outbox.Enqueue(Hint.OrderChanged(order.Id), now);
            return new DeliveryReceipt(order.Id, now);
        }, ct);
}
```

الـhandler هنا بخمس تبعيات، والاختبار المعماري يرفض أي كلاس يتجاوز ستاً. فشل إرسال التلميح لاحقاً لا يلمس المعاملة، فلا يتكرر الخصم.

## التقنيات التسع وما يلزم معها

ثلاث تقنيات من التسع تدخل أول تجربة (CDN للويب، Rate Limiting، Indexing)، واثنتان بمؤشر واضح (Load Balancing وHorizontal Scaling معاً)، واثنتان مؤجلتان بشرط (Caching المشترك، Replication)، واثنتان خارج المدى المنظور (Sharding، Consistent Hashing). أتفق مع جدول Codex في كلها.

| التقنية | أين في شهم وما المشكلة | المرحلة | مؤشر الإضافة | التكلفة وما يضيفه من فشل |
| --- | --- | --- | --- | --- |
| Load Balancing | أمام نسخ API. يوزّع الطلبات ويسحب النسخة المريضة | مع النسخة الثانية فقط. قبلها proxy المنصة للـTLS | نشر بلا توقف، أو الـAPI عنق الزجاجة في اختبار الحمل | رسم شهري، وإعداد affinity لـSignalR ومهلة خمول WebSocket، وفحص health خاطئ يسحب كل النسخ |
| CDN | ملفات الويب المبنية بـVite (JS/CSS ببصمة، صور، خطوط). يخفف زمن التحميل عن الأصل | أول تجربة، لأنه يأتي مع استضافة الويب. الـAPI لا يمر به أبداً | — | `index.html` بـ`no-cache` والملفات ذات البصمة `immutable`. الخطر: كاش لرد خاص لو مرّ الـAPI بالخطأ |
| Caching | قائمة المحافظات والمناطق فقط، في ذاكرة النسخة. يخفف قراءات متكررة قليلة التغيّر | أول تجربة محلياً إن احتجناه، Redis لاحقاً | Redis فقط إذا ثبت أن قراءات قابلة للتقادم تضغط PostgreSQL، أو احتجنا إبطالاً مشتركاً بين نسخ | بيانات قديمة تُعرض. القرارات الحساسة لا تقرأ من الكاش أبداً (القسم 6) |
| Rate Limiting | الدخول، GPS، الأوامر، واستدعاءات Google Routes. يمنع التخمين والفيضان بعد عودة الشبكة والفاتورة المفاجئة | أول تجربة، بـRateLimiter المضمّن في ASP.NET Core | محدد مركزي فقط إذا لزمت ميزانية عالمية مع عدة نسخ | حد ضيق يرفض كابتناً شرعياً بعد انقطاع، لذلك بهامش دفعة و`429` مع `Retry-After` |
| Horizontal Scaling | نسختا API من الصورة نفسها. توافر أعلى وسعة CPU | بمؤشر | شرط توافر من المالك، أو CPU الـAPI فوق 70% مع p95 متصاعد وقاعدة البيانات سليمة | SignalR scale-out وaffinity، ومفاتيح Data Protection مشتركة، ومجموع pools الاتصالات يتضاعف (القسم 5) |
| Indexing | قيود التفرّد التي تحمي الإسناد والخصم، وفهارس القراءة | أول migration | فهرس قراءة جديد فقط بعد `EXPLAIN (ANALYZE, BUFFERS)` و`pg_stat_statements` | كل فهرس يبطّئ الكتابة، خصوصاً GiST على موقع يتغير 66.7 مرة بالثانية |
| Replication | نسخة standby للتعافي، ونسخة قراءة للتقارير | أول تجربة: PITR فقط. standby قبل الإطلاق التجاري إن طلبه RTO | standby: RTO المطلوب أقل مما تحققه الاستعادة. قراءة: تقارير ترفع p95 الأوامر | تضاعف تكلفة القاعدة. نسخة القراءة متأخرة، فلا تُقرأ منها المحفظة أو الأهلية أبداً |
| Sharding | لا مكان له في V1. البديل الأبسط: partitioning زمني لـ`order_events` و`audit_events` و`wallet_entries` داخل القاعدة نفسها | خارج المدى | partitioning عند عشرات الملايين من الصفوف أو عند حسم D-P50. Sharding فقط إذا عجز أكبر خادم عن الكتابة | الاسم عالمي، والكابتن والمحفظة يعبران المدن، فأي تقسيم يكسر معاملة الإكمال الواحدة |
| Consistent Hashing | لا مكان له. يظهر فقط داخل منتج نشتريه (Redis Cluster يستعمل hash slots) | خارج المدى | — | — |

**ما يفيدنا أكثر من نصف القائمة أعلاه**

| البند | المقترح | المرحلة |
| --- | --- | --- |
| CI | GitHub Actions: build، اختبارات الوحدات، المعمارية، Testcontainers + PostGIS، والويب وFlutter | الآن |
| نشر migrations | EF migration bundle يُشغّل كخطوة مستقلة قبل تشغيل النسخة، لا `Migrate()` عند بدء التطبيق. SQL مراجَع في الـPR، وتغييرات «توسيع ثم تضييق» حتى تعمل النسخة القديمة مع المخطط الجديد | مع أول نشر |
| تجربة الاستعادة | شهرياً: استعادة لنقطة زمنية إلى قاعدة مؤقتة، تشغيل استعلامات فحص (مجموع الدفتر = الأرصدة)، تسجيل RTO الفعلي | قبل أول مستخدم حقيقي |
| المراقبة | OpenTelemetry للتتبع والمقاييس وlogs منظمة بـcorrelation ID. المقاييس: p95 لكل endpoint، الأخطاء، انتظار pool، عمر أقدم رسالة Outbox، تأخر الدفعات، اتصالات SignalR، استدعاءات Routes. لا توكنات ولا هواتف ولا إحداثيات GPS خام في الـlogs | مع الهيكل العامل |
| فشل طرف خارجي | Google Routes: مهلة قصيرة وقاطع دائرة ومحاولة واحدة، والنتيجة «المسار غير متاح» مع بقاء الطلب. FCM: إعادة محاولة من Outbox بتدرّج وحد، ثم وسم «ميتة» مع تنبيه. لا أمر أعمال ينتظر طرفاً خارجياً داخل معاملته | مع كل تكامل |
| الأسرار | مفاتيح JWT وبيانات Firebase وGoogle من مخزن أسرار المنصة، مع تدوير موثّق | مع أول نشر |

## ماذا يحدث عند تشغيل نسختين من الـAPI

معظم النظام يعمل كما هو لأن الحالة كلها في PostgreSQL. ثلاثة أشياء تحتاج عملاً: SignalR، ومفاتيح الحماية، وميزانية الاتصالات.

| الجانب | ما يحدث | ما نفعله |
| --- | --- | --- |
| REST وJWT | كل نسخة تتحقق من التوكن بمفتاح التوقيع نفسه | المفتاح من مخزن الأسرار، لا من ملف محلي |
| إلغاء الجلسة | `ActiveSessionMiddleware` يقرأ حالة الجلسة من PostgreSQL مع كل طلب، فالإلغاء يسري على كل النسخ فوراً (D-A97) | بلا كاش. استعلام مفتاح أساسي واحد لكل طلب، ونقيسه في اختبار الحمل |
| SignalR: الاتصال | اتصال WebSocket مربوط بنسخة واحدة. توثيق Microsoft يشترط sticky sessions في أي تشغيل بأكثر من خادم، إلا مع Azure SignalR Service | affinity في الموزّع (cookie)، أو الخدمة المُدارة |
| SignalR: الرسائل | تلميح يُرسل من النسخة A لا يصل لعميل متصل بالنسخة B | Redis backplane، أو Azure SignalR Service. Redis لا يخزّن الرسائل إذا سقط، لذلك العميل يعيد القراءة من REST عند إعادة الاتصال (وهذا التصميم المعتمد أصلاً) |
| خصوصية الموقع (D-A96) | عضوية المجموعة ليست صلاحية | قبل إرسال أي موقع للتاجر يُفحص أن الطلب ما زال في مرحلة الاستلام مع الإسناد نفسه. الفحص عند الإرسال، فلا يعتمد على إخراج العميل من المجموعة في كل نسخة |
| Data Protection | Identity يستعمله لبعض التوكنات، وantiforgery إن استُعمل. كل نسخة تولّد مفاتيحها افتراضياً | `PersistKeysToDbContext` في PostgreSQL مع اسم تطبيق ثابت. جدول تقني صغير يُذكر في R4 عند النسخة الثانية |
| اتصالات PostgreSQL | كل نسخة لها pool خاص، فالمجموع يتضاعف | `Maximum Pool Size` لكل نسخة × عدد النسخ + العمال أقل من حد القاعدة بهامش، أو PgBouncer أمام القاعدة |
| Rate limiting | المحدد المضمّن يعدّ لكل نسخة على حدة | مقبول مع نسختين (الحد الفعلي يصبح ضعفاً كحد أقصى). للدخول الحماية الأساسية lockout في Identity، وهو في PostgreSQL أصلاً |

**العمال الخلفيون على أكثر من نسخة**

- كل نسخة تشغّل العمال نفسهم. كل عامل يأخذ دفعة بـ`SELECT … FOR UPDATE SKIP LOCKED LIMIT n`، ويضع `lease_until` في المعاملة نفسها، ثم يعمل خارجها.
- عند تحديث الحالة يشترط العامل أن الحجز ما زال له (`WHERE lease_until = :mine`)، فلا يكتب عاملان نتيجة الرسالة نفسها.
- إذا مات العامل أثناء العمل ينتهي الحجز ويأخذها عامل آخر. النتيجة الممكنة: تلميح يصل مرتين، وهذا مقبول لأن التلميح يعني «أعد القراءة» فقط (D-A55).
- التوزيع: الدفعات ومواعيدها (`window_ends_at`) في PostgreSQL. بعد إعادة التشغيل يبحث العامل عن الدفعات المستحقة ويكملها.
- انتهاء العروض: تأخر العامل لا يسمح بقبول متأخر، لأن `AcceptOffer` يقارن `expires_at` بساعة السيرفر بنفسه. العامل ينظّف الحالة ويرسل التلميحات فقط.
- اختبار القبول: عاملان على 200 رسالة معاً، فتُعالج كل رسالة مرة واحدة في القاعدة. وقتل عامل أثناء العمل فتُستكمل رسائله بعد انتهاء الحجز.

## الكاش وحدود الطلبات والفهارس

القاعدة: ما يُعرض فقط قد يُخزّن مؤقتاً، وما يُبنى عليه قرار يُقرأ من PostgreSQL داخل الأمر.

**سياسة الكاش**

| البيان | أين يُخزّن | المدة والإبطال | المصدر عند القرار |
| --- | --- | --- | --- |
| ملفات الويب الثابتة | CDN والمتصفح | ذات البصمة: سنة `immutable`. `index.html`: `no-cache` | — |
| قائمة المحافظات والمناطق | ذاكرة النسخة + ETag للعميل | 60 ثانية، ومسح فوري بعد أي تعديل أدمن في النسخة نفسها | `CreateOrder` يتحقق من القاعدة |
| السعر والتغطية | لا كاش في السيرفر. قائمة وجهات التاجر بـETag | — | القاعدة + `expectedFeeFils` |
| المحفظة | لا كاش | `Cache-Control: no-store` | القاعدة |
| الجلسة | لا كاش | — | القاعدة مع كل طلب (D-A97) |
| أهلية الكابتن | لا كاش | — | تُحسب عند العرض وتُعاد تحت القفل عند القبول |
| GPS | صف آخر موقع هو نفسه الـ«كاش»، بلا Redis | `no-store`. للتاجر يتوقف عند `picked_up` (D-A96)، ولا يُعاد إرسال قراءة قديمة بعد إعادة الاتصال | القاعدة مع حالة الطلب |
| مخرجات Google Routes | لا تخزين في السيرفر | سياسة Routes API تقيّد تخزين معظم المحتوى وتسمح بـplace ID. المسار يُطلب عند الحاجة ويُعرض فقط | — |

**حدود الطلبات (قيم بداية تُضبط بالقياس)**

| المسار | المفتاح | الحد المقترح | السبب |
| --- | --- | --- | --- |
| الدخول | اسم المستخدم + IP | 5 محاولات/دقيقة للاسم، 30/دقيقة للـIP، وlockout في Identity | 30 للـIP لأن كباتن كثيرون قد يخرجون من IP شبكة الهاتف نفسه |
| GPS | الجلسة | token bucket: عينة كل 10 ثوانٍ بمتوسط، ودفعة حتى 6 | الهدف 30 ثانية، والهامش للعودة بعد انقطاع. العينة الأقدم من `sequence_number` الحالي تُهمل بلا خطأ |
| أوامر الأعمال | المستخدم | 30/دقيقة، و`AcceptOffer` 10/دقيقة | إعادة المحاولة بالمفتاح نفسه لا تضر، لكن الحلقات المكسورة تضر |
| Google Routes | الكابتن + الطلب | استدعاء واحد/دقيقة، وسقف تزامن عام، وquota يومية وتنبيه ميزانية في Google Cloud | الكلفة بالاستدعاء، لا بمعدل GPS |
| تقارير الأدمن | النسخة | سقف تزامن 2 | تمنع تقريراً ثقيلاً من رفع p95 الأوامر |

**الفهارس التي تفرض قاعدة عمل** (من `RELATIONSHIPS_AND_CONSTRAINTS.md` وردي السابق)

- `order_assignments`: `UNIQUE (order_id) WHERE ended_at IS NULL` و`UNIQUE (captain_user_id) WHERE ended_at IS NULL`.
- `wallet_entries`: `UNIQUE (order_id) WHERE entry_type = 'commission_debit'`، `UNIQUE (financial_effect_id)`، `UNIQUE (recharge_id) WHERE entry_type = 'recharge_credit'`.
- `idempotency_records`: `UNIQUE (actor_user_id, command_type, operation_key)`.
- `areas`: `UNIQUE NULLS NOT DISTINCT (governorate_id, parent_area_id, normalized_name)`.
- `scheduled_commitments`: الفهارس الجزئية للالتزام الساري والتفعيل مرة واحدة.

**فهارس القراءة من استعلامات حقيقية**

| الاستعلام | الفهرس |
| --- | --- |
| سجل طلبات التاجر (keyset) | `orders (merchant_id, created_at DESC, id DESC)` |
| طابور الأدمن | `orders (created_at) WHERE status IN ('pending_dispatch','dispatch_expired')` |
| رسائل Outbox المستحقة | `outbox_messages (next_attempt_at) WHERE processed_at IS NULL` |
| عروض الكابتن المفتوحة | `order_offers (captain_user_id, expires_at) WHERE status = 'open'` |
| أقرب كابتن | GiST على `captain_latest_locations (position)`، مع `ST_DWithin(position, :pickup, 3000) AND captured_at > now() - interval '90 seconds' ORDER BY position <-> :pickup LIMIT :batch` |
| خصومات آخر 7 أيام | `wallet_entries (wallet_id, created_at DESC)` |
| إحصاءات التسليم | `orders (delivered_at) WHERE status = 'delivered'` |

ملاحظة عن جدول المواقع: عمود `position` مفهرس، فكل تحديث يكتب مدخلاً جديداً في GiST (لا HOT update). عند 2,000 كابتن هذا مقبول، لكن الجدول يحتاج autovacuum أنشط من الافتراضي. ومع 2,000 صف فقط قد يكون المسح الكامل أسرع من الفهرس، فالقرار يُحسم بـ`EXPLAIN` في اختبار الحمل.

**متى نحتاج أكثر من قاعدة واحدة**

- **نسخة قراءة:** عندما ترفع تقارير الأدمن p95 الأوامر. تُوجّه لها القراءات التي تقبل التأخر فقط.
- **تقسيم جدول:** `order_events` و`audit_events` و`wallet_entries` شهرياً، عند الحجم الكبير أو حسم الاحتفاظ (D-P50)، لأن حذف شهر كامل أرخص من حذف صفوف.
- **قاعدة مستقلة:** للتحليلات فقط، بنقل دوري. الطلب والإسناد والمحفظة يبقون في قاعدة واحدة ومعاملة واحدة دائماً.

## خيارا الاستضافة ونموذج التكلفة

الفرق الأكبر بين الخيارين ليس نسخة API الثانية بل التوافر العالي لقاعدة البيانات: في المثال أدناه يصل إلى نحو 85% من كلفة الخيار الثاني. ونسختا API مع قاعدة واحدة لا تزيل نقطة الفشل الوحيدة.

الأرقام مثال على مزود واحد (DigitalOcean) لأن أسعاره منشورة وثابتة عبر المناطق. هذا ليس توصية بالمزود: المنطقة ومكان البيانات سؤال للمالك. العملة USD، والأسعار من صفحات المزود كما ظهرت يوم 2 ديسمبر 2026، ولا تشمل الضريبة.

**السعر الثابت الشهري**

| البند | أ: نسخة واحدة + قاعدة مع PITR | ب: نسختان + موزّع + SignalR scale-out + قاعدة HA |
| --- | --- | --- |
| حوسبة API (Droplet بـ 2 vCPU و2 GiB) | $18 | $36 |
| موزّع حمل | — | $12 |
| PostgreSQL | $30 (Standard، 2 GiB، عقدة واحدة) | $260 (Advanced، 8 GiB، primary + standby) |
| SignalR scale-out | — | Redis/Valkey مُدار أو وحدة Azure SignalR Standard. السعر لم يُتحقق منه |
| استضافة الويب وCDN | حسب الخطة | حسب الخطة |
| المراقبة | حسب الأداة | حسب الأداة |
| المجموع المعروف | **$48** | **$308 + scale-out** |

- لماذا $260: صفحة أسعار DigitalOcean تقول إن Standard Edition لا تقبل standby للعناقيد الجديدة ابتداءً من 30 نوفمبر 2026 لكل الحسابات، وأصغر خطة Advanced مذكورة 8 GiB بـ$130 للعقدة.
- الـWorker المستقل (اختياري في أي خيار): Droplet إضافي بـ$18، بالصورة نفسها و`SHAHM_ROLE=worker`. لا يغيّر استهلاك القاعدة.
- نقل البيانات: الـDroplet بـ$18 يشمل 3,000 GiB شهرياً، وهذا أكثر من الحاجة لـAPI يرد بـJSON.
- قبل الاعتماد: تحقّق من دعم امتداد PostGIS وPITR في الخطة المختارة، فلم أتحقق منهما لكل edition.

**الاستهلاك: Google Routes**

Compute Routes Essentials: أول 10,000 استدعاء شهرياً مجانية، ثم $5 لكل 1,000 حتى 100,000، ثم $4 لكل 1,000 حتى 500,000. مخطط الكلاسات يطلب `TRAFFIC_UNAWARE` وحقولاً قليلة، وهذا يبقي الطلب في Essentials. الافتراض أدناه: استدعاء واحد لكل رحلة استلام.

**التكلفة لكل 1,000 طلب مكتمل**

```latex
\text{cost per 1000} = \frac{\text{fixed monthly}}{\text{completed orders per month}} \times 1000 + \frac{\text{Routes bill}}{\text{completed orders}} \times 1000
```

| السيناريو | الخيار | الثابت | فاتورة Routes | لكل 1,000 طلب |
| --- | --- | --- | --- | --- |
| 30,000 طلب/شهر (نحو 1,000 يومياً) | أ | $48 | 20,000 × $5/1,000 = $100 | نحو $4.9 |
| 300,000 طلب/شهر (نحو 10,000 يومياً) | ب | $308 + scale-out | 90,000 × $5 + 200,000 × $4 لكل 1,000 = $1,250 | نحو $5.2 + scale-out |

الخلاصة من الجدول: عند الحجم الكبير تصبح الخرائط أكبر بند، فأهم قرار تكلفة هو عدد استدعاءات Routes لكل رحلة. استدعاء لكل تحديث GPS يضاعف الفاتورة نحو 20 مرة لرحلة استلام مدتها 10 دقائق. الأرقام بافتراض استدعاء واحد ودون الويب والمراقبة.

**الفشل والتعافي**

| الحدث | أ | ب | فقد البيانات |
| --- | --- | --- | --- |
| سقوط نسخة API | توقف حتى إعادة التشغيل (دقائق). العملاء يعيدون المحاولة بالمفتاح نفسه | الموزّع يسحبها، وعملاء SignalR يعيدون الاتصال والقراءة | لا شيء، الحالة كلها في PostgreSQL |
| سقوط قاعدة البيانات | توقف كامل حتى الاستعادة. RTO = زمن الاستعادة المقيس في التجربة | الـstandby يرتقي تلقائياً حسب توثيق DigitalOcean | أ: حسب دقة PITR (دقائق). ب: ثوانٍ في الغالب مع النسخ غير المتزامن |
| سقوط Redis (ب فقط) | — | تلميحات تضيع بين النسخ، والعملاء يعتمدون على القراءة الدورية | لا شيء |
| فشل Google أو FCM | «المسار غير متاح»، وOutbox يعيد المحاولة | نفسه | لا شيء |

أهداف أقترحها للنقاش مع المالك (ليست وعوداً): التجربة RTO 4 ساعات وRPO 15 دقيقة، والإطلاق التجاري RTO 15 دقيقة وRPO دقيقة واحدة.

**المصادر (فُتحت يوم 2 ديسمبر 2026)**

- [DigitalOcean — PostgreSQL Pricing](https://docs.digitalocean.com/products/databases/postgresql/details/pricing/)
- [DigitalOcean — Droplet pricing](https://digitalocean.com/pricing/droplets) · [Load Balancers](https://digitalocean.com/pricing/load-balancers)
- [Google Maps Platform — pricing list](https://developers.google.com/maps/billing-and-pricing/pricing) · [Routes API policies](https://developers.google.com/maps/documentation/routes/policies)
- [Azure SignalR Service pricing](https://azure.microsoft.com/pricing/details/signalr-service/) · [ASP.NET Core SignalR hosting and scaling](https://learn.microsoft.com/aspnet/core/signalr/scale)
- [ASP.NET Core Data Protection key storage](https://learn.microsoft.com/aspnet/core/security/data-protection/implementation/key-storage-providers)
- Hetzner أرخص للحوسبة، لكنه رفع أسعاره في 15 يونيو 2026 ([توثيق Hetzner](https://docs.hetzner.com/general/infrastructure-and-availability/price-adjustment/))، ومراجعات منشورة تذكر قيوداً على إنشاء خوادم جديدة للعملاء الجدد منذ يونيو. لم أعتمده في المثال.

## خطة اختبار الحمل

اختبار واحد مختلط يشغّل خمسة أنواع مرور معاً، لأن المشاكل تظهر من التداخل (مثل تحديثات GPS تزاحم قفل القبول)، لا من كل نوع وحده. كل الأرقام في هذا القسم افتراضات وأهداف أولية، لا قياسات، لأنه لا يوجد باكند لنقيسه.

**الأحمال الافتراضية**

| المرور | الافتراض | 100 كابتن | 500 | 2,000 |
| --- | --- | --- | --- | --- |
| GPS | عينة كل 30 ثانية (من رسالتكم) | 3.3/ث | 16.7/ث | 66.7/ث |
| عاصفة عودة الشبكة | كل الكباتن يرسلون 6 عينات مخزنة خلال دقيقة | 10/ث | 50/ث | 200/ث |
| طلبات جديدة | 1.5 توصيلة/ساعة لكل كابتن في الذروة | 150/ساعة | 750/ساعة | 3,000/ساعة |
| أوامر الأعمال | 7 أوامر لكل طلب (إنشاء، قبول، وصول، استلام، بدء، إكمال + محاولة قبول خاسرة) | 0.3/ث | 1.5/ث | 5.8/ث |
| قراءات التاجر | تاجر نشط لكل كابتين، قراءة بعد كل تلميح + قراءة احتياطية كل 60 ثانية | نحو 1/ث | نحو 5/ث | نحو 20/ث |
| اتصالات SignalR (ويب فقط) | تاجر لكل كابتين + أدمن | نحو 55 | نحو 260 | نحو 1,020 |
| اتصالات SignalR (لو الكابتن أيضاً) | + نصف الكباتن في الواجهة | نحو 105 | نحو 510 | نحو 2,020 |

**شكل الاختبار (k6 أو أداة مماثلة، على بيئة staging ببيانات seed ثابتة)**

1. تدرّج 10 دقائق حتى الحمل المستهدف.
2. ثبات 30 دقيقة: GPS بمعدل وصول ثابت مع تشتت عشوائي، والطلبات بدورة حياة كاملة وكابتنان يتنافسان على كل عرض، وقراءات التاجر والأدمن، وعملاء SignalR يسجلون وقت وصول التلميح.
3. عاصفة عودة الشبكة لمدة دقيقتين.
4. في الخيار ب: إيقاف نسخة API أثناء الثبات، وقياس إعادة الاتصال والأخطاء.
5. اختبار تحمّل ساعتين عند 500 كابتن، لاكتشاف تسرّب الذاكرة وتضخّم جدول المواقع.

الاختبار يتحقق من الصحة أيضاً بعد كل تشغيل: لا طلب بإسنادين حيين، ولا طلب بخصمين، ومجموع الدفتر يساوي الأرصدة.

**المقاييس والأهداف الأولية**

| المقياس | الهدف الأولي | من أين يُقاس |
| --- | --- | --- |
| p95 أوامر الأعمال | أقل من 300 ms | OpenTelemetry لكل endpoint |
| p95 GPS | أقل من 150 ms | نفسه |
| p95 القراءات | أقل من 200 ms | نفسه |
| أخطاء API | أقل من 0.5% باستثناء 409 المتوقعة (القبول الخاسر) | نفسه |
| زمن وصول التلميح | p95 أقل من 2 ثانية من commit | العميل يقارن الوقت المرسل بوقت الاستلام |
| انتظار اتصالات PostgreSQL | p95 أقل من 10 ms | مقاييس Npgsql |
| أقدم رسالة Outbox غير مرسلة | أقل من 10 ثوانٍ | استعلام دوري من العامل |
| CPU القاعدة | أقل من 60% مستمر | مزود القاعدة + `pg_stat_statements` |
| كلفة الخرائط | استدعاء واحد لكل رحلة | عداد في التطبيق يُقارن بفاتورة Google |

**من العارض إلى الإجراء**

| العارض | الإجراء الأول |
| --- | --- |
| p95 يرتفع واستعلام واحد يتصدر `pg_stat_statements` | تحسين الاستعلام أو الفهرس |
| CPU الـAPI فوق 70% والقاعدة سليمة | خادم أكبر أولاً، ثم نسخة ثانية |
| انتظار pool مرتفع وCPU القاعدة منخفض | حجم الـpool أو PgBouncer، أو معاملات طويلة تحمل اتصالاً |
| CPU القاعدة مرتفع بعد تحسين الاستعلامات | قاعدة أكبر، ثم نسخة قراءة للتقارير |
| عمر Outbox يزيد مع API سليم | تزامن أعلى للعامل، ثم Worker مستقل |
| ذاكرة النسخة تزيد مع اتصالات SignalR | نسخة ثانية مع backplane، أو خدمة مُدارة |

**قياس التحسن:** السيناريو نفسه بالبيانات نفسها قبل التغيير وبعده، تغيير واحد في كل مرة، وملخص k6 و`pg_stat_statements` يُحفظان في `docs/quality/` مع الكوميت. التحسن يُعتمد إذا تكرر في تشغيلين.

## أول ثلاث خطوات

الخطوات تطابق ترتيب Codex وردي السابق، مع إضافة الاختبار المعماري وخط الأساس للحمل مبكراً.

1. **الهيكل العامل وقواعد الحدود.**
   - العمل: `backend/` بالشجرة أعلاه، و`CommandExecutor` وOutbox مع العامل، وmigration لجداول المسار الأول بقيود R4، وhealth وOpenTelemetry، وCI.
   - الناتج القابل للتحقق: CI أخضر بـ`Shahm.ArchitectureTests`، وPR تجريبي يضيف اعتماداً ممنوعاً أو كلاساً بـ 7 تبعيات فيفشل. اختبار Testcontainers يثبت أن عاملي Outbox على 200 رسالة يعالجان كل رسالة مرة واحدة.
2. **شريحة `CreateOrder` منشورة على الخيار أ.**
   - العمل: دخول تاجر seed ← طلب مغطّى ومسعّر ← ظهوره للأدمن، مع rate limiting للدخول. النشر بـmigration bundle كخطوة منفصلة.
   - الناتج: رابط staging، واختبارات القبول الأربعة لـ`CreateOrder` ناجحة، ولوحة مراقبة تعرض p95 والأخطاء وانتظار pool وعمر Outbox.
3. **خط الأساس للحمل وتجربة الاستعادة.**
   - العمل: سكربتات GPS + `CreateOrder` + قراءات التاجر عند 100 و500 و2,000 كابتن، واستعادة PITR إلى قاعدة مؤقتة.
   - الناتج: تقرير في `docs/quality/` بالمقاييس التسعة الفعلية، وRTO مقيس، وقرار مكتوب: هل الخيار أ يكفي أول تجربة.

بعدها يأتي القبول والإكمال وSignalR، بعد حسم D-P47.

## أسئلة للمالك

أربعة أسئلة تتوقف عليها المرحلة التالية. السؤال 3 وحده قد يمس قراراً معتمداً (D-A55). D-A95 وD-A96 وسلوك الإسناد والخصم بقيت كما هي في كل ما سبق.

| # | السؤال | الخيار أ | الخيار ب | التوصية والأثر |
| --- | --- | --- | --- | --- |
| 1 | أين تُستضاف بيانات شهم؟ (أسماء، هواتف، مواقع كباتن) | مزود أوروبي (فرانكفورت مثلاً)، أرخص وأبسط | منطقة في الشرق الأوسط لدى مزود سحابي كبير، زمن استجابة أقل وتكلفة أعلى | **أ** للتجربة، بشرط مراجعة قانونية لنقل البيانات الشخصية خارج الأردن. لست مؤهلاً للحكم القانوني هنا، والنقل لاحقاً ممكن لأن التطبيق صورة واحدة وقاعدة واحدة |
| 2 | ما التوقف وفقد البيانات المقبولان في التجربة؟ | RTO 4 ساعات وRPO 15 دقيقة: قاعدة واحدة مع PITR وتجربة استعادة شهرية (الخيار أ، نحو $48/شهر في المثال) | RTO دقائق: standby من اليوم الأول (نحو $230 إضافية شهرياً في المثال) | **أ** للتجربة، و**ب** قبل الإطلاق التجاري. الأثر: أي سقوط للقاعدة في التجربة يوقف الطلبات حتى الاستعادة |
| 3 | هل يستعمل تطبيق الكابتن SignalR في V1؟ | لا: FCM/APNs ثم إعادة القراءة من REST، وSignalR للويب فقط | نعم في الواجهة الأمامية، مع FCM للخلفية | **أ.** اتصالات SignalR نحو 1,020 بدل 2,020 عند 2,000 كابتن، ولا مكتبة SignalR في Flutter. التبعة: إذا كان D-A55 يقصد الكابتن في «الواجهة الأمامية»، فهذا تضييق لنطاقه يُسجّل كقرار جديد حسب D-A102. تأخر ظهور العرض يصبح رهن زمن وصول FCM |
| 4 | ما سقف الميزانية الشهرية للتشغيل في التجربة، بما فيها Google؟ | سقف ثابت مع تنبيه عند 80% | بلا سقف، مراجعة شهرية | **أ.** السقف يُضبط كـquota وتنبيه ميزانية في Google Cloud والمزود، ويحدد متى يُعرض «المسار غير متاح» بدل فاتورة مفاجئة |

بعد الموافقة تُسجّل القرارات في السجل بمعرّفات جديدة، مع ملف مؤرّخ في `docs/changes/` ونتائج القياس كدليل، حسب D-A102.
