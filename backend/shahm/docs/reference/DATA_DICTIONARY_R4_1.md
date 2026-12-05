# R4.1 full data dictionary

Generated from the packaged ERD and C# model. This is a design inventory. Read projections are explicitly separated from stored tables.

[ERD walkthrough](../01_ERD_R4_1.md) · [Named SQL constraints](CONSTRAINTS_R4.md) · [Class properties](ERD_MAPPING.md)

## Inventory

| SQL object | C# type | Kind | Fields |
|---|---|---|---|
| `auth.users` | `ApplicationUser` | entity | 13 |
| `auth.roles` | `ApplicationRole` | entity | 4 |
| `auth.user_roles` | `ApplicationUserRole` | entity | 2 |
| `auth.user_sessions` | `UserSession` | entity | 7 |
| `auth.refresh_tokens` | `RefreshToken` | entity | 8 |
| `accounts.user_profiles` | `UserProfile` | entity | 3 |
| `reference.governorates` | `Governorate` | entity | 4 |
| `reference.areas` | `Area` | entity | 9 |
| `reference.merchant_categories` | `MerchantCategory` | entity | 4 |
| `pricing.merchant_area_prices` | `MerchantAreaPrice` | entity | 6 |
| `pricing.merchant_area_coverage` | `MerchantAreaCoverage` | entity | 4 |
| `accounts.merchants` | `Merchant` | entity | 9 |
| `accounts.merchant_pickup_locations` | `MerchantPickupLocation` | entity | 8 |
| `accounts.captains` | `Captain` | entity | 9 |
| `tracking.captain_availability` | `CaptainAvailability` | entity | 4 |
| `tracking.captain_latest_locations` | `CaptainLatestLocation` | entity | 7 |
| `auth.push_registrations` | `PushRegistration` | entity | 7 |
| `finance.commission_settings` | `CommissionSetting` | entity | 4 |
| `orders.orders` | `Order` | entity | 25 |
| `orders.order_assignments` | `OrderAssignment` | entity | 8 |
| `orders.order_events` | `OrderEvent` | entity | 10 |
| `orders.scheduled_commitments` | `ScheduledCommitment` | entity | 9 |
| `dispatch.settings` | `DispatchSetting` | entity | 9 |
| `dispatch.attempts` | `DispatchAttempt` | entity | 8 |
| `dispatch.batches` | `DispatchBatch` | entity | 7 |
| `dispatch.order_offers` | `OrderOffer` | entity | 10 |
| `finance.wallets` | `Wallet` | entity | 5 |
| `finance.wallet_recharges` | `WalletRecharge` | entity | 7 |
| `finance.wallet_entries` | `WalletEntry` | entity | 10 |
| `system.idempotency_records` | `IdempotencyRecord` | entity | 11 |
| `system.outbox_messages` | `OutboxMessage` | entity | 11 |
| `system.audit_events` | `AuditEvent` | entity | 11 |
| `readmodels.captain_rating_summary` | `CaptainRatingSummary` | read model | 3 |
| `readmodels.captain_delivery_statistics` | `CaptainDeliveryStatistics` | read model | 3 |
| `readmodels.captain_completed_deliveries` | `CaptainCompletedDelivery` | read model | 10 |
| `readmodels.merchant_account_status` | `MerchantAccountStatus` | read model | 6 |
| `readmodels.merchant_order_history` | `MerchantOrderHistory` | read model | 14 |
| `readmodels.merchant_current_order_tracking` | `MerchantCurrentOrderTracking` | read model | 16 |

## auth.users

حسابات الدخول المشتركة بين الأدوار

C# type `ApplicationUser` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | المعرف الثابت للمستخدم، ومنه ترتبط معلوماته وبقية سجلاته. |
| `username` | `varchar(30)` | `UserName: string` | No | مطلوب؛ 4–30 حسب قواعد الدخول السابقة | اسم الدخول الذي ينشئه الأدمن؛ ليس الاسم الكامل. |
| `normalized_username` | `varchar(30)` | `NormalizedUserName: string` | No | UNIQUE؛ صيغة موحدة غير حساسة لحالة الأحرف | المصدر الوحيد لمنع تكرار الاسم بين جميع الأدوار. |
| `password_hash` | `text` | `PasswordHash: string` | No | يديره ASP.NET Identity | بصمة كلمة المرور؛ لا تُحفظ كلمة المرور الأصلية. |
| `is_active` | `boolean` | `IsActive: bool` | No | فحصه شرط للوصول؛ القيمة الابتدائية تقررها عملية الإنشاء | نشاط الحساب، مستقل عن إتاحة الكابتن للعمل. |
| `security_stamp` | `text` | `SecurityStamp: string?` | Yes | حقل Identity تقني | إدارة التغييرات الأمنية وإبطال الاعتمادات حسب التنفيذ. |
| `concurrency_stamp` | `text` | `ConcurrencyStamp: string?` | Yes | حقل Identity تقني | اكتشاف تعارض تحديثات سجل الحساب. |
| `access_failed_count` | `integer` | `AccessFailedCount: int` | No | DEFAULT 0؛ CHECK >= 0 | عدد محاولات الدخول الفاشلة وفق سياسة Identity. |
| `lockout_enabled` | `boolean` | `LockoutEnabled: bool` | No | تضبطه سياسة Identity | هل قفل محاولات الدخول مسموح لهذا الحساب. |
| `lockout_end` | `timestamptz` | `LockoutEnd: DateTimeOffset?` | Yes | NULL عند عدم وجود قفل مؤقت | نهاية القفل المؤقت، ولا تعني نهاية صلاحية الحساب. |
| `created_at` | `timestamptz` | `CreatedAt: DateTimeOffset` | No | وقت السيرفر | وقت إنشاء الحساب. |
| `updated_at` | `timestamptz` | `UpdatedAt: DateTimeOffset` | No | يحدثه التطبيق عند التعديل | آخر تعديل، ولا يتحدث تلقائياً بمجرد DEFAULT now(). |
| `created_by_user_id` | `uuid` | `CreatedByUserId: Guid?` | Yes | FK -> auth.users.id | الأدمن المنشئ؛ NULL يقتصر على تهيئة الأدمن الأول/حدث نظام موثق. |

### Table notes

- إنشاء حساب Captain أو Merchant عملية Admin فقط داخل Backend؛ الدور القادم من العميل ليس تفويضاً.
- username فريد عالمياً، وahmad وAHMAD يعاملان كاسم واحد. القيد في PostgreSQL لازم حتى مع الفحص المسبق.
- المعرف ثابت ولا يُستخدم Username كمفتاح لربط الطلبات أو المحفظة.
- منع إعادة استعمال الاسم للأبد محسوم، بما فيه بعد التغيير أو الحذف؛ آلية الحجز الدائم مفتوحة. UNIQUE للاسم الحالي وحده لا يكفي.
- هذه أسماء ربط مقترحة لنموذج Identity، وليست دعوة لبناء جدول مستخدمين موازٍ له.
- حقول Identity الأخرى، إن ولدتها النسخة المعتمدة، تُراجع في Migrations. لا يعني وجودها اعتماد Email Login أو MFA أو تسجيل اجتماعي.
- R3: تعديل بيانات الكابتن لا يقرأ كلمة المرور الحالية ولا يعرضها؛ إعادة التعيين أمر مستقل للأدمن بمدخل جديد فقط. password_hash في Identity هو المصدر، ولا يضاف Password لجدول captains.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `created_by_user_id` | `auth.users(id)` | True | False |

## auth.roles

أدوار التطبيق

C# type `ApplicationRole` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف الدور. |
| `name` | `varchar(50)` | `Name: string` | No | أسماء حالية: Admin / Merchant / Captain | اسم تقني للدور، وليس تصنيف نشاط المتجر. |
| `normalized_name` | `varchar(50)` | `NormalizedName: string` | No | UNIQUE | اسم موحد لمنع تكرار الدور. |
| `concurrency_stamp` | `text` | `ConcurrencyStamp: string?` | Yes | حقل Identity | إدارة تحديث سجل الدور. |

### Table notes

أدوار التطبيق مختلفة عن أدوار PostgreSQL المستخدمة لإدارة الاتصال وصلاحيات قاعدة البيانات.

## auth.user_roles

ربط الحسابات بالأدوار

C# type `ApplicationUserRole` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `user_id` | `uuid` | `UserId: Guid` | No | FK -> auth.users.id؛ جزء من PK مركب | الحساب. |
| `role_id` | `uuid` | `RoleId: Guid` | No | FK -> auth.roles.id؛ جزء من PK مركب | الدور المسند له. |

### Table notes

- PK(user_id, role_id) يمنع تكرار الربط.
- قدرة Identity التقنية على ربط أكثر من دور لا تعتمد تلقائياً سياسة منح مستخدم شهم أدواراً متعددة.
- صلاحيات إنشاء/تغيير الدور وتسجيلها بالتدقيق يتحقق منها السيرفر.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `user_id` | `auth.users(id)` | False | False |
| `role_id` | `auth.roles(id)` | False | False |

## auth.user_sessions

جلسات الدخول

C# type `UserSession` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف الجلسة؛ يمكن حمله في Access Token. |
| `user_id` | `uuid` | `UserId: Guid` | No | FK -> auth.users.id | صاحب الجلسة. |
| `client_type` | `text` | `ClientType: string` | No | قيم تقنية مقترحة: captain_mobile / merchant_web / admin_web | الواجهة التي أنشأت الجلسة، ولا تمنح بحد ذاتها صلاحية. |
| `created_at` | `timestamptz` | `CreatedAt: DateTimeOffset` | No | وقت السيرفر | بداية الجلسة. |
| `expires_at` | `timestamptz` | `ExpiresAt: DateTimeOffset` | No | CHECK > created_at | الحد النهائي وفق سياسة العمر التي سيتم حسمها. |
| `revoked_at` | `timestamptz` | `RevokedAt: DateTimeOffset?` | Yes | NULL عندما لم تلغ الجلسة | وقت الإلغاء الصريح. |
| `revocation_reason` | `text` | `RevocationReason: string?` | Yes | سبب محدد غير سري | خروج، دخول جديد، إيقاف حساب أو سبب نظام. |

### Table notes

- للكابتن جلسة جهاز واحدة وفق القاعدة السابقة: دخول جديد يلغي السابقة ولا يلغي الطلب الجاري.
- لا يفترض تطبيق قاعدة الجهاز الواحد على موظفي الويب قبل حسم ذلك.
- Access Token مدته المستهدفة 15 دقيقة. التوكن الشهري ذُكر، لكن 30 يوماً ثابتة أو تمديدها بالنشاط لم يُحسم.
- قاعدة 90 يوماً الأقدم مستبدلة باتجاه شهر واحد؛ ثابت أم متجدد ما زال مفتوحاً، فلا تجمع السياستين.
- فحص التوقيع والصلاحية في JWT لا يكفي وحده للإبطال الفوري؛ تنفيذ الوصول يلتزم بحالة المستخدم والجلسة.
- تفعيل/إلغاء الجلسات عند الدخول المتزامن يحتاج معاملة وتزامناً مضبوطين، وليس فحصاً ثم إدراجاً منفصلاً.
- R4 E10 (uq_captain_unrevoked_mobile_session): UNIQUE INDEX (user_id) WHERE client_type = 'captain_mobile' AND revoked_at IS NULL. Under the user lock, revoke all preceding unrevoked Captain sessions, including expired ones, before inserting the new session. Captain role/session kind is server-determined. No change to D-P44.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `user_id` | `auth.users(id)` | False | False |

## auth.refresh_tokens

توكنات التجديد

C# type `RefreshToken` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف سجل التوكن. |
| `session_id` | `uuid` | `SessionId: Guid` | No | FK -> auth.user_sessions.id | الجلسة المرتبطة. |
| `token_hash` | `text` | `TokenHash: string` | No | UNIQUE | بصمة قيمة عشوائية قوية؛ القيمة الأصلية لا تخزن هنا. |
| `created_at` | `timestamptz` | `CreatedAt: DateTimeOffset` | No | وقت السيرفر | وقت الإصدار. |
| `expires_at` | `timestamptz` | `ExpiresAt: DateTimeOffset` | No | CHECK > created_at | لا يتجاوز الحد النهائي المقرر للجلسة. |
| `used_at` | `timestamptz` | `UsedAt: DateTimeOffset?` | Yes | يضبط عند تدويره | وقت استهلاكه بالتجديد. |
| `revoked_at` | `timestamptz` | `RevokedAt: DateTimeOffset?` | Yes | يضبط عند إبطاله | إلغاء التوكن أو عائلته وفق السياسة. |
| `replaced_by_token_id` | `uuid` | `ReplacedByTokenId: Guid?` | Yes | FK -> auth.refresh_tokens.id | التوكن البديل الذي صدر معه Access Token جديد. |

### Table notes

- التدوير وتسجيل الاستهلاك وإصدار البديل تتم ذرياً مع منع استهلاك التوكن مرتين.
- يعالج العقد إعادة استخدام توكن مستهلك وتزامن طلبات التجديد، دون تخزين Access/Refresh خام في السجلات.
- انتهاء العمر والتدوير لا يعنيان تلقائياً بدء شهر جديد للجلسة.
- لا يوجد جدول Access Tokens مقترح لكل JWT؛ يبقى قرار آلية الإصدار القياسية ومفاتيح التوقيع جزءاً من تنفيذ Auth.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `session_id` | `auth.user_sessions(id)` | False | False |
| `replaced_by_token_id` | `auth.refresh_tokens(id)` | True | False |

## accounts.user_profiles

الاسم الشخصي للحساب

C# type `UserProfile` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `user_id` | `uuid` | `UserId: Guid` | No | PK؛ FK -> auth.users.id | نفس معرف مستخدم Auth دون معرف بديل. |
| `full_name` | `text` | `FullName: string?` | Yes | مطلوب للكابتن؛ إلزامه لمستخدم المتجر لم يُحسم | الاسم الكامل للشخص، وليس اسم النشاط التجاري. |
| `updated_at` | `timestamptz` | `UpdatedAt: DateTimeOffset` | No | وقت السيرفر | وقت آخر تحديث للملف. |

### Table notes

- اسم الكابتن الكامل مطلوب. Home تعرض أول جزء من الاسم فقط، بينما Profile يبقى بالاسم الكامل.
- اسم الشخص الذي يدير المتجر ذُكر سابقاً ثم غاب عن القائمة الأخيرة؛ السؤال ما زال بلا إجابة.
- اسم المتجر لا يُنسخ إلى full_name كبديل عن اسم شخص غير معروف.
- أطوال الاسم وسياسات تغيير الاسم غير محددة؛ اختيار text هنا تقني مقترح ولا ينشئ حداً تجارياً جديداً.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `user_id` | `auth.users(id)` | False | True |

## reference.governorates

المحافظات التي يدخلها الأدمن يدوياً

C# type `Governorate` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف المحافظة. |
| `name_ar` | `text` | `NameAr: string` | No | اسم غير فارغ | اسم المحافظة بالعربية. |
| `name_en` | `text` | `NameEn: string?` | Yes | ترجمة مرجعية عند توفرها | الاسم الإنجليزي عند إدخاله. |
| `is_active` | `boolean` | `IsActive: bool` | No | قيمة إدارة | صلاحية اختيارات جديدة دون مسح التاريخ. |

### Table notes

- الأدمن يدير سجل المحافظات، ثم المناطق والتقسيمات التابعة لها؛ لا قائمة إنتاج وهمية ثابتة.
- المحافظة تحل محل طبقة City في المسودة السابقة وفق قرار صاحب المشروع الأحدث؛ ليست Governorate وCity مترادفتين في الكود القديم.
- تعطيل المحافظة يمنع اختيارات طلب جديدة ضمنها، ولا يحذف السجلات السابقة. المدن ليست طبقة إلزامية إضافية في الإصدار الأول.

## reference.areas

المناطق وتقسيماتها التفصيلية داخل المحافظة

C# type `Area` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف المنطقة. |
| `governorate_id` | `uuid` | `GovernorateId: Guid` | No | FK -> reference.governorates.id | المحافظة التابعة لها. |
| `parent_area_id` | `uuid` | `ParentAreaId: Guid?` | Yes | FK -> reference.areas (id, governorate_id)؛ مركّب مع governorate_id [E3] | NULL للمنطقة الرئيسية؛ معرف المنطقة الأم للتقسيم التفصيلي. |
| `name_ar` | `text` | `NameAr: string` | No | غير فارغ | اسم المنطقة بالعربية. |
| `normalized_name` | `text` | `NormalizedName: string` | No | GENERATED STORED؛ UQ مركّب [E1] | مفتاح مطابق للتطبيع الحالي. سياسة الحركات والتطويل E2 مفتوحة. |
| `name_en` | `text` | `NameEn: string?` | Yes | عند توفر ترجمة معتمدة | الاسم الإنجليزي. |
| `is_active` | `boolean` | `IsActive: bool` | No | قيمة إدارة | هل المنطقة مفعلة للاختيار. |
| `aliases` | `text[]` | `Aliases: string[]` | No | DEFAULT '{}'; أسماء بديلة ضمن سياق المحافظة والأصل | تهجئات وأسماء بديلة للبحث والتحقق من التعارض؛ ليست name_en. |
| `admin_notes` | `text` | `AdminNotes: string?` | Yes | Admin-only | ملاحظات داخلية للمنطقة أو التفرع؛ الفراغ غياب. |

### Table notes

- المحافظة -> منطقة -> تقسيم تفصيلي؛ المنطقة والتقسيم في الجدول نفسه، بلا جدول منفصل لكل مستوى.
- parent_area_id يشير إلى منطقة ضمن المحافظة نفسها؛ يلزم UNIQUE(id, governorate_id) وFK مركبة (parent_area_id, governorate_id) عند التنفيذ.
- ممنوع الإشارة للنفس أو تكوين دورة؛ العمق المعتمد للواجهة هو منطقة وتقسيم تفصيلي، ولا يفترض عدد مستويات غير محدود من تلقاء المخطط.
- تسعير/تغطية التقسيم التفصيلي صريحان للتاجر؛ لا يرث سعر أو تغطية الأم تلقائياً. اختيار أي مستوى كوجهة يحتاج سعره وتغطيته الفعالين.
- تعطيل أصل جغرافي يمنع اختيار فروعه لطلب جديد حتى لو بقيت مفعلة محلياً. الطلب القديم يحتفظ بلقطة الاسم والأجرة.
- لا حاجة إلى Polygon في النسخة الأولى التي تعتمد قوائم يدوية وعنوان منطقة؛ لا شرط احتواء جغرافي لتسجيل موقع المتجر.
- R3 / 2026-12-02: إضافة حزمة مناطق: محافظة واحدة، مناطق رئيسية وتفرعاتها في نموذج منظم، ثم إنشاء -> ملخص -> تأكيد الإنشاء. الملخص لا يكتب بيانات، والتأكيد يعيد التحقق وينشئ الصفوف الجديدة معاً.
- الحزمة مسودة واجهة وأمر أعمال، وليست جدول تخزين أو علاقة دائمة بين المناطق. parent_area_id يحفظ علاقة المنطقة بتفرعها.
- تطابق الاسم المؤكد ضمن المحافظة والأصل يتخطى السجل الموجود دون تغيير بياناته، ويمكن ربط تفرع جديد بأصل موجود. تعارض الأسماء البديلة أو تعدد المطابقات لا يدمج سجلات بصمت.
- إضافة تفرع لا تلغي المنطقة الأم ولا تنقل طلباتها أو أسعارها أو تغطيتها. أسعار وتغطية كل تفرع صريحة ومستقلة.
- aliases وadmin_notes حقول تخزين؛ عدد التفرعات والتجار والطلبات قراءات مشتقة. إنشاء/تعديل المناطق مدقق في system.audit_events دون جدول لكل نافذة.
- R4 E1 (uq_areas_scoped_normalized_name): UNIQUE NULLS NOT DISTINCT (governorate_id, parent_area_id, normalized_name). Use PostgreSQL 15+ for this form. Generated expression uses an immutable function whose normalization agrees with the current web examples. E2 is excluded.
- R4 E1 (normalize_area_name): reference.normalize_area_name(text) RETURNS text LANGUAGE sql IMMUTABLE STRICT PARALLEL SAFE. See AREA_NAME_NORMALIZATION_R4_1.md for the full function. ECMAScript whitespace, ICU-root lowercase, existing Arabic mappings. E2 remains open.
- R4 E1 (normalized_name_generation): normalized_name text COLLATE pg_catalog."C" GENERATED ALWAYS AS (reference.normalize_area_name(name_ar)) STORED NOT NULL. Compare the generated key exactly. Validate the target ICU version and parity fixtures before adoption.
- R4 E3 (uq_areas_id_governorate): UNIQUE (id, governorate_id). 
- R4 E3 (fk_areas_parent_within_governorate): FOREIGN KEY (parent_area_id, governorate_id) REFERENCES reference.areas (id, governorate_id). MATCH SIMPLE permits a NULL parent for a root. Rule preventing self-reference and maximum depth remain.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `governorate_id` | `reference.governorates(id)` | False | False |
| `parent_area_id, governorate_id` | `reference.areas(id, governorate_id)` | True | False |

## reference.merchant_categories

تصنيفات المتاجر

C# type `MerchantCategory` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف التصنيف. |
| `name_ar` | `text` | `NameAr: string` | No | غير فارغ | اسم التصنيف مثل مطعم أو مقهى؛ الأسماء الفعلية تدخل من الإدارة. |
| `name_en` | `text` | `NameEn: string?` | Yes | عند توفر ترجمة معتمدة | عرض التصنيف باللغة الإنجليزية. |
| `is_active` | `boolean` | `IsActive: bool` | No | قيمة إدارة | تعطيل الاختيار الجديد دون حذف المراجع القديمة. |

### Table notes

- تصنيف النشاط منفصل عن دور الحساب Merchant.
- المطلوب المؤكد هو وجود تصنيف للمتجر. النموذج الحالي يمثل تصنيفاً واحداً؛ السماح بأكثر من تصنيف يحتاج قراراً قبل تثبيت العلاقة النهائية.

## pricing.merchant_area_prices

أجرة توصيل مستقلة لكل تاجر ومنطقة

C# type `MerchantAreaPrice` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `merchant_id` | `uuid` | `MerchantId: Guid` | No | جزء PK؛ FK -> accounts.merchants.id | التاجر صاحب جدول السعر. |
| `area_id` | `uuid` | `AreaId: Guid` | No | جزء PK؛ FK -> reference.areas.id | المنطقة المسعرة. |
| `delivery_fee_fils` | `bigint` | `DeliveryFeeFils: long` | No | CHECK > 0؛ مضاعف 500 وفق القاعدة السابقة | الأجرة الكاملة بالفلس، لا تعتمد على مسافة الخرائط. |
| `is_active` | `boolean` | `IsActive: bool` | No | قيمة إدارة | تفعيل السعر للطلبات الجديدة؛ لا يعيد تسعير الطلبات القديمة. |
| `updated_at` | `timestamptz` | `UpdatedAt: DateTimeOffset` | No | وقت السيرفر | آخر تعديل. |
| `updated_by_user_id` | `uuid` | `UpdatedByUserId: Guid` | No | FK -> auth.users.id | الأدمن الذي اعتمد السعر. |

### Table notes

- PK(merchant_id, area_id): لا يوجد سعر عام للمنطقة يطبق تلقائياً على كل التجار.
- ثبت هذا التصحيح من نموذج MerchantAreaPrice وصفحة أسعار التجار في فرع Omar-Shaheem.
- تحفظ الأجرة الكاملة على orders كـsnapshot. تغيير السعر لا يغير طلباً سابقاً.
- الأهلية تحتاج منطقة فعالة وتغطية للتاجر وسعراً فعالاً موجباً؛ غياب السعر ليس سعراً صفرياً.
- لا يعتمد السعر على GPS أو مسافة مسار Google. تسعير أزواج مناطق الانطلاق والوصول لم يعتمد.
- قيد مضاعف 500 من التحليل السابق أبقي للمراجعة؛ لا تستنتج قواعد مالية جديدة من شكل الرسم.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `merchant_id` | `accounts.merchants(id)` | False | False |
| `area_id` | `reference.areas(id)` | False | False |
| `updated_by_user_id` | `auth.users(id)` | False | False |

## pricing.merchant_area_coverage

مناطق التسليم التي يغطيها التاجر

C# type `MerchantAreaCoverage` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `merchant_id` | `uuid` | `MerchantId: Guid` | No | جزء PK؛ FK -> accounts.merchants.id | التاجر الذي يغطي المنطقة. |
| `area_id` | `uuid` | `AreaId: Guid` | No | جزء PK؛ FK -> reference.areas.id | منطقة التسليم المخدومة. |
| `enabled_at` | `timestamptz` | `EnabledAt: DateTimeOffset` | No | وقت السيرفر | تاريخ تفعيل التغطية. |
| `enabled_by_user_id` | `uuid` | `EnabledByUserId: Guid` | No | FK -> auth.users.id | الأدمن المنفذ؛ تدقيق إجراءات التغطية في audit_events. |

### Table notes

- PK(merchant_id, area_id). التغطية مستقلة عن السعر؛ يمكن أن تغطي منطقة لم يسعرها الأدمن بعد، ولا يمكن الطلب إليها حتى يتوفر سعر صالح.
- وجود الصف يعني التغطية الحالية في النموذج المقترح؛ سحب التغطية يسجل كإجراء مدقق ولا يمحو الطلبات القديمة.
- لا توضع FK من السعر إلى التغطية: قد يجهز سعر لمنطقة غير مخدومة بعد.
- المرجع: src/domain/types.ts: MerchantCoverage، وsrc/application/queries.ts: resolveZoneFee في فرع Omar-Shaheem.
- هذه إضافة تقنية في مسودة ERD، وليست Migration مطبقة أو اعتماداً لعدد فروع/مستخدمي التاجر.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `merchant_id` | `accounts.merchants(id)` | False | False |
| `area_id` | `reference.areas(id)` | False | False |
| `enabled_by_user_id` | `auth.users(id)` | False | False |

## accounts.merchants

البيانات الأساسية للمتجر

C# type `Merchant` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف الجهة التجارية، مختلف عن معرف المستخدم الذي يديرها. |
| `user_id` | `uuid` | `UserId: Guid` | No | UNIQUE؛ FK -> auth.users.id | حساب Merchant الوحيد لهذا الفرع؛ غير مشترك مع فرع آخر. |
| `store_name` | `text` | `StoreName: string` | No | غير فارغ | اسم المتجر الكامل. |
| `category_id` | `uuid` | `CategoryId: Guid` | No | FK -> reference.merchant_categories.id | تصنيف المتجر المطلوب. |
| `store_phone_number` | `varchar(10)` | `StorePhoneNumber: string` | No | نص أرقام محلية موحدة وفق القاعدة السابقة | هاتف المتجر، وليس هاتف الكابتن أو هاتف مستخدم المتجر الشخصي. |
| `is_active` | `boolean` | `IsActive: bool` | No | قيمة إدارة | تفعيل المتجر تجارياً؛ مستقل عن وجود حساب الدخول وعن auth.users.is_active. |
| `created_at` | `timestamptz` | `CreatedAt: DateTimeOffset` | No | وقت السيرفر | وقت تسجيل المتجر. |
| `updated_at` | `timestamptz` | `UpdatedAt: DateTimeOffset` | No | وقت السيرفر | وقت آخر تعديل. |
| `created_by_user_id` | `uuid` | `CreatedByUserId: Guid` | No | FK -> auth.users.id | الأدمن المنشئ. |

### Table notes

- كل فرع جهة Merchant مستقلة وله حساب مستقل. لا parent_merchant_id ولا رابط بين الفروع في النسخة الأولى.
- user_id فريد وغير NULL: حساب واحد لهذا الفرع وحساب المستخدم لا يرتبط بفرعين. ينشئ الأدمن User + Role + Merchant + PickupLocation في معاملة.
- بيانات الدخول في auth.users فقط؛ لا نسخ Username أو PasswordHash في المتجر.
- أزيل جدول merchant_users من R2 لأن علاقة المستخدمين المتعددين غير مطلوبة. التفويض يقارن هوية الجلسة مع merchants.user_id، لا قيمة MerchantId القادمة من المتصفح وحدها.
- وجود حساب الفرع يثبت بمرجعه؛ نشاط الحساب ونشاط المتجر حالتان منفصلتان يتحكم بهما الأدمن. الحذف الفعلي وسياسة الاحتفاظ لا تستنتجان من is_active.
- التصنيف مطلوب؛ لم يطلب صاحب المشروع تصنيفات متعددة أو تفرد الاسم/الهاتف، فلا نضيف قيوداً مخترعة.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `user_id` | `auth.users(id)` | False | True |
| `category_id` | `reference.merchant_categories(id)` | False | False |
| `created_by_user_id` | `auth.users(id)` | False | False |

## accounts.merchant_pickup_locations

موقع استلام الطلبات من المتجر

C# type `MerchantPickupLocation` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف نقطة الاستلام. |
| `merchant_id` | `uuid` | `MerchantId: Guid` | No | UNIQUE؛ FK -> accounts.merchants.id | فرع مستقل له نقطة استلام حالية واحدة في تصميم الإصدار الأول. |
| `area_id` | `uuid` | `AreaId: Guid` | No | FK -> reference.areas.id | المنطقة المختارة؛ المحافظة تستخرج من المنطقة. |
| `pickup_point` | `geography(Point,4326)` | `PickupPoint: GeoPoint` | No | إحداثيات صحيحة؛ ليست (0,0)؛ بلا شرط احتواء في منطقة توصيل | إحداثيات الاستلام الدقيقة. |
| `is_active` | `boolean` | `IsActive: bool` | No | قيمة إدارة | صلاحية النقطة للاستخدام الجديد. |
| `created_at` | `timestamptz` | `CreatedAt: DateTimeOffset` | No | وقت السيرفر | إنشاء النقطة. |
| `updated_at` | `timestamptz` | `UpdatedAt: DateTimeOffset` | No | وقت السيرفر | آخر تعديل للإحداثيات. |
| `updated_by_user_id` | `uuid` | `UpdatedByUserId: Guid` | No | FK -> auth.users.id | الأدمن الذي حدد/عدل الموقع وفق القاعدة السابقة. |

### Table notes

- نقطة استلام واحدة لكل حساب فرع في النسخة الأولى؛ هذا تبسيط تقني متوافق مع فصل الفروع، لا دعم فروع متعددة تحت حساب واحد.
- area_id يحدد المنطقة/التقسيم المختار ومنها المحافظة؛ يمكن إرسال GovernorateId للتحقق دون تكراره كحقيقة مستقلة.
- pickup_point موقع المتجر الدقيق، لا مركز المنطقة ولا GPS العميل. X=Longitude وY=Latitude.
- التسجيل يقبل إحداثيات صحيحة ليست (0,0)، دون قيد احتواء ضمن مناطق التوصيل أو أسعارها.
- التغيير لا يعيد كتابة pickup_point_snapshot للطلبات السابقة. نقطة الاستلام يجب أن تخص Merchant الطلب بقيود مركبة/معاملة.
- R4 E4 (uq_merchant_pickups_id_merchant): UNIQUE (id, merchant_id). 

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `merchant_id` | `accounts.merchants(id)` | False | True |
| `area_id` | `reference.areas(id)` | False | False |
| `updated_by_user_id` | `auth.users(id)` | False | False |

## accounts.captains

بيانات الكابتن

C# type `Captain` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `user_id` | `uuid` | `UserId: Guid` | No | PK؛ FK -> accounts.user_profiles.user_id | معرف الكابتن نفسه من Users، مع وجود ملفه الشخصي. |
| `phone_number` | `varchar(10)` | `PhoneNumber: string` | No | نص أرقام محلية موحدة | هاتف الكابتن؛ لا يحفظ كعدد حتى لا يفقد الصفر الأول. |
| `work_governorate_id` | `uuid` | `WorkGovernorateId: Guid?` | Yes | FK -> reference.governorates.id؛ الإلزام/النطاق يحتاج تأكيداً | محافظة العمل أو نطاقه الأولي إذا تقرر استخدامه. |
| `created_at` | `timestamptz` | `CreatedAt: DateTimeOffset` | No | وقت السيرفر | وقت إنشاء بيانات الكابتن. |
| `updated_at` | `timestamptz` | `UpdatedAt: DateTimeOffset` | No | وقت السيرفر | آخر تعديل. |
| `admin_rating` | `numeric` | `AdminRating: decimal?` | Yes | CHECK finite ضمن 0..5؛ NULL بلا تقييم | قيمة التقييم الحالية التي يحددها الأدمن من صفحة الكباتن. |
| `rated_by_user_id` | `uuid` | `RatedByUserId: Guid?` | Yes | FK -> auth.users.id؛ Admin فقط | الأدمن صاحب آخر تقييم حالي. |
| `rated_at` | `timestamptz` | `RatedAt: DateTimeOffset?` | Yes | وقت السيرفر؛ مقترن بحقول التقييم | وقت آخر اعتماد لقيمة التقييم. |
| `admin_notes` | `text` | `AdminNotes: string?` | Yes | Admin-only; لا تدخل DTO الكابتن أو التاجر | ملاحظات الأدمن الداخلية؛ منفصلة عن قيمة التقييم ولا تنسخ إلى audit changes. |

### Table notes

- الاسم الكامل موجود في accounts.user_profiles، وUsername في auth.users؛ لا ينسخان إلى هذا الجدول.
- إكمال الملف شرط أهلية سابق؛ تفاصيل المحافظة/نطاق العمل الإلزامية لا تُخترع من هذا العمود المقترح.
- لا توجد هنا أعمدة balance أو current_order_id أو rating_average باعتبارها مصادر مستقلة؛ مصادرها موضحة في جداولها.
- لم نضف مركبة أو حساباً بنكياً أو وثائق هوية أو تاريخ ميلاد؛ لم تعتمد كمتطلبات لهذا الملف.
- مصدر التقييم في النسخة الأولى الأدمن وحده من صفحة الكباتن. حقل admin_rating قيمة حالية، وليس متوسط آراء تجار أو عملاء.
- لا نضيف جدول تقييمات لكل رحلة؛ وجود تقييم أحدث يستبدل القيمة الحالية ويسجل السابق/الجديد والمنفذ والوقت في audit_events.
- حقول admin_rating/rated_by_user_id/rated_at كلها NULL قبل أول تقييم، وتملأ معاً بعده. صفر تقييم صريح إن اعتمده الأدمن، ولا يحل محل NULL.
- work_governorate_id اختيار نطاق محتمل فقط؛ لا يحول مجرد وجوده إلى منع استقبال طلبات محافظة أخرى دون قرار أهلية.
- R3: admin_notes داخلية مستقلة عن التقييم. تعديل الملاحظات وحدها لا يغيّر rated_at/rated_by_user_id؛ التقييم غير الموجود NULL، و0 قيمة صريحة.
- الاسم في user_profiles، وبيانات الدخول والتفعيل في auth.users، والهاتف هنا، والإتاحة في captain_availability، والمال في finance؛ إجراءات صفحة الكابتن لا تتطلب تكرار هذه الحقائق.
- تفعيل الحساب لا يفعّل الإتاحة تلقائياً. إيقافه لا يحذف تاريخ المال أو الطلبات؛ المعالجة التشغيلية لرحلة جارية لا تستنتج من زر الإيقاف.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `user_id` | `accounts.user_profiles(user_id)` | False | True |
| `work_governorate_id` | `reference.governorates(id)` | True | False |
| `rated_by_user_id` | `auth.users(id)` | True | False |

## tracking.captain_availability

إتاحة الكابتن للعمل

C# type `CaptainAvailability` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `captain_user_id` | `uuid` | `CaptainUserId: Guid` | No | PK؛ FK -> accounts.captains.user_id | الكابتن. |
| `is_available` | `boolean` | `IsAvailable: bool` | No | DEFAULT false؛ أمر مؤكد من السيرفر | هل أعلن استعداده لاستقبال الطلبات. |
| `changed_at` | `timestamptz` | `ChangedAt: DateTimeOffset` | No | وقت السيرفر | وقت آخر تغيير مؤكد. |
| `changed_by_user_id` | `uuid` | `ChangedByUserId: Guid?` | Yes | FK -> auth.users.id | الكابتن/الأدمن؛ NULL لحدث نظام موثق. |

### Table notes

- حالة الحساب في Users، والإتاحة هنا، وصلاحية GPS، ووجود طلب جارٍ مفاهيم منفصلة.
- busy يستنتج من الإسناد/الطلب النشط، لا من Boolean ثان قد يتعارض معه.
- إشارات أذونات الجهاز تحتاج عقد تقرير موثوق؛ لم تعتمد أعمدة أذونات كإثبات دائم.
- شرط Push للإتاحة الوارد سابقاً تعارض مع إرشاد Apple 4.5.4، وقراره ما زال يحتاج حسمًا؛ لا يعتمده هذا الملف كحل نهائي.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `captain_user_id` | `accounts.captains(user_id)` | False | True |
| `changed_by_user_id` | `auth.users(id)` | True | False |

## tracking.captain_latest_locations

آخر موقع صالح معروف للكابتن

C# type `CaptainLatestLocation` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `captain_user_id` | `uuid` | `CaptainUserId: Guid` | No | PK؛ FK -> accounts.captains.user_id | صف واحد يحدث لكل كابتن. |
| `session_id` | `uuid` | `SessionId: Guid` | No | FK -> auth.user_sessions.id | الجلسة التي أرسلت العينة؛ يتحقق من ملكيتها. |
| `position` | `geography(Point,4326)` | `Position: GeoPoint` | No | نقطة صحيحة ليست (0,0)؛ فهرس GiST مقترح | إحداثيات الكابتن. |
| `accuracy_m` | `double precision` | `AccuracyM: double` | No | قيمة finite غير سالبة | الدقة المبلغ عنها بالأمتار؛ أهلية العرض تتطلب <=100m حسب القاعدة السابقة. |
| `captured_at` | `timestamptz` | `CapturedAt: DateTimeOffset` | No | وقت التقاط العينة؛ يتحقق من عمرها | زمن الهاتف ليس وحده مصدر الحكم. |
| `received_at` | `timestamptz` | `ReceivedAt: DateTimeOffset` | No | وقت السيرفر، لا يرسله العميل كسلطة | وقت وصول العينة الصالحة. |
| `sequence_number` | `bigint` | `SequenceNumber: long?` | Yes | عقد تقني مقترح؛ موجب/متزايد ضمن الجلسة | منع استبدال موقع أحدث بعينة أقدم وصلت متأخرة. |

### Table notes

- هدف الإرسال السابق: كل 30 ثانية أثناء Available أو وجود توصيل نشط. صلاحية العينة للعروض 90 ثانية، بدقة ضمن 100 متر.
- هذه أهداف تشغيلية مع قيود نظام الهاتف؛ لا ضمان لتوقيت الخلفية.
- إرسال نفس العينة القديمة مع وقت استلام جديد لا يجعلها موقعاً جديداً صالحاً؛ يلزم التحقق من captured_at والعمر والتسلسل.
- فقد الموقع لا يلغي توصيلاً جارياً. الأدمن يرى آخر موقع ووقته مع تنبيه القِدم.
- لا نحتفظ تلقائياً بمسار دائم لكل حركة؛ أخذ عينات التاريخ ومدة الاحتفاظ غير محددين.
- PostGIS اختيار تقني مقترح؛ لا نخزن Latitude/Longitude مستقلين قابلين للتعديل فوق position نفسه.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `captain_user_id` | `accounts.captains(user_id)` | False | True |
| `session_id` | `auth.user_sessions(id)` | False | False |

## auth.push_registrations

تسجيل قناة تنبيهات تطبيق الكابتن

C# type `PushRegistration` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف تسجيل قناة الجهاز. |
| `session_id` | `uuid` | `SessionId: Guid` | No | FK -> auth.user_sessions.id | الجلسة صاحبة القناة؛ المستخدم مشتق منها. |
| `platform` | `text` | `Platform: string` | No | android / ios | منصة التطبيق. |
| `push_token` | `text` | `PushToken: string` | No | حفظ محمي ومقيد الوصول؛ ليس Refresh Token | قيمة FCM/APNs اللازمة فعلياً لإرسال التنبيه. |
| `registered_at` | `timestamptz` | `RegisteredAt: DateTimeOffset` | No | وقت السيرفر | بدء التسجيل. |
| `updated_at` | `timestamptz` | `UpdatedAt: DateTimeOffset` | No | وقت السيرفر | آخر تحديث/تدوير لقيمة القناة. |
| `revoked_at` | `timestamptz` | `RevokedAt: DateTimeOffset?` | Yes | NULL أثناء صلاحية الربط | إلغاء التسجيل عند انتهاء ملكية الجلسة وفق العقد. |

### Table notes

- البيانات التشغيلية المطلوبة معتمدة كاتجاه، لكن مزود Push والعقد الفعلي لم يكتمل تحليلهما.
- يمنع ربط نفس القناة النشطة بجلسات/مستخدمين متعارضين؛ ينقل الربط بتفويض وتزامن مناسبين.
- push_token مطلوب للإرسال فلا يعامل مثل بصمة Refresh Token غير القابلة للاسترجاع؛ لا يكتب في logs.
- ليس هناك جدول واجهة Notifications أو سجل إشعارات للمستخدم؛ الشاشة والسجل ألغيا، والتنبيهات التشغيلية بقيت.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `session_id` | `auth.user_sessions(id)` | False | False |

## finance.commission_settings

إعداد العمولة العام

C# type `CommissionSetting` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `smallint` | `Id: short` | No | PK؛ صف إعداد واحد، القيمة 1 | إعداد عام للنظام. |
| `commission_rate_bps` | `integer` | `CommissionRateBps: int` | No | CHECK 0..10000؛ البداية السابقة 2000 | النسبة بوحدة basis points: 2000 = 20%. |
| `updated_at` | `timestamptz` | `UpdatedAt: DateTimeOffset` | No | وقت السيرفر | وقت التغيير. |
| `updated_by_user_id` | `uuid` | `UpdatedByUserId: Guid` | No | FK -> auth.users.id | الأدمن الذي غيّر النسبة. |

### Table notes

- نسبة عامة واحدة، وليس لكل كابتن نسبة مستقلة.
- التغيير يؤثر في اللقطات الجديدة فقط؛ النسبة والمبلغ المثبتان على طلب سابق لا يعاد حسابهما.
- تغييرات الإعداد تسجل في سجل التدقيق؛ فترة الاحتفاظ بالتدقيق لم تحدد.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `updated_by_user_id` | `auth.users(id)` | False | False |

## orders.orders

السجل الأصلي للطلب

C# type `Order` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف الطلب الثابت عبر مراحله وإعادة إسناده. |
| `order_number` | `bigint` | `OrderNumber: long` | No | GENERATED ALWAYS AS IDENTITY؛ UNIQUE [E5] | رقم تشغيلي مولّد. UUID يبقى مفتاح الطلب والتفويض؛ صيغة عرضه للعميل تحتاج تأكيدًا. |
| `merchant_id` | `uuid` | `MerchantId: Guid` | No | FK -> accounts.merchants.id | المتجر صاحب الطلب. |
| `created_by_user_id` | `uuid` | `CreatedByUserId: Guid` | No | FK -> auth.users.id | الحساب المخول الذي أنشأ الطلب. |
| `pickup_location_id` | `uuid` | `PickupLocationId: Guid` | No | FK -> accounts.merchant_pickup_locations (id, merchant_id)؛ مركّب مع merchant_id [E4] | مرجع نقطة استلام المتجر. |
| `destination_area_id` | `uuid` | `DestinationAreaId: Guid` | No | FK -> reference.areas.id | منطقة العميل المطلوبة؛ لا توجد إحداثيات عميل. |
| `order_kind` | `text` | `OrderKind: string` | No | instant / scheduled | نوع الطلب المعتمد سابقاً. |
| `status` | `text` | `Status: string` | No | مجموعة الحالات المحددة في قسم القواعد | حالة الطلب الحالية؛ مصدرها السيرفر. |
| `merchant_name_snapshot` | `text` | `MerchantNameSnapshot: string` | No | لقطة تاريخية غير فارغة | اسم المتجر كما يلزم عرضه بسجل العملية. |
| `pickup_label_snapshot` | `text` | `PickupLabelSnapshot: string?` | Yes | لقطة عند توفرها | وصف نقطة الاستلام دون اختراع عنوان مفقود. |
| `pickup_point_snapshot` | `geography(Point,4326)` | `PickupPointSnapshot: GeoPoint` | No | موقع صالح عند إنشاء الطلب | لقطة موقع الاستلام؛ لا تستبدل بموقع العميل. |
| `destination_area_name_snapshot` | `text` | `DestinationAreaNameSnapshot: string` | No | لقطة تاريخية | اسم منطقة التسليم المطلوب في التفاصيل والسجل. |
| `customer_name` | `text` | `CustomerName: string?` | Yes | اختياري؛ الفراغ يعامل كغياب | اسم العميل الذي يدخله المتجر؛ لا ينشئ حساب عميل. |
| `customer_phone` | `varchar(10)` | `CustomerPhone: string?` | Yes | اختياري؛ نص موحد | هاتف العميل؛ ليس شرط بدء التوصيل أو إتمامه. |
| `delivery_notes` | `text` | `DeliveryNotes: string?` | Yes | اختياري | ملاحظات التسليم؛ مستقلة عن تعليمات الاستلام. |
| `pickup_instructions` | `text` | `PickupInstructions: string?` | Yes | اختياري | تعليمات استلام الطلب من المتجر. |
| `delivery_fee_fils` | `bigint` | `DeliveryFeeFils: long` | No | CHECK >=0؛ مضاعف 500 حسب القاعدة السابقة | أجرة التوصيل الكاملة المثبتة عند إنشاء الطلب. |
| `commission_rate_bps_snapshot` | `integer` | `CommissionRateBpsSnapshot: int?` | Yes | CHECK 0..10000؛ مقترن بمبلغ اللقطة | النسبة المثبتة في نقطة التثبيت المعتمدة، لا قبلها تلقائياً. |
| `commission_amount_fils_snapshot` | `bigint` | `CommissionAmountFilsSnapshot: long?` | Yes | CHECK >=0؛ لا يتجاوز الأجرة | مبلغ العمولة بالفلس بعد التقريب المتفق عليه. |
| `scheduled_pickup_at` | `timestamptz` | `ScheduledPickupAt: DateTimeOffset?` | Yes | مطلوب إذا كان kind=scheduled | موعد الاستلام المجدول؛ دلالة المنطقة الزمنية تحتاج استكمال العقد. |
| `pickup_arrived_at` | `timestamptz` | `PickupArrivedAt: DateTimeOffset?` | Yes | أول وصول مثبت من السيرفر؛ لا يؤخذ من ساعة الجهاز | زر وصلت للمتجر للكابتن؛ وجوده يغلق إلغاء التاجر لهذا الطلب. |
| `created_at` | `timestamptz` | `CreatedAt: DateTimeOffset` | No | وقت السيرفر | وقت إنشاء الطلب. |
| `updated_at` | `timestamptz` | `UpdatedAt: DateTimeOffset` | No | وقت السيرفر | آخر تغيير. |
| `delivered_at` | `timestamptz` | `DeliveredAt: DateTimeOffset?` | Yes | مطلوب عند delivered | وقت إتمام التسليم المؤكد. |
| `cancelled_at` | `timestamptz` | `CancelledAt: DateTimeOffset?` | Yes | مطلوب عند cancelled | وقت الإلغاء المؤكد. |

### Table notes

- حالات الطلب السابقة: pending_dispatch, awaiting_captain, offered_privately, accepted, heading_to_pickup, picked_up, on_the_way, delivered, cancelled, dispatch_expired.
- أسماء الحالات أعلاه هي القاعدة الحالية المعروفة؛ لا يغيّر العميل الحالة بـPATCH عام ولا يضيف حالات مخترعة.
- لحظة تثبيت العمولة ما زالت مفتوحة D-P47 بسبب اختلاف المصادر. تثبت النسبة والمبلغ معاً عند النقطة المعتمدة لاحقاً؛ لا يفترض الإنشاء أو التوزيع أو القبول سياسة نهائية. الخصم مرة عند التسليم محسوم.
- يكون حقلا لقطة العمولة معاً NULL قبل نقطة التثبيت، ومعاً بقيمة بعدها. لا يُحوّل NULL إلى عمولة صفر.
- لا توجد أعمدة PIN/OTP أو محاولات تحقق أو قفل استلام: صاحب المشروع ألغى رمز الاستلام تماماً.
- تم الاستلام يؤكدها السيرفر دون رمز؛ زر بدء التوصيل المنفصل يبقى، ثم إتمام التسليم.
- الطلبات السابقة ليست نسخة في جدول ثان؛ هي قراءات من هذا السجل وإسناداته وأحداثه.
- يحافظ السجل التاريخي على تفاصيل الطلب اللازمة؛ سياسة حذف/تعمية بيانات العميل لم تُحسم ولا يُفهم snapshot على أنه احتفاظ أبدي بالمعلومات الشخصية.
- الإسناد الحالي يستخرج من order_assignments، فلا نضيف captain_id حالياً كمصدر ثان مستقل قد يتعارض.
- قرار R2: إذا غاب هاتف العميل يأخذه الكابتن من المتجر ثم يتواصل خارج النظام في الإصدار الأول. الهاتف يبقى اختيارياً ولا نخترع حساب عميل أو GPS له.
- زر «وصلت للمتجر» مستقل عن «تم الاستلام»: يسجل السيرفر pickup_arrived_at وحدث pickup_arrived مع الإسناد الجاري والمنفذ. لا نضيف حالة Order جديدة لمجرد حفظ الوصول.
- إلغاء Merchant مسموح لطلب فرعه قبل أول وصول فقط: pickup_arrived_at=NULL، ولم يستلم/يسلم الطلب، والطلب غير منتهٍ. الفحص والتحديث في معاملة لمنع السباق مع الوصول.
- لا يملك الكابتن أمر إلغاء. Admin مخول بالإلغاء عبر مراحل الطلب؛ ما بعد الاستلام لا يمنح Merchant استثناءً.
- إلغاء الأدمن لعملية اكتملت وخصمت عمولتها يحتاج سياسة تصحيح/تسوية؛ صلاحية الأدمن لا تحسم مبلغ العكس. لا نمحو delivered_at أو Ledger، ولا نعكس خصماً تلقائياً بلا قرار.
- الإلغاء يسجل الفاعل والسبب/الوقت في order_events، ويسحب العروض وينهي الإسناد/الالتزام مع الحدث وOutbox؛ لا حجز عمولة لفكه.
- تم الاستلام يتطلب الوصول المثبت من الكابتن الجاري؛ لا يدمج الزرين ولا يتيح الاستلام تجاوز خطوة الوصول. معالجة الوصول أو الاستلام الخاطئ للأدمن بإجراء مدقق.
- التحصيل النقدي أو CliQ للوجبة وأجرة التوصيل خارج نطاق الإصدار الأول؛ لا ندعي أن delivery_fee_fils إيصال تحصيل أو قيد شراء وجبة.
- R4 E4 (fk_orders_pickup_for_merchant): FOREIGN KEY (pickup_location_id, merchant_id) REFERENCES accounts.merchant_pickup_locations (id, merchant_id). Independent merchant and audit references are retained.
- R4 E5 (uq_orders_order_number): order_number bigint GENERATED ALWAYS AS IDENTITY; UNIQUE (order_number). Sequence gaps are allowed. Public format and possible volume exposure are review decisions.
- R4 E6 (ck_orders_status): CHECK (status IN ('pending_dispatch', 'awaiting_captain', 'offered_privately', 'accepted', 'heading_to_pickup', 'picked_up', 'on_the_way', 'delivered', 'cancelled', 'dispatch_expired')). 
- R4 E6 (ck_orders_kind): CHECK (order_kind IN ('instant', 'scheduled')). 
- R4 E6 (ck_orders_scheduled_time): CHECK (order_kind <> 'scheduled' OR scheduled_pickup_at IS NOT NULL). 
- R4 E6 (ck_orders_delivery_time): CHECK ((status = 'delivered') = (delivered_at IS NOT NULL)). 
- R4 E6 (ck_orders_cancel_time): CHECK ((status = 'cancelled') = (cancelled_at IS NOT NULL)). 
- R4 E6 (ck_orders_optional_phone): CHECK (customer_phone IS NULL OR customer_phone ~ '^07[0-9]{8}$'). 
- R4 E6 (ck_orders_fee_increment): CHECK (delivery_fee_fils >= 0 AND delivery_fee_fils % 500 = 0). R3 allows zero in stored history; creation still requires a positive active fee under D-A95.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `merchant_id` | `accounts.merchants(id)` | False | False |
| `created_by_user_id` | `auth.users(id)` | False | False |
| `pickup_location_id, merchant_id` | `accounts.merchant_pickup_locations(id, merchant_id)` | False | False |
| `destination_area_id` | `reference.areas(id)` | False | False |

## orders.order_assignments

تاريخ مسؤولية الكابتن عن الطلب

C# type `OrderAssignment` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف الإسناد؛ يحمل في الأوامر لمنع قبول أمر من إسناد قديم. |
| `order_id` | `uuid` | `OrderId: Guid` | No | FK -> orders.orders.id | الطلب. |
| `captain_user_id` | `uuid` | `CaptainUserId: Guid` | No | FK -> accounts.captains.user_id | الكابتن المسؤول في هذه الفترة. |
| `started_at` | `timestamptz` | `StartedAt: DateTimeOffset` | No | وقت السيرفر | بداية مسؤولية التنفيذ الفعلي. |
| `ended_at` | `timestamptz` | `EndedAt: DateTimeOffset?` | Yes | NULL طالما الإسناد جارٍ | نهاية الإسناد بتسليم/إلغاء/نقل. |
| `start_reason` | `text` | `StartReason: string` | No | وصف تقني مقترح للقبول أو الإسناد | سبب بداية الإسناد. |
| `end_reason` | `text` | `EndReason: string?` | Yes | مطلوب عند إنهاء الإسناد حسب العقد | تسليم، إلغاء أو إعادة إسناد؛ القيم التفصيلية تحتاج تثبيتاً. |
| `actor_user_id` | `uuid` | `ActorUserId: Guid?` | Yes | FK -> auth.users.id | من أكد القبول/الإسناد؛ NULL لعمل نظام موثق. |

### Table notes

- إسناد جارٍ واحد للطلب، وتوصيل نشط واحد للكابتن. تفرض بقيود تزامن/فهارس فريدة مناسبة، وليس UI فقط.
- لا تدخل الالتزامات المجدولة المستقبلية في هذا القيد قبل تفعيلها كتوصيل فعلي.
- لا يعاد استخدام إسناد انتهى؛ النقل يغلق السابق وينشئ إسناداً جديداً لنفس order_id في معاملة واحدة.
- الاستعلام عن سجل كابتن والتحقق من ملكيته لا يعتمد على captain_id يرسله العميل بلا تفويض.
- إتمام التسليم ينهي الإسناد ويحفظ حدثاً وخصماً واحداً في نفس المعاملة.
- تتبع التاجر يرتبط بهذا assignment_id، وليس بالكابتن وحده؛ عند النقل يسقط تفويض موقع الكابتن السابق ولا تعرض إحداثياته كأنها للكابتن الجديد.
- للمؤجل ينشأ إسناد التنفيذ عند ضغط الكابتن «بدء الذهاب للاستلام» فقط، لا بمجرد تأكيد الأدمن ولا عند حلول الموعد. الأمر يفحص الكابتن والالتزام وحالة الطلب وعدم وجود توصيل نشط آخر تحت التزامن.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `order_id` | `orders.orders(id)` | False | False |
| `captain_user_id` | `accounts.captains(user_id)` | False | False |
| `actor_user_id` | `auth.users(id)` | True | False |

## orders.order_events

سجل مراحل وأحداث الطلب

C# type `OrderEvent` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف الحدث. |
| `order_id` | `uuid` | `OrderId: Guid` | No | FK -> orders.orders.id | الطلب. |
| `assignment_id` | `uuid` | `AssignmentId: Guid?` | Yes | FK -> orders.order_assignments.id | الإسناد المرتبط إن وجد. |
| `actor_user_id` | `uuid` | `ActorUserId: Guid?` | Yes | FK -> auth.users.id | منفذ الإجراء؛ NULL للنظام. |
| `event_type` | `text` | `EventType: string` | No | أسماء تقنية يحددها عقد الأحداث | إنشاء، قبول، استلام، بدء توصيل، تسليم، إلغاء، نقل أو حدث توزيع مهم. |
| `from_status` | `text` | `FromStatus: string?` | Yes | من حالات الطلب؛ NULL للإنشاء | الحالة السابقة إن كان حدث انتقال. |
| `to_status` | `text` | `ToStatus: string?` | Yes | من حالات الطلب | الحالة اللاحقة؛ بعض الأحداث لا تغير الحالة. |
| `occurred_at` | `timestamptz` | `OccurredAt: DateTimeOffset` | No | وقت السيرفر | وقت وقوع الحدث. |
| `reason` | `text` | `Reason: string?` | Yes | سبب مدقق بلا أسرار | توضيح الإلغاء/النقل أو الاستثناء عند الحاجة. |
| `operation_id` | `uuid` | `OperationId: Guid?` | Yes | FK -> system.idempotency_records.id | العملية التي أنتجت الحدث إن كانت أمراً قابلاً لإعادة المحاولة. |

### Table notes

- سجل تاريخي Append-only. لا يوضع فيه Password أو PIN أو Token أو نسخة عشوائية من كامل الطلب.
- لا يعوض عن Wallet Ledger؛ الأثر المالي له سجل وقيود مستقلة.
- تسوية ما بعد الاستلام/التعويضات تبقى Admin-only؛ نموذج الحادث والتسوية التفصيلي ليس محسوماً في هذا الملف.
- أحداث R2: scheduled_captain_started، وpickup_arrived، وmerchant_cancelled/admin_cancelled أسماء تقنية مقترحة. كل حدث يحمل المنفذ والإسناد والوقت؛ يلزم تحقق الدور والملكية في السيرفر.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `order_id` | `orders.orders(id)` | False | False |
| `assignment_id` | `orders.order_assignments(id)` | True | False |
| `actor_user_id` | `auth.users(id)` | True | False |
| `operation_id` | `system.idempotency_records(id)` | True | False |

## orders.scheduled_commitments

الالتزامات المستقبلية المؤكدة

C# type `ScheduledCommitment` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف الالتزام. |
| `order_id` | `uuid` | `OrderId: Guid` | No | FK -> orders.orders.id | الطلب المجدول. |
| `captain_user_id` | `uuid` | `CaptainUserId: Guid` | No | FK -> accounts.captains.user_id | الكابتن الذي أكد الأدمن التطوع له. |
| `confirmed_by_user_id` | `uuid` | `ConfirmedByUserId: Guid` | No | FK -> auth.users.id | الأدمن الذي أكد الإسناد المستقبلي. |
| `confirmed_at` | `timestamptz` | `ConfirmedAt: DateTimeOffset` | No | وقت السيرفر | وقت التأكيد اليدوي. |
| `scheduled_pickup_at_snapshot` | `timestamptz` | `ScheduledPickupAtSnapshot: DateTimeOffset` | No | لقطة الموعد المعتمد | الموعد عند التأكيد؛ سياسة تعديله تحتاج عقداً. |
| `ended_at` | `timestamptz` | `EndedAt: DateTimeOffset?` | Yes | NULL أثناء سريان الالتزام | وقت إلغائه أو تفعيله/استبداله وفق العقد. |
| `end_reason` | `text` | `EndReason: string?` | Yes | قائمة القيم تحتاج استكمالاً | سبب نهاية الالتزام. |
| `activated_assignment_id` | `uuid` | `ActivatedAssignmentId: Guid?` | Yes | FK -> orders.order_assignments.id | الإسناد الفعلي عند تفعيل التوصيل. |

### Table notes

- التاجر ينشئ طلباً مؤجلاً يصل إلى الأدمن. يتواصل الأدمن خارج النظام عبر WhatsApp، ثم يختار الكابتن المتفرغ ويثبت الالتزام.
- لا نحفظ رسائل WhatsApp ولا ننفذ إسناداً تلقائياً اعتماداً على تفاعل خارجي.
- التأكيد يظهر الطلب في قائمة الكابتن المؤجلة وزر «بدء الذهاب للاستلام»؛ لا قبول ثانٍ ولا رحلة نشطة ولا كشف GPS للتاجر قبل ضغط البداية.
- زر البداية يستدعي أمراً idempotent: تحقق هوية الكابتن والالتزام الساري وعدم الإلغاء/التعارض، ثم إنشاء الإسناد وتعبئة activated_assignment_id وتسجيل الحدث ونقل الطلب إلى heading_to_pickup في معاملة واحدة.
- بعد البداية: وصلت للمتجر -> تم الاستلام دون رمز -> بدء التوصيل المنفصل -> تم التسليم.
- الموعد لا يبدأ الرحلة تلقائياً. تغيير الموعد بعد التأكيد وحد البدء المبكر وعدم الحضور/التأخير تبقى تفاصيل سياسة مفتوحة، ولا نعيد اعتماد مؤقتات 30 دقيقة/ساعة كقرار جديد.
- يمنع تفعيل الالتزام مرتين، ولا تمسح الالتزامات القديمة عند الاستبدال/الإلغاء. مستقبل واحد أو أكثر لا يساوي رحلات نشطة متعددة.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `order_id` | `orders.orders(id)` | False | False |
| `captain_user_id` | `accounts.captains(user_id)` | False | False |
| `confirmed_by_user_id` | `auth.users(id)` | False | False |
| `activated_assignment_id` | `orders.order_assignments(id)` | True | False |

## dispatch.settings

التحكم العام بالتوزيع

C# type `DispatchSetting` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `smallint` | `Id: short` | No | PK؛ صف واحد، القيمة 1 | إعداد التوزيع العام. |
| `public_dispatch_enabled` | `boolean` | `PublicDispatchEnabled: bool` | No | قرار أدمن؛ لا افتراض لقيمته الابتدائية | مفتاح Broadcast ON/OFF. |
| `initial_radius_m` | `integer` | `InitialRadiusM: int` | No | القيمة المطلوبة حالياً 3000 | نصف قطر البداية حول نقطة استلام المتجر. |
| `maximum_radius_m` | `integer` | `MaximumRadiusM: int` | No | القيمة المطلوبة حالياً 10000 | الحد الأقصى للتوزيع التلقائي. |
| `batch_size` | `integer` | `BatchSize: int` | No | CHECK >0؛ خط الأساس السابق 3 | عدد الكباتن الجدد في الدفعة. |
| `batch_window_seconds` | `integer` | `BatchWindowSeconds: int` | No | CHECK >0؛ خط الأساس السابق 60 | زمن انتظار الدفعة، مع فصل سياسة صلاحية العرض نفسه. |
| `policy_revision` | `bigint` | `PolicyRevision: long` | No | CHECK >0؛ يزيد عند التعديل | منع عامل توزيع قديم من تطبيق سياسة سُحبت. |
| `updated_at` | `timestamptz` | `UpdatedAt: DateTimeOffset` | No | وقت السيرفر | آخر تغيير. |
| `updated_by_user_id` | `uuid` | `UpdatedByUserId: Guid` | No | FK -> auth.users.id | الأدمن المسؤول. |

### Table notes

- المؤكد الأحدث: البداية 3km، النهاية 10km، دفعات صغيرة، ثم Admin يدوي؛ لا مرحلة لجميع كباتن المحافظة.
- 3 كباتن/60 ثانية خط أساس سابق جرى اقتراح الاحتفاظ به، وليس اعتماداً جديداً لعدد الجولات أو العدد الإجمالي للمستلمين.
- التدرج 3/6/8/10 كان اقتراحاً فقط ولم يؤكده صاحب المشروع؛ لا تثبته في قاعدة البيانات كسياسة نهائية.
- OFF يسحب العروض العامة غير المقبولة ويوقف الدفعات اللاحقة دون مس العمل المقبول. ON لا يعيد تلقائياً الطلبات المنتظرة يدوياً.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `updated_by_user_id` | `auth.users(id)` | False | False |

## dispatch.attempts

محاولة توزيع تلقائي لطلب

C# type `DispatchAttempt` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف المحاولة. |
| `order_id` | `uuid` | `OrderId: Guid` | No | FK -> orders.orders.id | الطلب الجاري توزيعه. |
| `policy_revision` | `bigint` | `PolicyRevision: long` | No | نسخة إعداد التشغيل | السياسة التي بدأت بها المحاولة. |
| `status` | `text` | `Status: string` | No | أسماء تقنية مقترحة؛ لا ينشئ حالة طلب جديدة | جارٍ/مقبول/مستنفد/مسحوب؛ القيم النهائية ضمن عقد التنفيذ. |
| `started_at` | `timestamptz` | `StartedAt: DateTimeOffset` | No | وقت السيرفر | البداية. |
| `ended_at` | `timestamptz` | `EndedAt: DateTimeOffset?` | Yes | عند الانتهاء | النهاية. |
| `manual_handoff_at` | `timestamptz` | `ManualHandoffAt: DateTimeOffset?` | Yes | عند التحويل للأدمن | دخول الطابور اليدوي، وليس إسناد كابتن تلقائياً. |
| `end_reason` | `text` | `EndReason: string?` | Yes | سبب التشغيل | قبول، استنفاد أو إيقاف Broadcast مثلاً. |

### Table notes

- محاولة عاملة واحدة للطلب. استئناف محاولات جديدة لا يحصل بصمت للطلبات التي أصبحت يدوية.
- تحفظ المواعيد/الحالة في PostgreSQL ويستعيد Worker العمل المستحق بعد إعادة التشغيل.
- عدد الدفعات/مدة المحاولة الكلية/سياسة إعادة العرض لم تحسم.
- رقم policy_revision وحده لا يعيد بناء إعدادات قديمة إذا استبدلت؛ تصميم حفظ لقطة السياسة أو نسخها ما زال مفتوحاً، ولم تضف R3 جدولاً أو حقلاً لهذا القرار.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `order_id` | `orders.orders(id)` | False | False |

## dispatch.batches

الدفعات والنطاقات الفعلية

C# type `DispatchBatch` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف الدفعة. |
| `attempt_id` | `uuid` | `AttemptId: Guid` | No | FK -> dispatch.attempts.id | محاولة التوزيع. |
| `batch_number` | `integer` | `BatchNumber: int` | No | CHECK >0؛ UNIQUE مع attempt_id | ترتيب الدفعة، دون افتراض 3 جولات فقط. |
| `radius_m` | `integer` | `RadiusM: int` | No | موجب ولا يتجاوز 10000 للتوزيع التلقائي | نصف القطر المستخدم فعلياً. |
| `opened_at` | `timestamptz` | `OpenedAt: DateTimeOffset` | No | وقت السيرفر | بداية إرسال هذه الدفعة. |
| `window_ends_at` | `timestamptz` | `WindowEndsAt: DateTimeOffset` | No | CHECK > opened_at | موعد تقدم العامل؛ ليس بالضرورة انتهاء جميع العروض السابقة. |
| `closed_at` | `timestamptz` | `ClosedAt: DateTimeOffset?` | Yes | عند إغلاق الدفعة | نهاية عمل الدفعة. |

### Table notes

- أول نطاق يبدأ 3000m. النطاقات الوسيطة وعدد الدفعات داخل كل نطاق ما زالت مفتوحة.
- عدد المستلمين يضبط حسب batch_size؛ توسيع النطاق لا يعني إرسالاً جماعياً لكل من فيه.
- لا يُعدّ إغلاق نافذة الدفعة قراراً ضمنياً بشأن انتهاء عروض سابقة؛ تلك السياسة تحتاج حسمًا.
- R4 R3-FIX (uq_dispatch_batch_attempt_number): UNIQUE (attempt_id, batch_number). R3 already intended a composite key; the drawing must not show uniqueness on a single component.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `attempt_id` | `dispatch.attempts(id)` | False | False |

## dispatch.order_offers

العرض الموجه لكابتن مؤهل

C# type `OrderOffer` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف العرض الذي يستخدمه أمر القبول. |
| `order_id` | `uuid` | `OrderId: Guid` | No | FK -> orders.orders.id | الطلب؛ المتجر المصدر يستخرج من الطلب. |
| `captain_user_id` | `uuid` | `CaptainUserId: Guid` | No | FK -> accounts.captains.user_id | الكابتن المستلم. |
| `batch_id` | `uuid` | `BatchId: Guid?` | Yes | FK -> dispatch.batches.id | موجود للعروض العامة؛ قد يغيب للعرض الخاص. |
| `offer_mode` | `text` | `OfferMode: string` | No | public_dispatch / admin_private حالياً | المطعم الذي يختار كابتناً بنفسه ما زال قراراً مفتوحاً. |
| `status` | `text` | `Status: string` | No | قيم تقنية: open/accepted/expired/withdrawn؛ declined للتاريخ المدعوم | حالة العرض التي يقررها السيرفر. |
| `created_at` | `timestamptz` | `CreatedAt: DateTimeOffset` | No | وقت السيرفر | وقت تقديم العرض. |
| `expires_at` | `timestamptz` | `ExpiresAt: DateTimeOffset` | No | CHECK > created_at | الموعد النهائي الفعلي للقبول حسب السياسة التي ستعتمد. |
| `responded_at` | `timestamptz` | `RespondedAt: DateTimeOffset?` | Yes | عند رد مؤكد | وقت القبول أو رفض قديم محفوظ. |
| `withdrawn_at` | `timestamptz` | `WithdrawnAt: DateTimeOffset?` | Yes | عند سحب العرض | قبول شخص آخر أو قرار إيقاف عام. |

### Table notes

- العرض ليس إسناداً. أول قبول صحيح ذرياً ينشئ/يؤكد الإسناد ويبطل العروض المنافسة.
- فحص الأهلية والانتهاء ووجود طلب جارٍ يعاد عند القبول في السيرفر.
- لا تكرار للعرض نفسه على كابتن داخل محاولة التوزيع؛ مفاتيح منع التكرار النهائية مرتبطة بقرار إعادة المحاولة المفتوح.
- واجهتا Home ونافذة الطلب الجديد بلا زر رفض الآن. السجل القديم أو عقد decline غير المستخدم لا يمحيان تلقائياً.
- إغلاق الورقة أو الضغط على لاحقاً لا ينشئ رفضاً ولا إلغاءً ولا قبولاً.
- العرض الخاص من الأدمن لكابتن واحد مدته السابقة دقيقتان؛ الفشل/الانتهاء يعيده للأدمن دون cascade تلقائي.
- لا نفترض أن المتجر يملك صلاحية اختيار كابتن مباشرة؛ هذا السؤال لم يجب عنه بعد.
- لا تخزن تفاصيل العميل الشخصية في حمولة عامة/Push؛ تعرض للكابتن المعني عبر القراءة المصرح بها.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `order_id` | `orders.orders(id)` | False | False |
| `captain_user_id` | `accounts.captains(user_id)` | False | False |
| `batch_id` | `dispatch.batches(id)` | True | False |

## finance.wallets

محفظة الكابتن

C# type `Wallet` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف المحفظة. |
| `captain_user_id` | `uuid` | `CaptainUserId: Guid` | No | UNIQUE؛ FK -> accounts.captains.user_id | محفظة واحدة لكل كابتن. |
| `balance_fils` | `bigint` | `BalanceFils: long` | No | قيمة مالية؛ قد تكون سالبة | الرصيد الحالي، مطابق لحركات السجل ضمن نفس المعاملة. |
| `created_at` | `timestamptz` | `CreatedAt: DateTimeOffset` | No | وقت السيرفر | وقت الإنشاء. |
| `updated_at` | `timestamptz` | `UpdatedAt: DateTimeOffset` | No | وقت السيرفر | وقت آخر حركة. |

### Table notes

- لا حقول held_balance أو reserved_commission أو available_after_hold؛ حجز العمولة أُلغي نهائياً.
- لا يفرض CHECK عام balance<=5000 على كل الحالات: السقف 5000 فلس يطبق على الرصيد الناتج عن شحن جديد، ولا يعيد كتابة أرصدة تاريخية فوق السقف.
- لا يفرض CHECK balance>=-1000 لأن نقطة تطبيق الحد السلبي بعد إلغاء الحجز لم تحسم.
- الرصيد الحالي ملخص يحفظ متسقاً مع Ledger؛ لا يحسب داخل Flutter ولا يقص إلى حدود العرض.
- الرصيد الابتدائي لا ينشأ من قيمة Demo؛ أي رصيد افتتاحي حقيقي يحتاج قيداً مالياً موثقاً.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `captain_user_id` | `accounts.captains(user_id)` | False | True |

## finance.wallet_recharges

شحن خارجي تحقّق منه الأدمن

C# type `WalletRecharge` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف إثبات الشحن المؤكد. |
| `wallet_id` | `uuid` | `WalletId: Guid` | No | FK -> finance.wallets.id | المحفظة المستفيدة. |
| `amount_fils` | `bigint` | `AmountFils: long` | No | CHECK >0 | قيمة الشحن بالفلس؛ ليست محدودة وحدها بـ5000. |
| `transfer_method` | `text` | `TransferMethod: string` | No | نوع وسيلة التحويل الخارجي المعتمدة | CliQ/بنك/محفظة خارجية وفق التنفيذ. |
| `external_reference` | `text` | `ExternalReference: string?` | Yes | صيغة/تفرد المرجع يحتاجان استكمالاً | المرجع الخارجي الذي تحقق منه الأدمن. |
| `confirmed_by_user_id` | `uuid` | `ConfirmedByUserId: Guid` | No | FK -> auth.users.id | الأدمن الذي أكد الاستلام. |
| `confirmed_at` | `timestamptz` | `ConfirmedAt: DateTimeOffset` | No | وقت السيرفر | وقت اعتماد الشحن. |

### Table notes

- لا يوجد طلب شحن أو دفع من واجهة الكابتن؛ هذا سجل Admin بعد التحقق الخارجي.
- ينشئ السجل وقيد recharge_credit ويحدّث الرصيد في معاملة واحدة، مع منع تكرار نفس العملية.
- مثال: رصيد -1000 + شحن 6000 = 5000 مسموح وفق القواعد الأخرى؛ رصيد 4000 + 1001 مرفوض.
- منع تسجيل الحوالة الخارجية نفسها كعمليتين مختلفتين يحتاج مرجعاً خارجياً وقاعدة تفرد موثوقة؛ المفتاح العشوائي وحده لا يثبت عدم تكرار الحوالة.
- وجود السجل في القاعدة لا يعيد سجل الشحن إلى واجهة الكابتن التي تعرض الخصومات فقط.
- R3: نافذة الشحن من صف الكابتن تستخدم نفس معاملة الشحن والمراجعة والتأكيد المستخدمة من صفحة المحافظ؛ لا سجل شحن موازٍ لكل مدخل واجهة.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `wallet_id` | `finance.wallets(id)` | False | False |
| `confirmed_by_user_id` | `auth.users(id)` | False | False |

## finance.wallet_entries

سجل الحركات المالية غير القابل لإعادة الكتابة

C# type `WalletEntry` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف الحركة المالية. |
| `wallet_id` | `uuid` | `WalletId: Guid` | No | FK -> finance.wallets.id | المحفظة. |
| `entry_type` | `text` | `EntryType: string` | No | recharge_credit / commission_debit / manual_adjustment | نوع الحركة؛ لا نوع حجز عمولة جديد. |
| `delta_fils` | `bigint` | `DeltaFils: long` | No | شحن >0؛ عمولة <=0؛ تعديل يدوي !=0 | التغير في الرصيد بالفلس؛ لا نحول عمولة صفر إلى خصم غير صفري. |
| `order_id` | `uuid` | `OrderId: Guid?` | Yes | FK -> orders.orders.id | مطلوب لعمولة إتمام طلب. |
| `recharge_id` | `uuid` | `RechargeId: Guid?` | Yes | FK -> finance.wallet_recharges.id | مطلوب لقيد الشحن المؤكد. |
| `financial_effect_id` | `uuid` | `FinancialEffectId: Guid` | No | UNIQUE | هوية مالية ثابتة لمنع تكرار الأثر. |
| `actor_user_id` | `uuid` | `ActorUserId: Guid?` | Yes | FK -> auth.users.id | الأدمن/المنفذ؛ NULL لخصم النظام المؤكد. |
| `created_at` | `timestamptz` | `CreatedAt: DateTimeOffset` | No | وقت السيرفر | وقت القيد. |
| `reason` | `text` | `Reason: string?` | Yes | مطلوب للتعديل اليدوي وفق العقد | توضيح التصحيح أو التسوية المدققة. |

### Table notes

- Append-only؛ التصحيح المالي قيد جديد موثق، لا UPDATE للمبلغ القديم ولا DELETE للدليل المالي.
- يمنع تكرار commission_debit لنفس order_id بقيد فريد مشروط مناسب إضافةً إلى financial_effect_id.
- عمولة التسليم تساوي سالب commission_amount_fils_snapshot؛ لا يحسبها التطبيق من نسبة حية.
- إذا كان مبلغ العمولة المثبت صفراً، يسمح التمثيل المقترح بأثر صفري دون إنقاص الرصيد؛ يراجع عقد سجل العرض ولا نخترع خصماً أدنى.
- ينفذ الخصم مرة عند إتمام التسليم فقط؛ القبول والاستلام وبدء التوصيل لا تخصم.
- على إعادة الإسناد يشحن فقط حساب الكابتن الذي أكمل التسليم، وتسويات الأدمن منفصلة ومدققة.
- القيد recharge_credit يرتبط بسجل شحن واحد، مع قيد يمنع قيدي شحن لنفس recharge_id.
- واجهة الخصومات تقرأ commission_debit للكابتن، ضمن نافذة العرض السابقة 7 أيام؛ القاعدة لا تحذف السجلات الأقدم.
- استعلام السجل يربط الطلب للحصول على اسم المتجر والمنطقة، دون إعادة نسخهما في كل قيد إلا إذا أثبت تصميم التاريخ الحاجة.
- R4 E9 (ck_wallet_entries_kind_details): CHECK ((entry_type = 'commission_debit' AND order_id IS NOT NULL AND delta_fils <= 0) OR (entry_type = 'recharge_credit' AND recharge_id IS NOT NULL AND delta_fils > 0) OR (entry_type = 'manual_adjustment' AND actor_user_id IS NOT NULL AND NULLIF(btrim(reason), '') IS NOT NULL AND delta_fils <> 0)). Recorded manual entries need actor and reason; this does not authorize an adjustment endpoint. One unpartitioned ledger preserves global uniqueness.
- R4 E9 (uq_wallet_order_commission): UNIQUE INDEX (order_id) WHERE entry_type = 'commission_debit'. 
- R4 E9 (uq_wallet_recharge_credit): UNIQUE INDEX (recharge_id) WHERE entry_type = 'recharge_credit'. 

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `wallet_id` | `finance.wallets(id)` | False | False |
| `order_id` | `orders.orders(id)` | True | False |
| `recharge_id` | `finance.wallet_recharges(id)` | True | False |
| `actor_user_id` | `auth.users(id)` | True | False |

## system.idempotency_records

منع تكرار الأوامر عند إعادة المحاولة

C# type `IdempotencyRecord` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف سجل العملية. |
| `actor_user_id` | `uuid` | `ActorUserId: Guid` | No | FK -> auth.users.id | المستخدم الذي أرسل الأمر. |
| `operation_key` | `text` | `OperationKey: string` | No | UNIQUE مع actor_user_id وcommand_type | المفتاح الذي يعاد نفسه لنفس محاولة العمل، وصيغته النهائية ضمن العقد. |
| `command_type` | `text` | `CommandType: string` | No | نوع أمر أعمال محدد | قبول/استلام/بدء/تسليم/شحن/تعديل، حسب العقد. |
| `target_order_id` | `uuid` | `TargetOrderId: Guid?` | Yes | FK -> orders.orders.id | الطلب إن كانت العملية تخص طلباً. |
| `request_fingerprint` | `text` | `RequestFingerprint: string` | No | بصمة مدخلات مطبعة لا تحوي كلمة مرور | رفض استخدام نفس المفتاح مع مدخلات مختلفة. |
| `processing_state` | `text` | `ProcessingState: string` | No | processing / completed قيم تقنية مقترحة | حالة المعالجة، لا حالة الطلب. |
| `created_at` | `timestamptz` | `CreatedAt: DateTimeOffset` | No | وقت السيرفر | بدء العملية. |
| `completed_at` | `timestamptz` | `CompletedAt: DateTimeOffset?` | Yes | عند حسم نتيجة الأمر | وقت حسم التنفيذ. |
| `response_code` | `smallint` | `ResponseCode: short?` | Yes | كود استجابة عند الحسم | إعادة النتيجة المناسبة للعميل. |
| `response_payload` | `jsonb` | `ResponsePayload: JsonDocument?` | Yes | نتيجة أعمال محدودة فقط | مثل معرف إيصال التسليم؛ لا Password/Token/نسخة ملف عميل. |

### Table notes

- UNIQUE(actor_user_id, command_type, operation_key) مع فحص fingerprint وتنفيذ ذري تحت التزامن.
- انقطاع الرد لا يعني فشل الأثر ولا نجاحه؛ lookup/إعادة المحاولة بالمفتاح نفسه يصالحان النتيجة.
- مدة الاحتفاظ والتنظيف تحتاج عقداً؛ لا يجوز تنظيف سجل العملية بما يسمح بإعادة خصم تاريخي، لذلك قيد الأثر المالي مستقل ودائم وفق سياسة السجل.
- لا تستعمل هذه الآلية لتخزين ردود Auth المحتوية على توكنات خام.
- R3: إنشاء حزمة المناطق أمر غير متعلق بطلب؛ target_order_id=NULL. actor + command_type + operation_key يربط النتيجة بالمدخلات المطَبّعة، والتأكيد المتكرر لا ينشئ الحزمة ثانية؛ لا جدول حزم دائم.
- R4 R3-FIX (uq_idempotency_actor_command_key): UNIQUE (actor_user_id, command_type, operation_key). R3 already intended a composite key; the drawing must not show uniqueness on a single component.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `actor_user_id` | `auth.users(id)` | False | False |
| `target_order_id` | `orders.orders(id)` | True | False |

## system.outbox_messages

إرسال أحداث الأعمال بعد حفظ العملية

C# type `OutboxMessage` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف الحدث الثابت. |
| `event_type` | `text` | `EventType: string` | No | عقد أحداث يحدد لاحقاً | نوع تغيير أعمال مؤكد. |
| `aggregate_id` | `uuid` | `AggregateId: Guid` | No | مرجع منطقي حسب event_type، وليس FK عاماً وهمياً | الطلب/المحفظة/الحساب المعني. |
| `payload` | `jsonb` | `Payload: JsonDocument` | No | حمولة محدودة ومصرح بها | بيانات إرسال التنبيه أو invalidation وفق العقد. |
| `created_at` | `timestamptz` | `CreatedAt: DateTimeOffset` | No | وقت السيرفر | يسجل داخل نفس معاملة العملية الأصلية. |
| `next_attempt_at` | `timestamptz` | `NextAttemptAt: DateTimeOffset` | No | موعد المحاولة المستحقة | خدمة خلفية تستعيد العمل بعد إعادة التشغيل. |
| `attempt_count` | `integer` | `AttemptCount: int` | No | DEFAULT 0؛ CHECK >=0 | عدد محاولات الإرسال. |
| `processed_at` | `timestamptz` | `ProcessedAt: DateTimeOffset?` | Yes | عند نجاح التسليم للوجهة المقصودة | ليس إثبات أن المستخدم شاهد Push. |
| `lease_until` | `timestamptz` | `LeaseUntil: DateTimeOffset?` | Yes | اختيار تقني للعامل؛ عقد القفل يحدد بالتنفيذ | منع عاملين من معالجة نفس الصف دون تنسيق. |
| `lease_token` | `uuid` | `LeaseToken: Guid?` | Yes | مرتبط بـ lease_until [E7] | هوية حجز لكل محاولة؛ لا يُسجّل نجاح أو إعادة جدولة بتوكن قديم. |
| `last_error_code` | `text` | `LastErrorCode: string?` | Yes | كود منقح بلا بيانات شخصية/أسرار | التشخيص دون تخزين استجابة حساسة. |

### Table notes

- للأحداث المهمة مثل الإسناد والتسليم والعمولة/الإدارة، وليس لكل عينة GPS.
- التنفيذ قد يعيد الإرسال؛ المستهلكون يتعاملون مع التكرار. لا يدعي النظام ضمان مشاهدة الإشعار.
- معلومات العميل الشخصية لا تدخل Push. SignalR/Push لا يستبدلان قراءة حالة الطلب من السيرفر.
- لا ينشئ Outbox شاشة سجل إشعارات ألغيت.
- R4 E7 (ck_outbox_lease_pair): CHECK ((lease_token IS NULL) = (lease_until IS NULL)). 
- R4 E7 (ix_outbox_pending_due): INDEX (next_attempt_at, id) WHERE processed_at IS NULL. Claim only due unfinished rows without an active lease. Clear both fields on success or retry after matching the current token.

## system.audit_events

تدقيق إجراءات الإدارة والأمان

C# type `AuditEvent` · entity

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `id` | `uuid` | `Id: Guid` | No | PK | معرف حدث التدقيق. |
| `actor_user_id` | `uuid` | `ActorUserId: Guid?` | Yes | FK -> auth.users.id | منفذ الإجراء؛ قد يكون NULL لحدث نظام/محاولة دخول مجهولة. |
| `subject_user_id` | `uuid` | `SubjectUserId: Guid?` | Yes | FK -> auth.users.id | الحساب المتأثر إن وجد. |
| `session_id` | `uuid` | `SessionId: Guid?` | Yes | FK -> auth.user_sessions.id | الجلسة المرتبطة إن وجدت. |
| `event_type` | `text` | `EventType: string` | No | عقد رموز يراجع لاحقاً | إنشاء/إيقاف حساب، تعديل صلاحية، إعداد عمولة أو إجراء إداري. |
| `resource_type` | `text` | `ResourceType: string?` | Yes | اسم نوع المورد | مورد غير مستخدم مثل إعداد عام. |
| `resource_id` | `text` | `ResourceId: string?` | Yes | مرجع منطقي بحسب النوع | لا ينشئ FK يشير لجداول مختلفة حسب القيمة. |
| `outcome` | `text` | `Outcome: string` | No | نجاح/رفض/فشل وفق العقد | النتيجة المدققة. |
| `occurred_at` | `timestamptz` | `OccurredAt: DateTimeOffset` | No | وقت السيرفر | وقت الحدث. |
| `reason` | `text` | `Reason: string?` | Yes | نص محدود ومنقح | سبب الإجراء دون أسرار أو نسخ بيانات شخصية. |
| `changes` | `jsonb` | `Changes: JsonDocument?` | Yes | حقول مسموحة محدودة بلا أسرار | قبل/بعد تعديلات الإدارة مثل admin_rating؛ لا كلمات مرور أو توكنات أو محتوى WhatsApp. |

### Table notes

- هذا هو سجل التدقيق المشترك المقترح، بدلاً من تكرار جدول AuthAudit وآخر AdminAudit بلا حاجة.
- لا يخزن Password أو PasswordHash أو Access/Refresh Token أو كامل تفاصيل العميل.
- ليس بديلاً عن أحداث الطلب أو Wallet Ledger. سياسة الاحتفاظ/التعمية وتعارضها مع حذف الحساب تحتاج حسمًا.
- تعديل تقييم الأدمن يسجل captain_user_id كمرجع منطقي إلى الحساب، والمنفذ، والوقت، وchanges بقيمتي before/after. سجل التدقيق لا يصبح API عاماً للتاجر.
- R3: تغييرات المناطق والتفرعات وحزمة الإنشاء تستعمل actor_user_id/occurred_at/resource_type/resource_id/changes. معرف العملية للحزمة ارتباط منطقي لا FK إلى جدول حزم غير موجود. احفظ IDs المنشأة/الموجودة والحقول المسموحة؛ لا كلمات مرور أو نص ملاحظات الكابتن.
- تعديل الملاحظات الداخلية يمكن تدقيقه ببيان notes_changed دون نسخ محتواها. إعادة تعيين كلمة المرور تسجل حدوث العملية ونتيجتها فقط.

### Foreign keys and optionality

| Child columns | References | Optional | Child key unique |
|---|---|---|---|
| `actor_user_id` | `auth.users(id)` | True | False |
| `subject_user_id` | `auth.users(id)` | True | False |
| `session_id` | `auth.user_sessions(id)` | True | False |

## readmodels.captain_rating_summary

التقييم الحالي للكابتن

C# type `CaptainRatingSummary` · read model

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `captain_user_id` | `uuid` | `CaptainUserId: Guid` | No | مرجع -> accounts.captains.user_id | صاحب التقييم. |
| `rating_value` | `numeric` | `RatingValue: decimal?` | Yes | مرجع -> accounts.captains.admin_rating | تقييم الأدمن الحالي من خمسة؛ NULL بلا تقييم. |
| `rated_at` | `timestamptz` | `RatedAt: DateTimeOffset?` | Yes | مرجع -> accounts.captains.rated_at | آخر تقييم؛ لا يعرض هوية الأدمن للتاجر/الكابتن. |

### Table notes

- المصدر accounts.captains.admin_rating؛ لا average_rating أو ratings_count أو تجميع آراء في النسخة الأولى.
- الكابتن يرى النجوم والقيمة من خمسة، ويظهر غياب التقييم بوضوح. العرض لا يحسب قيمة مختلفة عن السيرفر.
- تغيير التقييم للأدمن وحده مع التدقيق. سجل التقييمات من audit_events عند حاجة الإدارة؛ لا جدول حقائق خاماً جديداً بلا حاجة.

## readmodels.captain_delivery_statistics

الإحصاءات منذ بدء عمل الكابتن

C# type `CaptainDeliveryStatistics` · read model

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `captain_user_id` | `uuid` | `CaptainUserId: Guid` | No | مرجع -> accounts.captains.user_id | الكابتن. |
| `delivered_orders_count` | `bigint` | `DeliveredOrdersCount: long` | No | >=0؛ ناتج تجميع موثوق | جميع الطلبات المسلمة التي أكملها منذ بدء العمل. |
| `earnings_fils` | `bigint` | `EarningsFils: long?` | Yes | صافي أجور الطلبات المسلمة ناقص عمولتها المثبتة؛ NULL إذا نقصت لقطات لازمة | مجموع delivery_fee_fils - commission_amount_fils_snapshot للطلبات التي أتمها الكابتن. |

### Table notes

- إجمالي منذ بدء العمل: delivered_orders_count لطلبات الكابتن التي أتمها، وearnings_fils صافي أجور التوصيل بعد العمولة المثبتة لكل طلب.
- تربط الطلبات بإسناد الكابتن الذي أتم التسليم؛ لا يحتسب طلب أعيد إسناده لكابتن لم يكمله، ولا تجمع الإسنادات المتعددة فتكرر الطلب.
- لا تستخدم نسبة العمولة الحالية لإعادة حساب طلب قديم. snapshot=NULL ليست عمولة صفر؛ يعاد الصافي غير متاح عند نقص بيانات لازمة حتى معالجة المصدر.
- الصافي هنا بعد عمولة شهم، وليس بعد الوقود والمصاريف الشخصية. الشحن ليس ربحاً، وثمن الوجبة الذي يمر بيد الكابتن ليس أجرة توصيل.
- لا تحصر الملخص بنافذة سجل الخصومات. معالجة إلغاء عملية مكتملة/عكسها المالي ما زالت تحتاج سياسة صريحة.

## readmodels.captain_completed_deliveries

سجل الرحلات وتفاصيل الطلب السابق

C# type `CaptainCompletedDelivery` · read model

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `order_id` | `uuid` | `OrderId: Guid` | No | مرجع -> orders.orders.id | الطلب المسلم. |
| `assignment_id` | `uuid` | `AssignmentId: Guid` | No | مرجع -> orders.order_assignments.id | إسناد الكابتن الذي أتم التسليم. |
| `captain_user_id` | `uuid` | `CaptainUserId: Guid` | No | مرجع -> accounts.captains.user_id | صاحب سجل الإكمال المصرح به. |
| `merchant_name` | `text` | `MerchantName: string` | No | من لقطة الطلب | اسم المتجر التاريخي. |
| `destination_area_name` | `text` | `DestinationAreaName: string` | No | من لقطة الطلب | منطقة العميل. |
| `customer_name` | `text` | `CustomerName: string?` | Yes | من الطلب؛ حسب سياسة الإتاحة/الاحتفاظ | اسم العميل الاختياري. |
| `customer_phone` | `varchar(10)` | `CustomerPhone: string?` | Yes | من الطلب؛ حسب سياسة الإتاحة/الاحتفاظ | هاتف العميل الاختياري. |
| `delivery_notes` | `text` | `DeliveryNotes: string?` | Yes | من الطلب | ملاحظات التسليم الاختيارية. |
| `delivery_fee_fils` | `bigint` | `DeliveryFeeFils: long` | No | من لقطة الطلب | أجرة التوصيل الكاملة، لا مبلغ الخصم. |
| `delivered_at` | `timestamptz` | `DeliveredAt: DateTimeOffset` | No | من الطلب المؤكد | وقت الإتمام. |

### Table notes

- READ MODEL/استعلام مقترح من الجداول الأصلية؛ لا جدول PreviousOrders ينسخ الطلب عند التسليم.
- صفحة تفاصيل كل طلب سابق تقرأ السجل الصحيح الخاص بالكابتن. فراغ الحقول الاختيارية يخفي صفوفها.
- لا تثبت إتاحة تاريخية غير محدودة لبيانات العميل؛ مدة الاحتفاظ/التعمية لا تزال مفتوحة.
- القراءة المرقمة/بالمؤشر تمنع تنزيل كل السجل دفعة واحدة، ولا تستدعي API تفاصيل لكل صف تلقائياً.

## readmodels.merchant_account_status

وجود حساب التاجر وحالته — قراءة إدارية

C# type `MerchantAccountStatus` · read model

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `merchant_id` | `uuid` | `MerchantId: Guid` | No | مرجع -> accounts.merchants.id | الفرع المستقل. |
| `user_id` | `uuid` | `UserId: Guid` | No | مرجع -> accounts.merchants.user_id | حساب الفرع الوحيد. |
| `merchant_is_active` | `boolean` | `MerchantIsActive: bool` | No | مرجع -> accounts.merchants.is_active | تفعيل الجهة التجارية. |
| `login_is_active` | `boolean` | `LoginIsActive: bool` | No | مرجع -> auth.users.is_active | تفعيل حساب الدخول؛ لا يضمن وحده صلاحية الجلسة أو غياب القفل. |
| `created_at` | `timestamptz` | `CreatedAt: DateTimeOffset` | No | مرجع -> accounts.merchants.created_at | وقت إنشاء الفرع. |
| `updated_at` | `timestamptz` | `UpdatedAt: DateTimeOffset` | No | مرجع -> accounts.merchants.updated_at | تعديل بيانات الفرع؛ ليس توقيتاً جامعاً لكل Auth. |

### Table notes

- قراءة إدارية لحساب واحد لكل فرع. أزيلت linked_accounts_count/has_login_account لأن وجود مرجع حساب غير NULL شرط إنشاء الفرع الناجح.
- التعطيل لا يعني أن الحساب غير موجود. الأدمن يدير نشاط الحساب والمتجر والجلسات؛ الحذف الفعلي يحتاج سياسة احتفاظ مستقلة.
- لا تعاد كلمة مرور أو Hash أو Token للإدارة أو التاجر.

## readmodels.merchant_order_history

قائمة طلبات المتجر الحالية والسابقة

C# type `MerchantOrderHistory` · read model

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `order_id` | `uuid` | `OrderId: Guid` | No | مرجع -> orders.orders.id | معرف الطلب الأصلي دون إنشاء MerchantOrderId جديد. |
| `merchant_id` | `uuid` | `MerchantId: Guid` | No | مرجع -> orders.orders.merchant_id | أساس فلترة الملكية في السيرفر. |
| `order_kind` | `text` | `OrderKind: string` | No | مرجع -> orders.orders.order_kind | فوري أو مؤجل؛ ليس حالة نجاح/فشل. |
| `status` | `text` | `Status: string` | No | مرجع -> orders.orders.status | الحالة الحالية ضمن الحالات المعتمدة. |
| `destination_area_id` | `uuid` | `DestinationAreaId: Guid` | No | مرجع -> orders.orders.destination_area_id | منطقة التسليم. |
| `destination_area_name` | `text` | `DestinationAreaName: string` | No | مرجع -> orders.orders.destination_area_name_snapshot | الاسم المحفوظ للطلب تاريخياً. |
| `delivery_fee_fils` | `bigint` | `DeliveryFeeFils: long` | No | مرجع -> orders.orders.delivery_fee_fils | الأجرة الكاملة دون خصم عمولة من قيمة التوصيل. |
| `scheduled_pickup_at` | `timestamptz` | `ScheduledPickupAt: DateTimeOffset?` | Yes | مرجع -> orders.orders.scheduled_pickup_at | موعد الطلب المؤجل، NULL للفوري. |
| `created_at` | `timestamptz` | `CreatedAt: DateTimeOffset` | No | مرجع -> orders.orders.created_at | الإنشاء؛ مع order_id لترتيب الصفحات بثبات. |
| `updated_at` | `timestamptz` | `UpdatedAt: DateTimeOffset` | No | مرجع -> orders.orders.updated_at | آخر تعديل للطلب. |
| `delivered_at` | `timestamptz` | `DeliveredAt: DateTimeOffset?` | Yes | مرجع -> orders.orders.delivered_at | التسليم الفعلي إذا تم. |
| `cancelled_at` | `timestamptz` | `CancelledAt: DateTimeOffset?` | Yes | مرجع -> orders.orders.cancelled_at | الإلغاء إذا تم. |
| `current_assignment_id` | `uuid` | `CurrentAssignmentId: Guid?` | Yes | مرجع -> orders.order_assignments.id | الإسناد الجاري فقط؛ NULL بعد إقفاله أو قبل وجوده. |
| `current_captain_first_name` | `text` | `CurrentCaptainFirstName: string?` | Yes | مشتق من الإسناد الجاري وuser_profiles | الاسم الأول للكابتن الجاري فقط وفق السياسة نفسها، ولا يظهر الهاتف أو GPS في سجل التاجر. |

### Table notes

- نفس المصدر يخدم تبويبات الفوري والمؤجل والجاري والسابق بفلاتر مناسبة، ولا توجد نسخة للطلب في كل تبويب.
- السجل يشمل الطلبات المسلمة والملغاة والمنتهية دون قبول عند طلبها بالفلاتر، وليس المسلمة فقط.
- الكابتن الذي أتم طلباً سابقاً يستخرج من الإسناد النهائي المرتبط بحدث التسليم، لا من current_assignment_id الذي يصبح NULL بعد النهاية. لا يعرض كابتن مجدول مستقبلي على أنه كابتن تنفيذ جارٍ.
- تفاصيل طلب واحد تستكمل من orders: اسم/هاتف العميل والملاحظات الاختيارية، منطقة التسليم، الأجرة، لقطة المتجر/الاستلام والمراحل المسموح عرضها؛ لا نجلب هذه التفاصيل لكل صف مقدماً.
- ترقيم Keyset مقترح بالزوج (created_at, order_id) وبحد حجم صفحة؛ لا شرط COUNT شامل مع كل تحديث ولا تحميل كل السجل مرة واحدة.
- يحتوي اسم العميل/هاتفه في التفاصيل بحسب سياسة الاحتفاظ والتفويض؛ لا تعرض أسباب تدقيق داخلية أو أثر محفظة الكابتن للتاجر.
- سياسة تقليل بيانات الكابتن تطبق على كل واجهات Merchant، وليس صفحة الخريطة وحدها: اسم أول فقط، لا هاتف ولا اسم كامل ولا GPS في تفاصيل طلب مكتمل أو سجل الطلبات.

## readmodels.merchant_current_order_tracking

متابعة الطلب الجاري وموقع الكابتن المسموح

C# type `MerchantCurrentOrderTracking` · read model

| Column | SQL type | C# property and type | Nullable | Constraint / semantics | Description |
|---|---|---|---|---|---|
| `order_id` | `uuid` | `OrderId: Guid` | No | مرجع -> orders.orders.id | الطلب الذي يملكه المتجر المخول. |
| `merchant_id` | `uuid` | `MerchantId: Guid` | No | مرجع -> orders.orders.merchant_id | تفويض الملكية؛ لا يؤخذ كدليل من المتصفح وحده. |
| `order_kind` | `text` | `OrderKind: string` | No | مرجع -> orders.orders.order_kind | فوري/مؤجل. |
| `order_status` | `text` | `OrderStatus: string` | No | مرجع -> orders.orders.status | الحالة الحالية، مستقلة عن صلاحية إشارة GPS. |
| `assignment_id` | `uuid` | `AssignmentId: Guid?` | Yes | مرجع -> orders.order_assignments.id | الإسناد الجاري؛ لا يملأ من التزام مؤجل لم يفعل بعد. |
| `captain_first_name` | `text` | `CaptainFirstName: string?` | Yes | مشتق من user_profiles وفق تفويض العرض | الاسم الأول للكابتن المخول فقط؛ لا اسم كامل أو هاتف في واجهة التاجر. |
| `pickup_point` | `geography(Point,4326)` | `PickupPoint: GeoPoint` | No | مرجع -> orders.orders.pickup_point_snapshot | موقع المتجر الذي أنشئ عليه هذا الطلب. |
| `destination_area_name` | `text` | `DestinationAreaName: string` | No | مرجع -> orders.orders.destination_area_name_snapshot | المنطقة، وليست نقطة GPS للعميل. |
| `captain_position` | `geography(Point,4326)` | `CaptainPosition: GeoPoint?` | Yes | مشتق من tracking.captain_latest_locations.position | آخر موقع معروف مسموح عرضه؛ لا نسخة جديدة تحفظ لكل تاجر أو طلب. |
| `accuracy_m` | `double precision` | `AccuracyM: double?` | Yes | مشتق؛ finite >=0 | دقة العينة المعروضة؛ لا يختلق رقم عند غيابها. |
| `location_captured_at` | `timestamptz` | `LocationCapturedAt: DateTimeOffset?` | Yes | مشتق من captured_at | وقت أخذ GPS من الجهاز. |
| `location_received_at` | `timestamptz` | `LocationReceivedAt: DateTimeOffset?` | Yes | مشتق من received_at | وقت قبول السيرفر للعينة، ولا يتجدد بمجرد فتح الخريطة. |
| `location_revision` | `text` | `LocationRevision: string?` | Yes | مؤشر مشتق مبهم للعينة والإسناد | منع تكرار/خلط تحديثات الموقع؛ ليس SessionId أو Token أو عموداً مادياً معتمداً. |
| `is_location_stale` | `boolean` | `IsLocationStale: bool?` | Yes | مشتق وقت القراءة حسب نافذة الصلاحية | NULL مع عدم وجود عينة؛ true إذا تقادمت؛ لا يحفظ كحقيقة دائمة. |
| `tracking_state` | `text` | `TrackingState: string` | No | قيم عرض مقترحة؛ ليست حالات Order جديدة | waiting_assignment / not_started / live / stale / unavailable / hidden_after_pickup / finished. |
| `snapshot_at` | `timestamptz` | `SnapshotAt: DateTimeOffset` | No | وقت تجميع استجابة السيرفر | مرجع حساب العمر؛ لا يعني أن الموقع نفسه حديث. |

### Table notes

- سياسة خصوصية R2 بتفويض صاحب المشروع: التاجر يرى طلب فرعه فقط، والاسم الأول للكابتن المسؤول، وحالة الطلب.
- الموقع الدقيق متاح فقط أثناء رحلة الاستلام: إسناد فعلي جارٍ وطلب accepted/heading_to_pickup، بما فيها فترة الوصول قبل تم الاستلام. لا موقع لمجرد الالتزام المؤجل.
- عند تم الاستلام picked_up يوقف اشتراك موقع التاجر وتصبح جميع حقول الموقع والدقة والأوقات والمؤشر والتقادم NULL. تستمر حالات بدء التوصيل والتسليم دون GPS العميل/الكابتن للتاجر.
- عند الإلغاء أو التسليم أو إعادة الإسناد أو تعطيل الحساب/سحب التفويض يوقف البث القديم فوراً، ويتحقق السيرفر من صلاحية الإرسال؛ اسم Group ليس إذناً.
- هاتف الكابتن ومعرف جلسة Auth ومحفظته وتحركاته الأخرى غير موجودة في Merchant response. التواصل عند الحاجة عبر الإدارة في النسخة الأولى؛ لا نضيف خدمة أرقام وسيطة مدفوعة.
- إعادة الاتصال تعيد فحص التفويض وSnapshot حديثاً؛ أي رسالة لإسناد قديم تهمل. لا يعاد عرض موقع سبق حجبه من cache قديم.
- المصدر: merchants.user_id -> orders -> الإسناد الجاري -> captain_latest_locations. الموقع يقبل مرة واحدة ويعاد استخدامه؛ لا حفظ لكل تاجر ولا polling كل ثانية.
- الإتاحة/التتبع للأدمن موضوع تفويض مستقل؛ هذا المنع يخص التاجر ولا يوقف GPS اللازم للرحلة. لا أرشيف مسارات كامل في الإصدار الأول.
