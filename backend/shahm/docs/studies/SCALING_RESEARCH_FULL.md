# مذكرة Codex للنقاش حول بنية شهم وتشغيله

**2 ديسمبر 2026 · توصية للمراجعة مع Claude**

ابدأ بـ**Modular Monolith على ASP.NET Core مع PostgreSQL/PostGIS**. خلّي الفصل واضحًا في الكود، وابدأ بأقل عدد من الأجزاء التي تحتاج نشرًا ومراقبة. عرض المرونة يكون بحدود الوحدات واختبارها، وبإمكانية تشغيل نسخ عدة من التطبيق نفسه عندما يظهر احتياج للسعة أو التوافر. هذه توصية تصميمية لمشروع الـBackend. راجع `docs/backend/ARCHITECTURE.md` وسجل D-A53–D-A56 وD-A97 للاتجاهات المعتمدة. [معماريات تطبيقات .NET](https://learn.microsoft.com/en-us/dotnet/standard/modern-web-apps-azure-architecture/common-web-application-architectures)

## البنية التي أقترح مناقشتها

```text
backend/
  Shahm.Api/                 # HTTP, Auth, OpenAPI, SignalR, DI, health
  Shahm.Core/                # feature folders and shared domain primitives
    Identity/  Accounts/  CataloguePricing/
    Orders/  Dispatch/  Tracking/  Finance/
  Shahm.Infrastructure/      # EF/Npgsql, provider adapters and job execution
    Persistence/  Messaging/  Maps/
  Shahm.Tests/               # domain, contract, architecture and PostGIS integration
```

هذه نقطة انطلاق للمقارنة. نفصل مجلدات كل وحدة بحسب الاستخدام مثل `CreateOrder` و`CompleteDelivery`. استعلامات القراءة تستخدم DTOs حسب الدور وتبقى قريبة من استعمالها. يملك كل جدول وحدة واحدة للكتابة. عند تداخل الطلبات والمالية، ينسّق معالج إكمال الطلب عمل الوحدتين بعقود قصيرة وبمعاملة واحدة على نفس قاعدة البيانات. أثبت الحدود باختبار اعتماد وحماية المداخل الداخلية. فكّر في مشاريع مستقلة للوحدات إذا احتجنا عزلًا أقوى أثناء البناء، وفي Worker مستقل إذا ظهر احتياج تشغيل مستمر أو موارد ونشر مستقلان.

| الدالة | الثابت الذي تحميه | طريقة الإثبات |
|---|---|---|
| `CreateOrder` | التاجر من الجلسة. الوجهة مفعّلة ومغطّاة ومسعّرة. تثبّت الأجرة حين الإنشاء. | تاجر آخر لا يرى الطلب. إعادة الإرسال بنفس المفتاح والحمولة تعيد النتيجة. تغيير السعر لاحقًا لا يغيّر الطلب. |
| `AcceptOffer` | أول قبول صالح يربح. العرض والإتاحة والموقع والإسناد تُفحص تحت القفل المعتمد. توقيت تثبيت العمولة يعتمد على D-P47. | قبولان متزامنان من جلسات مختلفة ينتهيان بإسناد حي واحد. عرض منتهي أو جلسة ملغاة لا يقبلان الأمر. |
| `CompleteDelivery` | إنهاء الطلب والإسناد وخصم العمولة مرة واحدة وكتابة الـOutbox داخل معاملة واحدة. فشل معاملة واحدة يلغي كل كتاباتها. | جرب المفتاح نفسه ومفتاحين مختلفين وتزامن طلبين وفشل قاعدة البيانات أثناء المعاملة. فشل إرسال الإشعار بعد الحفظ لا يكرر الخصم. |

خلي مسار الاستلام يعتمد سياسة Google Routes المعتمدة. طرق استضافة Serverless Functions تدخل المقارنة فقط إذا خدمت استخدامًا متقطعًا وكان سعرها وسلوكها مع الاتصال المستمر والعامل واضحين. كمثال على قيود المنصات، اتصالات WebSocket على Cloud Run تخضع لمهلة الطلب، والنسخة التي تحافظ على اتصال مفتوح تُحسب نشطة حسب توثيق الخدمة. افحص هذا مع أي مزود مقترح. [WebSockets على Cloud Run](https://docs.cloud.google.com/run/docs/triggering/websockets)

## المفاهيم التسعة وتطبيقها على شهم

| المفهوم | ما أبدأ به | متى أزيد التعقيد وماذا أراقب؟ |
|---|---|---|
| **Load Balancing** | استعمل بوابة الاستضافة أو reverse proxy عند الحاجة لـTLS. توزيع الحمل الفعلي يبدأ مع أكثر من نسخة API. استعمل readiness وdraining، واسمح بـWebSockets واضبط مهلة الخمول. بيانات `Forwarded` تُقبل فقط من proxy معروف. | نسخة ثانية تُبرر بمتطلب توافر مستقل عن الحمل، أو عندما يثبت اختبار أن الـAPI هو عنق الزجاجة. قارن round robin أو الأقل اتصالات حسب شكل المرور وقدرات المنصة. التحقق يشمل سقوط نسخة وإعادة اتصال عميل. [AWS](https://aws.amazon.com/what-is/load-balancing/) · [ASP.NET Core خلف proxy](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-10.0) |
| **CDN** | استفد من CDN الموجود مع استضافة الويب للصور والخطوط وملفات JS/CSS ذات البصمة. صفحة HTML تراجع صلاحية النسخة. مسارات الجلسة والـAPI الخاصة تتجاوز الكاش المشترك، مع ضبط `no-store` للردود الحساسة. اختبر إعدادات الـedge مع حسابين. | توسعة الـCDN مفيدة إذا بيّنت قياسات حجم التنزيل أو زمنه أو حركة الشبكة للأصل. قارن cache hit ratio، وحجم البيانات، وتكلفة الطلبات. [RFC 9111](https://www.rfc-editor.org/rfc/rfc9111.html) · [CloudFront](https://docs.aws.amazon.com/AmazonCloudFront/latest/DeveloperGuide/Expiration.html) |
| **Caching** | ابدأ باستعلامات جيدة. خيار cache-aside بذاكرة محلية لقراءات مرجعية قليلة التغيير مثل قوائم المناطق إذا تكرر طلبها. حدد TTL ووقت إبطال الكاش بعد إتمام الكتابة، وحدود الذاكرة وعدد المفاتيح. السعر والتغطية يعاد حسمهما من البيانات المعتمدة عند إنشاء الطلب. الجلسة والمحفظة وأهلية قبول العرض والموقع الخاص تحتاج تحققًا من الحالة الحالية في العملية الحساسة. | إذا ثبت أن قراءات متكررة قابلة للتقادم تضغط على PostgreSQL، أو صار لعدة نسخ احتياج مثبت لإبطال مشترك، قارن الحلول المحلية والمشتركة وحدد ما يحصل عند سقوط الكاش. تجنب موجة إعادة تحميل لنفس المفتاح، وقِس hits والذاكرة والتقادم. [AWS Caching](https://aws.amazon.com/caching/best-practices/) · [ASP.NET Output Caching](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/output?view=aspnetcore-10.0) |
| **Rate Limiting** | قيد الدخول على مستوى محاولات الحساب والشبكة بما يراعي الشبكات المشتركة. اعمل ميزانية لـGPS بحسب الجلسة مع هامش لإعادة الاتصال، وسقف تزامن مستقل للعمليات المكلفة مثل الخرائط. استخدم `429` و`Retry-After` عندما يمكن تحديده. أعد المحاولة بتدرّج وعشوائية. الأوامر القابلة للتكرار تعيد استخدام نفس المفتاح. | المحدد داخل عملية API يحمي تلك النسخة. إذا أصبحت الميزانية العالمية مطلوبة مع نسخ متعددة، قارن محددًا مركزيًا أو بوابة تدعمه. اختبر المرور العادي والدفعات المفاجئة وما بعد الاتصال بـWebSocket، وميّز ذلك عن حماية تسجيل الدخول. [Microsoft](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit?view=aspnetcore-10.0) · [Cloudflare](https://developers.cloudflare.com/waf/rate-limiting-rules/best-practices/) · [HTTP 429](https://www.rfc-editor.org/rfc/rfc6585.html#section-4) |
| **Horizontal Scaling** | خلي النسخ تعتمد على PostgreSQL للجلسة والطلبات، مع كتابة متزامنة محكومة وتراخيص تنفيذ قصيرة للمهام. احسب ميزانية الاتصالات لكل عملية واضبط حد النسخ على قدرة قاعدة البيانات. اختبر محاولة قبول عرض على نسختين من التطبيق. | إذا أثبت اختبار الحمل أن السبب CPU أو تزامن اتصالات API، وسّع API. إذا كان السبب عمر الـOutbox أو ضغط التوزيع، ادرس Worker مستقل. إذا كان السبب DB أو provider خارجي، عالج السبب قبل إضافة API. راقب SignalR كاتصالات مفتوحة منفصلة عن RPS. [SignalR scaling](https://learn.microsoft.com/en-us/aspnet/core/signalr/scale?view=aspnetcore-10.0) · [Npgsql connection settings](https://www.npgsql.org/doc/connection-string-parameters.html) |
| **Indexing** | افصل قيود التفرّد التي تحمي الإسناد والخصم ومفاتيح التكرار عن فهارس الأداء. مرشح لسجل التاجر `(merchant_id, created_at DESC, id DESC)` مع keyset. مرشح للـOutbox بحسب استعلام المواعيد للرسائل غير المرسلة. في التوزيع اختبر `GiST` مع `ST_DWithin` على `geography` ثم حصر الكباتن المؤهلين بالأحدث والإتاحة. | تحقق من `EXPLAIN (ANALYZE, BUFFERS)` ببيانات اختبار واقعية وراجع `pg_stat_statements`. قِس كلفة تحديث فهرس GPS مع تحديثات الموقع، واختبر شرط الفهرس الجزئي أمام الاستعلام الحقيقي. [Multicolumn indexes](https://www.postgresql.org/docs/current/indexes-multicolumn.html) · [Partial indexes](https://www.postgresql.org/docs/current/indexes-partial.html) · [EXPLAIN](https://www.postgresql.org/docs/current/using-explain.html) · [PostGIS ST_DWithin](https://postgis.net/docs/ST_DWithin.html) |
| **Replication** | PostgreSQL primary للمعاملات والقراءة التي تأتي بعد الكتابة والجلسات. ضع نسخة احتياطية وخطة استعادة مجرّبة. اختر مزودًا يدعم الاستعادة لنقطة زمنية إذا كان مطلب فقد البيانات يبررها. | أضف standby للتعافي حسب RPO/RTO أو نسخة قراءة إذا القياس أثبت ضغط قراءات تقبل التأخر مثل تقرير محدد. اختبر التأخر والفشل والتحويل. بيانات الرصيد بعد خصم أو حالة طلب مباشرة بعد قبول تبقى على المسار المتّسق. [PostgreSQL standby](https://www.postgresql.org/docs/current/warm-standby.html) · [PITR](https://www.postgresql.org/docs/current/continuous-archiving.html) |
| **Sharding** | ابدأ بقاعدة واحدة ومخططات محكومة. قسّم جدولًا زمنيًا داخل القاعدة لاحقًا إذا ظهرت مشكلة مثبتة بالحجم أو الاحتفاظ. | توزيع البيانات على قواعد مستقلة يأتي إذا تجاوز عنق زجاجة الكتابة/الحجم الحلول الأبسط، أو إذا تطلبت مناطق التشغيل استقلالًا واضحًا. قارِن التوزيع حسب المدينة التشغيلية أو مجموعة التجار بحجم المعاملات العابرة للحدود. الطلب والمحفظة والكابتن قد يشتركون عبر الحدود، والاسم عالمي. احسب كلفة الفهارس الفريدة والترحيل والتقارير. [PostgreSQL partitioning](https://www.postgresql.org/docs/current/ddl-partitioning.html) · [Deployment stamps](https://learn.microsoft.com/en-us/azure/architecture/patterns/deployment-stamp) |
| **Consistent Hashing** | اترك PostgreSQL والـload balancer ينجزان عملهما بالطريقة الأصلية. حافظ على معرّفات ثابتة للعمليات المحمية. | إذا بنيت مجموعة عقد كاش أو توزيع مفاتيح يحتاج إعادة توزيع محدودة عند تغير العقد، استخدم آلية المنتج المختار وقِس المفاتيح الساخنة والانحراف. الورقة الأصلية تشرح مبدأ consistent hashing، بينما Redis Cluster يستخدم hash slots. قرار وضع سجل مالي على قاعدة يتطلب تصميم التوزيع والاتساق بذاته. [بحث Karger وزملائه](https://people.csail.mit.edu/karger/Papers/web.pdf) · [Redis Cluster](https://redis.io/docs/latest/operate/oss_and_stack/reference/cluster-spec/) |

## تفاصيل تستحق الحسم قبل الانتقال إلى نسختين

- **SignalR والجلسات:** اختبر Redis backplane وsession affinity إذا تم اختيارهما، أو خدمة SignalR مُدارة حسب المنصة والتكلفة. تحقّق من مواصفات transports لدى عملاء الويب وFlutter قبل الاعتماد على أي استثناء من affinity. شارك مفاتيح Data Protection إذا استخدمت cookies أو بيانات تعتمد عليها عبر النسخ. إضافة backplane توصل الحدث بين الخوادم. صلاحية المستخدم والإسناد ما زالت تحتاج فحص الخادم عند الاتصال والاستدعاء وتحديد متلقي الإرسال. خلي REST هو المرجع بعد إعادة الاتصال، وحافظ على حجب GPS عند الاستلام. [SignalR scaling](https://learn.microsoft.com/en-us/aspnet/core/signalr/scale?view=aspnetcore-10.0) · [Data Protection](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/configuration/overview?view=aspnetcore-10.0)
- **معالجة الأعمال بعد الحفظ:** اكتب الحدث في `outbox_messages` داخل المعاملة. استلم المهام على دفعات وبحجز محدود الوقت، وتحقق من ملكية الحجز عند تحديث حالة الإرسال. إذا انتهى الحجز أثناء الإرسال ممكن يوصل التلميح مرتين، لذلك صمّم المستهلك ليتحمّل التكرار. استخدم backoff وبحدود، ووسمًا ومراقبة للرسائل التي يتكرر فشلها. GPS يحفظ آخر عينة صالحة فقط ويظل خارج الـOutbox وفق اتجاه شهم. [Transactional Outbox](https://learn.microsoft.com/en-us/azure/architecture/databases/guide/transactional-out-box-cosmos) · [FCM at scale](https://firebase.google.com/docs/cloud-messaging/scale-fcm)
- **زمن الرحلة وكلفة الخرائط:** اطلب مسار الاستلام عند وجود حاجة واضحة، امنع تكرار الطلبات المتزامنة لنفس العملية حسب ما تسمح به شروط المزود، واضبط quota وميزانية الطلبات ومهلة الاتصال. احسب الخرائط على عدد استدعاءات Route لكل رحلة، مستقلة عن معدل GPS. راجع ترخيص تخزين أي رد map أو polyline قبل اعتماد كاش له. خطأ المزود يُعرض كمسار غير متاح وتبقى حالة الطلب محفوظة. [Routes Policies](https://developers.google.com/maps/documentation/routes/policies) · [Usage and billing](https://developers.google.com/maps/documentation/routes/usage-and-billing)
- **النشر والتعافي:** اختبر liveness وreadiness بشكل منفصل. انشر migration بعملية واحدة ومراجعة SQL، مع تغييرات متوافقة خلال النشر المتدرج. سجّل correlation IDs ومعرّفات العمليات بحيث يمكن تتبع الرفض دون كلمات مرور أو توكنات أو بيانات GPS خام. حدد مدة احتفاظ للقياسات وعينات التتبّع حسب الكلفة. جرّب استعادة قاعدة البيانات وقياس RTO الفعلي. [Health checks](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/health-checks?view=aspnetcore-10.0) · [EF migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying) · [OpenTelemetry .NET](https://opentelemetry.io/docs/languages/dotnet/)

## نموذج حمل وتكلفة قابل للمراجعة

هذه سيناريوهات افتراضية للاختبار. الثابت المستخدم من D-A48/D-A57 هو استهداف إرسال عينات GPS كل 30 ثانية أثناء الإتاحة أو التوصيل. حد حداثة الموقع للتوزيع 90 ثانية مع دقة مقبولة بحسب القرار.

| كباتن يرسلون بالتزامن | متوسط طلبات GPS/ثانية إذا توزعت العينات | فرض اختبار الدفعة |
|---:|---:|---|
| 100 | 3.3 | أوقف الشبكة مؤقتًا واختبر عودتهم معًا |
| 500 | 16.7 | اخلط GPS مع قراءات الأدمن وطلبات جديدة |
| 2,000 | 66.7 | أضف ضغط آخر عينة وفهرسها، واتصالات SignalR وإعادة الاتصال |

عدد اتصالات SignalR يتبع المتصلين من الأدوار الثلاثة. عدد إعادة قراءات REST بعد الإشعار يعتمد على عدد المستلمين لكل حدث ونسبة العملاء المتصلين. قِس منفصلًا تكلفة رحلة الاستلام وعمليات PostgreSQL وعمر المهام المتراكمة. اعمل مقارنة عند حمل مستمر وعند العودة من الانقطاع وعند سقوط نسخة. اقترح أهدافًا أولية لـp95 وتأخر الإشعار، واطلب من المالك RPO/RTO حسب المرحلة بدل معاملتها كوعود رقمية.

| خيار تشغيل | بنود التكلفة الرئيسية | مناسب عندما |
|---|---|---|
| API واحدة + PostgreSQL أساسي + نسخ احتياطي | حوسبة واحدة، قاعدة وتخزينها، النسخ، القياسات، الشبكة، الخرائط | تجربة محدودة تقبل توقف الـAPI خلال إعادة النشر أو التعافي. |
| API نسختان + موازن + SignalR scale-out حسب طريقة الاتصال | حوسبة لكل نسخة، موازن، backplane أو خدمة فورية، مزيد من الاتصالات والقياسات | شرط توافر API أعلى أو اختبار حمل يثبت الحاجة. توافر قاعدة البيانات يُحسب مستقلًا. |
| Worker منفصل | حوسبة مستقلة وعملية نشر ومراقبة إضافية. استهلاك قاعدة البيانات ما زال مشتركًا | قياس يظهر ضغطًا من العمل الخلفي على API، أو عند الحاجة لاستمرارية العامل أو التوسّع بمعزل عن الويب. |

استخدم هذه الصيغة للمقارنة: تكلفة الحوسبة + قاعدة البيانات والتخزين وI/O والنسخ الاحتياطي + البوابة والاتصال الفوري + نقل البيانات + القياسات + الخرائط. اعرض **التكلفة الشهرية وتكلفة كل 1,000 طلب مكتمل** عند سيناريوهين، مع احتساب الخرائط حسب استخدام الرحلات وبلد الفوترة. جهّز حدًا أعلى للنسخ يراعي مجموع pools لاتصالات PostgreSQL، وسقوفًا ومراقبة للتكلفة. الأرقام في جدول الحمل تقديرات حسابية. اختيار المزود والأسعار والتوافر الإقليمي ينتظر بيانات الفريق.

## ترتيب التنفيذ المقترح

1. وثّق حدود الوحدات والمسار الأول، وصحّح قيود R4 التي تدخل أول migration. جهّز API وPostGIS وCI وhealth ومسار استعادة إلى قاعدة اختبار. أثبت تطبيق الـmigration والقيود.
2. شغّل المسار **دخول تاجر → طلب مغطّى ومسعّر → حفظ الأجرة → ظهور الطلب للأدمن**. اختبر فصل بيانات التجار، تكرار الطلب وتثبيت السعر. اتخذ هذه الشريحة مثالًا لباقي الكود.
3. أضف القبول والإكمال والـOutbox وSignalR وفق القرارات التي تحتاجها كل شريحة. اختبر السلوك والميزانية بنسخة واحدة ثم نسختين. اختر ما يثبت حاجة فعلية بدل بناء كل بدائل التوسع بالتوازي.

## كيف استُخدمت الروابط التي أرسلها المالك؟

استُخدمت المقالات العامة كمدخل للمفاهيم، والتوثيق الرسمي للحكم على سلوك الأدوات. Meilisearch يشرح طبقة بحث خاصة بمنتجه، وSolace يصف تكرار وسيط الرسائل، وصفحة Config Controller تخص توزيع موارد يديرها Kubernetes. تفاصيل PostgreSQL في المقارنة مأخوذة من وثائقه مباشرة.

| الموضوع | الروابط المرسلة ومجال الاستفادة |
|---|---|
| Load Balancing | [F5](https://www.f5.com/glossary/load-balancer) · [AWS](https://aws.amazon.com/what-is/load-balancing/) · [DEV](https://dev.to/divine_nnanna2/load-balancing-techniques-for-scalable-backend-systems-c46). المفاهيم وأنواع توزيع الحمل. |
| CDN | [Radware](https://www.radware.com/cyberpedia/application-delivery/cdn/) · [Flashedge](https://www.flashedgecdn.com/blog/cdn-security-best-practices/). الحافة وتخفيف الضغط ومراجعة حماية الأصل. |
| Caching | [AWS](https://aws.amazon.com/caching/best-practices/) · [Medium](https://medium.com/@princesamuelpks/from-basics-to-best-practices-a-comprehensive-guide-to-caching-in-applications-818f32068b8e). اختيار القراءات وما يلزم لإبطال الكاش. |
| Rate Limiting | [Cloudflare](https://developers.cloudflare.com/waf/rate-limiting-rules/best-practices/) · [Medium](https://medium.com/@inni.chang/api-rate-limiting-implementation-strategies-and-best-practices-8a35572ed62c) · [Zuplo](https://zuplo.com/learning-center/10-best-practices-for-api-rate-limiting-in-2026). رابط Zuplo ظهر في نتائج البحث ولم تُفتح صفحته مباشرة. راجع [توثيق Zuplo](https://zuplo.com/docs/rate-limiting/getting-started) لتفاصيل أداته. |
| Horizontal Scaling | [Binadit](https://binadit.com/blog/horizontal-scaling-best-practices-high-availability-infrastructure) · [Medium](https://medium.com/@tameemrafay/9-key-strategies-and-best-practices-for-scaling-modern-systems-0def50e50f9f). عوامل تشغيل النسخ وتوزيع السعة. |
| Indexing | [Medium](https://medium.com/distributed-systems-engineering/the-ultimate-guide-to-query-optimization-indexes-caching-sharding-and-more-0ad2b618bd6c) · [Meilisearch](https://www.meilisearch.com/docs/capabilities/indexing/advanced/indexing_best_practices) · [DEV](https://dev.to/muhammmad_nawaz_d8ba895e1/best-practices-for-database-indexing-to-improve-query-performance-1k7e). فرز حاجات البحث عن فهارس PostgreSQL. |
| Replication | [Medium](https://medium.com/@alxkm/replication-strategies-a-deep-dive-into-leading-databases-ac7c24bfd283) · [Solace](https://docs.solace.com/Features/DR-Replication/Replication-Best-Practices.htm) · [Domo](https://www.domo.com/learn/article/data-replication). سياقات مختلفة للتوافر ونسخ البيانات. |
| Sharding | [Medium](https://devcookies.medium.com/day-3-database-scaling-techniques-sharding-replication-and-caching-89c6fcedc2cc) · [InterSystems](https://www.intersystems.com/resources/mastering-database-sharding-strategies-and-best-practices/) · [Config Controller](https://docs.cloud.google.com/kubernetes-engine/config-controller/docs/sharding). مبادئ فصل الحمل ومحدودية النقل بين منتجات مختلفة. |
| Consistent Hashing | [Medium](https://medium.com/@shivanimutke2501/day-31-system-design-concept-consistent-hashing-a0269302447a) · [Toptal](https://www.toptal.com/developers/big-data/consistent-hashing). تعذّر فتح رابط Medium الخاص بهذا الموضوع. المقارنة التقنية تستند إلى ورقة Karger الأصلية ومواصفات Redis Cluster. |
