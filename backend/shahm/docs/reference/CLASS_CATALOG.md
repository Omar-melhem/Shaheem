# SHAHM backend class catalog

R4.1 editable system design; approved behavior retained; candidates shown separately.

440 declared types. Framework contracts are selected integration surfaces; vendor internals and compiler-generated types are outside this application design.

Properties use C# types; operations are UML signatures. Infrastructure adapters repeat interface operations for full catalog visibility. Constructors, trivial generated accessors and compiler-generated members are not separately modeled.

## Index

**Shared**: [GeoPoint](#geopoint), [Money](#money), [OperationContext](#operationcontext), [PageQuery](#pagequery), [PageResult<T>](#pageresultt), [EmptyRequest](#emptyrequest), [ResourceIdRequest](#resourceidrequest), [ChangeReceipt](#changereceipt), [OperationError](#operationerror), [DomainRuleException](#domainruleexception), [RequestValidator](#requestvalidator), [ContractValidationFilter](#contractvalidationfilter)

**Identity**: [ApplicationUser](#applicationuser), [ApplicationRole](#applicationrole), [ApplicationUserRole](#applicationuserrole), [UserSession](#usersession), [RefreshToken](#refreshtoken), [UserProfile](#userprofile), [PushRegistration](#pushregistration), [LoginRequest](#loginrequest), [RefreshRequest](#refreshrequest), [TokenResponse](#tokenresponse), [MeDto](#medto), [PushRegistrationRequest](#pushregistrationrequest), [DeletionRequestDto](#deletionrequestdto), [AuthController](#authcontroller), [IdentityService](#identityservice), [IIdentityGateway](#iidentitygateway), [ISessionStore](#isessionstore), [ITokenIssuer](#itokenissuer), [ISessionLifetimePolicy](#isessionlifetimepolicy), [IUsernameReservationStore](#iusernamereservationstore), [SessionValidator](#sessionvalidator), [EfSessionStore](#efsessionstore), [IdentityGateway](#identitygateway), [JwtTokenIssuer](#jwttokenissuer), [ConfiguredSessionLifetimePolicy](#configuredsessionlifetimepolicy), [EfUsernameReservationStore](#efusernamereservationstore), [UsernameReservation](#usernamereservation), [SessionHubFilter](#sessionhubfilter), [ActiveSessionMiddleware](#activesessionmiddleware), [OperationContextFactory](#operationcontextfactory), [RoleAuthorizationHandler](#roleauthorizationhandler), [RoleRequirement](#rolerequirement), [JwtOptions](#jwtoptions), [SessionPolicyOptions](#sessionpolicyoptions), [ApplicationUserConfiguration](#applicationuserconfiguration), [ApplicationRoleConfiguration](#applicationroleconfiguration), [ApplicationUserRoleConfiguration](#applicationuserroleconfiguration), [UserSessionConfiguration](#usersessionconfiguration), [RefreshTokenConfiguration](#refreshtokenconfiguration), [UserProfileConfiguration](#userprofileconfiguration), [PushRegistrationConfiguration](#pushregistrationconfiguration), [UsernameReservationConfiguration](#usernamereservationconfiguration), [IActiveSessionReader](#iactivesessionreader), [ActiveSessionReader](#activesessionreader), [ISessionLifecycle](#isessionlifecycle), [SessionLifecycle](#sessionlifecycle), [SessionPushTarget](#sessionpushtarget), [ResetPasswordHandler](#resetpasswordhandler), [IdentityProfileFacts](#identityprofilefacts), [IIdentityProfileStore](#iidentityprofilestore), [EfIdentityProfileStore](#efidentityprofilestore), [IIdentityProfileWriter](#iidentityprofilewriter), [IdentityProfileWriter](#identityprofilewriter), [IIdentityProfileReader](#iidentityprofilereader), [IdentityProfileReader](#identityprofilereader), [ActiveCaptainSession](#activecaptainsession)

**Accounts**: [Merchant](#merchant), [MerchantPickupLocation](#merchantpickuplocation), [Captain](#captain), [CreateCaptainRequest](#createcaptainrequest), [CaptainProfileRequest](#captainprofilerequest), [PasswordResetRequest](#passwordresetrequest), [SetAccountStatusRequest](#setaccountstatusrequest), [CaptainRatingRequest](#captainratingrequest), [AdminCaptainDto](#admincaptaindto), [CaptainProfileDto](#captainprofiledto), [CaptainRatingDto](#captainratingdto), [CreateMerchantRequest](#createmerchantrequest), [MerchantProfileRequest](#merchantprofilerequest), [MerchantPickupRequest](#merchantpickuprequest), [AdminMerchantDto](#adminmerchantdto), [MerchantAccountDto](#merchantaccountdto), [PickupDto](#pickupdto), [AdminCaptainsController](#admincaptainscontroller), [AdminMerchantsController](#adminmerchantscontroller), [MerchantAccountController](#merchantaccountcontroller), [CaptainProfileController](#captainprofilecontroller), [IAccountStore](#iaccountstore), [EfAccountStore](#efaccountstore), [MerchantConfiguration](#merchantconfiguration), [MerchantPickupLocationConfiguration](#merchantpickuplocationconfiguration), [CaptainConfiguration](#captainconfiguration), [IMerchantOrderContextReader](#imerchantordercontextreader), [MerchantOrderContextReader](#merchantordercontextreader), [IAccountDispatchReader](#iaccountdispatchreader), [AccountDispatchReader](#accountdispatchreader), [MerchantOrderFacts](#merchantorderfacts), [CaptainAccountFacts](#captainaccountfacts), [IAccountQueries](#iaccountqueries), [EfAccountQueries](#efaccountqueries), [ListCaptainsHandler](#listcaptainshandler), [GetCaptainHandler](#getcaptainhandler), [CreateCaptainHandler](#createcaptainhandler), [UpdateCaptainHandler](#updatecaptainhandler), [SetCaptainRatingHandler](#setcaptainratinghandler), [SetAccountStatusHandler](#setaccountstatushandler), [ListMerchantsHandler](#listmerchantshandler), [GetMerchantHandler](#getmerchanthandler), [CreateMerchantHandler](#createmerchanthandler), [UpdateMerchantHandler](#updatemerchanthandler), [UpdatePickupHandler](#updatepickuphandler), [GetOwnMerchantHandler](#getownmerchanthandler), [GetOwnCaptainHandler](#getowncaptainhandler), [GetOwnRatingHandler](#getownratinghandler), [IMerchantOwnershipReader](#imerchantownershipreader), [MerchantOwnershipReader](#merchantownershipreader)

**Catalogue**: [Governorate](#governorate), [Area](#area), [MerchantCategory](#merchantcategory), [AreaHierarchyPolicy](#areahierarchypolicy), [ReferenceUpsertRequest](#referenceupsertrequest), [ReferenceDto](#referencedto), [AreaUpsertRequest](#areaupsertrequest), [AdminAreaDto](#adminareadto), [AreaBundleDraft](#areabundledraft), [AreaDraft](#areadraft), [SubdivisionDraft](#subdivisiondraft), [AreaBundlePlan](#areabundleplan), [AreaPlanItem](#areaplanitem), [CommitAreaBundleRequest](#commitareabundlerequest), [BundleReceipt](#bundlereceipt), [AdminCatalogueController](#admincataloguecontroller), [AdminAreasController](#adminareascontroller), [CatalogueService](#catalogueservice), [ICatalogueStore](#icataloguestore), [AreaBundlePlanner](#areabundleplanner), [EfCatalogueStore](#efcataloguestore), [GovernorateConfiguration](#governorateconfiguration), [AreaConfiguration](#areaconfiguration), [MerchantCategoryConfiguration](#merchantcategoryconfiguration), [IAreaCatalogueReader](#iareacataloguereader), [AreaCatalogueReader](#areacataloguereader), [AreaOrderability](#areaorderability), [ICatalogueQueries](#icataloguequeries), [EfCatalogueQueries](#efcataloguequeries)

**Pricing**: [MerchantAreaPrice](#merchantareaprice), [MerchantAreaCoverage](#merchantareacoverage), [MerchantAreaRequest](#merchantarearequest), [PriceRequest](#pricerequest), [CoverageRequest](#coveragerequest), [PricingRowDto](#pricingrowdto), [PricingCopyDraft](#pricingcopydraft), [PricingCopyPlan](#pricingcopyplan), [PriceChangeDto](#pricechangedto), [CommitPricingCopyRequest](#commitpricingcopyrequest), [DestinationDto](#destinationdto), [PricingController](#pricingcontroller), [PricingService](#pricingservice), [IPricingStore](#ipricingstore), [PricingCopyPlanner](#pricingcopyplanner), [EfPricingStore](#efpricingstore), [MerchantAreaPriceConfiguration](#merchantareapriceconfiguration), [MerchantAreaCoverageConfiguration](#merchantareacoverageconfiguration), [IDeliveryFeeQuote](#ideliveryfeequote), [DeliveryFeeQuote](#deliveryfeequote), [DeliveryFeeFacts](#deliveryfeefacts), [IPricingQueries](#ipricingqueries), [EfPricingQueries](#efpricingqueries)

**Orders**: [Order](#order), [OrderAssignment](#orderassignment), [OrderEvent](#orderevent), [ScheduledCommitment](#scheduledcommitment), [OrderTransitionPolicy](#ordertransitionpolicy), [OrderActionRequest](#orderactionrequest), [CreateOrderRequest](#createorderrequest), [CancelOrderRequest](#cancelorderrequest), [ConfirmCommitmentRequest](#confirmcommitmentrequest), [StartCommitmentRequest](#startcommitmentrequest), [OrderOutcomeDto](#orderoutcomedto), [DeliveryReceipt](#deliveryreceipt), [AssignmentDto](#assignmentdto), [OrderEventDto](#ordereventdto), [AdminOrderDto](#adminorderdto), [MerchantOrderDto](#merchantorderdto), [CaptainActiveOrderDto](#captainactiveorderdto), [CaptainCompletedDeliveryDto](#captaincompleteddeliverydto), [CommitmentDto](#commitmentdto), [MerchantOrdersController](#merchantorderscontroller), [AdminOrdersController](#adminorderscontroller), [CaptainOrdersController](#captainorderscontroller), [IOrderStore](#iorderstore), [IOrderQueries](#iorderqueries), [ICommissionSnapshotPolicy](#icommissionsnapshotpolicy), [EfOrderStore](#eforderstore), [EfOrderQueries](#eforderqueries), [ConfiguredCommissionSnapshotPolicy](#configuredcommissionsnapshotpolicy), [CommissionPolicyOptions](#commissionpolicyoptions), [OrderConfiguration](#orderconfiguration), [OrderAssignmentConfiguration](#orderassignmentconfiguration), [OrderEventConfiguration](#ordereventconfiguration), [ScheduledCommitmentConfiguration](#scheduledcommitmentconfiguration), [IActiveDeliveryGate](#iactivedeliverygate), [ActiveDeliveryGate](#activedeliverygate), [IOrderDispatchReader](#iorderdispatchreader), [OrderDispatchReader](#orderdispatchreader), [IOrderAssignmentWriter](#iorderassignmentwriter), [OrderAssignmentWriter](#orderassignmentwriter), [IOrderTrackingReader](#iordertrackingreader), [OrderTrackingReader](#ordertrackingreader), [IOrderAccessReader](#iorderaccessreader), [OrderAccessReader](#orderaccessreader), [OrderDispatchFacts](#orderdispatchfacts), [ScheduledConflictFacts](#scheduledconflictfacts), [OrderTrackingFacts](#ordertrackingfacts), [OrderAccessFacts](#orderaccessfacts), [CreateOrderHandler](#createorderhandler), [ListOwnOrdersHandler](#listownordershandler), [GetOwnOrderHandler](#getownorderhandler), [MerchantCancelHandler](#merchantcancelhandler), [ListAdminOrdersHandler](#listadminordershandler), [GetAdminOrderHandler](#getadminorderhandler), [AdminCancelHandler](#admincancelhandler), [ConfirmCommitmentHandler](#confirmcommitmenthandler), [GetActiveOrderHandler](#getactiveorderhandler), [GetCompletedOrdersHandler](#getcompletedordershandler), [GetOutcomeHandler](#getoutcomehandler), [ArriveHandler](#arrivehandler), [ConfirmPickupHandler](#confirmpickuphandler), [StartDeliveryHandler](#startdeliveryhandler), [CompleteDeliveryHandler](#completedeliveryhandler), [ListCommitmentsHandler](#listcommitmentshandler), [StartCommitmentHandler](#startcommitmenthandler), [OrderReferenceRow](#orderreferencerow), [PendingCreateOrderContract](#pendingcreateordercontract), [PendingCompletionReplayContract](#pendingcompletionreplaycontract), [CaptainWorkFacts](#captainworkfacts)

**Dispatch**: [DispatchSetting](#dispatchsetting), [DispatchAttempt](#dispatchattempt), [DispatchBatch](#dispatchbatch), [OrderOffer](#orderoffer), [CaptainEligibilityPolicy](#captaineligibilitypolicy), [EligibilityFacts](#eligibilityfacts), [EligibilityResult](#eligibilityresult), [OfferDto](#offerdto), [AcceptOfferRequest](#acceptofferrequest), [PrivateOfferRequest](#privateofferrequest), [BroadcastRequest](#broadcastrequest), [DispatchSettingsDto](#dispatchsettingsdto), [DispatchSettingsRequest](#dispatchsettingsrequest), [DispatchQueueItemDto](#dispatchqueueitemdto), [DispatchController](#dispatchcontroller), [IDispatchStore](#idispatchstore), [IDispatchPolicyProvider](#idispatchpolicyprovider), [DispatchPolicy](#dispatchpolicy), [DispatchEngine](#dispatchengine), [EfDispatchStore](#efdispatchstore), [SnapshotDispatchPolicyProvider](#snapshotdispatchpolicyprovider), [DispatchWorker](#dispatchworker), [OfferExpiryWorker](#offerexpiryworker), [ScheduleReviewWorker](#schedulereviewworker), [DispatchSettingConfiguration](#dispatchsettingconfiguration), [DispatchAttemptConfiguration](#dispatchattemptconfiguration), [DispatchBatchConfiguration](#dispatchbatchconfiguration), [OrderOfferConfiguration](#orderofferconfiguration), [IDispatchOfferControl](#idispatchoffercontrol), [DispatchOfferControl](#dispatchoffercontrol), [IDispatchQueries](#idispatchqueries), [EfDispatchQueries](#efdispatchqueries), [GetOwnOffersHandler](#getownoffershandler), [AcceptOfferHandler](#acceptofferhandler), [CreatePrivateOfferHandler](#createprivateofferhandler), [ReleaseQueuedOrderHandler](#releasequeuedorderhandler), [GetAdminQueueHandler](#getadminqueuehandler), [GetDispatchSettingsHandler](#getdispatchsettingshandler), [UpdateDispatchSettingsHandler](#updatedispatchsettingshandler), [SetBroadcastHandler](#setbroadcasthandler), [IDispatchPolicyReader](#idispatchpolicyreader), [DispatchPolicyReader](#dispatchpolicyreader), [ICaptainOfferEligibility](#icaptainoffereligibility), [CaptainOfferEligibility](#captainoffereligibility)

**Tracking**: [CaptainAvailability](#captainavailability), [CaptainLatestLocation](#captainlatestlocation), [TrackingVisibilityPolicy](#trackingvisibilitypolicy), [LocationSample](#locationsample), [AvailabilityRequest](#availabilityrequest), [AvailabilityDto](#availabilitydto), [MerchantTrackingDto](#merchanttrackingdto), [AdminTrackingDto](#admintrackingdto), [PickupRouteDto](#pickuproutedto), [RouteQuery](#routequery), [TrackingController](#trackingcontroller), [ITrackingStore](#itrackingstore), [IRouteProvider](#irouteprovider), [EfTrackingStore](#eftrackingstore), [GoogleRoutesClient](#googleroutesclient), [TrackingOptions](#trackingoptions), [GoogleRoutesOptions](#googleroutesoptions), [GeoPointConverter](#geopointconverter), [CaptainAvailabilityConfiguration](#captainavailabilityconfiguration), [CaptainLatestLocationConfiguration](#captainlatestlocationconfiguration), [ICaptainTrackingProvisioner](#icaptaintrackingprovisioner), [CaptainTrackingProvisioner](#captaintrackingprovisioner), [ITrackingEligibilityReader](#itrackingeligibilityreader), [TrackingEligibilityReader](#trackingeligibilityreader), [TrackingEligibilityFacts](#trackingeligibilityfacts), [ITrackingQueries](#itrackingqueries), [EfTrackingQueries](#eftrackingqueries), [ReportLocationHandler](#reportlocationhandler), [SetAvailabilityHandler](#setavailabilityhandler), [GetAvailabilityHandler](#getavailabilityhandler), [GetMerchantTrackingHandler](#getmerchanttrackinghandler), [GetAdminTrackingHandler](#getadmintrackinghandler), [GetPickupRouteHandler](#getpickuproutehandler), [PendingGpsSampleContract](#pendinggpssamplecontract), [ICaptainSpatialCandidateReader](#icaptainspatialcandidatereader), [CaptainSpatialCandidateReader](#captainspatialcandidatereader), [CaptainTrackingFacts](#captaintrackingfacts)

**Finance**: [CommissionSetting](#commissionsetting), [Wallet](#wallet), [WalletRecharge](#walletrecharge), [WalletEntry](#walletentry), [CommissionSnapshot](#commissionsnapshot), [CommissionCalculator](#commissioncalculator), [WalletRechargePolicy](#walletrechargepolicy), [RechargeRequest](#rechargerequest), [RechargeDto](#rechargedto), [WalletDebitDto](#walletdebitdto), [CaptainWalletDto](#captainwalletdto), [CaptainStatisticsDto](#captainstatisticsdto), [AdminWalletEntryDto](#adminwalletentrydto), [CommissionSettingRequest](#commissionsettingrequest), [CommissionSettingDto](#commissionsettingdto), [FinanceController](#financecontroller), [FinanceService](#financeservice), [IFinanceStore](#ifinancestore), [EfFinanceStore](#effinancestore), [CommissionSettingConfiguration](#commissionsettingconfiguration), [WalletConfiguration](#walletconfiguration), [WalletRechargeConfiguration](#walletrechargeconfiguration), [WalletEntryConfiguration](#walletentryconfiguration), [RechargeReceipt](#rechargereceipt), [ICaptainWalletProvisioner](#icaptainwalletprovisioner), [CaptainWalletProvisioner](#captainwalletprovisioner), [ILedger](#iledger), [Ledger](#ledger), [ICommissionRate](#icommissionrate), [CommissionRateReader](#commissionratereader), [IFinanceQueries](#ifinancequeries), [EfFinanceQueries](#effinancequeries)

**Platform**: [IdempotencyRecord](#idempotencyrecord), [OutboxMessage](#outboxmessage), [AuditEvent](#auditevent), [AuditEventDto](#auditeventdto), [AdminAlertDto](#adminalertdto), [DashboardDto](#dashboarddto), [InvalidationHint](#invalidationhint), [AdminOperationsController](#adminoperationscontroller), [AdminQueryService](#adminqueryservice), [IUnitOfWork](#iunitofwork), [IIdempotencyStore](#iidempotencystore), [IAuditStore](#iauditstore), [IOutboxStore](#ioutboxstore), [IRealtimeNotifier](#irealtimenotifier), [IPushSender](#ipushsender), [CommandExecutor](#commandexecutor), [AuditWriter](#auditwriter), [OutboxWriter](#outboxwriter), [OutboxDispatcher](#outboxdispatcher), [EfIdempotencyStore](#efidempotencystore), [EfAuditStore](#efauditstore), [EfOutboxStore](#efoutboxstore), [EfUnitOfWork](#efunitofwork), [FirebasePushSender](#firebasepushsender), [SignalRNotifier](#signalrnotifier), [RecipientResolver](#recipientresolver), [AuthorizedRecipient](#authorizedrecipient), [IShahmClient](#ishahmclient), [ShahmHub](#shahmhub), [ProblemExceptionHandler](#problemexceptionhandler), [CompositionRoot](#compositionroot), [OutboxWorker](#outboxworker), [FirebaseOptions](#firebaseoptions), [OutboxOptions](#outboxoptions), [PolicyReadinessValidator](#policyreadinessvalidator), [ShahmDbContext](#shahmdbcontext), [ShahmDbContextFactory](#shahmdbcontextfactory), [IdempotencyRecordConfiguration](#idempotencyrecordconfiguration), [OutboxMessageConfiguration](#outboxmessageconfiguration), [AuditEventConfiguration](#auditeventconfiguration), [IAdminQueries](#iadminqueries), [EfAdminQueries](#efadminqueries), [IReadRow](#ireadrow), [IReadDb](#ireaddb), [ShahmReadDbContext](#shahmreaddbcontext), [EfReadDb](#efreaddb), [IAuditQueries](#iauditqueries), [EfAuditQueries](#efauditqueries), [OutboxLease](#outboxlease), [OrderSubscriptionAuthorizer](#ordersubscriptionauthorizer)

**ReadModels**: [CaptainRatingSummary](#captainratingsummary), [CaptainDeliveryStatistics](#captaindeliverystatistics), [CaptainCompletedDelivery](#captaincompleteddelivery), [MerchantAccountStatus](#merchantaccountstatus), [MerchantOrderHistory](#merchantorderhistory), [MerchantCurrentOrderTracking](#merchantcurrentordertracking)

**External**: [IdentityUser<Guid>](#identityuserguid), [IdentityRole<Guid>](#identityroleguid), [IdentityUserRole<Guid>](#identityuserroleguid), [IdentityUserClaim<Guid>](#identityuserclaimguid), [IdentityUserLogin<Guid>](#identityuserloginguid), [IdentityRoleClaim<Guid>](#identityroleclaimguid), [IdentityUserToken<Guid>](#identityusertokenguid), [IdentityDbContext<ApplicationUser,ApplicationRole,Guid>](#identitydbcontextapplicationuserapplicationroleguid), [IEntityTypeConfiguration<T>](#ientitytypeconfigurationt), [BackgroundService](#backgroundservice), [ControllerBase](#controllerbase), [Hub<IShahmClient>](#hubishahmclient), [IHubFilter](#ihubfilter), [IExceptionHandler](#iexceptionhandler), [IAsyncActionFilter](#iasyncactionfilter), [AuthorizationHandler<RoleRequirement>](#authorizationhandlerrolerequirement), [IAuthorizationRequirement](#iauthorizationrequirement), [Exception](#exception), [UserManager<ApplicationUser>](#usermanagerapplicationuser), [RoleManager<ApplicationRole>](#rolemanagerapplicationrole), [FirebaseMessaging](#firebasemessaging), [GoogleCredential](#googlecredential), [JsonWebTokenHandler](#jsonwebtokenhandler), [Point](#point), [GoogleRoutesApi](#googleroutesapi), [FirebaseCloudMessagingApi](#firebasecloudmessagingapi), [ApplePushNotificationService](#applepushnotificationservice), [PostgreSqlPostGis](#postgresqlpostgis), [GoogleMapsFlutterSdk](#googlemapsfluttersdk), [MerchantWebClient](#merchantwebclient), [AdminWebClient](#adminwebclient), [CaptainFlutterClient](#captainflutterclient), [IDesignTimeDbContextFactory<ShahmDbContext>](#idesigntimedbcontextfactoryshahmdbcontext)

## ApplicationUser

`Identity / Domain` · **entity** · draw.io page `p011`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `auth.users`

- إنشاء حساب Captain أو Merchant عملية Admin فقط داخل Backend؛ الدور القادم من العميل ليس تفويضاً.
- username فريد عالمياً، وahmad وAHMAD يعاملان كاسم واحد. القيد في PostgreSQL لازم حتى مع الفحص المسبق.
- المعرف ثابت ولا يُستخدم Username كمفتاح لربط الطلبات أو المحفظة.
- منع إعادة استعمال الاسم للأبد محسوم، بما فيه بعد التغيير أو الحذف؛ آلية الحجز الدائم مفتوحة. UNIQUE للاسم الحالي وحده لا يكفي.
- هذه أسماء ربط مقترحة لنموذج Identity، وليست دعوة لبناء جدول مستخدمين موازٍ له.
- حقول Identity الأخرى، إن ولدتها النسخة المعتمدة، تُراجع في Migrations. لا يعني وجودها اعتماد Email Login أو MFA أو تسجيل اجتماعي.
- R4: تعديل بيانات الكابتن لا يقرأ كلمة المرور الحالية ولا يعرضها؛ إعادة التعيين أمر مستقل للأدمن بمدخل جديد فقط. password_hash في Identity هو المصدر، ولا يضاف Password لجدول captains.
Stock Identity auxiliary tables still require separate framework migration reconciliation.

```text
+ Id: Guid {inherited; mapped}
+ UserName: string {inherited; mapped}
+ NormalizedUserName: string {inherited; mapped}
+ PasswordHash: string {inherited; mapped}
+ IsActive: bool {get; private set;}
+ SecurityStamp: string? {inherited; mapped}
+ ConcurrencyStamp: string? {inherited; mapped}
+ AccessFailedCount: int {inherited; mapped}
+ LockoutEnabled: bool {inherited; mapped}
+ LockoutEnd: DateTimeOffset? {inherited; mapped}
+ CreatedAt: DateTimeOffset {get; private set;}
+ UpdatedAt: DateTimeOffset {get; private set;}
+ CreatedByUserId: Guid? {get; private set;}
──────── operations ────────
+ SetActive(active: bool, now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `IdentityUser<Guid>` | inherits |  →  |
| association | `ApplicationUser` | CreatedByUserId | 0..* → 0..1 |

## ApplicationRole

`Identity / Domain` · **entity** · draw.io page `p011`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `auth.roles`

أدوار التطبيق مختلفة عن أدوار PostgreSQL المستخدمة لإدارة الاتصال وصلاحيات قاعدة البيانات.

```text
+ Id: Guid {inherited; mapped}
+ Name: string {inherited; mapped}
+ NormalizedName: string {inherited; mapped}
+ ConcurrencyStamp: string? {inherited; mapped}
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `IdentityRole<Guid>` | inherits |  →  |

## ApplicationUserRole

`Identity / Domain` · **entity** · draw.io page `p011`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `auth.user_roles`

- PK(user_id, role_id) يمنع تكرار الربط.
- قدرة Identity التقنية على ربط أكثر من دور لا تعتمد تلقائياً سياسة منح مستخدم شهم أدواراً متعددة.
- صلاحيات إنشاء/تغيير الدور وتسجيلها بالتدقيق يتحقق منها السيرفر.

```text
+ UserId: Guid {inherited; mapped}
+ RoleId: Guid {inherited; mapped}
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `IdentityUserRole<Guid>` | inherits |  →  |
| association | `ApplicationUser` | UserId | 0..* → 1 |
| association | `ApplicationRole` | RoleId | 0..* → 1 |

## UserSession

`Identity / Domain` · **entity** · draw.io page `p011`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `auth.user_sessions`

- للكابتن جلسة جهاز واحدة وفق القاعدة السابقة: دخول جديد يلغي السابقة ولا يلغي الطلب الجاري.
- لا يفترض تطبيق قاعدة الجهاز الواحد على موظفي الويب قبل حسم ذلك.
- Access Token مدته المستهدفة 15 دقيقة. التوكن الشهري ذُكر، لكن 30 يوماً ثابتة أو تمديدها بالنشاط لم يُحسم.
- قاعدة 90 يوماً الأقدم مستبدلة باتجاه شهر واحد؛ ثابت أم متجدد ما زال مفتوحاً، فلا تجمع السياستين.
- فحص التوقيع والصلاحية في JWT لا يكفي وحده للإبطال الفوري؛ تنفيذ الوصول يلتزم بحالة المستخدم والجلسة.
- تفعيل/إلغاء الجلسات عند الدخول المتزامن يحتاج معاملة وتزامناً مضبوطين، وليس فحصاً ثم إدراجاً منفصلاً.
- R4 E10 (uq_captain_unrevoked_mobile_session): UNIQUE INDEX (user_id) WHERE client_type = 'captain_mobile' AND revoked_at IS NULL. Under the user lock, revoke all preceding unrevoked Captain sessions, including expired ones, before inserting the new session. Captain role/session kind is server-determined. No change to D-P44.

```text
+ Id: Guid {get; private set;}
+ UserId: Guid {get; private set;}
+ ClientType: string {get; private set;}
+ CreatedAt: DateTimeOffset {get; private set;}
+ ExpiresAt: DateTimeOffset {get; private set;}
+ RevokedAt: DateTimeOffset? {get; private set;}
+ RevocationReason: string? {get; private set;}
──────── operations ────────
+ IsValidAt(now: DateTimeOffset): bool
+ Revoke(reason: string, now: DateTimeOffset): void
+ ApplyExpiry(expiresAt: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `ApplicationUser` | UserId | 0..* → 1 |

## RefreshToken

`Identity / Domain` · **entity** · draw.io page `p011`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `auth.refresh_tokens`

- التدوير وتسجيل الاستهلاك وإصدار البديل تتم ذرياً مع منع استهلاك التوكن مرتين.
- يعالج العقد إعادة استخدام توكن مستهلك وتزامن طلبات التجديد، دون تخزين Access/Refresh خام في السجلات.
- انتهاء العمر والتدوير لا يعنيان تلقائياً بدء شهر جديد للجلسة.
- لا يوجد جدول Access Tokens مقترح لكل JWT؛ يبقى قرار آلية الإصدار القياسية ومفاتيح التوقيع جزءاً من تنفيذ Auth.

```text
+ Id: Guid {get; private set;}
+ SessionId: Guid {get; private set;}
+ TokenHash: string {get; private set;}
+ CreatedAt: DateTimeOffset {get; private set;}
+ ExpiresAt: DateTimeOffset {get; private set;}
+ UsedAt: DateTimeOffset? {get; private set;}
+ RevokedAt: DateTimeOffset? {get; private set;}
+ ReplacedByTokenId: Guid? {get; private set;}
──────── operations ────────
+ Consume(replacementId: Guid, now: DateTimeOffset): void
+ Revoke(now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `UserSession` | SessionId | 0..* → 1 |
| association | `RefreshToken` | ReplacedByTokenId | 0..* → 0..1 |

## UserProfile

`Identity / Domain` · **entity** · draw.io page `p011`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `accounts.user_profiles`

- اسم الكابتن الكامل مطلوب. Home تعرض أول جزء من الاسم فقط، بينما Profile يبقى بالاسم الكامل.
- اسم الشخص الذي يدير المتجر ذُكر سابقاً ثم غاب عن القائمة الأخيرة؛ السؤال ما زال بلا إجابة.
- اسم المتجر لا يُنسخ إلى full_name كبديل عن اسم شخص غير معروف.
- أطوال الاسم وسياسات تغيير الاسم غير محددة؛ اختيار text هنا تقني مقترح ولا ينشئ حداً تجارياً جديداً.

```text
+ UserId: Guid {get; private set;}
+ FullName: string? {get; private set;}
+ UpdatedAt: DateTimeOffset {get; private set;}
──────── operations ────────
+ Rename(fullName: string, now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `ApplicationUser` | UserId | 0..1 → 1 |

## Governorate

`Catalogue / Domain` · **entity** · draw.io page `p024`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `reference.governorates`

- الأدمن يدير سجل المحافظات، ثم المناطق والتقسيمات التابعة لها؛ لا قائمة إنتاج وهمية ثابتة.
- المحافظة تحل محل طبقة City في المسودة السابقة وفق قرار صاحب المشروع الأحدث؛ ليست Governorate وCity مترادفتين في الكود القديم.
- تعطيل المحافظة يمنع اختيارات طلب جديدة ضمنها، ولا يحذف السجلات السابقة. المدن ليست طبقة إلزامية إضافية في الإصدار الأول.

```text
+ Id: Guid {get; private set;}
+ NameAr: string {get; private set;}
+ NameEn: string? {get; private set;}
+ IsActive: bool {get; private set;}
──────── operations ────────
+ SetActive(active: bool): void
+ Rename(nameAr: string, nameEn: string?): void
```

## Area

`Catalogue / Domain` · **entity** · draw.io page `p024`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `reference.areas`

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

```text
+ Id: Guid {get; private set;}
+ GovernorateId: Guid {get; private set;}
+ ParentAreaId: Guid? {get; private set;}
+ NameAr: string {get; private set;}
+ NormalizedName: string {database generated}
+ NameEn: string? {get; private set;}
+ IsActive: bool {get; private set;}
+ Aliases: string[] {get; private set;}
+ AdminNotes: string? {get; private set;}
──────── operations ────────
+ Rename(name: string, aliases: string[]): void
+ SetActive(active: bool): void
+ SetAdminNotes(notes: string?): void
+ ChangeHierarchy(governorateId: Guid, parentAreaId: Guid?): void
+ SetEnglishName(nameEn: string?): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `Governorate` | GovernorateId | 0..* → 1 |
| association | `Area` | ParentAreaId | 0..* → 0..1 |

## MerchantCategory

`Catalogue / Domain` · **entity** · draw.io page `p024`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `reference.merchant_categories`

- تصنيف النشاط منفصل عن دور الحساب Merchant.
- المطلوب المؤكد هو وجود تصنيف للمتجر. النموذج الحالي يمثل تصنيفاً واحداً؛ السماح بأكثر من تصنيف يحتاج قراراً قبل تثبيت العلاقة النهائية.

```text
+ Id: Guid {get; private set;}
+ NameAr: string {get; private set;}
+ NameEn: string? {get; private set;}
+ IsActive: bool {get; private set;}
──────── operations ────────
+ SetActive(active: bool): void
+ Rename(nameAr: string, nameEn: string?): void
```

## MerchantAreaPrice

`Pricing / Domain` · **entity** · draw.io page `p028`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `pricing.merchant_area_prices`

- PK(merchant_id, area_id): لا يوجد سعر عام للمنطقة يطبق تلقائياً على كل التجار.
- ثبت هذا التصحيح من نموذج MerchantAreaPrice وصفحة أسعار التجار في فرع Omar-Shaheem.
- تحفظ الأجرة الكاملة على orders كـsnapshot. تغيير السعر لا يغير طلباً سابقاً.
- الأهلية تحتاج منطقة فعالة وتغطية للتاجر وسعراً فعالاً موجباً؛ غياب السعر ليس سعراً صفرياً.
- لا يعتمد السعر على GPS أو مسافة مسار Google. تسعير أزواج مناطق الانطلاق والوصول لم يعتمد.
- قيد مضاعف 500 من التحليل السابق أبقي للمراجعة؛ لا تستنتج قواعد مالية جديدة من شكل الرسم.

```text
+ MerchantId: Guid {get; private set;}
+ AreaId: Guid {get; private set;}
+ DeliveryFeeFils: long {get; private set;}
+ IsActive: bool {get; private set;}
+ UpdatedAt: DateTimeOffset {get; private set;}
+ UpdatedByUserId: Guid {get; private set;}
──────── operations ────────
+ SetFee(fils: long, actorId: Guid, now: DateTimeOffset): void
+ SetActive(active: bool, actorId: Guid, now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `Merchant` | MerchantId | 0..* → 1 |
| association | `Area` | AreaId | 0..* → 1 |
| association | `ApplicationUser` | UpdatedByUserId | 0..* → 1 |

## MerchantAreaCoverage

`Pricing / Domain` · **entity** · draw.io page `p028`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `pricing.merchant_area_coverage`

- PK(merchant_id, area_id). التغطية مستقلة عن السعر؛ يمكن أن تغطي منطقة لم يسعرها الأدمن بعد، ولا يمكن الطلب إليها حتى يتوفر سعر صالح.
- وجود الصف يعني التغطية الحالية في النموذج المقترح؛ سحب التغطية يسجل كإجراء مدقق ولا يمحو الطلبات القديمة.
- لا توضع FK من السعر إلى التغطية: قد يجهز سعر لمنطقة غير مخدومة بعد.
- المرجع: src/domain/types.ts: MerchantCoverage، وsrc/application/queries.ts: resolveZoneFee في فرع Omar-Shaheem.
- هذه إضافة تقنية في مسودة ERD، وليست Migration مطبقة أو اعتماداً لعدد فروع/مستخدمي التاجر.

```text
+ MerchantId: Guid {get; private set;}
+ AreaId: Guid {get; private set;}
+ EnabledAt: DateTimeOffset {get; private set;}
+ EnabledByUserId: Guid {get; private set;}
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `Merchant` | MerchantId | 0..* → 1 |
| association | `Area` | AreaId | 0..* → 1 |
| association | `ApplicationUser` | EnabledByUserId | 0..* → 1 |

## Merchant

`Accounts / Domain` · **entity** · draw.io page `p018`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `accounts.merchants`

- كل فرع جهة Merchant مستقلة وله حساب مستقل. لا parent_merchant_id ولا رابط بين الفروع في النسخة الأولى.
- user_id فريد وغير NULL: حساب واحد لهذا الفرع وحساب المستخدم لا يرتبط بفرعين. ينشئ الأدمن User + Role + Merchant + PickupLocation في معاملة.
- بيانات الدخول في auth.users فقط؛ لا نسخ Username أو PasswordHash في المتجر.
- أزيل جدول merchant_users من R2 لأن علاقة المستخدمين المتعددين غير مطلوبة. التفويض يقارن هوية الجلسة مع merchants.user_id، لا قيمة MerchantId القادمة من المتصفح وحدها.
- وجود حساب الفرع يثبت بمرجعه؛ نشاط الحساب ونشاط المتجر حالتان منفصلتان يتحكم بهما الأدمن. الحذف الفعلي وسياسة الاحتفاظ لا تستنتجان من is_active.
- التصنيف مطلوب؛ لم يطلب صاحب المشروع تصنيفات متعددة أو تفرد الاسم/الهاتف، فلا نضيف قيوداً مخترعة.

```text
+ Id: Guid {get; private set;}
+ UserId: Guid {get; private set;}
+ StoreName: string {get; private set;}
+ CategoryId: Guid {get; private set;}
+ StorePhoneNumber: string {get; private set;}
+ IsActive: bool {get; private set;}
+ CreatedAt: DateTimeOffset {get; private set;}
+ UpdatedAt: DateTimeOffset {get; private set;}
+ CreatedByUserId: Guid {get; private set;}
──────── operations ────────
+ UpdateProfile(storeName: string, categoryId: Guid, phone: string, now: DateTimeOffset): void
+ SetActive(active: bool, now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `ApplicationUser` | UserId | 0..1 → 1 |
| association | `MerchantCategory` | CategoryId | 0..* → 1 |
| association | `ApplicationUser` | CreatedByUserId | 0..* → 1 |

## MerchantPickupLocation

`Accounts / Domain` · **entity** · draw.io page `p018`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `accounts.merchant_pickup_locations`

- نقطة استلام واحدة لكل حساب فرع في النسخة الأولى؛ هذا تبسيط تقني متوافق مع فصل الفروع، لا دعم فروع متعددة تحت حساب واحد.
- area_id يحدد المنطقة/التقسيم المختار ومنها المحافظة؛ يمكن إرسال GovernorateId للتحقق دون تكراره كحقيقة مستقلة.
- pickup_point موقع المتجر الدقيق، لا مركز المنطقة ولا GPS العميل. X=Longitude وY=Latitude.
- التسجيل يقبل إحداثيات صحيحة ليست (0,0)، دون قيد احتواء ضمن مناطق التوصيل أو أسعارها.
- التغيير لا يعيد كتابة pickup_point_snapshot للطلبات السابقة. نقطة الاستلام يجب أن تخص Merchant الطلب بقيود مركبة/معاملة.
- R4 E4 (uq_merchant_pickups_id_merchant): UNIQUE (id, merchant_id). 

```text
+ Id: Guid {get; private set;}
+ MerchantId: Guid {get; private set;}
+ AreaId: Guid {get; private set;}
+ PickupPoint: GeoPoint {get; private set;}
+ IsActive: bool {get; private set;}
+ CreatedAt: DateTimeOffset {get; private set;}
+ UpdatedAt: DateTimeOffset {get; private set;}
+ UpdatedByUserId: Guid {get; private set;}
──────── operations ────────
+ ChangePoint(point: GeoPoint, actorId: Guid, now: DateTimeOffset): void
+ ChangeArea(areaId: Guid, actorId: Guid, now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `Merchant` | MerchantId | 0..1 → 1 |
| association | `Area` | AreaId | 0..* → 1 |
| association | `ApplicationUser` | UpdatedByUserId | 0..* → 1 |

## Captain

`Accounts / Domain` · **entity** · draw.io page `p018`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `accounts.captains`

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

```text
+ UserId: Guid {get; private set;}
+ PhoneNumber: string {get; private set;}
+ WorkGovernorateId: Guid? {get; private set;}
+ CreatedAt: DateTimeOffset {get; private set;}
+ UpdatedAt: DateTimeOffset {get; private set;}
+ AdminRating: decimal? {get; private set;}
+ RatedByUserId: Guid? {get; private set;}
+ RatedAt: DateTimeOffset? {get; private set;}
+ AdminNotes: string? {get; private set;}
──────── operations ────────
+ SetRating(value: decimal?, actorId: Guid, now: DateTimeOffset): bool
+ SetAdminNotes(notes: string?): bool
+ ChangePhone(phone: string, now: DateTimeOffset): void
+ SetWorkGovernorate(id: Guid?, now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `UserProfile` | UserId | 0..1 → 1 |
| association | `Governorate` | WorkGovernorateId | 0..* → 0..1 |
| association | `ApplicationUser` | RatedByUserId | 0..* → 0..1 |

## CaptainAvailability

`Tracking / Domain` · **entity** · draw.io page `p044`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `tracking.captain_availability`

- حالة الحساب في Users، والإتاحة هنا، وصلاحية GPS، ووجود طلب جارٍ مفاهيم منفصلة.
- busy يستنتج من الإسناد/الطلب النشط، لا من Boolean ثان قد يتعارض معه.
- إشارات أذونات الجهاز تحتاج عقد تقرير موثوق؛ لم تعتمد أعمدة أذونات كإثبات دائم.
- شرط Push للإتاحة الوارد سابقاً تعارض مع إرشاد Apple 4.5.4، وقراره ما زال يحتاج حسمًا؛ لا يعتمده هذا الملف كحل نهائي.

```text
+ CaptainUserId: Guid {get; private set;}
+ IsAvailable: bool {get; private set;}
+ ChangedAt: DateTimeOffset {get; private set;}
+ ChangedByUserId: Guid? {get; private set;}
──────── operations ────────
+ Change(available: bool, actorId: Guid, now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `Captain` | CaptainUserId | 0..1 → 1 |
| association | `ApplicationUser` | ChangedByUserId | 0..* → 0..1 |

## CaptainLatestLocation

`Tracking / Domain` · **entity** · draw.io page `p044`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `tracking.captain_latest_locations`

- هدف الإرسال السابق: كل 30 ثانية أثناء Available أو وجود توصيل نشط. صلاحية العينة للعروض 90 ثانية، بدقة ضمن 100 متر.
- هذه أهداف تشغيلية مع قيود نظام الهاتف؛ لا ضمان لتوقيت الخلفية.
- إرسال نفس العينة القديمة مع وقت استلام جديد لا يجعلها موقعاً جديداً صالحاً؛ يلزم التحقق من captured_at والعمر والتسلسل.
- فقد الموقع لا يلغي توصيلاً جارياً. الأدمن يرى آخر موقع ووقته مع تنبيه القِدم.
- لا نحتفظ تلقائياً بمسار دائم لكل حركة؛ أخذ عينات التاريخ ومدة الاحتفاظ غير محددين.
- PostGIS اختيار تقني مقترح؛ لا نخزن Latitude/Longitude مستقلين قابلين للتعديل فوق position نفسه.

```text
+ CaptainUserId: Guid {get; private set;}
+ SessionId: Guid {get; private set;}
+ Position: GeoPoint {get; private set;}
+ AccuracyM: double {get; private set;}
+ CapturedAt: DateTimeOffset {get; private set;}
+ ReceivedAt: DateTimeOffset {get; private set;}
+ SequenceNumber: long? {get; private set;}
──────── operations ────────
+ Replace(sessionId: Guid, position: GeoPoint, accuracyM: double, capturedAt: DateTimeOffset, receivedAt: DateTimeOffset, sequence: long?): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `Captain` | CaptainUserId | 0..1 → 1 |
| association | `UserSession` | SessionId | 0..* → 1 |

## PushRegistration

`Identity / Domain` · **entity** · draw.io page `p011`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `auth.push_registrations`

- البيانات التشغيلية المطلوبة معتمدة كاتجاه، لكن مزود Push والعقد الفعلي لم يكتمل تحليلهما.
- يمنع ربط نفس القناة النشطة بجلسات/مستخدمين متعارضين؛ ينقل الربط بتفويض وتزامن مناسبين.
- push_token مطلوب للإرسال فلا يعامل مثل بصمة Refresh Token غير القابلة للاسترجاع؛ لا يكتب في logs.
- ليس هناك جدول واجهة Notifications أو سجل إشعارات للمستخدم؛ الشاشة والسجل ألغيا، والتنبيهات التشغيلية بقيت.

```text
+ Id: Guid {get; private set;}
+ SessionId: Guid {get; private set;}
+ Platform: string {get; private set;}
+ PushToken: string {get; private set;}
+ RegisteredAt: DateTimeOffset {get; private set;}
+ UpdatedAt: DateTimeOffset {get; private set;}
+ RevokedAt: DateTimeOffset? {get; private set;}
──────── operations ────────
+ Revoke(now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `UserSession` | SessionId | 0..* → 1 |

## CommissionSetting

`Finance / Domain` · **entity** · draw.io page `p049`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `finance.commission_settings`

- نسبة عامة واحدة، وليس لكل كابتن نسبة مستقلة.
- التغيير يؤثر في اللقطات الجديدة فقط؛ النسبة والمبلغ المثبتان على طلب سابق لا يعاد حسابهما.
- تغييرات الإعداد تسجل في سجل التدقيق؛ فترة الاحتفاظ بالتدقيق لم تحدد.

```text
+ Id: short {get; private set;}
+ CommissionRateBps: int {get; private set;}
+ UpdatedAt: DateTimeOffset {get; private set;}
+ UpdatedByUserId: Guid {get; private set;}
──────── operations ────────
+ ChangeRate(bps: int, actorId: Guid, now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `ApplicationUser` | UpdatedByUserId | 0..* → 1 |

## Order

`Orders / Domain` · **entity** · draw.io page `p031`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `orders.orders`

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
Outbox, ledger and order/assignment writes share one transaction. No new capture trigger is fixed here.

```text
+ Id: Guid {get; private set;}
+ OrderNumber: long {database generated}
+ MerchantId: Guid {get; private set;}
+ CreatedByUserId: Guid {get; private set;}
+ PickupLocationId: Guid {get; private set;}
+ DestinationAreaId: Guid {get; private set;}
+ OrderKind: string {get; private set;}
+ Status: string {get; private set;}
+ MerchantNameSnapshot: string {get; private set;}
+ PickupLabelSnapshot: string? {get; private set;}
+ PickupPointSnapshot: GeoPoint {get; private set;}
+ DestinationAreaNameSnapshot: string {get; private set;}
+ CustomerName: string? {get; private set;}
+ CustomerPhone: string? {get; private set;}
+ DeliveryNotes: string? {get; private set;}
+ PickupInstructions: string? {get; private set;}
+ DeliveryFeeFils: long {get; private set;}
+ CommissionRateBpsSnapshot: int? {get; private set;}
+ CommissionAmountFilsSnapshot: long? {get; private set;}
+ ScheduledPickupAt: DateTimeOffset? {get; private set;}
+ PickupArrivedAt: DateTimeOffset? {get; private set;}
+ CreatedAt: DateTimeOffset {get; private set;}
+ UpdatedAt: DateTimeOffset {get; private set;}
+ DeliveredAt: DateTimeOffset? {get; private set;}
+ CancelledAt: DateTimeOffset? {get; private set;}
──────── operations ────────
+ RecordArrival(now: DateTimeOffset): DateTimeOffset
+ ConfirmPickup(now: DateTimeOffset): void
+ StartDelivery(now: DateTimeOffset): void
+ Complete(now: DateTimeOffset): void
+ Cancel(now: DateTimeOffset): void
+ CaptureCommission(snapshot: CommissionSnapshot): void
+ Accept(now: DateTimeOffset): void
+ BeginScheduledPickup(now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `Merchant` | MerchantId | 0..* → 1 |
| association | `ApplicationUser` | CreatedByUserId | 0..* → 1 |
| association | `MerchantPickupLocation` | PickupLocationId | 0..* → 1 |
| association | `Area` | DestinationAreaId | 0..* → 1 |

## OrderAssignment

`Orders / Domain` · **entity** · draw.io page `p031`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `orders.order_assignments`

- إسناد جارٍ واحد للطلب، وتوصيل نشط واحد للكابتن. تفرض بقيود تزامن/فهارس فريدة مناسبة، وليس UI فقط.
- لا تدخل الالتزامات المجدولة المستقبلية في هذا القيد قبل تفعيلها كتوصيل فعلي.
- لا يعاد استخدام إسناد انتهى؛ النقل يغلق السابق وينشئ إسناداً جديداً لنفس order_id في معاملة واحدة.
- الاستعلام عن سجل كابتن والتحقق من ملكيته لا يعتمد على captain_id يرسله العميل بلا تفويض.
- إتمام التسليم ينهي الإسناد ويحفظ حدثاً وخصماً واحداً في نفس المعاملة.
- تتبع التاجر يرتبط بهذا assignment_id، وليس بالكابتن وحده؛ عند النقل يسقط تفويض موقع الكابتن السابق ولا تعرض إحداثياته كأنها للكابتن الجديد.
- للمؤجل ينشأ إسناد التنفيذ عند ضغط الكابتن «بدء الذهاب للاستلام» فقط، لا بمجرد تأكيد الأدمن ولا عند حلول الموعد. الأمر يفحص الكابتن والالتزام وحالة الطلب وعدم وجود توصيل نشط آخر تحت التزامن.

```text
+ Id: Guid {get; private set;}
+ OrderId: Guid {get; private set;}
+ CaptainUserId: Guid {get; private set;}
+ StartedAt: DateTimeOffset {get; private set;}
+ EndedAt: DateTimeOffset? {get; private set;}
+ StartReason: string {get; private set;}
+ EndReason: string? {get; private set;}
+ ActorUserId: Guid? {get; private set;}
──────── operations ────────
+ End(reason: string, now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `Order` | OrderId | 0..* → 1 |
| association | `Captain` | CaptainUserId | 0..* → 1 |
| association | `ApplicationUser` | ActorUserId | 0..* → 0..1 |

## OrderEvent

`Orders / Domain` · **entity** · draw.io page `p031`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `orders.order_events`

- سجل تاريخي Append-only. لا يوضع فيه Password أو PIN أو Token أو نسخة عشوائية من كامل الطلب.
- لا يعوض عن Wallet Ledger؛ الأثر المالي له سجل وقيود مستقلة.
- تسوية ما بعد الاستلام/التعويضات تبقى Admin-only؛ نموذج الحادث والتسوية التفصيلي ليس محسوماً في هذا الملف.
- أحداث R2: scheduled_captain_started، وpickup_arrived، وmerchant_cancelled/admin_cancelled أسماء تقنية مقترحة. كل حدث يحمل المنفذ والإسناد والوقت؛ يلزم تحقق الدور والملكية في السيرفر.

```text
+ Id: Guid {get; private set;}
+ OrderId: Guid {get; private set;}
+ AssignmentId: Guid? {get; private set;}
+ ActorUserId: Guid? {get; private set;}
+ EventType: string {get; private set;}
+ FromStatus: string? {get; private set;}
+ ToStatus: string? {get; private set;}
+ OccurredAt: DateTimeOffset {get; private set;}
+ Reason: string? {get; private set;}
+ OperationId: Guid? {get; private set;}
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `Order` | OrderId | 0..* → 1 |
| association | `OrderAssignment` | AssignmentId | 0..* → 0..1 |
| association | `ApplicationUser` | ActorUserId | 0..* → 0..1 |
| association | `IdempotencyRecord` | OperationId | 0..* → 0..1 |

## ScheduledCommitment

`Orders / Domain` · **entity** · draw.io page `p031`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `orders.scheduled_commitments`

- التاجر ينشئ طلباً مؤجلاً يصل إلى الأدمن. يتواصل الأدمن خارج النظام عبر WhatsApp، ثم يختار الكابتن المتفرغ ويثبت الالتزام.
- لا نحفظ رسائل WhatsApp ولا ننفذ إسناداً تلقائياً اعتماداً على تفاعل خارجي.
- التأكيد يظهر الطلب في قائمة الكابتن المؤجلة وزر «بدء الذهاب للاستلام»؛ لا قبول ثانٍ ولا رحلة نشطة ولا كشف GPS للتاجر قبل ضغط البداية.
- زر البداية يستدعي أمراً idempotent: تحقق هوية الكابتن والالتزام الساري وعدم الإلغاء/التعارض، ثم إنشاء الإسناد وتعبئة activated_assignment_id وتسجيل الحدث ونقل الطلب إلى heading_to_pickup في معاملة واحدة.
- بعد البداية: وصلت للمتجر -> تم الاستلام دون رمز -> بدء التوصيل المنفصل -> تم التسليم.
- الموعد لا يبدأ الرحلة تلقائياً. تغيير الموعد بعد التأكيد وحد البدء المبكر وعدم الحضور/التأخير تبقى تفاصيل سياسة مفتوحة، ولا نعيد اعتماد مؤقتات 30 دقيقة/ساعة كقرار جديد.
- يمنع تفعيل الالتزام مرتين، ولا تمسح الالتزامات القديمة عند الاستبدال/الإلغاء. مستقبل واحد أو أكثر لا يساوي رحلات نشطة متعددة.

```text
+ Id: Guid {get; private set;}
+ OrderId: Guid {get; private set;}
+ CaptainUserId: Guid {get; private set;}
+ ConfirmedByUserId: Guid {get; private set;}
+ ConfirmedAt: DateTimeOffset {get; private set;}
+ ScheduledPickupAtSnapshot: DateTimeOffset {get; private set;}
+ EndedAt: DateTimeOffset? {get; private set;}
+ EndReason: string? {get; private set;}
+ ActivatedAssignmentId: Guid? {get; private set;}
──────── operations ────────
+ Activate(assignmentId: Guid): void
+ End(reason: string, now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `Order` | OrderId | 0..* → 1 |
| association | `Captain` | CaptainUserId | 0..* → 1 |
| association | `ApplicationUser` | ConfirmedByUserId | 0..* → 1 |
| association | `OrderAssignment` | ActivatedAssignmentId | 0..* → 0..1 |

## DispatchSetting

`Dispatch / Domain` · **entity** · draw.io page `p039`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `dispatch.settings`

- المؤكد الأحدث: البداية 3km، النهاية 10km، دفعات صغيرة، ثم Admin يدوي؛ لا مرحلة لجميع كباتن المحافظة.
- 3 كباتن/60 ثانية خط أساس سابق جرى اقتراح الاحتفاظ به، وليس اعتماداً جديداً لعدد الجولات أو العدد الإجمالي للمستلمين.
- التدرج 3/6/8/10 كان اقتراحاً فقط ولم يؤكده صاحب المشروع؛ لا تثبته في قاعدة البيانات كسياسة نهائية.
- OFF يسحب العروض العامة غير المقبولة ويوقف الدفعات اللاحقة دون مس العمل المقبول. ON لا يعيد تلقائياً الطلبات المنتظرة يدوياً.

```text
+ Id: short {get; private set;}
+ PublicDispatchEnabled: bool {get; private set;}
+ InitialRadiusM: int {get; private set;}
+ MaximumRadiusM: int {get; private set;}
+ BatchSize: int {get; private set;}
+ BatchWindowSeconds: int {get; private set;}
+ PolicyRevision: long {get; private set;}
+ UpdatedAt: DateTimeOffset {get; private set;}
+ UpdatedByUserId: Guid {get; private set;}
──────── operations ────────
+ SetBroadcast(enabled: bool, actorId: Guid, now: DateTimeOffset): void
+ ChangeBatchPolicy(size: int, windowSeconds: int, actorId: Guid, now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `ApplicationUser` | UpdatedByUserId | 0..* → 1 |

## DispatchAttempt

`Dispatch / Domain` · **entity** · draw.io page `p039`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `dispatch.attempts`

- محاولة عاملة واحدة للطلب. استئناف محاولات جديدة لا يحصل بصمت للطلبات التي أصبحت يدوية.
- تحفظ المواعيد/الحالة في PostgreSQL ويستعيد Worker العمل المستحق بعد إعادة التشغيل.
- عدد الدفعات/مدة المحاولة الكلية/سياسة إعادة العرض لم تحسم.
- رقم policy_revision وحده لا يعيد بناء إعدادات قديمة إذا استبدلت؛ تصميم حفظ لقطة السياسة أو نسخها ما زال مفتوحاً، ولم تضف R3 جدولاً أو حقلاً لهذا القرار.
D-P46 proposal: a stored DispatchPolicy snapshot; policy_revision alone cannot reproduce old values.

```text
+ Id: Guid {get; private set;}
+ OrderId: Guid {get; private set;}
+ PolicyRevision: long {get; private set;}
+ Status: string {get; private set;}
+ StartedAt: DateTimeOffset {get; private set;}
+ EndedAt: DateTimeOffset? {get; private set;}
+ ManualHandoffAt: DateTimeOffset? {get; private set;}
+ EndReason: string? {get; private set;}
──────── operations ────────
+ HandOff(reason: string, now: DateTimeOffset): void
+ End(reason: string, now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `Order` | OrderId | 0..* → 1 |

## DispatchBatch

`Dispatch / Domain` · **entity** · draw.io page `p039`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `dispatch.batches`

- أول نطاق يبدأ 3000m. النطاقات الوسيطة وعدد الدفعات داخل كل نطاق ما زالت مفتوحة.
- عدد المستلمين يضبط حسب batch_size؛ توسيع النطاق لا يعني إرسالاً جماعياً لكل من فيه.
- لا يُعدّ إغلاق نافذة الدفعة قراراً ضمنياً بشأن انتهاء عروض سابقة؛ تلك السياسة تحتاج حسمًا.
- R4 R3-FIX (uq_dispatch_batch_attempt_number): UNIQUE (attempt_id, batch_number). R3 already intended a composite key; the drawing must not show uniqueness on a single component.

```text
+ Id: Guid {get; private set;}
+ AttemptId: Guid {get; private set;}
+ BatchNumber: int {get; private set;}
+ RadiusM: int {get; private set;}
+ OpenedAt: DateTimeOffset {get; private set;}
+ WindowEndsAt: DateTimeOffset {get; private set;}
+ ClosedAt: DateTimeOffset? {get; private set;}
──────── operations ────────
+ Close(now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `DispatchAttempt` | AttemptId | 0..* → 1 |

## OrderOffer

`Dispatch / Domain` · **entity** · draw.io page `p039`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `dispatch.order_offers`

- العرض ليس إسناداً. أول قبول صحيح ذرياً ينشئ/يؤكد الإسناد ويبطل العروض المنافسة.
- فحص الأهلية والانتهاء ووجود طلب جارٍ يعاد عند القبول في السيرفر.
- لا تكرار للعرض نفسه على كابتن داخل محاولة التوزيع؛ مفاتيح منع التكرار النهائية مرتبطة بقرار إعادة المحاولة المفتوح.
- واجهتا Home ونافذة الطلب الجديد بلا زر رفض الآن. السجل القديم أو عقد decline غير المستخدم لا يمحيان تلقائياً.
- إغلاق الورقة أو الضغط على لاحقاً لا ينشئ رفضاً ولا إلغاءً ولا قبولاً.
- العرض الخاص من الأدمن لكابتن واحد مدته السابقة دقيقتان؛ الفشل/الانتهاء يعيده للأدمن دون cascade تلقائي.
- لا نفترض أن المتجر يملك صلاحية اختيار كابتن مباشرة؛ هذا السؤال لم يجب عنه بعد.
- لا تخزن تفاصيل العميل الشخصية في حمولة عامة/Push؛ تعرض للكابتن المعني عبر القراءة المصرح بها.

```text
+ Id: Guid {get; private set;}
+ OrderId: Guid {get; private set;}
+ CaptainUserId: Guid {get; private set;}
+ BatchId: Guid? {get; private set;}
+ OfferMode: string {get; private set;}
+ Status: string {get; private set;}
+ CreatedAt: DateTimeOffset {get; private set;}
+ ExpiresAt: DateTimeOffset {get; private set;}
+ RespondedAt: DateTimeOffset? {get; private set;}
+ WithdrawnAt: DateTimeOffset? {get; private set;}
──────── operations ────────
+ Accept(now: DateTimeOffset): void
+ Withdraw(now: DateTimeOffset): void
+ Expire(now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `Order` | OrderId | 0..* → 1 |
| association | `Captain` | CaptainUserId | 0..* → 1 |
| association | `DispatchBatch` | BatchId | 0..* → 0..1 |

## Wallet

`Finance / Domain` · **entity** · draw.io page `p049`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `finance.wallets`

- لا حقول held_balance أو reserved_commission أو available_after_hold؛ حجز العمولة أُلغي نهائياً.
- لا يفرض CHECK عام balance<=5000 على كل الحالات: السقف 5000 فلس يطبق على الرصيد الناتج عن شحن جديد، ولا يعيد كتابة أرصدة تاريخية فوق السقف.
- لا يفرض CHECK balance>=-1000 لأن نقطة تطبيق الحد السلبي بعد إلغاء الحجز لم تحسم.
- الرصيد الحالي ملخص يحفظ متسقاً مع Ledger؛ لا يحسب داخل Flutter ولا يقص إلى حدود العرض.
- الرصيد الابتدائي لا ينشأ من قيمة Demo؛ أي رصيد افتتاحي حقيقي يحتاج قيداً مالياً موثقاً.

```text
+ Id: Guid {get; private set;}
+ CaptainUserId: Guid {get; private set;}
+ BalanceFils: long {get; private set;}
+ CreatedAt: DateTimeOffset {get; private set;}
+ UpdatedAt: DateTimeOffset {get; private set;}
──────── operations ────────
+ ApplyRecharge(fils: long, now: DateTimeOffset): void
+ ApplyCommissionDebit(fils: long, now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `Captain` | CaptainUserId | 0..1 → 1 |

## WalletRecharge

`Finance / Domain` · **entity** · draw.io page `p049`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `finance.wallet_recharges`

- لا يوجد طلب شحن أو دفع من واجهة الكابتن؛ هذا سجل Admin بعد التحقق الخارجي.
- ينشئ السجل وقيد recharge_credit ويحدّث الرصيد في معاملة واحدة، مع منع تكرار نفس العملية.
- مثال: رصيد -1000 + شحن 6000 = 5000 مسموح وفق القواعد الأخرى؛ رصيد 4000 + 1001 مرفوض.
- منع تسجيل الحوالة الخارجية نفسها كعمليتين مختلفتين يحتاج مرجعاً خارجياً وقاعدة تفرد موثوقة؛ المفتاح العشوائي وحده لا يثبت عدم تكرار الحوالة.
- وجود السجل في القاعدة لا يعيد سجل الشحن إلى واجهة الكابتن التي تعرض الخصومات فقط.
- R3: نافذة الشحن من صف الكابتن تستخدم نفس معاملة الشحن والمراجعة والتأكيد المستخدمة من صفحة المحافظ؛ لا سجل شحن موازٍ لكل مدخل واجهة.

```text
+ Id: Guid {get; private set;}
+ WalletId: Guid {get; private set;}
+ AmountFils: long {get; private set;}
+ TransferMethod: string {get; private set;}
+ ExternalReference: string? {get; private set;}
+ ConfirmedByUserId: Guid {get; private set;}
+ ConfirmedAt: DateTimeOffset {get; private set;}
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `Wallet` | WalletId | 0..* → 1 |
| association | `ApplicationUser` | ConfirmedByUserId | 0..* → 1 |

## WalletEntry

`Finance / Domain` · **entity** · draw.io page `p049`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `finance.wallet_entries`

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

```text
+ Id: Guid {get; private set;}
+ WalletId: Guid {get; private set;}
+ EntryType: string {get; private set;}
+ DeltaFils: long {get; private set;}
+ OrderId: Guid? {get; private set;}
+ RechargeId: Guid? {get; private set;}
+ FinancialEffectId: Guid {get; private set;}
+ ActorUserId: Guid? {get; private set;}
+ CreatedAt: DateTimeOffset {get; private set;}
+ Reason: string? {get; private set;}
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `Wallet` | WalletId | 0..* → 1 |
| association | `Order` | OrderId | 0..* → 0..1 |
| association | `WalletRecharge` | RechargeId | 0..* → 0..1 |
| association | `ApplicationUser` | ActorUserId | 0..* → 0..1 |

## IdempotencyRecord

`Platform / Domain` · **entity** · draw.io page `p053`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `system.idempotency_records`

- UNIQUE(actor_user_id, command_type, operation_key) مع فحص fingerprint وتنفيذ ذري تحت التزامن.
- انقطاع الرد لا يعني فشل الأثر ولا نجاحه؛ lookup/إعادة المحاولة بالمفتاح نفسه يصالحان النتيجة.
- مدة الاحتفاظ والتنظيف تحتاج عقداً؛ لا يجوز تنظيف سجل العملية بما يسمح بإعادة خصم تاريخي، لذلك قيد الأثر المالي مستقل ودائم وفق سياسة السجل.
- لا تستعمل هذه الآلية لتخزين ردود Auth المحتوية على توكنات خام.
- R3: إنشاء حزمة المناطق أمر غير متعلق بطلب؛ target_order_id=NULL. actor + command_type + operation_key يربط النتيجة بالمدخلات المطَبّعة، والتأكيد المتكرر لا ينشئ الحزمة ثانية؛ لا جدول حزم دائم.
- R4 R3-FIX (uq_idempotency_actor_command_key): UNIQUE (actor_user_id, command_type, operation_key). R3 already intended a composite key; the drawing must not show uniqueness on a single component.

```text
+ Id: Guid {get; private set;}
+ ActorUserId: Guid {get; private set;}
+ OperationKey: string {get; private set;}
+ CommandType: string {get; private set;}
+ TargetOrderId: Guid? {get; private set;}
+ RequestFingerprint: string {get; private set;}
+ ProcessingState: string {get; private set;}
+ CreatedAt: DateTimeOffset {get; private set;}
+ CompletedAt: DateTimeOffset? {get; private set;}
+ ResponseCode: short? {get; private set;}
+ ResponsePayload: JsonDocument? {get; private set;}
──────── operations ────────
+ Complete(code: short, safePayload: JsonDocument, now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `ApplicationUser` | ActorUserId | 0..* → 1 |
| association | `Order` | TargetOrderId | 0..* → 0..1 |

## OutboxMessage

`Platform / Domain` · **entity** · draw.io page `p053`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `system.outbox_messages`

- للأحداث المهمة مثل الإسناد والتسليم والعمولة/الإدارة، وليس لكل عينة GPS.
- التنفيذ قد يعيد الإرسال؛ المستهلكون يتعاملون مع التكرار. لا يدعي النظام ضمان مشاهدة الإشعار.
- معلومات العميل الشخصية لا تدخل Push. SignalR/Push لا يستبدلان قراءة حالة الطلب من السيرفر.
- لا ينشئ Outbox شاشة سجل إشعارات ألغيت.
- R4 E7 (ck_outbox_lease_pair): CHECK ((lease_token IS NULL) = (lease_until IS NULL)). 
- R4 E7 (ix_outbox_pending_due): INDEX (next_attempt_at, id) WHERE processed_at IS NULL. Claim only due unfinished rows without an active lease. Clear both fields on success or retry after matching the current token.

```text
+ Id: Guid {get; private set;}
+ EventType: string {get; private set;}
+ AggregateId: Guid {get; private set;}
+ Payload: JsonDocument {get; private set;}
+ CreatedAt: DateTimeOffset {get; private set;}
+ NextAttemptAt: DateTimeOffset {get; private set;}
+ AttemptCount: int {get; private set;}
+ ProcessedAt: DateTimeOffset? {get; private set;}
+ LeaseUntil: DateTimeOffset? {get; private set;}
+ LeaseToken: Guid? {get; private set;}
+ LastErrorCode: string? {get; private set;}
──────── operations ────────
+ Lease(token: Guid, until: DateTimeOffset): void
+ MarkProcessed(leaseToken: Guid, now: DateTimeOffset): bool
+ ScheduleRetry(leaseToken: Guid, next: DateTimeOffset, errorCode: string): bool
```

## AuditEvent

`Platform / Domain` · **entity** · draw.io page `p053`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `system.audit_events`

- هذا هو سجل التدقيق المشترك المقترح، بدلاً من تكرار جدول AuthAudit وآخر AdminAudit بلا حاجة.
- لا يخزن Password أو PasswordHash أو Access/Refresh Token أو كامل تفاصيل العميل.
- ليس بديلاً عن أحداث الطلب أو Wallet Ledger. سياسة الاحتفاظ/التعمية وتعارضها مع حذف الحساب تحتاج حسمًا.
- تعديل تقييم الأدمن يسجل captain_user_id كمرجع منطقي إلى الحساب، والمنفذ، والوقت، وchanges بقيمتي before/after. سجل التدقيق لا يصبح API عاماً للتاجر.
- R3: تغييرات المناطق والتفرعات وحزمة الإنشاء تستعمل actor_user_id/occurred_at/resource_type/resource_id/changes. معرف العملية للحزمة ارتباط منطقي لا FK إلى جدول حزم غير موجود. احفظ IDs المنشأة/الموجودة والحقول المسموحة؛ لا كلمات مرور أو نص ملاحظات الكابتن.
- تعديل الملاحظات الداخلية يمكن تدقيقه ببيان notes_changed دون نسخ محتواها. إعادة تعيين كلمة المرور تسجل حدوث العملية ونتيجتها فقط.

```text
+ Id: Guid {get; private set;}
+ ActorUserId: Guid? {get; private set;}
+ SubjectUserId: Guid? {get; private set;}
+ SessionId: Guid? {get; private set;}
+ EventType: string {get; private set;}
+ ResourceType: string? {get; private set;}
+ ResourceId: string? {get; private set;}
+ Outcome: string {get; private set;}
+ OccurredAt: DateTimeOffset {get; private set;}
+ Reason: string? {get; private set;}
+ Changes: JsonDocument? {get; private set;}
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `ApplicationUser` | ActorUserId | 0..* → 0..1 |
| association | `ApplicationUser` | SubjectUserId | 0..* → 0..1 |
| association | `UserSession` | SessionId | 0..* → 0..1 |

## CaptainRatingSummary

`ReadModels / Queries` · **read model** · draw.io page `p059`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `readmodels.captain_rating_summary`

- المصدر accounts.captains.admin_rating؛ لا average_rating أو ratings_count أو تجميع آراء في النسخة الأولى.
- الكابتن يرى النجوم والقيمة من خمسة، ويظهر غياب التقييم بوضوح. العرض لا يحسب قيمة مختلفة عن السيرفر.
- تغيير التقييم للأدمن وحده مع التدقيق. سجل التقييمات من audit_events عند حاجة الإدارة؛ لا جدول حقائق خاماً جديداً بلا حاجة.
Read projection only. Query adapter filters by actor and maps it to a role DTO.

```text
+ CaptainUserId: Guid {get; init;}
+ RatingValue: decimal? {get; init;}
+ RatedAt: DateTimeOffset? {get; init;}
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IReadRow` | read projection |  →  |

## CaptainDeliveryStatistics

`ReadModels / Queries` · **read model** · draw.io page `p059`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `readmodels.captain_delivery_statistics`

- إجمالي منذ بدء العمل: delivered_orders_count لطلبات الكابتن التي أتمها، وearnings_fils صافي أجور التوصيل بعد العمولة المثبتة لكل طلب.
- تربط الطلبات بإسناد الكابتن الذي أتم التسليم؛ لا يحتسب طلب أعيد إسناده لكابتن لم يكمله، ولا تجمع الإسنادات المتعددة فتكرر الطلب.
- لا تستخدم نسبة العمولة الحالية لإعادة حساب طلب قديم. snapshot=NULL ليست عمولة صفر؛ يعاد الصافي غير متاح عند نقص بيانات لازمة حتى معالجة المصدر.
- الصافي هنا بعد عمولة شهم، وليس بعد الوقود والمصاريف الشخصية. الشحن ليس ربحاً، وثمن الوجبة الذي يمر بيد الكابتن ليس أجرة توصيل.
- لا تحصر الملخص بنافذة سجل الخصومات. معالجة إلغاء عملية مكتملة/عكسها المالي ما زالت تحتاج سياسة صريحة.
Read projection only. Query adapter filters by actor and maps it to a role DTO.

```text
+ CaptainUserId: Guid {get; init;}
+ DeliveredOrdersCount: long {get; init;}
+ EarningsFils: long? {get; init;}
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IReadRow` | read projection |  →  |

## CaptainCompletedDelivery

`ReadModels / Queries` · **read model** · draw.io page `p059`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `readmodels.captain_completed_deliveries`

- READ MODEL/استعلام مقترح من الجداول الأصلية؛ لا جدول PreviousOrders ينسخ الطلب عند التسليم.
- صفحة تفاصيل كل طلب سابق تقرأ السجل الصحيح الخاص بالكابتن. فراغ الحقول الاختيارية يخفي صفوفها.
- لا تثبت إتاحة تاريخية غير محدودة لبيانات العميل؛ مدة الاحتفاظ/التعمية لا تزال مفتوحة.
- القراءة المرقمة/بالمؤشر تمنع تنزيل كل السجل دفعة واحدة، ولا تستدعي API تفاصيل لكل صف تلقائياً.
Read projection only. Query adapter filters by actor and maps it to a role DTO.

```text
+ OrderId: Guid {get; init;}
+ AssignmentId: Guid {get; init;}
+ CaptainUserId: Guid {get; init;}
+ MerchantName: string {get; init;}
+ DestinationAreaName: string {get; init;}
+ CustomerName: string? {get; init;}
+ CustomerPhone: string? {get; init;}
+ DeliveryNotes: string? {get; init;}
+ DeliveryFeeFils: long {get; init;}
+ DeliveredAt: DateTimeOffset {get; init;}
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IReadRow` | read projection |  →  |

## MerchantAccountStatus

`ReadModels / Queries` · **read model** · draw.io page `p059`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `readmodels.merchant_account_status`

- قراءة إدارية لحساب واحد لكل فرع. أزيلت linked_accounts_count/has_login_account لأن وجود مرجع حساب غير NULL شرط إنشاء الفرع الناجح.
- التعطيل لا يعني أن الحساب غير موجود. الأدمن يدير نشاط الحساب والمتجر والجلسات؛ الحذف الفعلي يحتاج سياسة احتفاظ مستقلة.
- لا تعاد كلمة مرور أو Hash أو Token للإدارة أو التاجر.
Read projection only. Query adapter filters by actor and maps it to a role DTO.

```text
+ MerchantId: Guid {get; init;}
+ UserId: Guid {get; init;}
+ MerchantIsActive: bool {get; init;}
+ LoginIsActive: bool {get; init;}
+ CreatedAt: DateTimeOffset {get; init;}
+ UpdatedAt: DateTimeOffset {get; init;}
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IReadRow` | read projection |  →  |

## MerchantOrderHistory

`ReadModels / Queries` · **read model** · draw.io page `p059`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `readmodels.merchant_order_history`

- نفس المصدر يخدم تبويبات الفوري والمؤجل والجاري والسابق بفلاتر مناسبة، ولا توجد نسخة للطلب في كل تبويب.
- السجل يشمل الطلبات المسلمة والملغاة والمنتهية دون قبول عند طلبها بالفلاتر، وليس المسلمة فقط.
- الكابتن الذي أتم طلباً سابقاً يستخرج من الإسناد النهائي المرتبط بحدث التسليم، لا من current_assignment_id الذي يصبح NULL بعد النهاية. لا يعرض كابتن مجدول مستقبلي على أنه كابتن تنفيذ جارٍ.
- تفاصيل طلب واحد تستكمل من orders: اسم/هاتف العميل والملاحظات الاختيارية، منطقة التسليم، الأجرة، لقطة المتجر/الاستلام والمراحل المسموح عرضها؛ لا نجلب هذه التفاصيل لكل صف مقدماً.
- ترقيم Keyset مقترح بالزوج (created_at, order_id) وبحد حجم صفحة؛ لا شرط COUNT شامل مع كل تحديث ولا تحميل كل السجل مرة واحدة.
- يحتوي اسم العميل/هاتفه في التفاصيل بحسب سياسة الاحتفاظ والتفويض؛ لا تعرض أسباب تدقيق داخلية أو أثر محفظة الكابتن للتاجر.
- سياسة تقليل بيانات الكابتن تطبق على كل واجهات Merchant، وليس صفحة الخريطة وحدها: اسم أول فقط، لا هاتف ولا اسم كامل ولا GPS في تفاصيل طلب مكتمل أو سجل الطلبات.
Read projection only. Query adapter filters by actor and maps it to a role DTO.

```text
+ OrderId: Guid {get; init;}
+ MerchantId: Guid {get; init;}
+ OrderKind: string {get; init;}
+ Status: string {get; init;}
+ DestinationAreaId: Guid {get; init;}
+ DestinationAreaName: string {get; init;}
+ DeliveryFeeFils: long {get; init;}
+ ScheduledPickupAt: DateTimeOffset? {get; init;}
+ CreatedAt: DateTimeOffset {get; init;}
+ UpdatedAt: DateTimeOffset {get; init;}
+ DeliveredAt: DateTimeOffset? {get; init;}
+ CancelledAt: DateTimeOffset? {get; init;}
+ CurrentAssignmentId: Guid? {get; init;}
+ CurrentCaptainFirstName: string? {get; init;}
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IReadRow` | read projection |  →  |

## MerchantCurrentOrderTracking

`ReadModels / Queries` · **read model** · draw.io page `p059`

**Status:** R4 storage / projection mapping; methods proposed

**ERD source:** `readmodels.merchant_current_order_tracking`

- سياسة خصوصية R2 بتفويض صاحب المشروع: التاجر يرى طلب فرعه فقط، والاسم الأول للكابتن المسؤول، وحالة الطلب.
- الموقع الدقيق متاح فقط أثناء رحلة الاستلام: إسناد فعلي جارٍ وطلب accepted/heading_to_pickup، بما فيها فترة الوصول قبل تم الاستلام. لا موقع لمجرد الالتزام المؤجل.
- عند تم الاستلام picked_up يوقف اشتراك موقع التاجر وتصبح جميع حقول الموقع والدقة والأوقات والمؤشر والتقادم NULL. تستمر حالات بدء التوصيل والتسليم دون GPS العميل/الكابتن للتاجر.
- عند الإلغاء أو التسليم أو إعادة الإسناد أو تعطيل الحساب/سحب التفويض يوقف البث القديم فوراً، ويتحقق السيرفر من صلاحية الإرسال؛ اسم Group ليس إذناً.
- هاتف الكابتن ومعرف جلسة Auth ومحفظته وتحركاته الأخرى غير موجودة في Merchant response. التواصل عند الحاجة عبر الإدارة في النسخة الأولى؛ لا نضيف خدمة أرقام وسيطة مدفوعة.
- إعادة الاتصال تعيد فحص التفويض وSnapshot حديثاً؛ أي رسالة لإسناد قديم تهمل. لا يعاد عرض موقع سبق حجبه من cache قديم.
- المصدر: merchants.user_id -> orders -> الإسناد الجاري -> captain_latest_locations. الموقع يقبل مرة واحدة ويعاد استخدامه؛ لا حفظ لكل تاجر ولا polling كل ثانية.
- الإتاحة/التتبع للأدمن موضوع تفويض مستقل؛ هذا المنع يخص التاجر ولا يوقف GPS اللازم للرحلة. لا أرشيف مسارات كامل في الإصدار الأول.
Read projection only. Query adapter filters by actor and maps it to a role DTO.

```text
+ OrderId: Guid {get; init;}
+ MerchantId: Guid {get; init;}
+ OrderKind: string {get; init;}
+ OrderStatus: string {get; init;}
+ AssignmentId: Guid? {get; init;}
+ CaptainFirstName: string? {get; init;}
+ PickupPoint: GeoPoint {get; init;}
+ DestinationAreaName: string {get; init;}
+ CaptainPosition: GeoPoint? {get; init;}
+ AccuracyM: double? {get; init;}
+ LocationCapturedAt: DateTimeOffset? {get; init;}
+ LocationReceivedAt: DateTimeOffset? {get; init;}
+ LocationRevision: string? {get; init;}
+ IsLocationStale: bool? {get; init;}
+ TrackingState: string {get; init;}
+ SnapshotAt: DateTimeOffset {get; init;}
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IReadRow` | read projection |  →  |

## GeoPoint

`Shared / Domain` · **value object** · draw.io page `p009`

**Status:** Proposed technical design

Validate finite ranges; reject (0,0) pickup. Infrastructure maps to Point SRID 4326; longitude is X.

```text
+ Latitude: double {get;}
+ Longitude: double {get;}
──────── operations ────────
+ Create(latitude: double, longitude: double): GeoPoint
+ IsValidPickup(): bool
```

## Money

`Shared / Domain` · **value object** · draw.io page `p009`

**Status:** Proposed technical design

Currency is JOD; integer fils stored; checked arithmetic.

```text
+ Fils: long {get;}
──────── operations ────────
+ FromFils(fils: long): Money
+ ToJod(): decimal
```

## CommissionSnapshot

`Finance / Domain` · **value object** · draw.io page `p049`

**Status:** Proposed technical design

```text
+ RateBps: int {get;}
+ AmountFils: long {get;}
```

## CommissionCalculator

`Finance / Domain` · **service** · draw.io page `p049`

**Status:** Proposed technical design

Nonnegative fee/rate. Checked integer arithmetic; round positive products to nearest fils, half up. No binary floating-point.

```text
──────── operations ────────
+ Calculate(feeFils: long, rateBps: int): CommissionSnapshot
```

## OrderTransitionPolicy

`Orders / Domain` · **policy** · draw.io page `p031`

**Status:** Proposed technical design

Arrival remains after reassignment; delivered cancellation refused pending D-P48; Captain cannot cancel or decline.
Use the same domain transition predicates for display checks and mutation. Status and role are never substitutes for resource ownership, live assignment or first-arrival guards.

```text
──────── operations ────────
+ CanArrive(order: Order): bool
+ CanPickup(order: Order): bool
+ CanStartDelivery(order: Order): bool
+ CanComplete(order: Order): bool
+ CanMerchantCancel(order: Order): bool
+ CanAdminCancel(order: Order): bool
```

## AreaHierarchyPolicy

`Catalogue / Domain` · **policy** · draw.io page `p024`

**Status:** Proposed technical design

Root or one child level; same governorate; no cycle/self-parent. Scoped name collision checks also require the store transaction.

```text
──────── operations ────────
+ ValidateParent(area: Area, parent: Area?): void
+ NormalizeName(name: string): string
```

## CaptainEligibilityPolicy

`Dispatch / Domain` · **policy** · draw.io page `p039`

**Status:** Proposed technical design

Account, availability, current assignment, freshness, accuracy, scheduled commitment guard. No invented wallet floor (D-P41). Facts assembled server-side under command locks; client-provided eligibility never grants acceptance.

```text
──────── operations ────────
+ Evaluate(facts: EligibilityFacts, now: DateTimeOffset): EligibilityResult
```

## EligibilityFacts

`Dispatch / Domain` · **record** · draw.io page `p039`

**Status:** Proposed technical design

Verify current session and server receipt time. Candidate clock-corrected capture age remains separately pending C7.

```text
+ AccountActive: bool
+ IsAvailable: bool
+ HasLiveAssignment: bool
+ LocationReceivedAt: DateTimeOffset?
+ LocationAccuracyM: double?
+ NextCommitmentAt: DateTimeOffset?
+ LocationFromCurrentSession: bool
```

## EligibilityResult

`Dispatch / Domain` · **record** · draw.io page `p039`

**Status:** Proposed technical design

```text
+ Eligible: bool
+ ReasonCodes: string[]
```

## TrackingVisibilityPolicy

`Tracking / Domain` · **policy** · draw.io page `p044`

**Status:** Proposed technical design

Only own order plus active assignment on pickup leg; authorization is checked separately. Location withheld at pickup.

```text
──────── operations ────────
+ CanMerchantTrack(orderStage: string, hasAuthorizedLiveAssignment: bool): bool
```

## WalletRechargePolicy

`Finance / Domain` · **policy** · draw.io page `p049`

**Status:** Proposed technical design

amount > 0; checked balance + amount <= 5000. Existing over-cap balances remain, not silently clamped.

```text
──────── operations ────────
+ Validate(balanceFils: long, amountFils: long): void
```

## OperationContext

`Shared / Application` · **record** · draw.io page `p009`

**Status:** Proposed technical design

Constructed from verified server auth + headers; never trust client actor/role fields. Secrets excluded from fingerprints/logs and stored responses.

```text
+ ActorUserId: Guid
+ SessionId: Guid
+ Roles: string[]
+ OperationId: Guid
+ IdempotencyKey: Guid?
+ RequestFingerprint: string?
```

## PageQuery

`Shared / Contracts` · **request** · draw.io page `p009`

**Status:** Proposed technical design

Query binding; enforce server maximum page size.

```text
+ Cursor: string?
+ Limit: int
+ Search: string?
```

## PageResult<T>

`Shared / Contracts` · **record** · draw.io page `p009`

**Status:** Proposed technical design

```text
+ Items: IReadOnlyList<T>
+ NextCursor: string?
```

## EmptyRequest

`Shared / Contracts` · **request** · draw.io page `p009`

**Status:** Proposed technical design

No JSON body required.

```text
```

## ResourceIdRequest

`Shared / Contracts` · **request** · draw.io page `p009`

**Status:** Proposed technical design

```text
+ Id: Guid {route}
```

## OrderActionRequest

`Orders / Contracts` · **request** · draw.io page `p031`

**Status:** Proposed technical design

```text
+ OrderId: Guid {route}
```

## ChangeReceipt

`Shared / Contracts` · **record** · draw.io page `p009`

**Status:** Proposed technical design

```text
+ ResourceId: string
+ ChangedAt: DateTimeOffset
+ Outcome: string
```

## OperationError

`Shared / Application` · **record** · draw.io page `p009`

**Status:** Proposed technical design

```text
+ Code: string
+ HttpStatus: int
+ FieldErrors: IReadOnlyDictionary<string,string[]>
```

## DomainRuleException

`Shared / Application` · **exception** · draw.io page `p010`

**Status:** Proposed technical design

Translated into safe RFC 9457 ProblemDetails. Internal stack traces never serialized.

```text
+ Code: string
+ FieldErrors: IReadOnlyDictionary<string,string[]>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `Exception` | inherits |  →  |

## LoginRequest

`Identity / Contracts` · **record** · draw.io page `p011`

**Status:** Proposed technical design

No public sign-up. Invalid role/client combination rejected. Secret never enters idempotency/outbox/audit.

```text
+ UserName: string
+ Password: string {secret}
+ ClientType: string
```

## RefreshRequest

`Identity / Contracts` · **record** · draw.io page `p011`

**Status:** Proposed technical design

Mobile body; web refresh transport is an adapter concern, proposed HttpOnly secure cookie + CSRF protection.

```text
+ RefreshToken: string {secret}
```

## TokenResponse

`Identity / Contracts` · **record** · draw.io page `p012`

**Status:** Proposed technical design

RefreshToken body for mobile only; web adapter sets cookie. Never cache/replay in generic idempotency storage.

```text
+ AccessToken: string {secret}
+ AccessExpiresAt: DateTimeOffset
+ RefreshToken: string? {secret}
+ SessionExpiresAt: DateTimeOffset
```

## MeDto

`Identity / Contracts` · **record** · draw.io page `p012`

**Status:** Proposed technical design

```text
+ UserId: Guid
+ UserName: string
+ Roles: string[]
+ DisplayName: string?
```

## PushRegistrationRequest

`Identity / Contracts` · **record** · draw.io page `p012`

**Status:** Proposed technical design

Owner session from auth; revoke prior association for a token when device session rotates.

```text
+ Token: string {secret}
+ Platform: string
```

## DeletionRequestDto

`Identity / Contracts` · **record** · draw.io page `p012`

**Status:** Proposed technical design

Pending or Completed only if evidenced. Retention and actual erasure unresolved D-P50.

```text
+ RequestedAt: DateTimeOffset?
+ State: string
```

## CreateCaptainRequest

`Accounts / Contracts` · **record** · draw.io page `p018`

**Status:** Proposed technical design

```text
+ FullName: string
+ PhoneNumber: string
+ UserName: string
+ InitialPassword: string {secret}
+ WorkGovernorateId: Guid?
```

## CaptainProfileRequest

`Accounts / Contracts` · **record** · draw.io page `p018`

**Status:** Proposed technical design

No password field; username reservations checked on rename.

```text
+ CaptainId: Guid {route}
+ FullName: string
+ PhoneNumber: string
+ UserName: string
+ WorkGovernorateId: Guid?
```

## PasswordResetRequest

`Accounts / Contracts` · **record** · draw.io page `p018`

**Status:** Proposed technical design

Explicit command. No current password retrieved or returned.

```text
+ UserId: Guid {route}
+ NewPassword: string {secret}
```

## SetAccountStatusRequest

`Accounts / Contracts` · **record** · draw.io page `p018`

**Status:** Proposed technical design

```text
+ UserId: Guid {route}
+ Active: bool
+ Reason: string?
```

## CaptainRatingRequest

`Accounts / Contracts` · **record** · draw.io page `p018`

**Status:** Proposed technical design

0 is rated; null is no rating; notes-only edit leaves rating metadata unchanged.

```text
+ CaptainId: Guid {route}
+ Value: decimal?
+ AdminNotes: string?
```

## AdminCaptainDto

`Accounts / Contracts` · **record** · draw.io page `p018`

**Status:** Proposed technical design

```text
+ CaptainId: Guid
+ UserName: string
+ FullName: string?
+ PhoneNumber: string
+ WorkGovernorateId: Guid?
+ AccountActive: bool
+ IsAvailable: bool
+ Eligibility: EligibilityResult
+ WalletBalanceFils: long
+ RatingValue: decimal?
+ RatedAt: DateTimeOffset?
+ RatedByUserId: Guid?
+ AdminNotes: string?
+ DeliveredCount: long
```

## CaptainProfileDto

`Accounts / Contracts` · **record** · draw.io page `p019`

**Status:** Proposed technical design

```text
+ FirstName: string?
+ PhoneNumber: string
+ AccountActive: bool
+ WorkGovernorateId: Guid?
```

## CaptainRatingDto

`Accounts / Contracts` · **record** · draw.io page `p019`

**Status:** Proposed technical design

No admin identity or internal notes.

```text
+ RatingValue: decimal?
+ RatedAt: DateTimeOffset?
```

## CreateMerchantRequest

`Accounts / Contracts` · **record** · draw.io page `p019`

**Status:** Proposed technical design

```text
+ StoreName: string
+ CategoryId: Guid
+ PhoneNumber: string
+ UserName: string
+ InitialPassword: string {secret}
+ PickupAreaId: Guid
+ PickupPoint: GeoPoint
```

## MerchantProfileRequest

`Accounts / Contracts` · **record** · draw.io page `p019`

**Status:** Proposed technical design

```text
+ MerchantId: Guid {route}
+ StoreName: string
+ CategoryId: Guid
+ PhoneNumber: string
+ UserName: string
+ IsActive: bool
```

## MerchantPickupRequest

`Accounts / Contracts` · **record** · draw.io page `p019`

**Status:** Proposed technical design

```text
+ MerchantId: Guid {route}
+ AreaId: Guid
+ Position: GeoPoint
```

## AdminMerchantDto

`Accounts / Contracts` · **record** · draw.io page `p019`

**Status:** Proposed technical design

```text
+ MerchantId: Guid
+ UserId: Guid
+ UserName: string
+ StoreName: string
+ CategoryId: Guid
+ StorePhoneNumber: string
+ MerchantActive: bool
+ LoginActive: bool
+ Pickup: PickupDto?
```

## MerchantAccountDto

`Accounts / Contracts` · **record** · draw.io page `p019`

**Status:** Proposed technical design

```text
+ StoreName: string
+ CategoryName: string
+ StorePhoneNumber: string
+ CanCreateOrders: bool
+ Pickup: PickupDto?
```

## PickupDto

`Accounts / Contracts` · **record** · draw.io page `p019`

**Status:** Proposed technical design

```text
+ Label: string?
+ Position: GeoPoint
+ AreaName: string
+ IsActive: bool
```

## ReferenceUpsertRequest

`Catalogue / Contracts` · **record** · draw.io page `p024`

**Status:** Proposed technical design

Shared shape for Governorate/Category; id absent on create.

```text
+ Id: Guid? {route}
+ NameAr: string
+ NameEn: string?
+ IsActive: bool
```

## ReferenceDto

`Catalogue / Contracts` · **record** · draw.io page `p024`

**Status:** Proposed technical design

```text
+ Id: Guid
+ NameAr: string
+ NameEn: string?
+ IsActive: bool
```

## AreaUpsertRequest

`Catalogue / Contracts` · **record** · draw.io page `p024`

**Status:** Proposed technical design

Adding a child does not delete the parent or migrate existing orders/prices/coverage.

```text
+ Id: Guid? {route}
+ GovernorateId: Guid
+ ParentAreaId: Guid?
+ NameAr: string
+ NameEn: string?
+ Aliases: string[]
+ AdminNotes: string?
+ IsActive: bool
```

## AdminAreaDto

`Catalogue / Contracts` · **record** · draw.io page `p024`

**Status:** Proposed technical design

```text
+ Id: Guid
+ GovernorateId: Guid
+ ParentAreaId: Guid?
+ NameAr: string
+ NameEn: string?
+ Aliases: string[]
+ AdminNotes: string?
+ IsActive: bool
+ EffectiveActive: bool
+ SubdivisionCount: long
+ MerchantCoverageCount: long
+ OrderCount: long
```

## AreaBundleDraft

`Catalogue / Contracts` · **record** · draw.io page `p024`

**Status:** Proposed technical design

Preview draft only; no table.

```text
+ GovernorateId: Guid
+ Areas: IReadOnlyList<AreaDraft>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| composition | `AreaDraft` | areas | 1 → 1..* |

## AreaDraft

`Catalogue / Contracts` · **record** · draw.io page `p025`

**Status:** Proposed technical design

```text
+ ClientRowId: Guid
+ NameAr: string
+ Aliases: string[]
+ AdminNotes: string?
+ Children: IReadOnlyList<SubdivisionDraft>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| composition | `SubdivisionDraft` | children | 1 → 0..* |

## SubdivisionDraft

`Catalogue / Contracts` · **record** · draw.io page `p025`

**Status:** Proposed technical design

```text
+ ClientRowId: Guid
+ NameAr: string
+ Aliases: string[]
+ AdminNotes: string?
```

## AreaBundlePlan

`Catalogue / Contracts` · **record** · draw.io page `p025`

**Status:** Proposed technical design

```text
+ Fingerprint: string
+ GovernorateId: Guid
+ Items: IReadOnlyList<AreaPlanItem>
+ NewAreas: int
+ NewSubdivisions: int
+ ReusedCount: int
+ Errors: IReadOnlyList<OperationError>
```

## AreaPlanItem

`Catalogue / Contracts` · **record** · draw.io page `p025`

**Status:** Proposed technical design

Action create or reuse; ambiguity is an error. Existing entities unchanged.

```text
+ ClientRowId: Guid
+ ParentClientRowId: Guid?
+ ExistingId: Guid?
+ NameAr: string
+ Action: string
```

## CommitAreaBundleRequest

`Catalogue / Contracts` · **record** · draw.io page `p025`

**Status:** Proposed technical design

```text
+ Draft: AreaBundleDraft
+ ReviewedFingerprint: string
```

## BundleReceipt

`Catalogue / Contracts` · **record** · draw.io page `p025`

**Status:** Proposed technical design

```text
+ CreatedIds: Guid[]
+ ReusedIds: Guid[]
+ NewAreas: int
+ NewSubdivisions: int
```

## MerchantAreaRequest

`Pricing / Contracts` · **record** · draw.io page `p028`

**Status:** Proposed technical design

```text
+ MerchantId: Guid {route}
+ AreaId: Guid {route}
```

## PriceRequest

`Pricing / Contracts` · **record** · draw.io page `p028`

**Status:** Proposed technical design

```text
+ MerchantId: Guid {route}
+ AreaId: Guid {route}
+ FeeFils: long
+ IsActive: bool
```

## CoverageRequest

`Pricing / Contracts` · **record** · draw.io page `p028`

**Status:** Proposed technical design

explicit / all_active / none. Select all uses whole active catalogue, no search filtering.

```text
+ MerchantId: Guid {route}
+ AreaIds: Guid[]
+ Mode: string
```

## PricingRowDto

`Pricing / Contracts` · **record** · draw.io page `p028`

**Status:** Proposed technical design

```text
+ AreaId: Guid
+ AreaName: string
+ Covered: bool
+ FeeFils: long?
+ PriceActive: bool
+ EffectiveAreaActive: bool
```

## PricingCopyDraft

`Pricing / Contracts` · **record** · draw.io page `p028`

**Status:** Proposed technical design

Mode missing_only or replace explicitly selected; proposed names, behavior must match current approved preview.

```text
+ TargetId: Guid {route}
+ SourceId: Guid
+ Mode: string
```

## PricingCopyPlan

`Pricing / Contracts` · **record** · draw.io page `p028`

**Status:** Proposed technical design

```text
+ Fingerprint: string
+ Changes: IReadOnlyList<PriceChangeDto>
+ UnchangedCount: int
```

## PriceChangeDto

`Pricing / Contracts` · **record** · draw.io page `p028`

**Status:** Proposed technical design

```text
+ AreaId: Guid
+ BeforeFils: long?
+ AfterFils: long
+ BeforeActive: bool?
+ AfterActive: bool
```

## CommitPricingCopyRequest

`Pricing / Contracts` · **record** · draw.io page `p029`

**Status:** Proposed technical design

```text
+ Draft: PricingCopyDraft
+ ReviewedFingerprint: string
```

## DestinationDto

`Pricing / Contracts` · **record** · draw.io page `p029`

**Status:** Proposed technical design

Only active covered priced destinations for the authenticated Merchant. No internal notes.

```text
+ AreaId: Guid
+ GovernorateName: string
+ AreaName: string
+ ParentName: string?
+ FeeFils: long
```

## CreateOrderRequest

`Orders / Contracts` · **record** · draw.io page `p031`

**Status:** Proposed technical design

Merchant resolved from session. Server supplies current fee and pickup snapshot; no client price authority.
C6 ExpectedFeeFils candidate is shown in PendingCreateOrderContract. Current DTO is unchanged.

```text
+ DestinationAreaId: Guid
+ Kind: string
+ ScheduledPickupAt: DateTimeOffset?
+ CustomerName: string?
+ CustomerPhone: string?
+ DeliveryNotes: string?
+ PickupInstructions: string?
```

## CancelOrderRequest

`Orders / Contracts` · **record** · draw.io page `p031`

**Status:** Proposed technical design

```text
+ OrderId: Guid {route}
+ Reason: string?
```

## ConfirmCommitmentRequest

`Orders / Contracts` · **record** · draw.io page `p031`

**Status:** Proposed technical design

Current unstarted commitment can be replaced only via approved guard. No clock auto-start.

```text
+ OrderId: Guid {route}
+ CaptainId: Guid
```

## StartCommitmentRequest

`Orders / Contracts` · **record** · draw.io page `p032`

**Status:** Proposed technical design

```text
+ CommitmentId: Guid {route}
```

## OrderOutcomeDto

`Orders / Contracts` · **record** · draw.io page `p032`

**Status:** Proposed technical design

Own/current-or-historical assignment scope; reassigned is distinct from cancellation.

```text
+ OrderId: Guid
+ Outcome: string
+ DeliveredAt: DateTimeOffset?
```

## DeliveryReceipt

`Orders / Contracts` · **record** · draw.io page `p032`

**Status:** Proposed technical design

```text
+ OrderId: Guid
+ DeliveredAt: DateTimeOffset
```

## AssignmentDto

`Orders / Contracts` · **record** · draw.io page `p032`

**Status:** Proposed technical design

Admin-only.

```text
+ AssignmentId: Guid
+ CaptainId: Guid
+ StartedAt: DateTimeOffset
+ EndedAt: DateTimeOffset?
+ StartReason: string
+ EndReason: string?
```

## OrderEventDto

`Orders / Contracts` · **record** · draw.io page `p032`

**Status:** Proposed technical design

Admin-only.

```text
+ EventType: string
+ OccurredAt: DateTimeOffset
+ ActorUserId: Guid?
+ Reason: string?
```

## AdminOrderDto

`Orders / Contracts` · **record** · draw.io page `p032`

**Status:** Proposed technical design

```text
+ OrderId: Guid
+ MerchantId: Guid
+ Kind: string
+ Status: string
+ DestinationAreaName: string
+ Pickup: PickupDto
+ CustomerName: string?
+ CustomerPhone: string?
+ DeliveryNotes: string?
+ PickupInstructions: string?
+ FeeFils: long
+ CommissionRateBps: int?
+ CommissionFils: long?
+ ScheduledPickupAt: DateTimeOffset?
+ ArrivedAt: DateTimeOffset?
+ DeliveredAt: DateTimeOffset?
+ CancelledAt: DateTimeOffset?
+ Assignments: IReadOnlyList<AssignmentDto>
+ Events: IReadOnlyList<OrderEventDto>
```

## MerchantOrderDto

`Orders / Contracts` · **record** · draw.io page `p032`

**Status:** Proposed technical design

No Captain phone/full name/user id/session id/wallet/rating or embedded location.

```text
+ OrderId: Guid
+ Kind: string
+ Status: string
+ DestinationAreaName: string
+ FeeFils: long
+ CustomerName: string?
+ CustomerPhone: string?
+ DeliveryNotes: string?
+ PickupInstructions: string?
+ CaptainFirstName: string?
+ CanCancel: bool
+ ScheduledPickupAt: DateTimeOffset?
+ ArrivedAt: DateTimeOffset?
+ CreatedAt: DateTimeOffset
+ DeliveredAt: DateTimeOffset?
+ CancelledAt: DateTimeOffset?
```

## CaptainActiveOrderDto

`Orders / Contracts` · **record** · draw.io page `p032`

**Status:** Proposed technical design

```text
+ OrderId: Guid
+ AssignmentId: Guid
+ Stage: string
+ MerchantName: string
+ Pickup: PickupDto
+ DestinationAreaName: string
+ CustomerName: string?
+ CustomerPhone: string?
+ DeliveryNotes: string?
+ PickupInstructions: string?
+ FullFeeFils: long
+ PickupArrivedAt: DateTimeOffset?
```

## CaptainCompletedDeliveryDto

`Orders / Contracts` · **record** · draw.io page `p032`

**Status:** Proposed technical design

```text
+ OrderId: Guid
+ MerchantName: string
+ DestinationAreaName: string
+ CustomerName: string?
+ CustomerPhone: string?
+ DeliveryNotes: string?
+ FullFeeFils: long
+ DeliveredAt: DateTimeOffset
```

## CommitmentDto

`Orders / Contracts` · **record** · draw.io page `p033`

**Status:** Proposed technical design

```text
+ CommitmentId: Guid
+ OrderId: Guid
+ ScheduledPickupAt: DateTimeOffset
+ MerchantName: string
+ Pickup: PickupDto
+ DestinationAreaName: string
+ FeeFils: long
+ CanStart: bool
```

## OfferDto

`Dispatch / Contracts` · **record** · draw.io page `p039`

**Status:** Proposed technical design

Offer recipient only; read does not reserve the order.

```text
+ OfferId: Guid
+ OrderId: Guid
+ MerchantName: string
+ Pickup: PickupDto
+ DestinationAreaName: string
+ FullFeeFils: long
+ ExpiresAt: DateTimeOffset
+ Mode: string
```

## AcceptOfferRequest

`Dispatch / Contracts` · **record** · draw.io page `p039`

**Status:** Proposed technical design

```text
+ OfferId: Guid {route}
```

## PrivateOfferRequest

`Dispatch / Contracts` · **record** · draw.io page `p040`

**Status:** Proposed technical design

Private offer acceptance still atomic and eligibility checked. Not a forced reassignment.

```text
+ OrderId: Guid {route}
+ CaptainId: Guid
```

## BroadcastRequest

`Dispatch / Contracts` · **record** · draw.io page `p040`

**Status:** Proposed technical design

```text
+ Enabled: bool
```

## DispatchSettingsDto

`Dispatch / Contracts` · **record** · draw.io page `p040`

**Status:** Proposed technical design

Start 3000, max 10000; other values unresolved D-P46. Must not use demo defaults in production.

```text
+ PublicDispatchEnabled: bool
+ InitialRadiusM: int
+ MaximumRadiusM: int
+ BatchSize: int
+ BatchWindowSeconds: int
+ PolicyRevision: long
```

## DispatchSettingsRequest

`Dispatch / Contracts` · **record** · draw.io page `p040`

**Status:** Proposed technical design

Only approved values accepted after D-P46. Radius bounds fixed by current decision.

```text
+ BatchSize: int
+ BatchWindowSeconds: int
+ ExpectedRevision: long
```

## DispatchQueueItemDto

`Dispatch / Contracts` · **record** · draw.io page `p040`

**Status:** Proposed technical design

```text
+ OrderId: Guid
+ AttemptId: Guid?
+ Status: string
+ HandedOffAt: DateTimeOffset?
+ Reason: string?
```

## LocationSample

`Tracking / Contracts` · **record** · draw.io page `p044`

**Status:** Proposed technical design

Captain/session from auth; server ReceivedAt authoritative freshness; reject out-of-order samples.

```text
+ Position: GeoPoint
+ AccuracyM: double
+ CapturedAt: DateTimeOffset
+ SequenceNumber: long?
```

## AvailabilityRequest

`Tracking / Contracts` · **record** · draw.io page `p044`

**Status:** Proposed technical design

```text
+ Available: bool
```

## AvailabilityDto

`Tracking / Contracts` · **record** · draw.io page `p044`

**Status:** Proposed technical design

```text
+ Available: bool
+ Eligibility: EligibilityResult
```

## MerchantTrackingDto

`Tracking / Contracts` · **record** · draw.io page `p044`

**Status:** Proposed technical design

Position fields always null when withheld; revision tags suppress late frames for old assignment.

```text
+ OrderId: Guid
+ AssignmentId: Guid?
+ CaptainFirstName: string?
+ Position: GeoPoint?
+ AccuracyM: double?
+ CapturedAt: DateTimeOffset?
+ ReceivedAt: DateTimeOffset?
+ Revision: string?
+ State: string
+ IsStale: bool?
+ SnapshotAt: DateTimeOffset
```

## AdminTrackingDto

`Tracking / Contracts` · **record** · draw.io page `p044`

**Status:** Proposed technical design

Admin permission separate from Merchant tracking.

```text
+ CaptainId: Guid
+ FullName: string?
+ Position: GeoPoint?
+ AccuracyM: double?
+ CapturedAt: DateTimeOffset?
+ ReceivedAt: DateTimeOffset?
+ IsStale: bool
+ ActiveOrderId: Guid?
```

## PickupRouteDto

`Tracking / Contracts` · **record** · draw.io page `p044`

**Status:** Proposed technical design

Route to merchant pickup only; no customer destination GPS route; no fee calculation from route.

```text
+ DistanceMeters: int
+ DurationSeconds: long
+ EncodedPolyline: string
+ CalculatedAt: DateTimeOffset
```

## RouteQuery

`Tracking / Contracts` · **record** · draw.io page `p045`

**Status:** Proposed technical design

Internal provider input; REST endpoint takes own OrderId, resolves points server-side.

```text
+ Origin: GeoPoint
+ MerchantPickup: GeoPoint
```

## RechargeRequest

`Finance / Contracts` · **record** · draw.io page `p049`

**Status:** Proposed technical design

Admin confirms external cash/bank/CliQ handling; no bank API calls.

```text
+ CaptainId: Guid {route}
+ AmountFils: long
+ TransferMethod: string
+ ExternalReference: string?
+ ExternalVerificationConfirmed: bool
```

## RechargeDto

`Finance / Contracts` · **record** · draw.io page `p049`

**Status:** Proposed technical design

Admin-only recharge history; no invented historical balance-after value.

```text
+ RechargeId: Guid
+ AmountFils: long
+ TransferMethod: string
+ ExternalReference: string?
+ ConfirmedByUserId: Guid
+ ConfirmedAt: DateTimeOffset
```

## WalletDebitDto

`Finance / Contracts` · **record** · draw.io page `p050`

**Status:** Proposed technical design

```text
+ EntryId: Guid
+ OrderId: Guid
+ DeltaFils: long
+ CreatedAt: DateTimeOffset
```

## CaptainWalletDto

`Finance / Contracts` · **record** · draw.io page `p050`

**Status:** Proposed technical design

Seven-day debit window; no recharge history.

```text
+ BalanceFils: long
+ Debits: IReadOnlyList<WalletDebitDto>
+ WindowStart: DateTimeOffset
+ SnapshotAt: DateTimeOffset
```

## CaptainStatisticsDto

`Finance / Contracts` · **record** · draw.io page `p050`

**Status:** Proposed technical design

Lifetime aggregate; unknown legacy earnings stays null, not invented zero.

```text
+ DeliveredCount: long
+ NetEarningsFils: long?
```

## AdminWalletEntryDto

`Finance / Contracts` · **record** · draw.io page `p050`

**Status:** Proposed technical design

```text
+ EntryId: Guid
+ Type: string
+ DeltaFils: long
+ OrderId: Guid?
+ RechargeId: Guid?
+ FinancialEffectId: Guid
+ ActorUserId: Guid?
+ CreatedAt: DateTimeOffset
+ Reason: string?
```

## CommissionSettingRequest

`Finance / Contracts` · **record** · draw.io page `p050`

**Status:** Proposed technical design

```text
+ RateBps: int
```

## CommissionSettingDto

`Finance / Contracts` · **record** · draw.io page `p050`

**Status:** Proposed technical design

```text
+ RateBps: int
+ UpdatedAt: DateTimeOffset
```

## AuditEventDto

`Platform / Contracts` · **record** · draw.io page `p053`

**Status:** Proposed technical design

Allowlisted changes only; never credentials, push tokens, internal-note text or GPS.

```text
+ Id: Guid
+ ActorUserId: Guid?
+ EventType: string
+ ResourceType: string?
+ ResourceId: string?
+ Outcome: string
+ OccurredAt: DateTimeOffset
+ Reason: string?
+ Changes: JsonDocument?
```

## AdminAlertDto

`Platform / Contracts` · **record** · draw.io page `p053`

**Status:** Proposed technical design

Derived actionable items; no persistent read state until D-P52.

```text
+ Key: string
+ Kind: string
+ ResourceId: Guid?
+ OccurredAt: DateTimeOffset
+ Summary: string
```

## DashboardDto

`Platform / Contracts` · **record** · draw.io page `p053`

**Status:** Proposed technical design

```text
+ ActiveDeliveries: long
+ AvailableCaptains: long
+ AdminQueueCount: long
+ ScheduledCommitments: long
+ SnapshotAt: DateTimeOffset
```

## InvalidationHint

`Platform / Contracts` · **record** · draw.io page `p053`

**Status:** Proposed technical design

IDs only; no location, money, customer data or credentials; event id deduplicates outbox delivery. Outbox delivery uses the durable outbox ID; duplicate identical hints are safe.

```text
+ EventId: Guid
+ ResourceType: string
+ ResourceId: Guid
+ AssignmentId: Guid?
```

## AuthController

`Identity / API` · **controller** · draw.io page `p012`

**Status:** Proposed technical design

Logical API surface. Register actual routes with a feature-scoped handler/delegate; grouping on this diagram does not require a controller constructor with every handler.

```text
──────── operations ────────
+ LoginAsync(request: LoginRequest, ct: CancellationToken): Task<ActionResult<TokenResponse>>
+ RefreshAsync(request: RefreshRequest, ct: CancellationToken): Task<ActionResult<TokenResponse>>
+ LogoutAsync(request: EmptyRequest, ct: CancellationToken): Task<ActionResult<ChangeReceipt>>
+ GetMeAsync(request: EmptyRequest, ct: CancellationToken): Task<ActionResult<MeDto>>
+ RegisterPushAsync(request: PushRegistrationRequest, ct: CancellationToken): Task<ActionResult<ChangeReceipt>>
+ RequestDeletionAsync(request: EmptyRequest, ct: CancellationToken): Task<ActionResult<DeletionRequestDto>>
+ GetDeletionRequestAsync(request: EmptyRequest, ct: CancellationToken): Task<ActionResult<DeletionRequestDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `ControllerBase` | inherits |  →  |
| dependency | `IdentityService` | feature endpoint delegate |  →  |

## AdminCaptainsController

`Accounts / API` · **controller** · draw.io page `p019`

**Status:** Proposed technical design

Logical API surface. Register actual routes with a feature-scoped handler/delegate; grouping on this diagram does not require a controller constructor with every handler.

```text
──────── operations ────────
+ ListCaptainsAsync(request: PageQuery, ct: CancellationToken): Task<ActionResult<PageResult<AdminCaptainDto>>>
+ GetCaptainAsync(request: ResourceIdRequest, ct: CancellationToken): Task<ActionResult<AdminCaptainDto>>
+ CreateCaptainAsync(request: CreateCaptainRequest, ct: CancellationToken): Task<ActionResult<AdminCaptainDto>>
+ UpdateCaptainAsync(request: CaptainProfileRequest, ct: CancellationToken): Task<ActionResult<AdminCaptainDto>>
+ SetCaptainRatingAsync(request: CaptainRatingRequest, ct: CancellationToken): Task<ActionResult<AdminCaptainDto>>
+ ResetPasswordAsync(request: PasswordResetRequest, ct: CancellationToken): Task<ActionResult<ChangeReceipt>>
+ SetAccountStatusAsync(request: SetAccountStatusRequest, ct: CancellationToken): Task<ActionResult<ChangeReceipt>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `ControllerBase` | inherits |  →  |
| dependency | `ListCaptainsHandler` | feature endpoint delegate |  →  |
| dependency | `GetCaptainHandler` | feature endpoint delegate |  →  |
| dependency | `CreateCaptainHandler` | feature endpoint delegate |  →  |
| dependency | `UpdateCaptainHandler` | feature endpoint delegate |  →  |
| dependency | `SetCaptainRatingHandler` | feature endpoint delegate |  →  |
| dependency | `ResetPasswordHandler` | feature endpoint delegate |  →  |
| dependency | `SetAccountStatusHandler` | feature endpoint delegate |  →  |

## AdminMerchantsController

`Accounts / API` · **controller** · draw.io page `p020`

**Status:** Proposed technical design

Logical API surface. Register actual routes with a feature-scoped handler/delegate; grouping on this diagram does not require a controller constructor with every handler.

```text
──────── operations ────────
+ ListMerchantsAsync(request: PageQuery, ct: CancellationToken): Task<ActionResult<PageResult<AdminMerchantDto>>>
+ GetMerchantAsync(request: ResourceIdRequest, ct: CancellationToken): Task<ActionResult<AdminMerchantDto>>
+ CreateMerchantAsync(request: CreateMerchantRequest, ct: CancellationToken): Task<ActionResult<AdminMerchantDto>>
+ UpdateMerchantAsync(request: MerchantProfileRequest, ct: CancellationToken): Task<ActionResult<AdminMerchantDto>>
+ UpdatePickupAsync(request: MerchantPickupRequest, ct: CancellationToken): Task<ActionResult<AdminMerchantDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `ControllerBase` | inherits |  →  |
| dependency | `ListMerchantsHandler` | feature endpoint delegate |  →  |
| dependency | `GetMerchantHandler` | feature endpoint delegate |  →  |
| dependency | `CreateMerchantHandler` | feature endpoint delegate |  →  |
| dependency | `UpdateMerchantHandler` | feature endpoint delegate |  →  |
| dependency | `UpdatePickupHandler` | feature endpoint delegate |  →  |

## MerchantAccountController

`Accounts / API` · **controller** · draw.io page `p020`

**Status:** Proposed technical design

Logical API surface. Register actual routes with a feature-scoped handler/delegate; grouping on this diagram does not require a controller constructor with every handler.

```text
──────── operations ────────
+ GetOwnMerchantAsync(request: EmptyRequest, ct: CancellationToken): Task<ActionResult<MerchantAccountDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `ControllerBase` | inherits |  →  |
| dependency | `GetOwnMerchantHandler` | feature endpoint delegate |  →  |

## CaptainProfileController

`Accounts / API` · **controller** · draw.io page `p020`

**Status:** Proposed technical design

Logical API surface. Register actual routes with a feature-scoped handler/delegate; grouping on this diagram does not require a controller constructor with every handler.

```text
──────── operations ────────
+ GetOwnCaptainAsync(request: EmptyRequest, ct: CancellationToken): Task<ActionResult<CaptainProfileDto>>
+ GetOwnRatingAsync(request: EmptyRequest, ct: CancellationToken): Task<ActionResult<CaptainRatingDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `ControllerBase` | inherits |  →  |
| dependency | `GetOwnCaptainHandler` | feature endpoint delegate |  →  |
| dependency | `GetOwnRatingHandler` | feature endpoint delegate |  →  |

## AdminCatalogueController

`Catalogue / API` · **controller** · draw.io page `p025`

**Status:** Proposed technical design

Logical API surface. Register actual routes with a feature-scoped handler/delegate; grouping on this diagram does not require a controller constructor with every handler.

```text
──────── operations ────────
+ ListGovernoratesAsync(request: PageQuery, ct: CancellationToken): Task<ActionResult<PageResult<ReferenceDto>>>
+ CreateGovernorateAsync(request: ReferenceUpsertRequest, ct: CancellationToken): Task<ActionResult<ReferenceDto>>
+ UpdateGovernorateAsync(request: ReferenceUpsertRequest, ct: CancellationToken): Task<ActionResult<ReferenceDto>>
+ ListCategorysAsync(request: PageQuery, ct: CancellationToken): Task<ActionResult<PageResult<ReferenceDto>>>
+ CreateCategoryAsync(request: ReferenceUpsertRequest, ct: CancellationToken): Task<ActionResult<ReferenceDto>>
+ UpdateCategoryAsync(request: ReferenceUpsertRequest, ct: CancellationToken): Task<ActionResult<ReferenceDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `ControllerBase` | inherits |  →  |
| dependency | `CatalogueService` | feature endpoint delegate |  →  |

## AdminAreasController

`Catalogue / API` · **controller** · draw.io page `p025`

**Status:** Proposed technical design

Logical API surface. Register actual routes with a feature-scoped handler/delegate; grouping on this diagram does not require a controller constructor with every handler.

```text
──────── operations ────────
+ ListAreasAsync(request: PageQuery, ct: CancellationToken): Task<ActionResult<PageResult<AdminAreaDto>>>
+ CreateAreaAsync(request: AreaUpsertRequest, ct: CancellationToken): Task<ActionResult<AdminAreaDto>>
+ UpdateAreaAsync(request: AreaUpsertRequest, ct: CancellationToken): Task<ActionResult<AdminAreaDto>>
+ PreviewBundleAsync(request: AreaBundleDraft, ct: CancellationToken): Task<ActionResult<AreaBundlePlan>>
+ CommitBundleAsync(request: CommitAreaBundleRequest, ct: CancellationToken): Task<ActionResult<BundleReceipt>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `ControllerBase` | inherits |  →  |
| dependency | `CatalogueService` | feature endpoint delegate |  →  |

## PricingController

`Pricing / API` · **controller** · draw.io page `p029`

**Status:** Proposed technical design

Logical API surface. Register actual routes with a feature-scoped handler/delegate; grouping on this diagram does not require a controller constructor with every handler.

```text
──────── operations ────────
+ GetPricingAsync(request: ResourceIdRequest, ct: CancellationToken): Task<ActionResult<IReadOnlyList<PricingRowDto>>>
+ SetPriceAsync(request: PriceRequest, ct: CancellationToken): Task<ActionResult<PricingRowDto>>
+ SetCoverageAsync(request: CoverageRequest, ct: CancellationToken): Task<ActionResult<ChangeReceipt>>
+ PreviewCopyAsync(request: PricingCopyDraft, ct: CancellationToken): Task<ActionResult<PricingCopyPlan>>
+ CommitCopyAsync(request: CommitPricingCopyRequest, ct: CancellationToken): Task<ActionResult<ChangeReceipt>>
+ GetDestinationsAsync(request: PageQuery, ct: CancellationToken): Task<ActionResult<PageResult<DestinationDto>>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `ControllerBase` | inherits |  →  |
| dependency | `PricingService` | feature endpoint delegate |  →  |

## MerchantOrdersController

`Orders / API` · **controller** · draw.io page `p033`

**Status:** Proposed technical design

Logical API surface. Register actual routes with a feature-scoped handler/delegate; grouping on this diagram does not require a controller constructor with every handler.

```text
──────── operations ────────
+ CreateOrderAsync(request: CreateOrderRequest, ct: CancellationToken): Task<ActionResult<MerchantOrderDto>>
+ ListOwnOrdersAsync(request: PageQuery, ct: CancellationToken): Task<ActionResult<PageResult<MerchantOrderDto>>>
+ GetOwnOrderAsync(request: OrderActionRequest, ct: CancellationToken): Task<ActionResult<MerchantOrderDto>>
+ MerchantCancelAsync(request: CancelOrderRequest, ct: CancellationToken): Task<ActionResult<MerchantOrderDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `ControllerBase` | inherits |  →  |
| dependency | `CreateOrderHandler` | feature endpoint delegate |  →  |
| dependency | `ListOwnOrdersHandler` | feature endpoint delegate |  →  |
| dependency | `GetOwnOrderHandler` | feature endpoint delegate |  →  |
| dependency | `MerchantCancelHandler` | feature endpoint delegate |  →  |

## AdminOrdersController

`Orders / API` · **controller** · draw.io page `p033`

**Status:** Proposed technical design

Logical API surface. Register actual routes with a feature-scoped handler/delegate; grouping on this diagram does not require a controller constructor with every handler.

```text
──────── operations ────────
+ ListAdminOrdersAsync(request: PageQuery, ct: CancellationToken): Task<ActionResult<PageResult<AdminOrderDto>>>
+ GetAdminOrderAsync(request: OrderActionRequest, ct: CancellationToken): Task<ActionResult<AdminOrderDto>>
+ AdminCancelAsync(request: CancelOrderRequest, ct: CancellationToken): Task<ActionResult<AdminOrderDto>>
+ ConfirmCommitmentAsync(request: ConfirmCommitmentRequest, ct: CancellationToken): Task<ActionResult<CommitmentDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `ControllerBase` | inherits |  →  |
| dependency | `ListAdminOrdersHandler` | feature endpoint delegate |  →  |
| dependency | `GetAdminOrderHandler` | feature endpoint delegate |  →  |
| dependency | `AdminCancelHandler` | feature endpoint delegate |  →  |
| dependency | `ConfirmCommitmentHandler` | feature endpoint delegate |  →  |

## CaptainOrdersController

`Orders / API` · **controller** · draw.io page `p033`

**Status:** Proposed technical design

Logical API surface. Register actual routes with a feature-scoped handler/delegate; grouping on this diagram does not require a controller constructor with every handler.

```text
──────── operations ────────
+ GetActiveOrderAsync(request: EmptyRequest, ct: CancellationToken): Task<ActionResult<CaptainActiveOrderDto?>>
+ GetCompletedOrdersAsync(request: PageQuery, ct: CancellationToken): Task<ActionResult<PageResult<CaptainCompletedDeliveryDto>>>
+ GetOutcomeAsync(request: OrderActionRequest, ct: CancellationToken): Task<ActionResult<OrderOutcomeDto>>
+ ArriveAsync(request: OrderActionRequest, ct: CancellationToken): Task<ActionResult<CaptainActiveOrderDto>>
+ ConfirmPickupAsync(request: OrderActionRequest, ct: CancellationToken): Task<ActionResult<CaptainActiveOrderDto>>
+ StartDeliveryAsync(request: OrderActionRequest, ct: CancellationToken): Task<ActionResult<CaptainActiveOrderDto>>
+ CompleteDeliveryAsync(request: OrderActionRequest, ct: CancellationToken): Task<ActionResult<DeliveryReceipt>>
+ ListCommitmentsAsync(request: PageQuery, ct: CancellationToken): Task<ActionResult<PageResult<CommitmentDto>>>
+ StartCommitmentAsync(request: StartCommitmentRequest, ct: CancellationToken): Task<ActionResult<CaptainActiveOrderDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `ControllerBase` | inherits |  →  |
| dependency | `GetActiveOrderHandler` | feature endpoint delegate |  →  |
| dependency | `GetCompletedOrdersHandler` | feature endpoint delegate |  →  |
| dependency | `GetOutcomeHandler` | feature endpoint delegate |  →  |
| dependency | `ArriveHandler` | feature endpoint delegate |  →  |
| dependency | `ConfirmPickupHandler` | feature endpoint delegate |  →  |
| dependency | `StartDeliveryHandler` | feature endpoint delegate |  →  |
| dependency | `CompleteDeliveryHandler` | feature endpoint delegate |  →  |
| dependency | `ListCommitmentsHandler` | feature endpoint delegate |  →  |
| dependency | `StartCommitmentHandler` | feature endpoint delegate |  →  |

## DispatchController

`Dispatch / API` · **controller** · draw.io page `p040`

**Status:** Proposed technical design

Logical API surface. Register actual routes with a feature-scoped handler/delegate; grouping on this diagram does not require a controller constructor with every handler.

```text
──────── operations ────────
+ GetOwnOffersAsync(request: EmptyRequest, ct: CancellationToken): Task<ActionResult<IReadOnlyList<OfferDto>>>
+ AcceptOfferAsync(request: AcceptOfferRequest, ct: CancellationToken): Task<ActionResult<CaptainActiveOrderDto>>
+ CreatePrivateOfferAsync(request: PrivateOfferRequest, ct: CancellationToken): Task<ActionResult<ChangeReceipt>>
+ ReleaseQueuedOrderAsync(request: OrderActionRequest, ct: CancellationToken): Task<ActionResult<ChangeReceipt>>
+ GetAdminQueueAsync(request: PageQuery, ct: CancellationToken): Task<ActionResult<PageResult<DispatchQueueItemDto>>>
+ GetDispatchSettingsAsync(request: EmptyRequest, ct: CancellationToken): Task<ActionResult<DispatchSettingsDto>>
+ UpdateDispatchSettingsAsync(request: DispatchSettingsRequest, ct: CancellationToken): Task<ActionResult<DispatchSettingsDto>>
+ SetBroadcastAsync(request: BroadcastRequest, ct: CancellationToken): Task<ActionResult<DispatchSettingsDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `ControllerBase` | inherits |  →  |
| dependency | `GetOwnOffersHandler` | feature endpoint delegate |  →  |
| dependency | `AcceptOfferHandler` | feature endpoint delegate |  →  |
| dependency | `CreatePrivateOfferHandler` | feature endpoint delegate |  →  |
| dependency | `ReleaseQueuedOrderHandler` | feature endpoint delegate |  →  |
| dependency | `GetAdminQueueHandler` | feature endpoint delegate |  →  |
| dependency | `GetDispatchSettingsHandler` | feature endpoint delegate |  →  |
| dependency | `UpdateDispatchSettingsHandler` | feature endpoint delegate |  →  |
| dependency | `SetBroadcastHandler` | feature endpoint delegate |  →  |

## TrackingController

`Tracking / API` · **controller** · draw.io page `p045`

**Status:** Proposed technical design

Logical API surface. Register actual routes with a feature-scoped handler/delegate; grouping on this diagram does not require a controller constructor with every handler.

```text
──────── operations ────────
+ ReportLocationAsync(request: LocationSample, ct: CancellationToken): Task<ActionResult<ChangeReceipt>>
+ SetAvailabilityAsync(request: AvailabilityRequest, ct: CancellationToken): Task<ActionResult<AvailabilityDto>>
+ GetAvailabilityAsync(request: EmptyRequest, ct: CancellationToken): Task<ActionResult<AvailabilityDto>>
+ GetMerchantTrackingAsync(request: OrderActionRequest, ct: CancellationToken): Task<ActionResult<MerchantTrackingDto>>
+ GetAdminTrackingAsync(request: PageQuery, ct: CancellationToken): Task<ActionResult<PageResult<AdminTrackingDto>>>
+ GetPickupRouteAsync(request: OrderActionRequest, ct: CancellationToken): Task<ActionResult<PickupRouteDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `ControllerBase` | inherits |  →  |
| dependency | `ReportLocationHandler` | feature endpoint delegate |  →  |
| dependency | `SetAvailabilityHandler` | feature endpoint delegate |  →  |
| dependency | `GetAvailabilityHandler` | feature endpoint delegate |  →  |
| dependency | `GetMerchantTrackingHandler` | feature endpoint delegate |  →  |
| dependency | `GetAdminTrackingHandler` | feature endpoint delegate |  →  |
| dependency | `GetPickupRouteHandler` | feature endpoint delegate |  →  |

## FinanceController

`Finance / API` · **controller** · draw.io page `p050`

**Status:** Proposed technical design

Logical API surface. Register actual routes with a feature-scoped handler/delegate; grouping on this diagram does not require a controller constructor with every handler.

```text
──────── operations ────────
+ RechargeWalletAsync(request: RechargeRequest, ct: CancellationToken): Task<ActionResult<RechargeReceipt>>
+ ListRechargesAsync(request: ResourceIdRequest, ct: CancellationToken): Task<ActionResult<IReadOnlyList<RechargeDto>>>
+ ListWalletEntriesAsync(request: ResourceIdRequest, ct: CancellationToken): Task<ActionResult<IReadOnlyList<AdminWalletEntryDto>>>
+ GetOwnWalletAsync(request: EmptyRequest, ct: CancellationToken): Task<ActionResult<CaptainWalletDto>>
+ GetOwnStatisticsAsync(request: EmptyRequest, ct: CancellationToken): Task<ActionResult<CaptainStatisticsDto>>
+ GetCommissionAsync(request: EmptyRequest, ct: CancellationToken): Task<ActionResult<CommissionSettingDto>>
+ SetCommissionAsync(request: CommissionSettingRequest, ct: CancellationToken): Task<ActionResult<CommissionSettingDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `ControllerBase` | inherits |  →  |
| dependency | `FinanceService` | feature endpoint delegate |  →  |

## AdminOperationsController

`Platform / API` · **controller** · draw.io page `p053`

**Status:** Proposed technical design

Logical API surface. Register actual routes with a feature-scoped handler/delegate; grouping on this diagram does not require a controller constructor with every handler.

```text
──────── operations ────────
+ ListAuditAsync(request: PageQuery, ct: CancellationToken): Task<ActionResult<PageResult<AuditEventDto>>>
+ ListAlertsAsync(request: PageQuery, ct: CancellationToken): Task<ActionResult<PageResult<AdminAlertDto>>>
+ GetDashboardAsync(request: PageQuery, ct: CancellationToken): Task<ActionResult<DashboardDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `ControllerBase` | inherits |  →  |
| dependency | `AdminQueryService` | feature endpoint delegate |  →  |

## IdentityService

`Identity / Application` · **service** · draw.io page `p012`

**Status:** Proposed technical design

One request-scoped operation; commands execute through CommandExecutor. Read projections enforce ownership and privacy before serialization.
Permanent non-reuse remains approved. Registration/rename cannot ship until a reservation mechanism (D-P45) is selected.

```text
- _identityGateway: IIdentityGateway
- _sessionStore: ISessionStore
- _tokenIssuer: ITokenIssuer
- _sessionLifetimePolicy: ISessionLifetimePolicy
- _unitOfWork: IUnitOfWork
- _auditWriter: AuditWriter
- _auditStore: IAuditStore
- _activeSessionReader: IActiveSessionReader
- _timeProvider: TimeProvider
──────── operations ────────
+ LoginAsync(context: OperationContext, request: LoginRequest, ct: CancellationToken): Task<TokenResponse>
+ RefreshAsync(context: OperationContext, request: RefreshRequest, ct: CancellationToken): Task<TokenResponse>
+ LogoutAsync(context: OperationContext, request: EmptyRequest, ct: CancellationToken): Task<ChangeReceipt>
+ GetMeAsync(context: OperationContext, request: EmptyRequest, ct: CancellationToken): Task<MeDto>
+ RegisterPushAsync(context: OperationContext, request: PushRegistrationRequest, ct: CancellationToken): Task<ChangeReceipt>
+ RequestDeletionAsync(context: OperationContext, request: EmptyRequest, ct: CancellationToken): Task<DeletionRequestDto>
+ GetDeletionRequestAsync(context: OperationContext, request: EmptyRequest, ct: CancellationToken): Task<DeletionRequestDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IIdentityGateway` | _identityGateway | 0..* → 1 |
| association | `ISessionStore` | _sessionStore | 0..* → 1 |
| association | `ITokenIssuer` | _tokenIssuer | 0..* → 1 |
| association | `ISessionLifetimePolicy` | _sessionLifetimePolicy | 0..* → 1 |
| association | `IUnitOfWork` | _unitOfWork | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `IAuditStore` | _auditStore | 0..* → 1 |
| association | `IActiveSessionReader` | _activeSessionReader | 0..* → 1 |

## CatalogueService

`Catalogue / Application` · **service** · draw.io page `p025`

**Status:** Proposed technical design

One request-scoped operation; commands execute through CommandExecutor. Read projections enforce ownership and privacy before serialization.

```text
- _catalogueStore: ICatalogueStore
- _areaHierarchyPolicy: AreaHierarchyPolicy
- _areaBundlePlanner: AreaBundlePlanner
- _commandExecutor: CommandExecutor
- _auditWriter: AuditWriter
- _catalogueQueries: ICatalogueQueries
- _timeProvider: TimeProvider
──────── operations ────────
+ ListGovernoratesAsync(context: OperationContext, request: PageQuery, ct: CancellationToken): Task<PageResult<ReferenceDto>>
+ CreateGovernorateAsync(context: OperationContext, request: ReferenceUpsertRequest, ct: CancellationToken): Task<ReferenceDto>
+ UpdateGovernorateAsync(context: OperationContext, request: ReferenceUpsertRequest, ct: CancellationToken): Task<ReferenceDto>
+ ListCategorysAsync(context: OperationContext, request: PageQuery, ct: CancellationToken): Task<PageResult<ReferenceDto>>
+ CreateCategoryAsync(context: OperationContext, request: ReferenceUpsertRequest, ct: CancellationToken): Task<ReferenceDto>
+ UpdateCategoryAsync(context: OperationContext, request: ReferenceUpsertRequest, ct: CancellationToken): Task<ReferenceDto>
+ ListAreasAsync(context: OperationContext, request: PageQuery, ct: CancellationToken): Task<PageResult<AdminAreaDto>>
+ CreateAreaAsync(context: OperationContext, request: AreaUpsertRequest, ct: CancellationToken): Task<AdminAreaDto>
+ UpdateAreaAsync(context: OperationContext, request: AreaUpsertRequest, ct: CancellationToken): Task<AdminAreaDto>
+ PreviewBundleAsync(context: OperationContext, request: AreaBundleDraft, ct: CancellationToken): Task<AreaBundlePlan>
+ CommitBundleAsync(context: OperationContext, request: CommitAreaBundleRequest, ct: CancellationToken): Task<BundleReceipt>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `ICatalogueStore` | _catalogueStore | 0..* → 1 |
| association | `AreaHierarchyPolicy` | _areaHierarchyPolicy | 0..* → 1 |
| association | `AreaBundlePlanner` | _areaBundlePlanner | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `ICatalogueQueries` | _catalogueQueries | 0..* → 1 |

## PricingService

`Pricing / Application` · **service** · draw.io page `p029`

**Status:** Proposed technical design

One request-scoped operation; commands execute through CommandExecutor. Read projections enforce ownership and privacy before serialization.

```text
- _pricingStore: IPricingStore
- _areaCatalogueReader: IAreaCatalogueReader
- _merchantOrderContextReader: IMerchantOrderContextReader
- _pricingCopyPlanner: PricingCopyPlanner
- _commandExecutor: CommandExecutor
- _auditWriter: AuditWriter
- _timeProvider: TimeProvider
- _pricingQueries: IPricingQueries
──────── operations ────────
+ GetPricingAsync(context: OperationContext, request: ResourceIdRequest, ct: CancellationToken): Task<IReadOnlyList<PricingRowDto>>
+ SetPriceAsync(context: OperationContext, request: PriceRequest, ct: CancellationToken): Task<PricingRowDto>
+ SetCoverageAsync(context: OperationContext, request: CoverageRequest, ct: CancellationToken): Task<ChangeReceipt>
+ PreviewCopyAsync(context: OperationContext, request: PricingCopyDraft, ct: CancellationToken): Task<PricingCopyPlan>
+ CommitCopyAsync(context: OperationContext, request: CommitPricingCopyRequest, ct: CancellationToken): Task<ChangeReceipt>
+ GetDestinationsAsync(context: OperationContext, request: PageQuery, ct: CancellationToken): Task<PageResult<DestinationDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IPricingStore` | _pricingStore | 0..* → 1 |
| association | `IAreaCatalogueReader` | _areaCatalogueReader | 0..* → 1 |
| association | `IMerchantOrderContextReader` | _merchantOrderContextReader | 0..* → 1 |
| association | `PricingCopyPlanner` | _pricingCopyPlanner | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `IPricingQueries` | _pricingQueries | 0..* → 1 |

## FinanceService

`Finance / Application` · **service** · draw.io page `p050`

**Status:** Proposed technical design

One request-scoped operation; commands execute through CommandExecutor. Read projections enforce ownership and privacy before serialization.

```text
- _financeStore: IFinanceStore
- _financeQueries: IFinanceQueries
- _walletRechargePolicy: WalletRechargePolicy
- _commandExecutor: CommandExecutor
- _auditWriter: AuditWriter
- _outboxWriter: OutboxWriter
- _timeProvider: TimeProvider
──────── operations ────────
+ RechargeWalletAsync(context: OperationContext, request: RechargeRequest, ct: CancellationToken): Task<RechargeReceipt>
+ ListRechargesAsync(context: OperationContext, request: ResourceIdRequest, ct: CancellationToken): Task<IReadOnlyList<RechargeDto>>
+ ListWalletEntriesAsync(context: OperationContext, request: ResourceIdRequest, ct: CancellationToken): Task<IReadOnlyList<AdminWalletEntryDto>>
+ GetOwnWalletAsync(context: OperationContext, request: EmptyRequest, ct: CancellationToken): Task<CaptainWalletDto>
+ GetOwnStatisticsAsync(context: OperationContext, request: EmptyRequest, ct: CancellationToken): Task<CaptainStatisticsDto>
+ GetCommissionAsync(context: OperationContext, request: EmptyRequest, ct: CancellationToken): Task<CommissionSettingDto>
+ SetCommissionAsync(context: OperationContext, request: CommissionSettingRequest, ct: CancellationToken): Task<CommissionSettingDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IFinanceStore` | _financeStore | 0..* → 1 |
| association | `IFinanceQueries` | _financeQueries | 0..* → 1 |
| association | `WalletRechargePolicy` | _walletRechargePolicy | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |

## AdminQueryService

`Platform / Queries` · **service** · draw.io page `p053`

**Status:** Proposed technical design

One request-scoped operation; commands execute through CommandExecutor. Read projections enforce ownership and privacy before serialization.

```text
- _auditQueries: IAuditQueries
- _adminQueries: IAdminQueries
- _readDb: IReadDb
──────── operations ────────
+ ListAuditAsync(context: OperationContext, request: PageQuery, ct: CancellationToken): Task<PageResult<AuditEventDto>>
+ ListAlertsAsync(context: OperationContext, request: PageQuery, ct: CancellationToken): Task<PageResult<AdminAlertDto>>
+ GetDashboardAsync(context: OperationContext, request: PageQuery, ct: CancellationToken): Task<DashboardDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IAuditQueries` | _auditQueries | 0..* → 1 |
| association | `IAdminQueries` | _adminQueries | 0..* → 1 |
| association | `IReadDb` | _readDb | 0..* → 1 |

## IIdentityGateway

`Identity / Contracts` · **interface** · draw.io page `p012`

**Status:** Proposed technical design

Identity UserManager/RoleManager store, same scoped database transaction as account creation. Password policy D-P53 must be approved.

```text
──────── operations ────────
+ AuthenticateAsync(userName: string, password: string, ct: CancellationToken): Task<ApplicationUser?>
+ CreateAsync(user: ApplicationUser, password: string, role: string, ct: CancellationToken): Task<Guid>
+ RenameAsync(userId: Guid, newName: string, ct: CancellationToken): Task
+ ResetPasswordAsync(userId: Guid, password: string, ct: CancellationToken): Task
+ GetRolesAsync(userId: Guid, ct: CancellationToken): Task<string[]>
+ IsUserActiveAsync(userId: Guid, ct: CancellationToken): Task<bool>
```

## ISessionStore

`Identity / Application` · **interface** · draw.io page `p012`

**Status:** Proposed technical design

```text
──────── operations ────────
+ LockUserAsync(userId: Guid, ct: CancellationToken): Task
+ GetActiveAsync(sessionId: Guid, ct: CancellationToken): Task<UserSession?>
+ LockRefreshByHashAsync(hash: string, ct: CancellationToken): Task<RefreshToken?>
+ RevokeForUserAsync(userId: Guid, reason: string, ct: CancellationToken): Task
+ AddSession(session: UserSession): void
+ AddRefresh(token: RefreshToken): void
+ UpsertPushAsync(sessionId: Guid, request: PushRegistrationRequest, ct: CancellationToken): Task
+ GetPushRegistrationsAsync(userIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<PushRegistration>>
+ ReadActiveCaptainSessionsAsync(captainIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<ActiveCaptainSession>>
```

## ITokenIssuer

`Identity / Application` · **interface** · draw.io page `p012`

**Status:** Proposed technical design

Cryptographic RNG; stored refresh hashes only; no refresh payload in generic idempotency cache.

```text
──────── operations ────────
+ IssueAccess(user: ApplicationUser, roles: string[], sessionId: Guid, now: DateTimeOffset): string
+ GenerateRefresh(): string
+ HashRefresh(token: string): string
```

## ISessionLifetimePolicy

`Identity / Application` · **interface** · draw.io page `p013`

**Status:** Proposed technical design

D-P44 fixed vs sliding month unresolved. Fail startup without approved configuration; no 90-day fallback.

```text
──────── operations ────────
+ CalculateSessionExpiry(createdAt: DateTimeOffset, activityAt: DateTimeOffset): DateTimeOffset
+ CalculateRefreshExpiry(session: UserSession, now: DateTimeOffset): DateTimeOffset
```

## IUsernameReservationStore

`Identity / Decision Candidates` · **interface** · draw.io page `p013`

**Status:** Pending — D-P45

Permanent uniqueness after rename/delete. Concrete append-only table proposal separately identified as ERD extension D-P45; no release method.
Design candidate only. Not wired into the R4 runtime plan or physical schema.

```text
──────── operations ────────
+ ReserveAsync(normalizedName: string, ct: CancellationToken): Task
+ IsReservedAsync(normalizedName: string, ct: CancellationToken): Task<bool>
```

## IAccountStore

`Accounts / Application` · **interface** · draw.io page `p020`

**Status:** Proposed technical design

```text
──────── operations ────────
+ LockCaptainAsync(userId: Guid, ct: CancellationToken): Task<Captain>
+ GetMerchantByUserAsync(userId: Guid, ct: CancellationToken): Task<Merchant?>
+ AddCaptain(captain: Captain): void
+ AddMerchant(merchant: Merchant, pickup: MerchantPickupLocation): void
+ GetMerchantAsync(id: Guid, ct: CancellationToken): Task<Merchant>
+ GetPickupAsync(merchantId: Guid, ct: CancellationToken): Task<MerchantPickupLocation?>
+ ReadOwnerUserIdAsync(merchantId: Guid, ct: CancellationToken): Task<Guid?>
+ ReadCandidateAccountsAsync(captainIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<CaptainAccountFacts>>
```

## ICatalogueStore

`Catalogue / Application` · **interface** · draw.io page `p026`

**Status:** Proposed technical design

Locking and all catalogue writes use one governorate advisory-lock discipline, including individual edits; plan cannot race a rename or alias update.

```text
──────── operations ────────
+ LockGovernorateAsync(id: Guid, ct: CancellationToken): Task
+ GetAreasAsync(governorateId: Guid, ct: CancellationToken): Task<IReadOnlyList<Area>>
+ AddArea(area: Area): void
+ GetAreaAsync(id: Guid, ct: CancellationToken): Task<Area>
+ GetGovernorateAsync(id: Guid, ct: CancellationToken): Task<Governorate>
+ GetCategoryAsync(id: Guid, ct: CancellationToken): Task<MerchantCategory>
+ AddGovernorate(item: Governorate): void
+ AddCategory(item: MerchantCategory): void
```

## IPricingStore

`Pricing / Application` · **interface** · draw.io page `p029`

**Status:** Proposed technical design

Price-copy locks source and target merchant scopes in UUID order; fingerprint includes source/target active flags and fees. Coverage stays independent.

```text
──────── operations ────────
+ LockMerchantsAsync(ids: Guid[], ct: CancellationToken): Task
+ GetRowsAsync(merchantId: Guid, ct: CancellationToken): Task<IReadOnlyList<PricingRowDto>>
+ UpsertPrice(price: MerchantAreaPrice): void
+ ReplaceCoverageAsync(merchantId: Guid, areaIds: Guid[], actorId: Guid, now: DateTimeOffset, ct: CancellationToken): Task
+ GetPriceAsync(merchantId: Guid, areaId: Guid, ct: CancellationToken): Task<MerchantAreaPrice?>
+ GetOrderableFeeFactsAsync(merchantId: Guid, areaId: Guid, ct: CancellationToken): Task<DeliveryFeeFacts>
```

## IOrderStore

`Orders / Application` · **interface** · draw.io page `p033`

**Status:** Proposed technical design

```text
──────── operations ────────
+ LockOrderAsync(orderId: Guid, ct: CancellationToken): Task<Order>
+ GetLiveAssignmentAsync(orderId: Guid, ct: CancellationToken): Task<OrderAssignment?>
+ HasLiveAssignmentAsync(captainId: Guid, ct: CancellationToken): Task<bool>
+ GetCommitmentAsync(id: Guid, ct: CancellationToken): Task<ScheduledCommitment>
+ GetCurrentCommitmentAsync(orderId: Guid, ct: CancellationToken): Task<ScheduledCommitment?>
+ AddOrder(order: Order): void
+ AddAssignment(assignment: OrderAssignment): void
+ AddCommitment(commitment: ScheduledCommitment): void
+ AppendEvent(item: OrderEvent): void
+ GetDueScheduledCommitmentsAsync(now: DateTimeOffset, ct: CancellationToken): Task<IReadOnlyList<ScheduledCommitment>>
+ GetCompletedAssignmentAsync(orderId: Guid, ct: CancellationToken): Task<OrderAssignment?>
+ ReadCaptainWorkAsync(captainIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<CaptainWorkFacts>>
```

## IOrderQueries

`Orders / Queries` · **interface** · draw.io page `p033`

**Status:** Proposed technical design

```text
──────── operations ────────
+ AdminDetailAsync(orderId: Guid, ct: CancellationToken): Task<AdminOrderDto>
+ AdminListAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<AdminOrderDto>>
+ MerchantDetailAsync(userId: Guid, orderId: Guid, ct: CancellationToken): Task<MerchantOrderDto>
+ MerchantListAsync(userId: Guid, query: PageQuery, ct: CancellationToken): Task<PageResult<MerchantOrderDto>>
+ CaptainActiveAsync(userId: Guid, ct: CancellationToken): Task<CaptainActiveOrderDto?>
+ CaptainHistoryAsync(userId: Guid, query: PageQuery, ct: CancellationToken): Task<PageResult<CaptainCompletedDeliveryDto>>
+ CaptainOutcomeAsync(userId: Guid, orderId: Guid, ct: CancellationToken): Task<OrderOutcomeDto>
+ CaptainCommitmentsAsync(userId: Guid, query: PageQuery, ct: CancellationToken): Task<PageResult<CommitmentDto>>
```

## IDispatchStore

`Dispatch / Application` · **interface** · draw.io page `p040`

**Status:** Proposed technical design

```text
──────── operations ────────
+ GetSettingsAsync(ct: CancellationToken): Task<DispatchSetting>
+ GetOfferAsync(offerId: Guid, ct: CancellationToken): Task<OrderOffer>
+ LockDueAttemptAsync(now: DateTimeOffset, ct: CancellationToken): Task<DispatchAttempt?>
+ AddAttempt(attempt: DispatchAttempt): void
+ AddBatch(batch: DispatchBatch): void
+ AddOffer(offer: OrderOffer): void
+ WithdrawForOrderAsync(orderId: Guid, ct: CancellationToken): Task
+ WithdrawPublicAsync(ct: CancellationToken): Task
+ ExpireOffersAsync(now: DateTimeOffset, ct: CancellationToken): Task<int>
+ LockSettingsAsync(ct: CancellationToken): Task<DispatchSetting>
+ GetBatchAsync(id: Guid, ct: CancellationToken): Task<DispatchBatch>
+ GetAttemptBatchesAsync(attemptId: Guid, ct: CancellationToken): Task<IReadOnlyList<DispatchBatch>>
```

## ITrackingStore

`Tracking / Application` · **interface** · draw.io page `p045`

**Status:** Proposed technical design

```text
──────── operations ────────
+ ReplaceIfNewerAsync(captainId: Guid, sessionId: Guid, sample: LocationSample, receivedAt: DateTimeOffset, ct: CancellationToken): Task<bool>
+ GetLatestAsync(captainId: Guid, ct: CancellationToken): Task<CaptainLatestLocation?>
+ GetAvailabilityAsync(captainId: Guid, ct: CancellationToken): Task<CaptainAvailability>
+ AddAvailability(availability: CaptainAvailability): void
+ SearchRecentCandidatesAsync(pickup: GeoPoint, radiusM: int, receivedSince: DateTimeOffset, ct: CancellationToken): Task<Guid[]>
+ ReadCandidateTrackingAsync(captainIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<CaptainTrackingFacts>>
```

## IFinanceStore

`Finance / Application` · **interface** · draw.io page `p050`

**Status:** Proposed technical design

```text
──────── operations ────────
+ LockWalletAsync(captainId: Guid, ct: CancellationToken): Task<Wallet>
+ GetCommissionAsync(ct: CancellationToken): Task<CommissionSetting>
+ HasCompletionDebitAsync(orderId: Guid, ct: CancellationToken): Task<bool>
+ AddEntry(entry: WalletEntry): void
+ AddRecharge(recharge: WalletRecharge): void
+ AddWallet(wallet: Wallet): void
```

## IUnitOfWork

`Platform / Application` · **interface** · draw.io page `p054`

**Status:** Proposed technical design

Same scoped DbContext for all stores and Identity. No nested independent commits; do not call external providers inside transaction.

```text
──────── operations ────────
+ BeginAsync(ct: CancellationToken): Task
+ SaveAsync(ct: CancellationToken): Task
+ CommitAsync(ct: CancellationToken): Task
+ RollbackAsync(ct: CancellationToken): Task
```

## IIdempotencyStore

`Platform / Application` · **interface** · draw.io page `p054`

**Status:** Proposed technical design

Unique actor/key/command scope; payload mismatch rejected; recheck auth before replay. Store only role-safe result, not auth secrets.

```text
──────── operations ────────
+ AcquireAsync(context: OperationContext, command: string, ct: CancellationToken): Task<IdempotencyRecord>
+ Complete(record: IdempotencyRecord, code: short, safePayload: JsonDocument, now: DateTimeOffset): void
```

## IAuditStore

`Platform / Application` · **interface** · draw.io page `p054`

**Status:** Proposed technical design

Deletion request Pending can be read from audit event; no claim of completed erasure. Review retention separately.

```text
──────── operations ────────
+ Append(item: AuditEvent): void
+ GetDeletionRequestAsync(userId: Guid, ct: CancellationToken): Task<DeletionRequestDto>
```

## IOutboxStore

`Platform / Application` · **interface** · draw.io page `p054`

**Status:** Proposed technical design

Claim unfinished due rows using SKIP LOCKED with a per-claim UUID. Success/retry update only the current lease token and clear both lease fields. Old worker returns false.

```text
──────── operations ────────
+ Append(item: OutboxMessage): void
+ LeaseDueAsync(now: DateTimeOffset, limit: int, ct: CancellationToken): Task<IReadOnlyList<OutboxLease>>
+ MarkProcessedAsync(id: Guid, leaseToken: Guid, now: DateTimeOffset, ct: CancellationToken): Task<bool>
+ RetryAsync(id: Guid, leaseToken: Guid, nextAt: DateTimeOffset, errorCode: string, ct: CancellationToken): Task<bool>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| dependency | `OutboxLease` | returns leased batch |  →  |

## IRealtimeNotifier

`Platform / Application` · **interface** · draw.io page `p054`

**Status:** Proposed technical design

```text
──────── operations ────────
+ NotifyAuthorizedAsync(hint: InvalidationHint, ct: CancellationToken): Task
+ InvalidateTrackingAsync(orderId: Guid, assignmentId: Guid?, ct: CancellationToken): Task
```

## IPushSender

`Platform / Application` · **interface** · draw.io page `p054`

**Status:** Proposed technical design

Only active sessions; invalidate revoked/invalid registrations, retry transient failures.

```text
──────── operations ────────
+ SendAsync(target: SessionPushTarget, hint: InvalidationHint, ct: CancellationToken): Task
```

## IRouteProvider

`Tracking / Application` · **interface** · draw.io page `p045`

**Status:** Proposed technical design

```text
──────── operations ────────
+ ComputePickupRouteAsync(query: RouteQuery, ct: CancellationToken): Task<PickupRouteDto>
```

## ICommissionSnapshotPolicy

`Orders / Decision Candidates` · **interface** · draw.io page `p033`

**Status:** Pending D-P47

Orders owns capture timing. Finance.ICommissionRate supplies the rate; D-P47 must decide triggers before production. No new constraint or default trigger.

```text
──────── operations ────────
+ ShouldCapture(trigger: string, order: Order): bool
```

## IDispatchPolicyProvider

`Dispatch / Decision Candidates` · **interface** · draw.io page `p040`

**Status:** Pending — D-P46

D-P46 version history open; no reconstructing old attempt from changed current settings. Proposed persisted snapshot extension documented.
Design candidate only. Not wired into the R4 runtime plan or physical schema.

```text
──────── operations ────────
+ CaptureCurrentAsync(ct: CancellationToken): Task<DispatchPolicy>
+ ResolveForAttemptAsync(attempt: DispatchAttempt, ct: CancellationToken): Task<DispatchPolicy>
```

## DispatchPolicy

`Dispatch / Decision Candidates` · **value object** · draw.io page `p040`

**Status:** Pending — D-P46

3000/10000 approved. Intermediate radii/counts/windows/expiry require D-P46. Proposal includes complete per-attempt frozen policy.
Design candidate only. Not wired into the R4 runtime plan or physical schema.

```text
+ Revision: long
+ InitialRadiusM: int
+ MaximumRadiusM: int
+ BatchSize: int
+ BatchWindowSeconds: int
+ RadiiMeters: int[]
+ MaximumBatches: int
+ OfferExpirySeconds: int
```

## AreaBundlePlanner

`Catalogue / Application` · **service** · draw.io page `p026`

**Status:** Proposed technical design

Pure deterministic planner; canonical normalization, sibling scope and alias conflicts; fingerprint covers reviewed inputs and relevant catalogue facts.

```text
──────── operations ────────
+ Plan(draft: AreaBundleDraft, existing: IReadOnlyList<Area>): AreaBundlePlan
```

## PricingCopyPlanner

`Pricing / Application` · **service** · draw.io page `p029`

**Status:** Proposed technical design

```text
──────── operations ────────
+ Plan(draft: PricingCopyDraft, source: IReadOnlyList<PricingRowDto>, target: IReadOnlyList<PricingRowDto>): PricingCopyPlan
```

## CommandExecutor

`Platform / Application` · **service** · draw.io page `p054`

**Status:** Proposed technical design

Atomic domain writes, idempotency response, audit and outbox; secrets/auth endpoints use dedicated transactions. No outbound HTTP in callback.

```text
- _uow: IUnitOfWork
- _keys: IIdempotencyStore
──────── operations ────────
+ ExecuteAsync<T>(context: OperationContext, command: string, action: Func<CancellationToken,Task<T>>, ct: CancellationToken): Task<T>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IUnitOfWork` | _uow | 0..* → 1 |
| association | `IIdempotencyStore` | _keys | 0..* → 1 |

## AuditWriter

`Platform / Application` · **service** · draw.io page `p054`

**Status:** Proposed technical design

Allowlist changes; notes-only audit excludes note text.

```text
- _store: IAuditStore
──────── operations ────────
+ Record(context: OperationContext, eventType: string, resourceId: string, safeChanges: JsonDocument?): void
+ RecordNotesChanged(context: OperationContext, resourceId: string): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IAuditStore` | _store | 0..* → 1 |

## OutboxWriter

`Platform / Application` · **service** · draw.io page `p054`

**Status:** Proposed technical design

Generate the storage ID once on insert. Publish that same ID as InvalidationHint.EventId. Domain relevance and recipients are owned by originating use case and resolved under current access.

```text
- _store: IOutboxStore
──────── operations ────────
+ Enqueue(resourceType: string, resourceId: Guid, assignmentId: Guid?, now: DateTimeOffset): Guid
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOutboxStore` | _store | 0..* → 1 |

## DispatchEngine

`Dispatch / Application` · **service** · draw.io page `p041`

**Status:** Proposed technical design

Resumes durable state after restart; no simultaneous broadcast to every Captain; schedule review warns only, never auto-starts.
Production rolling-batch settings and snapshot mechanism await D-P46; do not use demo defaults.
Spatial query supplies a bounded candidate list; eligibility facade filters candidates in sets without locking or accepting for them.

```text
- _dispatchStore: IDispatchStore
- _orderDispatchReader: IOrderDispatchReader
- _captainSpatialCandidateReader: ICaptainSpatialCandidateReader
- _captainOfferEligibility: ICaptainOfferEligibility
- _dispatchPolicyReader: IDispatchPolicyReader
- _unitOfWork: IUnitOfWork
- _outboxWriter: OutboxWriter
──────── operations ────────
+ AdvanceDueBatchAsync(ct: CancellationToken): Task<bool>
+ ExpireOffersAsync(ct: CancellationToken): Task<int>
+ ReviewScheduledConflictsAsync(ct: CancellationToken): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IDispatchStore` | _dispatchStore | 0..* → 1 |
| association | `IOrderDispatchReader` | _orderDispatchReader | 0..* → 1 |
| association | `ICaptainSpatialCandidateReader` | _captainSpatialCandidateReader | 0..* → 1 |
| association | `ICaptainOfferEligibility` | _captainOfferEligibility | 0..* → 1 |
| association | `IDispatchPolicyReader` | _dispatchPolicyReader | 0..* → 1 |
| association | `IUnitOfWork` | _unitOfWork | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |

## OutboxDispatcher

`Platform / Application` · **service** · draw.io page `p055`

**Status:** Proposed technical design

Resolve recipients from current authorized state, never from stale group membership. Sends only IDs; providers called after commit. Store must enumerate current recipient registrations. Send current SessionPushTarget values through IPushSender, never an Identity EF entity.

```text
- _outboxStore: IOutboxStore
- _realtimeNotifier: IRealtimeNotifier
- _pushSender: IPushSender
- _recipientResolver: RecipientResolver
──────── operations ────────
+ DispatchDueAsync(ct: CancellationToken): Task<int>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOutboxStore` | _outboxStore | 0..* → 1 |
| association | `IRealtimeNotifier` | _realtimeNotifier | 0..* → 1 |
| association | `IPushSender` | _pushSender | 0..* → 1 |
| association | `RecipientResolver` | _recipientResolver | 0..* → 1 |

## SessionValidator

`Identity / Application` · **service** · draw.io page `p013`

**Status:** Proposed technical design

Check active user and session on every authenticated API request, hub invocation and outbound recipient evaluation.

```text
- _activeSessionReader: IActiveSessionReader
──────── operations ────────
+ ValidateAsync(userId: Guid, sessionId: Guid, ct: CancellationToken): Task<bool>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IActiveSessionReader` | _activeSessionReader | 0..* → 1 |

## RequestValidator

`Shared / Application` · **service** · draw.io page `p010`

**Status:** Proposed technical design

Feature-specific explicit branches/rules for designed requests; syntax only. Database-dependent checks remain inside transaction. No reflection-only generic validation assumption.

```text
──────── operations ────────
+ Validate<T>(request: T): IReadOnlyList<OperationError>
```

## EfSessionStore

`Identity / Infrastructure` · **adapter** · draw.io page `p013`

**Status:** Proposed technical design

Tracked writes/parameterized queries; relational constraints and transaction locks documented in TRANSACTIONS_AND_GAPS.md.

```text
- _db: ShahmDbContext
──────── operations ────────
+ LockUserAsync(userId: Guid, ct: CancellationToken): Task
+ GetActiveAsync(sessionId: Guid, ct: CancellationToken): Task<UserSession?>
+ LockRefreshByHashAsync(hash: string, ct: CancellationToken): Task<RefreshToken?>
+ RevokeForUserAsync(userId: Guid, reason: string, ct: CancellationToken): Task
+ AddSession(session: UserSession): void
+ AddRefresh(token: RefreshToken): void
+ UpsertPushAsync(sessionId: Guid, request: PushRegistrationRequest, ct: CancellationToken): Task
+ GetPushRegistrationsAsync(userIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<PushRegistration>>
+ ReadActiveCaptainSessionsAsync(captainIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<ActiveCaptainSession>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `ISessionStore` | implements |  →  |
| association | `ShahmDbContext` | _db | 0..* → 1 |

## EfAccountStore

`Accounts / Infrastructure` · **adapter** · draw.io page `p020`

**Status:** Proposed technical design

Tracked writes/parameterized queries; relational constraints and transaction locks documented in TRANSACTIONS_AND_GAPS.md.

```text
- _db: ShahmDbContext
──────── operations ────────
+ LockCaptainAsync(userId: Guid, ct: CancellationToken): Task<Captain>
+ GetMerchantByUserAsync(userId: Guid, ct: CancellationToken): Task<Merchant?>
+ AddCaptain(captain: Captain): void
+ AddMerchant(merchant: Merchant, pickup: MerchantPickupLocation): void
+ GetMerchantAsync(id: Guid, ct: CancellationToken): Task<Merchant>
+ GetPickupAsync(merchantId: Guid, ct: CancellationToken): Task<MerchantPickupLocation?>
+ ReadOwnerUserIdAsync(merchantId: Guid, ct: CancellationToken): Task<Guid?>
+ ReadCandidateAccountsAsync(captainIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<CaptainAccountFacts>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IAccountStore` | implements |  →  |
| association | `ShahmDbContext` | _db | 0..* → 1 |

## EfCatalogueStore

`Catalogue / Infrastructure` · **adapter** · draw.io page `p026`

**Status:** Proposed technical design

Tracked writes/parameterized queries; relational constraints and transaction locks documented in TRANSACTIONS_AND_GAPS.md.

```text
- _db: ShahmDbContext
──────── operations ────────
+ LockGovernorateAsync(id: Guid, ct: CancellationToken): Task
+ GetAreasAsync(governorateId: Guid, ct: CancellationToken): Task<IReadOnlyList<Area>>
+ AddArea(area: Area): void
+ GetAreaAsync(id: Guid, ct: CancellationToken): Task<Area>
+ GetGovernorateAsync(id: Guid, ct: CancellationToken): Task<Governorate>
+ GetCategoryAsync(id: Guid, ct: CancellationToken): Task<MerchantCategory>
+ AddGovernorate(item: Governorate): void
+ AddCategory(item: MerchantCategory): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `ICatalogueStore` | implements |  →  |
| association | `ShahmDbContext` | _db | 0..* → 1 |

## EfPricingStore

`Pricing / Infrastructure` · **adapter** · draw.io page `p029`

**Status:** Proposed technical design

Tracked writes/parameterized queries; relational constraints and transaction locks documented in TRANSACTIONS_AND_GAPS.md.

```text
- _db: ShahmDbContext
──────── operations ────────
+ LockMerchantsAsync(ids: Guid[], ct: CancellationToken): Task
+ GetRowsAsync(merchantId: Guid, ct: CancellationToken): Task<IReadOnlyList<PricingRowDto>>
+ UpsertPrice(price: MerchantAreaPrice): void
+ ReplaceCoverageAsync(merchantId: Guid, areaIds: Guid[], actorId: Guid, now: DateTimeOffset, ct: CancellationToken): Task
+ GetPriceAsync(merchantId: Guid, areaId: Guid, ct: CancellationToken): Task<MerchantAreaPrice?>
+ GetOrderableFeeFactsAsync(merchantId: Guid, areaId: Guid, ct: CancellationToken): Task<DeliveryFeeFacts>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IPricingStore` | implements |  →  |
| association | `ShahmDbContext` | _db | 0..* → 1 |

## EfOrderStore

`Orders / Infrastructure` · **adapter** · draw.io page `p033`

**Status:** Proposed technical design

Tracked writes/parameterized queries; relational constraints and transaction locks documented in TRANSACTIONS_AND_GAPS.md.

```text
- _db: ShahmDbContext
──────── operations ────────
+ LockOrderAsync(orderId: Guid, ct: CancellationToken): Task<Order>
+ GetLiveAssignmentAsync(orderId: Guid, ct: CancellationToken): Task<OrderAssignment?>
+ HasLiveAssignmentAsync(captainId: Guid, ct: CancellationToken): Task<bool>
+ GetCommitmentAsync(id: Guid, ct: CancellationToken): Task<ScheduledCommitment>
+ GetCurrentCommitmentAsync(orderId: Guid, ct: CancellationToken): Task<ScheduledCommitment?>
+ AddOrder(order: Order): void
+ AddAssignment(assignment: OrderAssignment): void
+ AddCommitment(commitment: ScheduledCommitment): void
+ AppendEvent(item: OrderEvent): void
+ GetDueScheduledCommitmentsAsync(now: DateTimeOffset, ct: CancellationToken): Task<IReadOnlyList<ScheduledCommitment>>
+ GetCompletedAssignmentAsync(orderId: Guid, ct: CancellationToken): Task<OrderAssignment?>
+ ReadCaptainWorkAsync(captainIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<CaptainWorkFacts>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IOrderStore` | implements |  →  |
| association | `ShahmDbContext` | _db | 0..* → 1 |

## EfOrderQueries

`Orders / Queries` · **adapter** · draw.io page `p033`

**Status:** Proposed technical design

Tracked writes/parameterized queries; relational constraints and transaction locks documented in TRANSACTIONS_AND_GAPS.md.

```text
- _readDb: IReadDb
──────── operations ────────
+ AdminDetailAsync(orderId: Guid, ct: CancellationToken): Task<AdminOrderDto>
+ AdminListAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<AdminOrderDto>>
+ MerchantDetailAsync(userId: Guid, orderId: Guid, ct: CancellationToken): Task<MerchantOrderDto>
+ MerchantListAsync(userId: Guid, query: PageQuery, ct: CancellationToken): Task<PageResult<MerchantOrderDto>>
+ CaptainActiveAsync(userId: Guid, ct: CancellationToken): Task<CaptainActiveOrderDto?>
+ CaptainHistoryAsync(userId: Guid, query: PageQuery, ct: CancellationToken): Task<PageResult<CaptainCompletedDeliveryDto>>
+ CaptainOutcomeAsync(userId: Guid, orderId: Guid, ct: CancellationToken): Task<OrderOutcomeDto>
+ CaptainCommitmentsAsync(userId: Guid, query: PageQuery, ct: CancellationToken): Task<PageResult<CommitmentDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IOrderQueries` | implements |  →  |
| dependency | `CaptainCompletedDelivery` | internal projection; map to role DTO |  →  |
| dependency | `MerchantOrderHistory` | internal projection; map to role DTO |  →  |
| dependency | `OrderReferenceRow` | optional operational reference projection |  →  |
| association | `IReadDb` | _readDb | 0..* → 1 |

## EfDispatchStore

`Dispatch / Infrastructure` · **adapter** · draw.io page `p041`

**Status:** Proposed technical design

Tracked writes/parameterized queries; relational constraints and transaction locks documented in TRANSACTIONS_AND_GAPS.md.

```text
- _db: ShahmDbContext
──────── operations ────────
+ GetSettingsAsync(ct: CancellationToken): Task<DispatchSetting>
+ GetOfferAsync(offerId: Guid, ct: CancellationToken): Task<OrderOffer>
+ LockDueAttemptAsync(now: DateTimeOffset, ct: CancellationToken): Task<DispatchAttempt?>
+ AddAttempt(attempt: DispatchAttempt): void
+ AddBatch(batch: DispatchBatch): void
+ AddOffer(offer: OrderOffer): void
+ WithdrawForOrderAsync(orderId: Guid, ct: CancellationToken): Task
+ WithdrawPublicAsync(ct: CancellationToken): Task
+ ExpireOffersAsync(now: DateTimeOffset, ct: CancellationToken): Task<int>
+ LockSettingsAsync(ct: CancellationToken): Task<DispatchSetting>
+ GetBatchAsync(id: Guid, ct: CancellationToken): Task<DispatchBatch>
+ GetAttemptBatchesAsync(attemptId: Guid, ct: CancellationToken): Task<IReadOnlyList<DispatchBatch>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IDispatchStore` | implements |  →  |
| association | `ShahmDbContext` | _db | 0..* → 1 |

## EfTrackingStore

`Tracking / Infrastructure` · **adapter** · draw.io page `p045`

**Status:** Proposed technical design

Tracked writes/parameterized queries; relational constraints and transaction locks documented in TRANSACTIONS_AND_GAPS.md.

```text
- _db: ShahmDbContext
──────── operations ────────
+ ReplaceIfNewerAsync(captainId: Guid, sessionId: Guid, sample: LocationSample, receivedAt: DateTimeOffset, ct: CancellationToken): Task<bool>
+ GetLatestAsync(captainId: Guid, ct: CancellationToken): Task<CaptainLatestLocation?>
+ GetAvailabilityAsync(captainId: Guid, ct: CancellationToken): Task<CaptainAvailability>
+ AddAvailability(availability: CaptainAvailability): void
+ SearchRecentCandidatesAsync(pickup: GeoPoint, radiusM: int, receivedSince: DateTimeOffset, ct: CancellationToken): Task<Guid[]>
+ ReadCandidateTrackingAsync(captainIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<CaptainTrackingFacts>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `ITrackingStore` | implements |  →  |
| association | `ShahmDbContext` | _db | 0..* → 1 |

## EfFinanceStore

`Finance / Infrastructure` · **adapter** · draw.io page `p051`

**Status:** Proposed technical design

Tracked writes/parameterized queries; relational constraints and transaction locks documented in TRANSACTIONS_AND_GAPS.md.

```text
- _db: ShahmDbContext
──────── operations ────────
+ LockWalletAsync(captainId: Guid, ct: CancellationToken): Task<Wallet>
+ GetCommissionAsync(ct: CancellationToken): Task<CommissionSetting>
+ HasCompletionDebitAsync(orderId: Guid, ct: CancellationToken): Task<bool>
+ AddEntry(entry: WalletEntry): void
+ AddRecharge(recharge: WalletRecharge): void
+ AddWallet(wallet: Wallet): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IFinanceStore` | implements |  →  |
| association | `ShahmDbContext` | _db | 0..* → 1 |

## EfIdempotencyStore

`Platform / Infrastructure` · **adapter** · draw.io page `p055`

**Status:** Proposed technical design

Tracked writes/parameterized queries; relational constraints and transaction locks documented in TRANSACTIONS_AND_GAPS.md.

```text
- _db: ShahmDbContext
──────── operations ────────
+ AcquireAsync(context: OperationContext, command: string, ct: CancellationToken): Task<IdempotencyRecord>
+ Complete(record: IdempotencyRecord, code: short, safePayload: JsonDocument, now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IIdempotencyStore` | implements |  →  |
| association | `ShahmDbContext` | _db | 0..* → 1 |

## EfAuditStore

`Platform / Infrastructure` · **adapter** · draw.io page `p055`

**Status:** Proposed technical design

Tracked writes/parameterized queries; relational constraints and transaction locks documented in TRANSACTIONS_AND_GAPS.md.

```text
- _db: ShahmDbContext
──────── operations ────────
+ Append(item: AuditEvent): void
+ GetDeletionRequestAsync(userId: Guid, ct: CancellationToken): Task<DeletionRequestDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IAuditStore` | implements |  →  |
| association | `ShahmDbContext` | _db | 0..* → 1 |

## EfOutboxStore

`Platform / Infrastructure` · **adapter** · draw.io page `p055`

**Status:** Proposed technical design

Tracked writes/parameterized queries; relational constraints and transaction locks documented in TRANSACTIONS_AND_GAPS.md.

```text
- _db: ShahmDbContext
──────── operations ────────
+ Append(item: OutboxMessage): void
+ LeaseDueAsync(now: DateTimeOffset, limit: int, ct: CancellationToken): Task<IReadOnlyList<OutboxLease>>
+ MarkProcessedAsync(id: Guid, leaseToken: Guid, now: DateTimeOffset, ct: CancellationToken): Task<bool>
+ RetryAsync(id: Guid, leaseToken: Guid, nextAt: DateTimeOffset, errorCode: string, ct: CancellationToken): Task<bool>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IOutboxStore` | implements |  →  |
| association | `ShahmDbContext` | _db | 0..* → 1 |

## EfUnitOfWork

`Platform / Infrastructure` · **adapter** · draw.io page `p055`

**Status:** Proposed technical design

```text
- _db: ShahmDbContext
──────── operations ────────
+ BeginAsync(ct: CancellationToken): Task
+ SaveAsync(ct: CancellationToken): Task
+ CommitAsync(ct: CancellationToken): Task
+ RollbackAsync(ct: CancellationToken): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IUnitOfWork` | implements |  →  |
| association | `ShahmDbContext` | _db | 0..* → 1 |

## IdentityGateway

`Identity / Infrastructure` · **adapter** · draw.io page `p013`

**Status:** Proposed technical design

```text
- _users: UserManager<ApplicationUser>
- _roles: RoleManager<ApplicationRole>
- _db: ShahmDbContext
──────── operations ────────
+ AuthenticateAsync(userName: string, password: string, ct: CancellationToken): Task<ApplicationUser?>
+ CreateAsync(user: ApplicationUser, password: string, role: string, ct: CancellationToken): Task<Guid>
+ RenameAsync(userId: Guid, newName: string, ct: CancellationToken): Task
+ ResetPasswordAsync(userId: Guid, password: string, ct: CancellationToken): Task
+ GetRolesAsync(userId: Guid, ct: CancellationToken): Task<string[]>
+ IsUserActiveAsync(userId: Guid, ct: CancellationToken): Task<bool>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IIdentityGateway` | implements |  →  |
| association | `UserManager<ApplicationUser>` | _users | 0..* → 1 |
| association | `RoleManager<ApplicationRole>` | _roles | 0..* → 1 |
| association | `ShahmDbContext` | _db | 0..* → 1 |

## JwtTokenIssuer

`Identity / Infrastructure` · **adapter** · draw.io page `p013`

**Status:** Proposed technical design

```text
- _options: JwtOptions
- _clock: TimeProvider
- _handler: JsonWebTokenHandler
──────── operations ────────
+ IssueAccess(user: ApplicationUser, roles: string[], sessionId: Guid, now: DateTimeOffset): string
+ GenerateRefresh(): string
+ HashRefresh(token: string): string
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `ITokenIssuer` | implements |  →  |
| association | `JwtOptions` | _options | 0..* → 1 |
| association | `JsonWebTokenHandler` | _handler | 0..* → 1 |

## ConfiguredSessionLifetimePolicy

`Identity / Infrastructure` · **adapter** · draw.io page `p013`

**Status:** Proposed technical design

Proposed adapter, gated by D-P44; startup validation refuses missing/unapproved mode.

```text
- _options: SessionPolicyOptions
──────── operations ────────
+ CalculateSessionExpiry(createdAt: DateTimeOffset, activityAt: DateTimeOffset): DateTimeOffset
+ CalculateRefreshExpiry(session: UserSession, now: DateTimeOffset): DateTimeOffset
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `ISessionLifetimePolicy` | implements |  →  |
| association | `SessionPolicyOptions` | _options | 0..* → 1 |

## EfUsernameReservationStore

`Identity / Decision Candidates` · **adapter** · draw.io page `p013`

**Status:** Pending — D-P45

TECHNICAL ERD EXTENSION proposal, not a table already in R3.
Design candidate only. Not wired into the R4 runtime plan or physical schema.

```text
- _db: ShahmDbContext
──────── operations ────────
+ ReserveAsync(normalizedName: string, ct: CancellationToken): Task
+ IsReservedAsync(normalizedName: string, ct: CancellationToken): Task<bool>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IUsernameReservationStore` | implements |  →  |
| association | `ShahmDbContext` | _db | 0..* → 1 |

## UsernameReservation

`Identity / Decision Candidates` · **proposed entity** · draw.io page `p013`

**Status:** Pending — D-P45

Proposed auth.username_reservations; PK normalized_name. Append-only permanent tombstone independent of user deletion; reserve current and new names transactionally. D-P45 mechanism proposal only.
Design candidate only. Not wired into the R4 runtime plan or physical schema.

```text
+ NormalizedName: string {get;}
+ ReservedAt: DateTimeOffset {get;}
```

## ConfiguredCommissionSnapshotPolicy

`Orders / Decision Candidates` · **adapter** · draw.io page `p034`

**Status:** Pending D-P47

Blocked policy until D-P47 is resolved; does not silently codify prototype timing.

```text
- _options: CommissionPolicyOptions
──────── operations ────────
+ ShouldCapture(trigger: string, order: Order): bool
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `ICommissionSnapshotPolicy` | implements |  →  |
| association | `CommissionPolicyOptions` | _options | 0..* → 1 |

## SnapshotDispatchPolicyProvider

`Dispatch / Decision Candidates` · **adapter** · draw.io page `p041`

**Status:** Pending — D-P46

Proposed JSON policy_snapshot on dispatch.attempts; exact frozen revision at attempt start. Requires ERD migration and D-P46 settings decision.
Design candidate only. Not wired into the R4 runtime plan or physical schema.

```text
- _db: ShahmDbContext
──────── operations ────────
+ CaptureCurrentAsync(ct: CancellationToken): Task<DispatchPolicy>
+ ResolveForAttemptAsync(attempt: DispatchAttempt, ct: CancellationToken): Task<DispatchPolicy>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IDispatchPolicyProvider` | implements |  →  |
| association | `ShahmDbContext` | _db | 0..* → 1 |

## GoogleRoutesClient

`Tracking / Infrastructure` · **adapter** · draw.io page `p045`

**Status:** Proposed technical design

POST computeRoutes, DRIVE, TRAFFIC_UNAWARE, minimal field mask. Secrets server-side. Timeout, cancellation, rate limits, no fallback fabricated route.

```text
- _http: HttpClient
- _options: GoogleRoutesOptions
──────── operations ────────
+ ComputePickupRouteAsync(query: RouteQuery, ct: CancellationToken): Task<PickupRouteDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IRouteProvider` | implements |  →  |
| dependency | `GoogleRoutesApi` | HTTPS computeRoutes |  →  |
| association | `GoogleRoutesOptions` | _options | 0..* → 1 |

## FirebasePushSender

`Platform / Infrastructure` · **adapter** · draw.io page `p055`

**Status:** Proposed technical design

Firebase Admin .NET via ADC GoogleCredential; Android FCM; iOS FCM -> APNs. No Firebase Authentication dependency.

```text
- _messaging: FirebaseMessaging
──────── operations ────────
+ SendAsync(target: SessionPushTarget, hint: InvalidationHint, ct: CancellationToken): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IPushSender` | implements |  →  |
| dependency | `FirebaseCloudMessagingApi` | FCM HTTP v1 via Admin SDK |  →  |
| dependency | `GoogleCredential` | service credentials |  →  |
| association | `FirebaseMessaging` | _messaging | 0..* → 1 |

## SignalRNotifier

`Platform / Infrastructure` · **adapter** · draw.io page `p055`

**Status:** Proposed technical design

Resource/session checks at send time. Merchant invalidation contains IDs only; REST snapshot enforces latest stage.

```text
- _hubContext<ShahmHub,IShahmClient>: IHubContext<ShahmHub,IShahmClient>
- _recipientResolver: RecipientResolver
- _activeSessionReader: IActiveSessionReader
──────── operations ────────
+ NotifyAuthorizedAsync(hint: InvalidationHint, ct: CancellationToken): Task
+ InvalidateTrackingAsync(orderId: Guid, assignmentId: Guid?, ct: CancellationToken): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IRealtimeNotifier` | implements |  →  |
| association | `RecipientResolver` | _recipientResolver | 0..* → 1 |
| association | `IActiveSessionReader` | _activeSessionReader | 0..* → 1 |

## RecipientResolver

`Platform / Queries` · **service** · draw.io page `p055`

**Status:** Proposed technical design

Filter current roles, ownership, assignment and active sessions. Historical outbox events do not leak revoked resources.
Must read current state from primary or an equivalent consistent route; no replica lag on recipient authorization.

```text
- _readDb: IReadDb
- _activeSessionReader: IActiveSessionReader
- _orderAccessReader: IOrderAccessReader
──────── operations ────────
+ ResolveAsync(hint: InvalidationHint, ct: CancellationToken): Task<IReadOnlyList<AuthorizedRecipient>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IReadDb` | _readDb | 0..* → 1 |
| association | `IActiveSessionReader` | _activeSessionReader | 0..* → 1 |
| association | `IOrderAccessReader` | _orderAccessReader | 0..* → 1 |

## AuthorizedRecipient

`Platform / Application` · **record** · draw.io page `p055`

**Status:** Proposed technical design

```text
+ UserId: Guid
+ SessionId: Guid
+ PushTargets: IReadOnlyList<SessionPushTarget>
+ AllowRealtime: bool
```

## IShahmClient

`Platform / Contracts` · **interface** · draw.io page `p056`

**Status:** Proposed technical design

Typed SignalR client callback; no sensitive payloads.

```text
──────── operations ────────
+ Invalidate(hint: InvalidationHint): Task
```

## ShahmHub

`Platform / API` · **hub** · draw.io page `p056`

**Status:** Proposed technical design

Hub at /hubs/v1/shahm; JWT/session authorization, per-resource subscriptions; reconnect re-authorizes; group names are not permissions. Push and SignalR remain distinct delivery channels. Keep reconnect/resource revalidation and suppress tracking after pickup.
Platform owns the transport. It verifies the session through Identity.Contracts.IActiveSessionReader before calling its local subscription authorizer. Identity owns no order access logic.

```text
- _activeSessionReader: IActiveSessionReader
- _orderSubscriptionAuthorizer: OrderSubscriptionAuthorizer
──────── operations ────────
+ SubscribeOrder(orderId: Guid): Task
+ UnsubscribeOrder(orderId: Guid): Task
+ OnConnectedAsync(): Task
+ OnDisconnectedAsync(error: Exception?): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `Hub<IShahmClient>` | inherits |  →  |
| association | `IActiveSessionReader` | _activeSessionReader | 0..* → 1 |
| association | `OrderSubscriptionAuthorizer` | _orderSubscriptionAuthorizer | 0..* → 1 |

## SessionHubFilter

`Identity / API` · **filter** · draw.io page `p014`

**Status:** Proposed technical design

Reject revoked session on every invocation; outbound uses RecipientResolver too.

```text
- _validator: SessionValidator
──────── operations ────────
+ InvokeMethodAsync(context: HubInvocationContext, next: Func<HubInvocationContext,ValueTask<object?>>): ValueTask<object?>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IHubFilter` | implements |  →  |
| association | `SessionValidator` | _validator | 0..* → 1 |

## ActiveSessionMiddleware

`Identity / API` · **middleware** · draw.io page `p014`

**Status:** Proposed technical design

Placed after authentication; authenticated endpoints verify session, never just signature.

```text
- _validator: SessionValidator
──────── operations ────────
+ InvokeAsync(context: HttpContext, next: RequestDelegate): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `SessionValidator` | _validator | 0..* → 1 |

## ProblemExceptionHandler

`Platform / API` · **exception handler** · draw.io page `p056`

**Status:** Proposed technical design

```text
- _problems: IProblemDetailsService
──────── operations ────────
+ TryHandleAsync(context: HttpContext, error: Exception, ct: CancellationToken): ValueTask<bool>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IExceptionHandler` | implements |  →  |

## OperationContextFactory

`Identity / API` · **factory** · draw.io page `p014`

**Status:** Proposed technical design

Reads validated claims, session and idempotency header. Missing required command key -> stable 400.

```text
──────── operations ────────
+ Create(context: HttpContext): OperationContext
```

## ContractValidationFilter

`Shared / API` · **filter** · draw.io page `p010`

**Status:** Proposed technical design

```text
- _validator: RequestValidator
──────── operations ────────
+ OnActionExecutionAsync(context: ActionExecutingContext, next: ActionExecutionDelegate): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IAsyncActionFilter` | implements |  →  |
| association | `RequestValidator` | _validator | 0..* → 1 |

## RoleAuthorizationHandler

`Identity / API` · **handler** · draw.io page `p014`

**Status:** Proposed technical design

```text
──────── operations ────────
+ HandleRequirementAsync(context: AuthorizationHandlerContext, requirement: RoleRequirement): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `AuthorizationHandler<RoleRequirement>` | inherits |  →  |

## RoleRequirement

`Identity / API` · **record** · draw.io page `p014`

**Status:** Proposed technical design

```text
+ Role: string
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IAuthorizationRequirement` | implements |  →  |

## CompositionRoot

`Platform / Host` · **bootstrap** · draw.io page `p056`

**Status:** Proposed technical design

Registers scoped services/stores and policies, auth/authorization, OpenAPI, route handlers, DI workers, resilience and limits. No direct domain IO.

```text
──────── operations ────────
+ AddShahmServices(services: IServiceCollection, configuration: IConfiguration): IServiceCollection
+ MapShahmEndpoints(app: WebApplication): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| dependency | `ShahmDbContext` | registers scoped |  →  |
| dependency | `ShahmHub` | maps endpoint |  →  |

## DispatchWorker

`Dispatch / Infrastructure` · **worker** · draw.io page `p041`

**Status:** Proposed technical design

Create DI scope per batch; AdvanceDueBatchAsync; coordinated by database leases/locks across instances. ScheduleReviewWorker never starts an order automatically.

```text
- _scopes: IServiceScopeFactory
- _clock: TimeProvider
──────── operations ────────
# ExecuteAsync(stoppingToken: CancellationToken): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| dependency | `DispatchEngine` | resolves per iteration |  →  |
| generalization | `BackgroundService` | inherits |  →  |

## OfferExpiryWorker

`Dispatch / Infrastructure` · **worker** · draw.io page `p041`

**Status:** Proposed technical design

Create DI scope per batch; ExpireOffersAsync; coordinated by database leases/locks across instances. ScheduleReviewWorker never starts an order automatically.

```text
- _scopes: IServiceScopeFactory
- _clock: TimeProvider
──────── operations ────────
# ExecuteAsync(stoppingToken: CancellationToken): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| dependency | `DispatchEngine` | resolves per iteration |  →  |
| generalization | `BackgroundService` | inherits |  →  |

## ScheduleReviewWorker

`Dispatch / Infrastructure` · **worker** · draw.io page `p041`

**Status:** Proposed technical design

Create DI scope per batch; ReviewScheduledConflictsAsync; coordinated by database leases/locks across instances. ScheduleReviewWorker never starts an order automatically.

```text
- _scopes: IServiceScopeFactory
- _clock: TimeProvider
──────── operations ────────
# ExecuteAsync(stoppingToken: CancellationToken): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| dependency | `DispatchEngine` | resolves per iteration |  →  |
| generalization | `BackgroundService` | inherits |  →  |

## OutboxWorker

`Platform / Infrastructure` · **worker** · draw.io page `p056`

**Status:** Proposed technical design

Create DI scope per batch; DispatchDueAsync; coordinated by database leases/locks across instances. ScheduleReviewWorker never starts an order automatically.

```text
- _scopes: IServiceScopeFactory
- _clock: TimeProvider
──────── operations ────────
# ExecuteAsync(stoppingToken: CancellationToken): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| dependency | `OutboxDispatcher` | resolves per iteration |  →  |
| generalization | `BackgroundService` | inherits |  →  |

## JwtOptions

`Identity / Infrastructure` · **configuration** · draw.io page `p014`

**Status:** Proposed technical design

15 minutes; signing keys external secret store/config, rotation supported.

```text
+ Issuer: string
+ Audience: string
+ SigningKeyReference: string
+ AccessLifetimeMinutes: int
──────── operations ────────
+ Validate(): void
```

## SessionPolicyOptions

`Identity / Infrastructure` · **configuration** · draw.io page `p014`

**Status:** Proposed technical design

D-P44 no default; fixed/sliding calendar semantics must be decided.

```text
+ MonthMode: string?
+ PolicyApproved: bool
──────── operations ────────
+ Validate(): void
```

## CommissionPolicyOptions

`Orders / Decision Candidates` · **configuration** · draw.io page `p034`

**Status:** Pending D-P47

D-P47 no silent fallback.

```text
+ InstantCaptureTrigger: string?
+ ScheduledCaptureTrigger: string?
+ PolicyApproved: bool
──────── operations ────────
+ Validate(): void
```

## TrackingOptions

`Tracking / Infrastructure` · **configuration** · draw.io page `p045`

**Status:** Proposed technical design

Approved targets 30 / 90 / 100 respectively; enforce current owning docs. Idle sampling is a client policy, not invented here.

```text
+ ActiveSampleIntervalSeconds: int
+ FreshnessSeconds: int
+ MaximumAccuracyMeters: double
──────── operations ────────
+ Validate(): void
```

## GoogleRoutesOptions

`Tracking / Infrastructure` · **configuration** · draw.io page `p045`

**Status:** Proposed technical design

Server secret; quota and timeout deployment values proposed.

```text
+ ApiKeySecretReference: string
+ TimeoutSeconds: int
──────── operations ────────
+ Validate(): void
```

## FirebaseOptions

`Platform / Infrastructure` · **configuration** · draw.io page `p056`

**Status:** Proposed technical design

ADC/service identity; APNs key configured in Firebase externally, not stored per user.

```text
+ ProjectId: string
+ CredentialReference: string
──────── operations ────────
+ Validate(): void
```

## OutboxOptions

`Platform / Infrastructure` · **configuration** · draw.io page `p056`

**Status:** Proposed technical design

Infrastructure tuning, no permanent drop of essential financial state; outbox is notification hint only.

```text
+ BatchSize: int
+ LeaseSeconds: int
+ MaximumRetryDelaySeconds: int
──────── operations ────────
+ Validate(): void
```

## PolicyReadinessValidator

`Platform / Infrastructure` · **configuration** · draw.io page `p056`

**Status:** Proposed technical design

Startup gate for unresolved policies required by enabled workflows; no fake production-ready defaults.

```text
+ RequiredDecisionIds: string[]
──────── operations ────────
+ Validate(): void
```

## IdentityUser<Guid>

`External / Framework` · **external type** · draw.io page `p060`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.Identity — IdentityUser base properties include Id, UserName, NormalizedUserName, PasswordHash, SecurityStamp, ConcurrencyStamp, AccessFailedCount, LockoutEnabled, LockoutEnd and optional email/phone/2FA members. Explicit inherited R4 mappings are repeated on ApplicationUser for traceability.

```text
+ Id: Guid
+ UserName: string?
+ NormalizedUserName: string?
+ Email: string?
+ NormalizedEmail: string?
+ EmailConfirmed: bool
+ PasswordHash: string?
+ SecurityStamp: string?
+ ConcurrencyStamp: string?
+ PhoneNumber: string?
+ PhoneNumberConfirmed: bool
+ TwoFactorEnabled: bool
+ LockoutEnd: DateTimeOffset?
+ LockoutEnabled: bool
+ AccessFailedCount: int
```

## IdentityRole<Guid>

`External / Framework` · **external type** · draw.io page `p060`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.Identity — Id, Name, NormalizedName and ConcurrencyStamp inherited; R4 aliases shown in ApplicationRole.

```text
+ Id: Guid
+ Name: string?
+ NormalizedName: string?
+ ConcurrencyStamp: string?
```

## IdentityUserRole<Guid>

`External / Framework` · **external type** · draw.io page `p060`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.Identity — UserId and RoleId inherited composite key.

```text
+ UserId: Guid
+ RoleId: Guid
```

## IdentityUserClaim<Guid>

`External / Framework` · **external type** · draw.io page `p060`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.Identity — Framework ancillary table; not shown in R4; not proof of feature approval.

```text
+ Id: int
+ UserId: Guid
+ ClaimType: string?
+ ClaimValue: string?
```

## IdentityUserLogin<Guid>

`External / Framework` · **external type** · draw.io page `p060`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.Identity — Framework ancillary table; social login remains out of scope.

```text
+ LoginProvider: string
+ ProviderKey: string
+ ProviderDisplayName: string?
+ UserId: Guid
```

## IdentityRoleClaim<Guid>

`External / Framework` · **external type** · draw.io page `p060`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.Identity — Framework ancillary table; admin hierarchy remains unresolved.

```text
+ Id: int
+ RoleId: Guid
+ ClaimType: string?
+ ClaimValue: string?
```

## IdentityUserToken<Guid>

`External / Framework` · **external type** · draw.io page `p060`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.Identity — Framework ancillary table; NOT the custom rotating refresh token store.

```text
+ UserId: Guid
+ LoginProvider: string
+ Name: string
+ Value: string?
```

## IdentityDbContext<ApplicationUser,ApplicationRole,Guid>

`External / Framework` · **external type** · draw.io page `p060`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.Identity.EntityFrameworkCore — Generic abbreviation: actual context must use the full 8-argument form to bind ApplicationUserRole plus standard claim/login/token types; documented in architecture.

```text
```

## IEntityTypeConfiguration<T>

`External / Framework` · **external type** · draw.io page `p060`

**Status:** Existing framework contract; relevant surface only

Microsoft.EntityFrameworkCore — Configure(builder: EntityTypeBuilder<T>): void

```text
```

## BackgroundService

`External / Framework` · **external type** · draw.io page `p061`

**Status:** Existing framework contract; relevant surface only

Microsoft.Extensions.Hosting — ExecuteAsync(stoppingToken: CancellationToken): Task (abstract protected)

```text
```

## ControllerBase

`External / Framework` · **external type** · draw.io page `p061`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.Mvc — Framework MVC controller base.

```text
```

## Hub<IShahmClient>

`External / Framework` · **external type** · draw.io page `p061`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.SignalR — Typed hub base.

```text
```

## IHubFilter

`External / Framework` · **external type** · draw.io page `p061`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.SignalR — Framework invocation filter.

```text
```

## IExceptionHandler

`External / Framework` · **external type** · draw.io page `p061`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.Diagnostics — Framework exception boundary.

```text
```

## IAsyncActionFilter

`External / Framework` · **external type** · draw.io page `p061`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.Mvc.Filters — Framework action filter.

```text
```

## AuthorizationHandler<RoleRequirement>

`External / Framework` · **external type** · draw.io page `p061`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.Authorization — Framework authorization handler base.

```text
```

## IAuthorizationRequirement

`External / Framework` · **external type** · draw.io page `p061`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.Authorization — Marker interface.

```text
```

## Exception

`External / Framework` · **external type** · draw.io page `p061`

**Status:** Existing framework contract; relevant surface only

System — Framework exception base.

```text
```

## UserManager<ApplicationUser>

`External / Framework` · **external type** · draw.io page `p062`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.Identity — Consumed framework operations: create, update, password reset, role membership; implementation internals omitted.

```text
```

## RoleManager<ApplicationRole>

`External / Framework` · **external type** · draw.io page `p062`

**Status:** Existing framework contract; relevant surface only

Microsoft.AspNetCore.Identity — Role normalization/storage; approved role set only.

```text
```

## FirebaseMessaging

`External / Framework` · **external type** · draw.io page `p062`

**Status:** Existing framework contract; relevant surface only

FirebaseAdmin.Messaging — Consumed operation SendAsync(Message, CancellationToken).

```text
```

## GoogleCredential

`External / Framework` · **external type** · draw.io page `p062`

**Status:** Existing framework contract; relevant surface only

Google.Apis.Auth.OAuth2 — Application default credentials provider, not end-user identity.

```text
```

## JsonWebTokenHandler

`External / Framework` · **external type** · draw.io page `p062`

**Status:** Existing framework contract; relevant surface only

Microsoft.IdentityModel.JsonWebTokens — JWT issuance; signature validation delegated to ASP.NET JwtBearer.

```text
```

## Point

`External / Framework` · **external type** · draw.io page `p062`

**Status:** Existing framework contract; relevant surface only

NetTopologySuite.Geometries — PostGIS geography(Point,4326) mapping; X longitude, Y latitude.

```text
```

## ShahmDbContext

`Platform / Infrastructure` · **DbContext** · draw.io page `p056`

**Status:** Proposed technical design

Write context. One scoped unit-of-work per operation. EF mappings may only be accessed by the owning stores and Platform configuration. Stock Identity technical ancillary tables are outside the 32 domain-table R4 count.

```text
+ UserSessionSet: DbSet<UserSession>
+ RefreshTokenSet: DbSet<RefreshToken>
+ UserProfileSet: DbSet<UserProfile>
+ GovernorateSet: DbSet<Governorate>
+ AreaSet: DbSet<Area>
+ MerchantCategorySet: DbSet<MerchantCategory>
+ MerchantAreaPriceSet: DbSet<MerchantAreaPrice>
+ MerchantAreaCoverageSet: DbSet<MerchantAreaCoverage>
+ MerchantSet: DbSet<Merchant>
+ MerchantPickupLocationSet: DbSet<MerchantPickupLocation>
+ CaptainSet: DbSet<Captain>
+ CaptainAvailabilitySet: DbSet<CaptainAvailability>
+ CaptainLatestLocationSet: DbSet<CaptainLatestLocation>
+ PushRegistrationSet: DbSet<PushRegistration>
+ CommissionSettingSet: DbSet<CommissionSetting>
+ OrderSet: DbSet<Order>
+ OrderAssignmentSet: DbSet<OrderAssignment>
+ OrderEventSet: DbSet<OrderEvent>
+ ScheduledCommitmentSet: DbSet<ScheduledCommitment>
+ DispatchSettingSet: DbSet<DispatchSetting>
+ DispatchAttemptSet: DbSet<DispatchAttempt>
+ DispatchBatchSet: DbSet<DispatchBatch>
+ OrderOfferSet: DbSet<OrderOffer>
+ WalletSet: DbSet<Wallet>
+ WalletRechargeSet: DbSet<WalletRecharge>
+ WalletEntrySet: DbSet<WalletEntry>
+ IdempotencyRecordSet: DbSet<IdempotencyRecord>
+ OutboxMessageSet: DbSet<OutboxMessage>
+ AuditEventSet: DbSet<AuditEvent>
──────── operations ────────
# OnModelCreating(builder: ModelBuilder): void
+ SaveChangesAsync(ct: CancellationToken): Task<int>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| generalization | `IdentityDbContext<ApplicationUser,ApplicationRole,Guid>` | inherits (full generic binding in guide) |  →  |
| dependency | `PostgreSqlPostGis` | Npgsql + EF Core |  →  |

## ShahmDbContextFactory

`Platform / Infrastructure` · **design-time factory** · draw.io page `p057`

**Status:** Proposed technical design

Implements IDesignTimeDbContextFactory<ShahmDbContext> from EF Design; dev/migrations only, no embedded production secret.

```text
──────── operations ────────
+ CreateDbContext(args: string[]): ShahmDbContext
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IDesignTimeDbContextFactory<ShahmDbContext>` | implements |  →  |

## GeoPointConverter

`Tracking / Infrastructure` · **mapper** · draw.io page `p045`

**Status:** Proposed technical design

NTS conversion design: prove provider spatial translation in integration tests; if converter hides spatial LINQ, use parameterized geography SQL/repository. SRID always 4326.

```text
──────── operations ────────
+ ToPoint(value: GeoPoint): Point
+ FromPoint(value: Point): GeoPoint
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| dependency | `GeoPoint` | maps |  →  |
| dependency | `Point` | maps |  →  |

## ApplicationUserConfiguration

`Identity / Persistence` · **EF configuration** · draw.io page `p014`

**Status:** Proposed technical design

Map auth.users using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<ApplicationUser>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = ApplicationUser |  →  |
| dependency | `ApplicationUser` | maps |  →  |

## ApplicationRoleConfiguration

`Identity / Persistence` · **EF configuration** · draw.io page `p014`

**Status:** Proposed technical design

Map auth.roles using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<ApplicationRole>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = ApplicationRole |  →  |
| dependency | `ApplicationRole` | maps |  →  |

## ApplicationUserRoleConfiguration

`Identity / Persistence` · **EF configuration** · draw.io page `p015`

**Status:** Proposed technical design

Map auth.user_roles using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<ApplicationUserRole>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = ApplicationUserRole |  →  |
| dependency | `ApplicationUserRole` | maps |  →  |

## UserSessionConfiguration

`Identity / Persistence` · **EF configuration** · draw.io page `p015`

**Status:** Proposed technical design

Map auth.user_sessions using ERD R4; see the constraint register. R4 rules: uq_captain_unrevoked_mobile_session.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<UserSession>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = UserSession |  →  |
| dependency | `UserSession` | maps |  →  |

## RefreshTokenConfiguration

`Identity / Persistence` · **EF configuration** · draw.io page `p015`

**Status:** Proposed technical design

Map auth.refresh_tokens using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<RefreshToken>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = RefreshToken |  →  |
| dependency | `RefreshToken` | maps |  →  |

## UserProfileConfiguration

`Identity / Persistence` · **EF configuration** · draw.io page `p015`

**Status:** Proposed technical design

Map accounts.user_profiles using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<UserProfile>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = UserProfile |  →  |
| dependency | `UserProfile` | maps |  →  |

## GovernorateConfiguration

`Catalogue / Persistence` · **EF configuration** · draw.io page `p026`

**Status:** Proposed technical design

Map reference.governorates using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<Governorate>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = Governorate |  →  |
| dependency | `Governorate` | maps |  →  |

## AreaConfiguration

`Catalogue / Persistence` · **EF configuration** · draw.io page `p026`

**Status:** Proposed technical design

Map reference.areas using ERD R4; see the constraint register. R4 rules: uq_areas_scoped_normalized_name, normalize_area_name, normalized_name_generation, uq_areas_id_governorate, fk_areas_parent_within_governorate.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<Area>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = Area |  →  |
| dependency | `Area` | maps |  →  |

## MerchantCategoryConfiguration

`Catalogue / Persistence` · **EF configuration** · draw.io page `p026`

**Status:** Proposed technical design

Map reference.merchant_categories using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<MerchantCategory>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = MerchantCategory |  →  |
| dependency | `MerchantCategory` | maps |  →  |

## MerchantAreaPriceConfiguration

`Pricing / Persistence` · **EF configuration** · draw.io page `p029`

**Status:** Proposed technical design

Map pricing.merchant_area_prices using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<MerchantAreaPrice>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = MerchantAreaPrice |  →  |
| dependency | `MerchantAreaPrice` | maps |  →  |

## MerchantAreaCoverageConfiguration

`Pricing / Persistence` · **EF configuration** · draw.io page `p029`

**Status:** Proposed technical design

Map pricing.merchant_area_coverage using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<MerchantAreaCoverage>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = MerchantAreaCoverage |  →  |
| dependency | `MerchantAreaCoverage` | maps |  →  |

## MerchantConfiguration

`Accounts / Persistence` · **EF configuration** · draw.io page `p020`

**Status:** Proposed technical design

Map accounts.merchants using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<Merchant>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = Merchant |  →  |
| dependency | `Merchant` | maps |  →  |

## MerchantPickupLocationConfiguration

`Accounts / Persistence` · **EF configuration** · draw.io page `p020`

**Status:** Proposed technical design

Map accounts.merchant_pickup_locations using ERD R4; see the constraint register. R4 rules: uq_merchant_pickups_id_merchant.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<MerchantPickupLocation>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = MerchantPickupLocation |  →  |
| dependency | `MerchantPickupLocation` | maps |  →  |

## CaptainConfiguration

`Accounts / Persistence` · **EF configuration** · draw.io page `p020`

**Status:** Proposed technical design

Map accounts.captains using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<Captain>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = Captain |  →  |
| dependency | `Captain` | maps |  →  |

## CaptainAvailabilityConfiguration

`Tracking / Persistence` · **EF configuration** · draw.io page `p046`

**Status:** Proposed technical design

Map tracking.captain_availability using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<CaptainAvailability>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = CaptainAvailability |  →  |
| dependency | `CaptainAvailability` | maps |  →  |

## CaptainLatestLocationConfiguration

`Tracking / Persistence` · **EF configuration** · draw.io page `p046`

**Status:** Proposed technical design

Map tracking.captain_latest_locations using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<CaptainLatestLocation>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = CaptainLatestLocation |  →  |
| dependency | `CaptainLatestLocation` | maps |  →  |

## PushRegistrationConfiguration

`Identity / Persistence` · **EF configuration** · draw.io page `p015`

**Status:** Proposed technical design

Map auth.push_registrations using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<PushRegistration>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = PushRegistration |  →  |
| dependency | `PushRegistration` | maps |  →  |

## CommissionSettingConfiguration

`Finance / Persistence` · **EF configuration** · draw.io page `p051`

**Status:** Proposed technical design

Map finance.commission_settings using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<CommissionSetting>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = CommissionSetting |  →  |
| dependency | `CommissionSetting` | maps |  →  |

## OrderConfiguration

`Orders / Persistence` · **EF configuration** · draw.io page `p034`

**Status:** Proposed technical design

Map orders.orders using ERD R4; see the constraint register. R4 rules: fk_orders_pickup_for_merchant, uq_orders_order_number, ck_orders_status, ck_orders_kind, ck_orders_scheduled_time, ck_orders_delivery_time, ck_orders_cancel_time, ck_orders_optional_phone, ck_orders_fee_increment.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<Order>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = Order |  →  |
| dependency | `Order` | maps |  →  |

## OrderAssignmentConfiguration

`Orders / Persistence` · **EF configuration** · draw.io page `p034`

**Status:** Proposed technical design

Map orders.order_assignments using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<OrderAssignment>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = OrderAssignment |  →  |
| dependency | `OrderAssignment` | maps |  →  |

## OrderEventConfiguration

`Orders / Persistence` · **EF configuration** · draw.io page `p034`

**Status:** Proposed technical design

Map orders.order_events using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<OrderEvent>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = OrderEvent |  →  |
| dependency | `OrderEvent` | maps |  →  |

## ScheduledCommitmentConfiguration

`Orders / Persistence` · **EF configuration** · draw.io page `p034`

**Status:** Proposed technical design

Map orders.scheduled_commitments using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<ScheduledCommitment>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = ScheduledCommitment |  →  |
| dependency | `ScheduledCommitment` | maps |  →  |

## DispatchSettingConfiguration

`Dispatch / Persistence` · **EF configuration** · draw.io page `p041`

**Status:** Proposed technical design

Map dispatch.settings using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<DispatchSetting>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = DispatchSetting |  →  |
| dependency | `DispatchSetting` | maps |  →  |

## DispatchAttemptConfiguration

`Dispatch / Persistence` · **EF configuration** · draw.io page `p041`

**Status:** Proposed technical design

Map dispatch.attempts using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<DispatchAttempt>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = DispatchAttempt |  →  |
| dependency | `DispatchAttempt` | maps |  →  |

## DispatchBatchConfiguration

`Dispatch / Persistence` · **EF configuration** · draw.io page `p041`

**Status:** Proposed technical design

Map dispatch.batches using ERD R4; see the constraint register. R4 rules: uq_dispatch_batch_attempt_number.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<DispatchBatch>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = DispatchBatch |  →  |
| dependency | `DispatchBatch` | maps |  →  |

## OrderOfferConfiguration

`Dispatch / Persistence` · **EF configuration** · draw.io page `p042`

**Status:** Proposed technical design

Map dispatch.order_offers using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<OrderOffer>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = OrderOffer |  →  |
| dependency | `OrderOffer` | maps |  →  |

## WalletConfiguration

`Finance / Persistence` · **EF configuration** · draw.io page `p051`

**Status:** Proposed technical design

Map finance.wallets using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<Wallet>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = Wallet |  →  |
| dependency | `Wallet` | maps |  →  |

## WalletRechargeConfiguration

`Finance / Persistence` · **EF configuration** · draw.io page `p051`

**Status:** Proposed technical design

Map finance.wallet_recharges using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<WalletRecharge>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = WalletRecharge |  →  |
| dependency | `WalletRecharge` | maps |  →  |

## WalletEntryConfiguration

`Finance / Persistence` · **EF configuration** · draw.io page `p051`

**Status:** Proposed technical design

Map finance.wallet_entries using ERD R4; see the constraint register. R4 rules: ck_wallet_entries_kind_details, uq_wallet_order_commission, uq_wallet_recharge_credit.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<WalletEntry>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = WalletEntry |  →  |
| dependency | `WalletEntry` | maps |  →  |

## IdempotencyRecordConfiguration

`Platform / Persistence` · **EF configuration** · draw.io page `p057`

**Status:** Proposed technical design

Map system.idempotency_records using ERD R4; see the constraint register. R4 rules: uq_idempotency_actor_command_key.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<IdempotencyRecord>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = IdempotencyRecord |  →  |
| dependency | `IdempotencyRecord` | maps |  →  |

## OutboxMessageConfiguration

`Platform / Persistence` · **EF configuration** · draw.io page `p057`

**Status:** Proposed technical design

Map system.outbox_messages using ERD R4; see the constraint register. R4 rules: ck_outbox_lease_pair, ix_outbox_pending_due.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<OutboxMessage>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = OutboxMessage |  →  |
| dependency | `OutboxMessage` | maps |  →  |

## AuditEventConfiguration

`Platform / Persistence` · **EF configuration** · draw.io page `p057`

**Status:** Proposed technical design

Map system.audit_events using ERD R4; see the constraint register.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<AuditEvent>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = AuditEvent |  →  |
| dependency | `AuditEvent` | maps |  →  |

## UsernameReservationConfiguration

`Identity / Decision Candidates` · **EF configuration** · draw.io page `p015`

**Status:** Pending — D-P45

PROPOSED auth.username_reservations; all mapped scalar members, keys, FK/index/nullability and delete behavior. See exact R3 dictionary and TRANSACTIONS_AND_GAPS.md.
Design candidate only. Not wired into the R4 runtime plan or physical schema.

```text
──────── operations ────────
+ Configure(builder: EntityTypeBuilder<UsernameReservation>): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IEntityTypeConfiguration<T>` | T = UsernameReservation |  →  |
| dependency | `UsernameReservation` | maps |  →  |

## GoogleRoutesApi

`External / Integrations` · **external API** · draw.io page `p062`

**Status:** Approved integration direction; adapter details proposed

HTTPS routes.googleapis.com — directions/v2:computeRoutes. DRIVE / TRAFFIC_UNAWARE; duration, distanceMeters, encodedPolyline only.

```text
```

## FirebaseCloudMessagingApi

`External / Integrations` · **external API** · draw.io page `p062`

**Status:** Approved integration direction; adapter details proposed

HTTPS fcm.googleapis.com — v1/projects/{projectId}/messages:send. Server service account, active registration token, identifier-only data message.

```text
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| dependency | `ApplePushNotificationService` | iOS delivery |  →  |

## ApplePushNotificationService

`External / Integrations` · **external service** · draw.io page `p062`

**Status:** Approved integration direction; adapter details proposed

iOS delivery through Firebase APNs configuration. No direct APNs .NET client in this design.

```text
```

## PostgreSqlPostGis

`External / Integrations` · **database** · draw.io page `p063`

**Status:** Approved integration direction; adapter details proposed

Authoritative relational database, geography points, FK/unique/partial indexes, row locks, advisory locks, outbox leases.

```text
```

## GoogleMapsFlutterSdk

`External / Integrations` · **client SDK** · draw.io page `p063`

**Status:** Approved integration direction; adapter details proposed

Captain client map rendering; not an ASP.NET package. Separate Google Maps app navigation link for pickup.

```text
```

## MerchantWebClient

`External / Integrations` · **client application** · draw.io page `p063`

**Status:** Approved integration direction; adapter details proposed

Generated TypeScript REST client + @microsoft/signalr. Own-merchant reads only.

```text
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| dependency | `ShahmHub` | SignalR hints |  →  |

## AdminWebClient

`External / Integrations` · **client application** · draw.io page `p063`

**Status:** Approved integration direction; adapter details proposed

Generated TypeScript REST client + @microsoft/signalr; admin operations.

```text
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| dependency | `ShahmHub` | SignalR hints |  →  |

## CaptainFlutterClient

`External / Integrations` · **client application** · draw.io page `p063`

**Status:** Approved integration direction; adapter details proposed

Generated Dart REST client + SignalR client adapter + firebase_messaging + google_maps_flutter. Exact Flutter package compatibility belongs to client work. SignalR remains in the foreground design (D-A55); device comparison does not change the current direction.

```text
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| dependency | `GoogleMapsFlutterSdk` | map and pickup navigation |  →  |
| dependency | `ShahmHub` | SignalR hints |  →  |

## IAdminQueries

`Platform / Queries` · **interface** · draw.io page `p057`

**Status:** Proposed technical design

```text
──────── operations ────────
+ GetDashboardAsync(ct: CancellationToken): Task<DashboardDto>
+ GetAlertsAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<AdminAlertDto>>
```

## EfAdminQueries

`Platform / Queries` · **adapter** · draw.io page `p057`

**Status:** Proposed technical design

Derived operational counts/alerts; no independent notification table.

```text
- _readDb: IReadDb
──────── operations ────────
+ GetDashboardAsync(ct: CancellationToken): Task<DashboardDto>
+ GetAlertsAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<AdminAlertDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IAdminQueries` | implements |  →  |
| association | `IReadDb` | _readDb | 0..* → 1 |

## IDesignTimeDbContextFactory<ShahmDbContext>

`External / Framework` · **external type** · draw.io page `p063`

**Status:** Proposed technical design

Microsoft.EntityFrameworkCore.Design; build-time only.

```text
──────── operations ────────
+ CreateDbContext(args: string[]): ShahmDbContext
```

## RechargeReceipt

`Finance / Contracts` · **record** · draw.io page `p051`

**Status:** Proposed technical design

Balance returned by the locked recharge transaction and saved in its safe idempotency receipt.

```text
+ Recharge: RechargeDto
+ BalanceAfterFils: long
```

## IMerchantOrderContextReader

`Accounts / Contracts` · **interface** · draw.io page `p020`

**Status:** R4 design proposal

Server resolves branch ownership, activity, pickup validity. Recheck under the command locking protocol.

```text
──────── operations ────────
+ RequireOrderContextAsync(merchantUserId: Guid, ct: CancellationToken): Task<MerchantOrderFacts>
```

## MerchantOrderContextReader

`Accounts / Application` · **service** · draw.io page `p021`

**Status:** R4 design proposal

Server resolves branch ownership, activity, pickup validity. Recheck under the command locking protocol.

```text
- _accountStore: IAccountStore
──────── operations ────────
+ RequireOrderContextAsync(merchantUserId: Guid, ct: CancellationToken): Task<MerchantOrderFacts>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IMerchantOrderContextReader` | implements |  →  |
| association | `IAccountStore` | _accountStore | 0..* → 1 |

## IAccountDispatchReader

`Accounts / Contracts` · **interface** · draw.io page `p021`

**Status:** R4 design proposal

Locks the Captain assignment scope after the order. Return account activity only; caller cannot mutate Captain.

```text
──────── operations ────────
+ LockCaptainScopeAsync(captainId: Guid, ct: CancellationToken): Task<CaptainAccountFacts>
+ ReadCandidateAccountsAsync(captainIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<CaptainAccountFacts>>
```

## AccountDispatchReader

`Accounts / Application` · **service** · draw.io page `p021`

**Status:** R4 design proposal

Locks the Captain assignment scope after the order. Return account activity only; caller cannot mutate Captain.

```text
- _accountStore: IAccountStore
──────── operations ────────
+ LockCaptainScopeAsync(captainId: Guid, ct: CancellationToken): Task<CaptainAccountFacts>
+ ReadCandidateAccountsAsync(captainIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<CaptainAccountFacts>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IAccountDispatchReader` | implements |  →  |
| association | `IAccountStore` | _accountStore | 0..* → 1 |

## IActiveDeliveryGate

`Orders / Contracts` · **interface** · draw.io page `p034`

**Status:** R4 design proposal

For account deactivation. Align order/Captain locking and re-read under lock; refuse active delivery without cancelling.

```text
──────── operations ────────
+ RequireNoLiveDeliveryAsync(captainId: Guid, ct: CancellationToken): Task
```

## ActiveDeliveryGate

`Orders / Application` · **service** · draw.io page `p034`

**Status:** R4 design proposal

For account deactivation. Align order/Captain locking and re-read under lock; refuse active delivery without cancelling.

```text
- _orderStore: IOrderStore
──────── operations ────────
+ RequireNoLiveDeliveryAsync(captainId: Guid, ct: CancellationToken): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IActiveDeliveryGate` | implements |  →  |
| association | `IOrderStore` | _orderStore | 0..* → 1 |

## ICaptainWalletProvisioner

`Finance / Contracts` · **interface** · draw.io page `p051`

**Status:** R4 design proposal

Finance owns wallet creation; join account creation write transaction.

```text
──────── operations ────────
+ CreateWallet(captainId: Guid, now: DateTimeOffset): void
```

## CaptainWalletProvisioner

`Finance / Application` · **service** · draw.io page `p051`

**Status:** R4 design proposal

Finance owns wallet creation; join account creation write transaction.

```text
- _financeStore: IFinanceStore
──────── operations ────────
+ CreateWallet(captainId: Guid, now: DateTimeOffset): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `ICaptainWalletProvisioner` | implements |  →  |
| association | `IFinanceStore` | _financeStore | 0..* → 1 |

## ICaptainTrackingProvisioner

`Tracking / Contracts` · **interface** · draw.io page `p046`

**Status:** R4 design proposal

Creation/suspension coordination only; reactivation does not change availability.

```text
──────── operations ────────
+ InitializeUnavailable(captainId: Guid, actorId: Guid, now: DateTimeOffset): void
+ SetUnavailableAsync(captainId: Guid, actorId: Guid, now: DateTimeOffset, ct: CancellationToken): Task
```

## CaptainTrackingProvisioner

`Tracking / Application` · **service** · draw.io page `p046`

**Status:** R4 design proposal

Creation/suspension coordination only; reactivation does not change availability.

```text
- _trackingStore: ITrackingStore
──────── operations ────────
+ InitializeUnavailable(captainId: Guid, actorId: Guid, now: DateTimeOffset): void
+ SetUnavailableAsync(captainId: Guid, actorId: Guid, now: DateTimeOffset, ct: CancellationToken): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `ICaptainTrackingProvisioner` | implements |  →  |
| association | `ITrackingStore` | _trackingStore | 0..* → 1 |

## IAreaCatalogueReader

`Catalogue / Contracts` · **interface** · draw.io page `p026`

**Status:** R4 design proposal

Check governorate and ancestors. Selection of all areas is based on the whole catalogue.

```text
──────── operations ────────
+ ListActiveDestinationIdsAsync(ct: CancellationToken): Task<Guid[]>
+ GetEffectiveAreaAsync(areaId: Guid, ct: CancellationToken): Task<AreaOrderability>
```

## AreaCatalogueReader

`Catalogue / Application` · **service** · draw.io page `p026`

**Status:** R4 design proposal

Check governorate and ancestors. Selection of all areas is based on the whole catalogue.

```text
- _catalogueStore: ICatalogueStore
──────── operations ────────
+ ListActiveDestinationIdsAsync(ct: CancellationToken): Task<Guid[]>
+ GetEffectiveAreaAsync(areaId: Guid, ct: CancellationToken): Task<AreaOrderability>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IAreaCatalogueReader` | implements |  →  |
| association | `ICatalogueStore` | _catalogueStore | 0..* → 1 |

## IDeliveryFeeQuote

`Pricing / Contracts` · **interface** · draw.io page `p030`

**Status:** R4 design proposal

Read active coverage and price inside the caller write unit of work. Compare to proposed expected fee only if C6 is approved.

```text
──────── operations ────────
+ GetCurrentAsync(merchantId: Guid, areaId: Guid, ct: CancellationToken): Task<DeliveryFeeFacts>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| dependency | `DeliveryFeeFacts` | returns immutable facts |  →  |

## DeliveryFeeQuote

`Pricing / Application` · **service** · draw.io page `p030`

**Status:** R4 design proposal

Read active coverage and price inside the caller write unit of work. Compare to proposed expected fee only if C6 is approved.

```text
- _pricingStore: IPricingStore
- _areaCatalogueReader: IAreaCatalogueReader
──────── operations ────────
+ GetCurrentAsync(merchantId: Guid, areaId: Guid, ct: CancellationToken): Task<DeliveryFeeFacts>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IDeliveryFeeQuote` | implements |  →  |
| association | `IPricingStore` | _pricingStore | 0..* → 1 |
| association | `IAreaCatalogueReader` | _areaCatalogueReader | 0..* → 1 |

## IOrderDispatchReader

`Orders / Contracts` · **interface** · draw.io page `p034`

**Status:** R4 design proposal

Order owns states and order-lock protocol; a dispatch worker receives immutable operational facts.

```text
──────── operations ────────
+ LockOfferableAsync(orderId: Guid, ct: CancellationToken): Task<OrderDispatchFacts>
+ GetDueScheduledCommitmentsAsync(now: DateTimeOffset, ct: CancellationToken): Task<IReadOnlyList<ScheduledConflictFacts>>
+ ReadCaptainWorkAsync(captainIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<CaptainWorkFacts>>
```

## OrderDispatchReader

`Orders / Application` · **service** · draw.io page `p035`

**Status:** R4 design proposal

Order owns states and order-lock protocol; a dispatch worker receives immutable operational facts.

```text
- _orderStore: IOrderStore
- _orderTransitionPolicy: OrderTransitionPolicy
──────── operations ────────
+ LockOfferableAsync(orderId: Guid, ct: CancellationToken): Task<OrderDispatchFacts>
+ GetDueScheduledCommitmentsAsync(now: DateTimeOffset, ct: CancellationToken): Task<IReadOnlyList<ScheduledConflictFacts>>
+ ReadCaptainWorkAsync(captainIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<CaptainWorkFacts>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IOrderDispatchReader` | implements |  →  |
| association | `IOrderStore` | _orderStore | 0..* → 1 |
| association | `OrderTransitionPolicy` | _orderTransitionPolicy | 0..* → 1 |

## IOrderAssignmentWriter

`Orders / Contracts` · **interface** · draw.io page `p035`

**Status:** R4 design proposal

Runs under the parent transaction; order and assignment writes are owned by Orders. D-P47 capture point unresolved.

```text
──────── operations ────────
+ AssignFromOfferAsync(orderId: Guid, captainId: Guid, mode: string, context: OperationContext, ct: CancellationToken): Task<CaptainActiveOrderDto>
```

## OrderAssignmentWriter

`Orders / Application` · **service** · draw.io page `p035`

**Status:** R4 design proposal

Runs under the parent transaction; order and assignment writes are owned by Orders. D-P47 capture point unresolved.

```text
- _orderStore: IOrderStore
- _accountDispatchReader: IAccountDispatchReader
- _orderTransitionPolicy: OrderTransitionPolicy
- _outboxWriter: OutboxWriter
──────── operations ────────
+ AssignFromOfferAsync(orderId: Guid, captainId: Guid, mode: string, context: OperationContext, ct: CancellationToken): Task<CaptainActiveOrderDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IOrderAssignmentWriter` | implements |  →  |
| association | `IOrderStore` | _orderStore | 0..* → 1 |
| association | `IAccountDispatchReader` | _accountDispatchReader | 0..* → 1 |
| association | `OrderTransitionPolicy` | _orderTransitionPolicy | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |

## IDispatchOfferControl

`Dispatch / Contracts` · **interface** · draw.io page `p042`

**Status:** R4 design proposal

Dispatch owns offer writes and durable queue/attempt coordination. Call under the same transaction.

```text
──────── operations ────────
+ WithdrawOpenOffersAsync(orderId: Guid, now: DateTimeOffset, ct: CancellationToken): Task
+ QueueNewOrderAsync(orderId: Guid, ct: CancellationToken): Task
```

## DispatchOfferControl

`Dispatch / Application` · **service** · draw.io page `p042`

**Status:** R4 design proposal

Dispatch owns offer writes and durable queue/attempt coordination. Call under the same transaction.

```text
- _dispatchStore: IDispatchStore
──────── operations ────────
+ WithdrawOpenOffersAsync(orderId: Guid, now: DateTimeOffset, ct: CancellationToken): Task
+ QueueNewOrderAsync(orderId: Guid, ct: CancellationToken): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IDispatchOfferControl` | implements |  →  |
| association | `IDispatchStore` | _dispatchStore | 0..* → 1 |

## ITrackingEligibilityReader

`Tracking / Contracts` · **interface** · draw.io page `p046`

**Status:** R4 design proposal

Uses server receive time, valid accuracy/fix and active session. Estimated capture time method remains pending C7.

```text
──────── operations ────────
+ ReadFromCurrentSessionAsync(captainId: Guid, sessionId: Guid, ct: CancellationToken): Task<TrackingEligibilityFacts>
+ ReadCandidateTrackingAsync(captainIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<CaptainTrackingFacts>>
```

## TrackingEligibilityReader

`Tracking / Application` · **service** · draw.io page `p046`

**Status:** R4 design proposal

Uses server receive time, valid accuracy/fix and active session. Estimated capture time method remains pending C7.

```text
- _trackingStore: ITrackingStore
──────── operations ────────
+ ReadFromCurrentSessionAsync(captainId: Guid, sessionId: Guid, ct: CancellationToken): Task<TrackingEligibilityFacts>
+ ReadCandidateTrackingAsync(captainIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<CaptainTrackingFacts>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `ITrackingEligibilityReader` | implements |  →  |
| association | `ITrackingStore` | _trackingStore | 0..* → 1 |

## IOrderTrackingReader

`Orders / Contracts` · **interface** · draw.io page `p035`

**Status:** R4 design proposal

Return stage and currently authorized pickup-leg context. Tracking receives no mutable Order.

```text
──────── operations ────────
+ GetPickupLegAsync(orderId: Guid, actorId: Guid, ct: CancellationToken): Task<OrderTrackingFacts>
```

## OrderTrackingReader

`Orders / Application` · **service** · draw.io page `p035`

**Status:** R4 design proposal

Return stage and currently authorized pickup-leg context. Tracking receives no mutable Order.

```text
- _orderStore: IOrderStore
──────── operations ────────
+ GetPickupLegAsync(orderId: Guid, actorId: Guid, ct: CancellationToken): Task<OrderTrackingFacts>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IOrderTrackingReader` | implements |  →  |
| association | `IOrderStore` | _orderStore | 0..* → 1 |

## IOrderAccessReader

`Orders / Contracts` · **interface** · draw.io page `p035`

**Status:** R4 design proposal

Authorized scope facts. Missing or foreign order receives the same not-found outcome. Use owning merchant id from the order and resolve it to user id through Accounts. Missing or inaccessible rows must not leak the order.

```text
──────── operations ────────
+ ReadAccessFactsAsync(orderId: Guid, ct: CancellationToken): Task<OrderAccessFacts>
```

## OrderAccessReader

`Orders / Application` · **service** · draw.io page `p035`

**Status:** R4 design proposal

Authorized scope facts. Missing or foreign order receives the same not-found outcome.

```text
- _orderStore: IOrderStore
- _merchantOwnershipReader: IMerchantOwnershipReader
──────── operations ────────
+ ReadAccessFactsAsync(orderId: Guid, ct: CancellationToken): Task<OrderAccessFacts>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IOrderAccessReader` | implements |  →  |
| association | `IOrderStore` | _orderStore | 0..* → 1 |
| association | `IMerchantOwnershipReader` | _merchantOwnershipReader | 0..* → 1 |

## ILedger

`Finance / Contracts` · **interface** · draw.io page `p051`

**Status:** R4 design proposal

Use the caller transaction. Finance locks the wallet after the order lock and owns the balance/entry writes. Stable effect id independent from command key.
For PostCommissionDebitAsync, commissionSnapshotFils equals the immutable orders.orders.commission_amount_fils_snapshot from the order already locked by CompleteDeliveryHandler. Never read the current rate or recompute for posting. A missing snapshot is not zero; capture timing remains D-P47.

```text
──────── operations ────────
+ PostCommissionDebitAsync(orderId: Guid, captainUserId: Guid, commissionSnapshotFils: long, financialEffectId: Guid, ct: CancellationToken): Task
```

## Ledger

`Finance / Application` · **service** · draw.io page `p052`

**Status:** R4 design proposal

Use the caller transaction. Finance locks the wallet after the order lock and owns the balance/entry writes. Stable effect id independent from command key.
For PostCommissionDebitAsync, commissionSnapshotFils equals the immutable orders.orders.commission_amount_fils_snapshot from the order already locked by CompleteDeliveryHandler. Never read the current rate or recompute for posting. A missing snapshot is not zero; capture timing remains D-P47.

```text
- _financeStore: IFinanceStore
──────── operations ────────
+ PostCommissionDebitAsync(orderId: Guid, captainUserId: Guid, commissionSnapshotFils: long, financialEffectId: Guid, ct: CancellationToken): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `ILedger` | implements |  →  |
| association | `IFinanceStore` | _financeStore | 0..* → 1 |

## ICommissionRate

`Finance / Contracts` · **interface** · draw.io page `p052`

**Status:** R4 design proposal

Finance owns the rate. Orders owns the decision of when to snapshot; D-P47 still open.

```text
──────── operations ────────
+ ReadCurrentRateBpsAsync(ct: CancellationToken): Task<int>
```

## CommissionRateReader

`Finance / Application` · **service** · draw.io page `p052`

**Status:** R4 design proposal

Finance owns the rate. Orders owns the decision of when to snapshot; D-P47 still open.

```text
- _financeStore: IFinanceStore
──────── operations ────────
+ ReadCurrentRateBpsAsync(ct: CancellationToken): Task<int>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `ICommissionRate` | implements |  →  |
| association | `IFinanceStore` | _financeStore | 0..* → 1 |

## IActiveSessionReader

`Identity / Contracts` · **interface** · draw.io page `p015`

**Status:** R4 design proposal

Check current account/session on HTTP requests and sensitive hub paths. Provide only session-scoped delivery data to Platform.

```text
──────── operations ────────
+ ValidateAsync(userId: Guid, sessionId: Guid, ct: CancellationToken): Task<bool>
+ ReadPushTargetsAsync(userIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<SessionPushTarget>>
+ ReadActiveCaptainSessionsAsync(captainIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<ActiveCaptainSession>>
```

## ActiveSessionReader

`Identity / Application` · **service** · draw.io page `p015`

**Status:** R4 design proposal

Check current account/session on HTTP requests and sensitive hub paths. Provide only session-scoped delivery data to Platform.

```text
- _sessionStore: ISessionStore
- _identityGateway: IIdentityGateway
──────── operations ────────
+ ValidateAsync(userId: Guid, sessionId: Guid, ct: CancellationToken): Task<bool>
+ ReadPushTargetsAsync(userIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<SessionPushTarget>>
+ ReadActiveCaptainSessionsAsync(captainIds: Guid[], ct: CancellationToken): Task<IReadOnlyList<ActiveCaptainSession>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IActiveSessionReader` | implements |  →  |
| association | `ISessionStore` | _sessionStore | 0..* → 1 |
| association | `IIdentityGateway` | _identityGateway | 0..* → 1 |

## ISessionLifecycle

`Identity / Contracts` · **interface** · draw.io page `p015`

**Status:** R4 design proposal

Identity owns revocation; join the caller transaction.

```text
──────── operations ────────
+ RevokeForUserAsync(userId: Guid, reason: string, ct: CancellationToken): Task
```

## SessionLifecycle

`Identity / Application` · **service** · draw.io page `p016`

**Status:** R4 design proposal

Identity owns revocation; join the caller transaction.

```text
- _sessionStore: ISessionStore
──────── operations ────────
+ RevokeForUserAsync(userId: Guid, reason: string, ct: CancellationToken): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `ISessionLifecycle` | implements |  →  |
| association | `ISessionStore` | _sessionStore | 0..* → 1 |

## MerchantOrderFacts

`Accounts / Contracts` · **record** · draw.io page `p021`

**Status:** R4 design proposal

```text
+ MerchantId: Guid
+ PickupLocationId: Guid
+ PickupPoint: GeoPoint
+ MerchantName: string
+ PickupLabel: string?
```

## CaptainAccountFacts

`Accounts / Contracts` · **record** · draw.io page `p021`

**Status:** R4 design proposal

```text
+ CaptainId: Guid
+ AccountActive: bool
```

## AreaOrderability

`Catalogue / Contracts` · **record** · draw.io page `p026`

**Status:** R4 design proposal

```text
+ AreaId: Guid
+ IsEffectivelyActive: bool
+ AreaName: string
```

## DeliveryFeeFacts

`Pricing / Contracts` · **record** · draw.io page `p030`

**Status:** R4 design proposal

```text
+ AreaName: string
+ Covered: bool
+ IsPriceActive: bool
+ FeeFils: long?
```

## OrderDispatchFacts

`Orders / Contracts` · **record** · draw.io page `p035`

**Status:** R4 design proposal

```text
+ OrderId: Guid
+ PickupPoint: GeoPoint
+ Status: string
+ Kind: string
+ HasActiveAssignment: bool
```

## ScheduledConflictFacts

`Orders / Contracts` · **record** · draw.io page `p035`

**Status:** R4 design proposal

```text
+ OrderId: Guid
+ CaptainId: Guid
+ ScheduledPickupAt: DateTimeOffset
```

## TrackingEligibilityFacts

`Tracking / Contracts` · **record** · draw.io page `p046`

**Status:** R4 design proposal

```text
+ IsAvailable: bool
+ ReceivedAt: DateTimeOffset?
+ AccuracyM: double?
+ IsValidFix: bool
+ FromCurrentSession: bool
```

## OrderTrackingFacts

`Orders / Contracts` · **record** · draw.io page `p036`

**Status:** R4 design proposal

```text
+ OrderId: Guid
+ AssignmentId: Guid?
+ Stage: string
+ CaptainId: Guid?
+ PickupPoint: GeoPoint
```

## OrderAccessFacts

`Orders / Contracts` · **record** · draw.io page `p036`

**Status:** R4 design proposal

```text
+ OrderId: Guid
+ MerchantUserId: Guid
+ LiveCaptainId: Guid?
+ LiveAssignmentId: Guid?
+ Stage: string
```

## SessionPushTarget

`Identity / Contracts` · **record** · draw.io page `p016`

**Status:** R4 design proposal

```text
+ SessionId: Guid
+ Platform: string
+ PushToken: string {secret}
```

## IReadRow

`Platform / Contracts` · **interface** · draw.io page `p057`

**Status:** R4 design proposal

Marker for keyless or read-only projections owned by the consuming query module.

```text
```

## IReadDb

`Platform / Contracts` · **interface** · draw.io page `p057`

**Status:** R4 design proposal

TRow is constrained to IReadRow. Consumers live in Queries only. Parameterized read SQL; SELECT-only database principal is the execution guard. No entities exposed for mutation or SaveChanges; authoritative command facts come from owner contracts on the primary.

```text
──────── operations ────────
+ Query<TRow>(): IQueryable<TRow>
+ SqlAsync<TRow>(sql: FormattableString, ct: CancellationToken): Task<IReadOnlyList<TRow>>
```

## ShahmReadDbContext

`Platform / Queries` · **DbContext** · draw.io page `p057`

**Status:** R4 design proposal

Internal EF context for no-tracking/keyless projections. Give this context a read-only credential; no migration ownership.

```text
──────── operations ────────
# OnModelCreating(builder: ModelBuilder): void
```

## EfReadDb

`Platform / Queries` · **adapter** · draw.io page `p058`

**Status:** R4 design proposal

Read port implementation; Future read replica only for projections explicitly tolerant of lag.

```text
- _shahmReadDbContext: ShahmReadDbContext
──────── operations ────────
+ Query<TRow>(): IQueryable<TRow>
+ SqlAsync<TRow>(sql: FormattableString, ct: CancellationToken): Task<IReadOnlyList<TRow>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IReadDb` | implements |  →  |
| association | `ShahmReadDbContext` | _shahmReadDbContext | 0..* → 1 |

## IAccountQueries

`Accounts / Queries` · **interface** · draw.io page `p021`

**Status:** R4 design proposal

```text
──────── operations ────────
+ QueryCaptainsAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<AdminCaptainDto>>
+ QueryMerchantsAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<AdminMerchantDto>>
+ GetCaptainDtoAsync(userId: Guid, ct: CancellationToken): Task<AdminCaptainDto>
+ GetMerchantDtoAsync(id: Guid, ct: CancellationToken): Task<AdminMerchantDto>
```

## EfAccountQueries

`Accounts / Queries` · **adapter** · draw.io page `p021`

**Status:** R4 design proposal

Read-only, authorized, owner-shaped projections. No write context.

```text
- _readDb: IReadDb
──────── operations ────────
+ QueryCaptainsAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<AdminCaptainDto>>
+ QueryMerchantsAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<AdminMerchantDto>>
+ GetCaptainDtoAsync(userId: Guid, ct: CancellationToken): Task<AdminCaptainDto>
+ GetMerchantDtoAsync(id: Guid, ct: CancellationToken): Task<AdminMerchantDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IAccountQueries` | implements |  →  |
| dependency | `CaptainRatingSummary` | internal projection; map to role DTO |  →  |
| dependency | `MerchantAccountStatus` | internal projection; map to role DTO |  →  |
| association | `IReadDb` | _readDb | 0..* → 1 |

## ICatalogueQueries

`Catalogue / Queries` · **interface** · draw.io page `p027`

**Status:** R4 design proposal

```text
──────── operations ────────
+ QueryAreasAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<AdminAreaDto>>
+ QueryGovernoratesAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<ReferenceDto>>
+ QueryCategoriesAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<ReferenceDto>>
```

## EfCatalogueQueries

`Catalogue / Queries` · **adapter** · draw.io page `p027`

**Status:** R4 design proposal

Read-only, authorized, owner-shaped projections. No write context.

```text
- _readDb: IReadDb
──────── operations ────────
+ QueryAreasAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<AdminAreaDto>>
+ QueryGovernoratesAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<ReferenceDto>>
+ QueryCategoriesAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<ReferenceDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `ICatalogueQueries` | implements |  →  |
| association | `IReadDb` | _readDb | 0..* → 1 |

## IPricingQueries

`Pricing / Queries` · **interface** · draw.io page `p030`

**Status:** R4 design proposal

```text
──────── operations ────────
+ GetEligibleDestinationsAsync(merchantId: Guid, query: PageQuery, ct: CancellationToken): Task<PageResult<DestinationDto>>
```

## EfPricingQueries

`Pricing / Queries` · **adapter** · draw.io page `p030`

**Status:** R4 design proposal

Read-only, authorized, owner-shaped projections. No write context.

```text
- _readDb: IReadDb
──────── operations ────────
+ GetEligibleDestinationsAsync(merchantId: Guid, query: PageQuery, ct: CancellationToken): Task<PageResult<DestinationDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IPricingQueries` | implements |  →  |
| association | `IReadDb` | _readDb | 0..* → 1 |

## IDispatchQueries

`Dispatch / Queries` · **interface** · draw.io page `p042`

**Status:** R4 design proposal

```text
──────── operations ────────
+ GetOwnOffersAsync(captainId: Guid, ct: CancellationToken): Task<IReadOnlyList<OfferDto>>
+ GetQueueAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<DispatchQueueItemDto>>
```

## EfDispatchQueries

`Dispatch / Queries` · **adapter** · draw.io page `p042`

**Status:** R4 design proposal

Read-only, authorized, owner-shaped projections. No write context.

```text
- _readDb: IReadDb
──────── operations ────────
+ GetOwnOffersAsync(captainId: Guid, ct: CancellationToken): Task<IReadOnlyList<OfferDto>>
+ GetQueueAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<DispatchQueueItemDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IDispatchQueries` | implements |  →  |
| association | `IReadDb` | _readDb | 0..* → 1 |

## ITrackingQueries

`Tracking / Queries` · **interface** · draw.io page `p046`

**Status:** R4 design proposal

```text
──────── operations ────────
+ QueryAdminAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<AdminTrackingDto>>
+ QueryMerchantAsync(userId: Guid, orderId: Guid, ct: CancellationToken): Task<MerchantTrackingDto>
```

## EfTrackingQueries

`Tracking / Queries` · **adapter** · draw.io page `p046`

**Status:** R4 design proposal

Read-only, authorized, owner-shaped projections. No write context.

```text
- _readDb: IReadDb
──────── operations ────────
+ QueryAdminAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<AdminTrackingDto>>
+ QueryMerchantAsync(userId: Guid, orderId: Guid, ct: CancellationToken): Task<MerchantTrackingDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `ITrackingQueries` | implements |  →  |
| dependency | `MerchantCurrentOrderTracking` | internal projection; map to role DTO |  →  |
| association | `IReadDb` | _readDb | 0..* → 1 |

## IFinanceQueries

`Finance / Queries` · **interface** · draw.io page `p052`

**Status:** R4 design proposal

```text
──────── operations ────────
+ GetOwnWalletAsync(captainId: Guid, now: DateTimeOffset, ct: CancellationToken): Task<CaptainWalletDto>
+ GetStatisticsAsync(captainId: Guid, ct: CancellationToken): Task<CaptainStatisticsDto>
+ GetRechargesAsync(captainId: Guid, ct: CancellationToken): Task<IReadOnlyList<RechargeDto>>
+ GetEntriesAsync(captainId: Guid, ct: CancellationToken): Task<IReadOnlyList<AdminWalletEntryDto>>
```

## EfFinanceQueries

`Finance / Queries` · **adapter** · draw.io page `p052`

**Status:** R4 design proposal

Read-only, authorized, owner-shaped projections. No write context.

```text
- _readDb: IReadDb
──────── operations ────────
+ GetOwnWalletAsync(captainId: Guid, now: DateTimeOffset, ct: CancellationToken): Task<CaptainWalletDto>
+ GetStatisticsAsync(captainId: Guid, ct: CancellationToken): Task<CaptainStatisticsDto>
+ GetRechargesAsync(captainId: Guid, ct: CancellationToken): Task<IReadOnlyList<RechargeDto>>
+ GetEntriesAsync(captainId: Guid, ct: CancellationToken): Task<IReadOnlyList<AdminWalletEntryDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IFinanceQueries` | implements |  →  |
| dependency | `CaptainDeliveryStatistics` | internal projection; map to role DTO |  →  |
| association | `IReadDb` | _readDb | 0..* → 1 |

## IAuditQueries

`Platform / Queries` · **interface** · draw.io page `p058`

**Status:** R4 design proposal

```text
──────── operations ────────
+ QueryAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<AuditEventDto>>
```

## EfAuditQueries

`Platform / Queries` · **adapter** · draw.io page `p058`

**Status:** R4 design proposal

Read-only, authorized, owner-shaped projections. No write context.

```text
- _readDb: IReadDb
──────── operations ────────
+ QueryAsync(query: PageQuery, ct: CancellationToken): Task<PageResult<AuditEventDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IAuditQueries` | implements |  →  |
| association | `IReadDb` | _readDb | 0..* → 1 |

## ListCaptainsHandler

`Accounts / Queries` · **query handler** · draw.io page `p021`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _accountQueries: IAccountQueries
──────── operations ────────
+ ListCaptainsAsync(context: OperationContext, request: PageQuery, ct: CancellationToken): Task<PageResult<AdminCaptainDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IAccountQueries` | _accountQueries | 0..* → 1 |

## GetCaptainHandler

`Accounts / Queries` · **query handler** · draw.io page `p021`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _accountQueries: IAccountQueries
──────── operations ────────
+ GetCaptainAsync(context: OperationContext, request: ResourceIdRequest, ct: CancellationToken): Task<AdminCaptainDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IAccountQueries` | _accountQueries | 0..* → 1 |

## CreateCaptainHandler

`Accounts / Application` · **use-case handler** · draw.io page `p022`

**Status:** R4 feature ownership design

Account creation coordinates Identity, profile, unavailable tracking and Finance wallet in one unit of work. Permanent username reservation remains pending D-P45 before release.

```text
- _accountStore: IAccountStore
- _identityGateway: IIdentityGateway
- _captainWalletProvisioner: ICaptainWalletProvisioner
- _captainTrackingProvisioner: ICaptainTrackingProvisioner
- _auditWriter: AuditWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
- _identityProfileWriter: IIdentityProfileWriter
──────── operations ────────
+ CreateCaptainAsync(context: OperationContext, request: CreateCaptainRequest, ct: CancellationToken): Task<AdminCaptainDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IAccountStore` | _accountStore | 0..* → 1 |
| association | `IIdentityGateway` | _identityGateway | 0..* → 1 |
| association | `ICaptainWalletProvisioner` | _captainWalletProvisioner | 0..* → 1 |
| association | `ICaptainTrackingProvisioner` | _captainTrackingProvisioner | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |
| association | `IIdentityProfileWriter` | _identityProfileWriter | 0..* → 1 |

## UpdateCaptainHandler

`Accounts / Application` · **use-case handler** · draw.io page `p022`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _accountStore: IAccountStore
- _identityGateway: IIdentityGateway
- _auditWriter: AuditWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
- _identityProfileWriter: IIdentityProfileWriter
──────── operations ────────
+ UpdateCaptainAsync(context: OperationContext, request: CaptainProfileRequest, ct: CancellationToken): Task<AdminCaptainDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IAccountStore` | _accountStore | 0..* → 1 |
| association | `IIdentityGateway` | _identityGateway | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |
| association | `IIdentityProfileWriter` | _identityProfileWriter | 0..* → 1 |

## SetCaptainRatingHandler

`Accounts / Application` · **use-case handler** · draw.io page `p022`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _accountStore: IAccountStore
- _auditWriter: AuditWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ SetCaptainRatingAsync(context: OperationContext, request: CaptainRatingRequest, ct: CancellationToken): Task<AdminCaptainDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IAccountStore` | _accountStore | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## ResetPasswordHandler

`Identity / Application` · **use-case handler** · draw.io page `p016`

**Status:** R4 feature ownership design

Identity verifies and changes credentials. Revoke relevant sessions according to the owning policy; audit without secrets.

```text
- _identityGateway: IIdentityGateway
- _sessionLifecycle: ISessionLifecycle
- _auditWriter: AuditWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ ResetPasswordAsync(context: OperationContext, request: PasswordResetRequest, ct: CancellationToken): Task<ChangeReceipt>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IIdentityGateway` | _identityGateway | 0..* → 1 |
| association | `ISessionLifecycle` | _sessionLifecycle | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## SetAccountStatusHandler

`Accounts / Application` · **use-case handler** · draw.io page `p022`

**Status:** R4 feature ownership design

Existing refusal while an active delivery exists; no automatic reassign or cancel.

```text
- _accountStore: IAccountStore
- _identityGateway: IIdentityGateway
- _activeDeliveryGate: IActiveDeliveryGate
- _sessionLifecycle: ISessionLifecycle
- _captainTrackingProvisioner: ICaptainTrackingProvisioner
- _auditWriter: AuditWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ SetAccountStatusAsync(context: OperationContext, request: SetAccountStatusRequest, ct: CancellationToken): Task<ChangeReceipt>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IAccountStore` | _accountStore | 0..* → 1 |
| association | `IIdentityGateway` | _identityGateway | 0..* → 1 |
| association | `IActiveDeliveryGate` | _activeDeliveryGate | 0..* → 1 |
| association | `ISessionLifecycle` | _sessionLifecycle | 0..* → 1 |
| association | `ICaptainTrackingProvisioner` | _captainTrackingProvisioner | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## ListMerchantsHandler

`Accounts / Queries` · **query handler** · draw.io page `p022`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _accountQueries: IAccountQueries
──────── operations ────────
+ ListMerchantsAsync(context: OperationContext, request: PageQuery, ct: CancellationToken): Task<PageResult<AdminMerchantDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IAccountQueries` | _accountQueries | 0..* → 1 |

## GetMerchantHandler

`Accounts / Queries` · **query handler** · draw.io page `p022`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _accountQueries: IAccountQueries
──────── operations ────────
+ GetMerchantAsync(context: OperationContext, request: ResourceIdRequest, ct: CancellationToken): Task<AdminMerchantDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IAccountQueries` | _accountQueries | 0..* → 1 |

## CreateMerchantHandler

`Accounts / Application` · **use-case handler** · draw.io page `p022`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _accountStore: IAccountStore
- _identityGateway: IIdentityGateway
- _areaCatalogueReader: IAreaCatalogueReader
- _auditWriter: AuditWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ CreateMerchantAsync(context: OperationContext, request: CreateMerchantRequest, ct: CancellationToken): Task<AdminMerchantDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IAccountStore` | _accountStore | 0..* → 1 |
| association | `IIdentityGateway` | _identityGateway | 0..* → 1 |
| association | `IAreaCatalogueReader` | _areaCatalogueReader | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## UpdateMerchantHandler

`Accounts / Application` · **use-case handler** · draw.io page `p022`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _accountStore: IAccountStore
- _identityGateway: IIdentityGateway
- _auditWriter: AuditWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ UpdateMerchantAsync(context: OperationContext, request: MerchantProfileRequest, ct: CancellationToken): Task<AdminMerchantDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IAccountStore` | _accountStore | 0..* → 1 |
| association | `IIdentityGateway` | _identityGateway | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## UpdatePickupHandler

`Accounts / Application` · **use-case handler** · draw.io page `p022`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _accountStore: IAccountStore
- _areaCatalogueReader: IAreaCatalogueReader
- _auditWriter: AuditWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ UpdatePickupAsync(context: OperationContext, request: MerchantPickupRequest, ct: CancellationToken): Task<AdminMerchantDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IAccountStore` | _accountStore | 0..* → 1 |
| association | `IAreaCatalogueReader` | _areaCatalogueReader | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## GetOwnMerchantHandler

`Accounts / Application` · **query handler** · draw.io page `p023`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _accountStore: IAccountStore
──────── operations ────────
+ GetOwnMerchantAsync(context: OperationContext, request: EmptyRequest, ct: CancellationToken): Task<MerchantAccountDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IAccountStore` | _accountStore | 0..* → 1 |

## GetOwnCaptainHandler

`Accounts / Application` · **query handler** · draw.io page `p023`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts. Read the authorized profile through Identity’s current profile contract.

```text
- _accountStore: IAccountStore
- _identityProfileReader: IIdentityProfileReader
──────── operations ────────
+ GetOwnCaptainAsync(context: OperationContext, request: EmptyRequest, ct: CancellationToken): Task<CaptainProfileDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IAccountStore` | _accountStore | 0..* → 1 |
| association | `IIdentityProfileReader` | _identityProfileReader | 0..* → 1 |

## GetOwnRatingHandler

`Accounts / Application` · **query handler** · draw.io page `p023`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _accountStore: IAccountStore
──────── operations ────────
+ GetOwnRatingAsync(context: OperationContext, request: EmptyRequest, ct: CancellationToken): Task<CaptainRatingDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IAccountStore` | _accountStore | 0..* → 1 |

## CreateOrderHandler

`Orders / Application` · **use-case handler** · draw.io page `p036`

**Status:** R4 feature ownership design

Resolve Merchant and pickup from trusted session. Validate coverage and current positive fee; snapshot in a single transaction. C6 is a separate pending contract proposal.

```text
- _merchantOrderContextReader: IMerchantOrderContextReader
- _deliveryFeeQuote: IDeliveryFeeQuote
- _orderStore: IOrderStore
- _dispatchOfferControl: IDispatchOfferControl
- _outboxWriter: OutboxWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ CreateOrderAsync(context: OperationContext, request: CreateOrderRequest, ct: CancellationToken): Task<MerchantOrderDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| dependency | `PendingCreateOrderContract` | review alternative only |  →  |
| association | `IMerchantOrderContextReader` | _merchantOrderContextReader | 0..* → 1 |
| association | `IDeliveryFeeQuote` | _deliveryFeeQuote | 0..* → 1 |
| association | `IOrderStore` | _orderStore | 0..* → 1 |
| association | `IDispatchOfferControl` | _dispatchOfferControl | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## ListOwnOrdersHandler

`Orders / Queries` · **query handler** · draw.io page `p036`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _orderQueries: IOrderQueries
──────── operations ────────
+ ListOwnOrdersAsync(context: OperationContext, request: PageQuery, ct: CancellationToken): Task<PageResult<MerchantOrderDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderQueries` | _orderQueries | 0..* → 1 |

## GetOwnOrderHandler

`Orders / Queries` · **query handler** · draw.io page `p036`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _orderQueries: IOrderQueries
──────── operations ────────
+ GetOwnOrderAsync(context: OperationContext, request: OrderActionRequest, ct: CancellationToken): Task<MerchantOrderDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderQueries` | _orderQueries | 0..* → 1 |

## MerchantCancelHandler

`Orders / Application` · **use-case handler** · draw.io page `p036`

**Status:** R4 feature ownership design

Orders locks the order, verifies the owning merchant user using the Accounts contract, then checks first-arrival and final-state guards. No orderability precondition for cancellation. It competes with Arrive on the same order lock and returns not-found for foreign orders.

```text
- _orderStore: IOrderStore
- _merchantOwnershipReader: IMerchantOwnershipReader
- _orderTransitionPolicy: OrderTransitionPolicy
- _dispatchOfferControl: IDispatchOfferControl
- _outboxWriter: OutboxWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ MerchantCancelAsync(context: OperationContext, request: CancelOrderRequest, ct: CancellationToken): Task<MerchantOrderDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderStore` | _orderStore | 0..* → 1 |
| association | `IMerchantOwnershipReader` | _merchantOwnershipReader | 0..* → 1 |
| association | `OrderTransitionPolicy` | _orderTransitionPolicy | 0..* → 1 |
| association | `IDispatchOfferControl` | _dispatchOfferControl | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## ListAdminOrdersHandler

`Orders / Queries` · **query handler** · draw.io page `p036`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _orderQueries: IOrderQueries
──────── operations ────────
+ ListAdminOrdersAsync(context: OperationContext, request: PageQuery, ct: CancellationToken): Task<PageResult<AdminOrderDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderQueries` | _orderQueries | 0..* → 1 |

## GetAdminOrderHandler

`Orders / Queries` · **query handler** · draw.io page `p036`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _orderQueries: IOrderQueries
──────── operations ────────
+ GetAdminOrderAsync(context: OperationContext, request: OrderActionRequest, ct: CancellationToken): Task<AdminOrderDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderQueries` | _orderQueries | 0..* → 1 |

## AdminCancelHandler

`Orders / Application` · **use-case handler** · draw.io page `p036`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _orderStore: IOrderStore
- _orderTransitionPolicy: OrderTransitionPolicy
- _dispatchOfferControl: IDispatchOfferControl
- _auditWriter: AuditWriter
- _outboxWriter: OutboxWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ AdminCancelAsync(context: OperationContext, request: CancelOrderRequest, ct: CancellationToken): Task<AdminOrderDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderStore` | _orderStore | 0..* → 1 |
| association | `OrderTransitionPolicy` | _orderTransitionPolicy | 0..* → 1 |
| association | `IDispatchOfferControl` | _dispatchOfferControl | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## ConfirmCommitmentHandler

`Orders / Application` · **use-case handler** · draw.io page `p037`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _orderStore: IOrderStore
- _accountDispatchReader: IAccountDispatchReader
- _orderTransitionPolicy: OrderTransitionPolicy
- _outboxWriter: OutboxWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ ConfirmCommitmentAsync(context: OperationContext, request: ConfirmCommitmentRequest, ct: CancellationToken): Task<CommitmentDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderStore` | _orderStore | 0..* → 1 |
| association | `IAccountDispatchReader` | _accountDispatchReader | 0..* → 1 |
| association | `OrderTransitionPolicy` | _orderTransitionPolicy | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## GetActiveOrderHandler

`Orders / Queries` · **query handler** · draw.io page `p037`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _orderQueries: IOrderQueries
──────── operations ────────
+ GetActiveOrderAsync(context: OperationContext, request: EmptyRequest, ct: CancellationToken): Task<CaptainActiveOrderDto?>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderQueries` | _orderQueries | 0..* → 1 |

## GetCompletedOrdersHandler

`Orders / Queries` · **query handler** · draw.io page `p037`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _orderQueries: IOrderQueries
──────── operations ────────
+ GetCompletedOrdersAsync(context: OperationContext, request: PageQuery, ct: CancellationToken): Task<PageResult<CaptainCompletedDeliveryDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderQueries` | _orderQueries | 0..* → 1 |

## GetOutcomeHandler

`Orders / Queries` · **query handler** · draw.io page `p037`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _orderQueries: IOrderQueries
──────── operations ────────
+ GetOutcomeAsync(context: OperationContext, request: OrderActionRequest, ct: CancellationToken): Task<OrderOutcomeDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderQueries` | _orderQueries | 0..* → 1 |

## ArriveHandler

`Orders / Application` · **use-case handler** · draw.io page `p037`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _orderStore: IOrderStore
- _orderTransitionPolicy: OrderTransitionPolicy
- _outboxWriter: OutboxWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ ArriveAsync(context: OperationContext, request: OrderActionRequest, ct: CancellationToken): Task<CaptainActiveOrderDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderStore` | _orderStore | 0..* → 1 |
| association | `OrderTransitionPolicy` | _orderTransitionPolicy | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## ConfirmPickupHandler

`Orders / Application` · **use-case handler** · draw.io page `p037`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _orderStore: IOrderStore
- _orderTransitionPolicy: OrderTransitionPolicy
- _outboxWriter: OutboxWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ ConfirmPickupAsync(context: OperationContext, request: OrderActionRequest, ct: CancellationToken): Task<CaptainActiveOrderDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderStore` | _orderStore | 0..* → 1 |
| association | `OrderTransitionPolicy` | _orderTransitionPolicy | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## StartDeliveryHandler

`Orders / Application` · **use-case handler** · draw.io page `p037`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _orderStore: IOrderStore
- _orderTransitionPolicy: OrderTransitionPolicy
- _outboxWriter: OutboxWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ StartDeliveryAsync(context: OperationContext, request: OrderActionRequest, ct: CancellationToken): Task<CaptainActiveOrderDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderStore` | _orderStore | 0..* → 1 |
| association | `OrderTransitionPolicy` | _orderTransitionPolicy | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## CompleteDeliveryHandler

`Orders / Application` · **use-case handler** · draw.io page `p037`

**Status:** R4 feature ownership design

Tenant/assignment authorization, order lock, owned status/assignment edits, ILedger, event and outbox in one transaction. Same key and payload replays stored receipt. C4 different-key historical receipt is pending.
Pass only the order's stored commission snapshot to ILedger. Do not substitute the current rate or recalculate a debit.

```text
- _orderStore: IOrderStore
- _orderTransitionPolicy: OrderTransitionPolicy
- _ledger: ILedger
- _outboxWriter: OutboxWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ CompleteDeliveryAsync(context: OperationContext, request: OrderActionRequest, ct: CancellationToken): Task<DeliveryReceipt>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| dependency | `PendingCompletionReplayContract` | review alternative only |  →  |
| association | `IOrderStore` | _orderStore | 0..* → 1 |
| association | `OrderTransitionPolicy` | _orderTransitionPolicy | 0..* → 1 |
| association | `ILedger` | _ledger | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## ListCommitmentsHandler

`Orders / Queries` · **query handler** · draw.io page `p037`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _orderQueries: IOrderQueries
──────── operations ────────
+ ListCommitmentsAsync(context: OperationContext, request: PageQuery, ct: CancellationToken): Task<PageResult<CommitmentDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderQueries` | _orderQueries | 0..* → 1 |

## StartCommitmentHandler

`Orders / Application` · **use-case handler** · draw.io page `p038`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _orderStore: IOrderStore
- _accountDispatchReader: IAccountDispatchReader
- _orderTransitionPolicy: OrderTransitionPolicy
- _outboxWriter: OutboxWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ StartCommitmentAsync(context: OperationContext, request: StartCommitmentRequest, ct: CancellationToken): Task<CaptainActiveOrderDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderStore` | _orderStore | 0..* → 1 |
| association | `IAccountDispatchReader` | _accountDispatchReader | 0..* → 1 |
| association | `OrderTransitionPolicy` | _orderTransitionPolicy | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## GetOwnOffersHandler

`Dispatch / Queries` · **query handler** · draw.io page `p042`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _dispatchQueries: IDispatchQueries
──────── operations ────────
+ GetOwnOffersAsync(context: OperationContext, request: EmptyRequest, ct: CancellationToken): Task<IReadOnlyList<OfferDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IDispatchQueries` | _dispatchQueries | 0..* → 1 |

## AcceptOfferHandler

`Dispatch / Application` · **use-case handler** · draw.io page `p042`

**Status:** R4 feature ownership design

Lock order then Captain scope; revalidate open offer, broadcast settings, session, availability, fresh fix and live assignment. Orders writes assignment via its contract; Dispatch withdraws competitors.
The eligibility facade executes only after the order lock; accepting and withdrawing offers still run in the same write transaction.

```text
- _dispatchStore: IDispatchStore
- _orderDispatchReader: IOrderDispatchReader
- _orderAssignmentWriter: IOrderAssignmentWriter
- _captainOfferEligibility: ICaptainOfferEligibility
- _outboxWriter: OutboxWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ AcceptOfferAsync(context: OperationContext, request: AcceptOfferRequest, ct: CancellationToken): Task<CaptainActiveOrderDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IDispatchStore` | _dispatchStore | 0..* → 1 |
| association | `IOrderDispatchReader` | _orderDispatchReader | 0..* → 1 |
| association | `IOrderAssignmentWriter` | _orderAssignmentWriter | 0..* → 1 |
| association | `ICaptainOfferEligibility` | _captainOfferEligibility | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## CreatePrivateOfferHandler

`Dispatch / Application` · **use-case handler** · draw.io page `p042`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _dispatchStore: IDispatchStore
- _orderDispatchReader: IOrderDispatchReader
- _accountDispatchReader: IAccountDispatchReader
- _auditWriter: AuditWriter
- _outboxWriter: OutboxWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ CreatePrivateOfferAsync(context: OperationContext, request: PrivateOfferRequest, ct: CancellationToken): Task<ChangeReceipt>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IDispatchStore` | _dispatchStore | 0..* → 1 |
| association | `IOrderDispatchReader` | _orderDispatchReader | 0..* → 1 |
| association | `IAccountDispatchReader` | _accountDispatchReader | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## ReleaseQueuedOrderHandler

`Dispatch / Application` · **use-case handler** · draw.io page `p042`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _dispatchStore: IDispatchStore
- _orderDispatchReader: IOrderDispatchReader
- _auditWriter: AuditWriter
- _outboxWriter: OutboxWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ ReleaseQueuedOrderAsync(context: OperationContext, request: OrderActionRequest, ct: CancellationToken): Task<ChangeReceipt>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IDispatchStore` | _dispatchStore | 0..* → 1 |
| association | `IOrderDispatchReader` | _orderDispatchReader | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## GetAdminQueueHandler

`Dispatch / Queries` · **query handler** · draw.io page `p043`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _dispatchQueries: IDispatchQueries
──────── operations ────────
+ GetAdminQueueAsync(context: OperationContext, request: PageQuery, ct: CancellationToken): Task<PageResult<DispatchQueueItemDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IDispatchQueries` | _dispatchQueries | 0..* → 1 |

## GetDispatchSettingsHandler

`Dispatch / Application` · **query handler** · draw.io page `p043`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _dispatchStore: IDispatchStore
──────── operations ────────
+ GetDispatchSettingsAsync(context: OperationContext, request: EmptyRequest, ct: CancellationToken): Task<DispatchSettingsDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IDispatchStore` | _dispatchStore | 0..* → 1 |

## UpdateDispatchSettingsHandler

`Dispatch / Application` · **use-case handler** · draw.io page `p043`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _dispatchStore: IDispatchStore
- _auditWriter: AuditWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ UpdateDispatchSettingsAsync(context: OperationContext, request: DispatchSettingsRequest, ct: CancellationToken): Task<DispatchSettingsDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IDispatchStore` | _dispatchStore | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## SetBroadcastHandler

`Dispatch / Application` · **use-case handler** · draw.io page `p043`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _dispatchStore: IDispatchStore
- _auditWriter: AuditWriter
- _outboxWriter: OutboxWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ SetBroadcastAsync(context: OperationContext, request: BroadcastRequest, ct: CancellationToken): Task<DispatchSettingsDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IDispatchStore` | _dispatchStore | 0..* → 1 |
| association | `AuditWriter` | _auditWriter | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## ReportLocationHandler

`Tracking / Application` · **use-case handler** · draw.io page `p047`

**Status:** R4 feature ownership design

Latest valid location, server received timestamp, no GPS outbox. C7 is a pending candidate; do not assume a bounded network delay.

```text
- _trackingStore: ITrackingStore
- _activeSessionReader: IActiveSessionReader
- _realtimeNotifier: IRealtimeNotifier
- _timeProvider: TimeProvider
──────── operations ────────
+ ReportLocationAsync(context: OperationContext, request: LocationSample, ct: CancellationToken): Task<ChangeReceipt>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| dependency | `PendingGpsSampleContract` | review alternative only |  →  |
| association | `ITrackingStore` | _trackingStore | 0..* → 1 |
| association | `IActiveSessionReader` | _activeSessionReader | 0..* → 1 |
| association | `IRealtimeNotifier` | _realtimeNotifier | 0..* → 1 |

## SetAvailabilityHandler

`Tracking / Application` · **use-case handler** · draw.io page `p047`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _trackingStore: ITrackingStore
- _activeSessionReader: IActiveSessionReader
- _outboxWriter: OutboxWriter
- _commandExecutor: CommandExecutor
- _timeProvider: TimeProvider
──────── operations ────────
+ SetAvailabilityAsync(context: OperationContext, request: AvailabilityRequest, ct: CancellationToken): Task<AvailabilityDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `ITrackingStore` | _trackingStore | 0..* → 1 |
| association | `IActiveSessionReader` | _activeSessionReader | 0..* → 1 |
| association | `OutboxWriter` | _outboxWriter | 0..* → 1 |
| association | `CommandExecutor` | _commandExecutor | 0..* → 1 |

## GetAvailabilityHandler

`Tracking / Application` · **query handler** · draw.io page `p047`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _trackingStore: ITrackingStore
- _activeSessionReader: IActiveSessionReader
──────── operations ────────
+ GetAvailabilityAsync(context: OperationContext, request: EmptyRequest, ct: CancellationToken): Task<AvailabilityDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `ITrackingStore` | _trackingStore | 0..* → 1 |
| association | `IActiveSessionReader` | _activeSessionReader | 0..* → 1 |

## GetMerchantTrackingHandler

`Tracking / Queries` · **query handler** · draw.io page `p047`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _trackingQueries: ITrackingQueries
- _orderTrackingReader: IOrderTrackingReader
──────── operations ────────
+ GetMerchantTrackingAsync(context: OperationContext, request: OrderActionRequest, ct: CancellationToken): Task<MerchantTrackingDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `ITrackingQueries` | _trackingQueries | 0..* → 1 |
| association | `IOrderTrackingReader` | _orderTrackingReader | 0..* → 1 |

## GetAdminTrackingHandler

`Tracking / Queries` · **query handler** · draw.io page `p047`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _trackingQueries: ITrackingQueries
──────── operations ────────
+ GetAdminTrackingAsync(context: OperationContext, request: PageQuery, ct: CancellationToken): Task<PageResult<AdminTrackingDto>>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `ITrackingQueries` | _trackingQueries | 0..* → 1 |

## GetPickupRouteHandler

`Tracking / Application` · **query handler** · draw.io page `p047`

**Status:** R4 feature ownership design

R4 feature slice; authorize actor/resource and use the owner module’s contracts.

```text
- _orderTrackingReader: IOrderTrackingReader
- _trackingStore: ITrackingStore
- _routeProvider: IRouteProvider
──────── operations ────────
+ GetPickupRouteAsync(context: OperationContext, request: OrderActionRequest, ct: CancellationToken): Task<PickupRouteDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderTrackingReader` | _orderTrackingReader | 0..* → 1 |
| association | `ITrackingStore` | _trackingStore | 0..* → 1 |
| association | `IRouteProvider` | _routeProvider | 0..* → 1 |

## OrderReferenceRow

`Orders / Queries` · **read-only record** · draw.io page `p038`

**Status:** R4 design proposal

Internal read projection for the persistent operational reference. Public DTO fields, format and visibility require confirmation.

```text
+ OrderId: Guid
+ OrderNumber: long
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IReadRow` | read projection |  →  |

## PendingCreateOrderContract

`Orders / Decision Candidates` · **proposed contract** · draw.io page `p038`

**Status:** Pending product decision

C6 only. Explicit confirmation uses a different command key once approved. Candidate 409 fee_changed and 422 not_orderable response contract.

```text
+ ExpectedFeeFils: long
```

## PendingCompletionReplayContract

`Orders / Decision Candidates` · **proposed contract** · draw.io page `p038`

**Status:** Pending product decision

C4 only. Proposed historical completer authorization and same receipt with a distinct key; actor ID is internal and never leaked.

```text
+ OrderId: Guid
+ DeliveredAt: DateTimeOffset
+ CompletedByCaptainUserId: Guid
```

## PendingGpsSampleContract

`Tracking / Decision Candidates` · **proposed contract** · draw.io page `p047`

**Status:** Pending product decision

E8/C7 only. Client capture-to-send delta cannot bound network latency or clock jumps. No extra live GPS field or new acceptance window.

```text
+ CapturedAt: DateTimeOffset
+ SentAt: DateTimeOffset
+ EstimatedCapturedAt: DateTimeOffset
```

## OutboxLease

`Platform / Application` · **record** · draw.io page `p058`

**Status:** R4 design proposal

Immutable claim; Hint.EventId equals MessageId across retries.

```text
+ MessageId: Guid
+ LeaseToken: Guid
+ Hint: InvalidationHint
+ LeaseUntil: DateTimeOffset
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| dependency | `InvalidationHint` | carries hint |  →  |

## IdentityProfileFacts

`Identity / Contracts` · **record** · draw.io page `p016`

**Status:** R4 design proposal

```text
+ UserId: Guid
+ FullName: string?
```

## IIdentityProfileStore

`Identity / Application` · **interface** · draw.io page `p016`

**Status:** R4 design proposal

```text
──────── operations ────────
+ GetProfileAsync(userId: Guid, ct: CancellationToken): Task<UserProfile?>
+ UpsertProfile(profile: UserProfile): void
```

## EfIdentityProfileStore

`Identity / Infrastructure` · **adapter** · draw.io page `p016`

**Status:** R4 design proposal

```text
- _shahmDbContext: ShahmDbContext
──────── operations ────────
+ GetProfileAsync(userId: Guid, ct: CancellationToken): Task<UserProfile?>
+ UpsertProfile(profile: UserProfile): void
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IIdentityProfileStore` | implements |  →  |
| association | `ShahmDbContext` | _shahmDbContext | 0..* → 1 |

## IIdentityProfileWriter

`Identity / Contracts` · **interface** · draw.io page `p016`

**Status:** R4 design proposal

Identity owns accounts.user_profiles. Exposes only scoped name data, not the entity.

```text
──────── operations ────────
+ SetFullNameAsync(userId: Guid, fullName: string, now: DateTimeOffset, ct: CancellationToken): Task
```

## IdentityProfileWriter

`Identity / Application` · **service** · draw.io page `p016`

**Status:** R4 design proposal

Identity owns accounts.user_profiles. Exposes only scoped name data, not the entity.

```text
- _identityProfileStore: IIdentityProfileStore
──────── operations ────────
+ SetFullNameAsync(userId: Guid, fullName: string, now: DateTimeOffset, ct: CancellationToken): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IIdentityProfileWriter` | implements |  →  |
| association | `IIdentityProfileStore` | _identityProfileStore | 0..* → 1 |

## IIdentityProfileReader

`Identity / Contracts` · **interface** · draw.io page `p016`

**Status:** R4 design proposal

Identity owns accounts.user_profiles. Exposes only scoped name data, not the entity.

```text
──────── operations ────────
+ ReadAsync(userId: Guid, ct: CancellationToken): Task<IdentityProfileFacts>
```

## IdentityProfileReader

`Identity / Application` · **service** · draw.io page `p017`

**Status:** R4 design proposal

Identity owns accounts.user_profiles. Exposes only scoped name data, not the entity.

```text
- _identityProfileStore: IIdentityProfileStore
──────── operations ────────
+ ReadAsync(userId: Guid, ct: CancellationToken): Task<IdentityProfileFacts>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IIdentityProfileReader` | implements |  →  |
| association | `IIdentityProfileStore` | _identityProfileStore | 0..* → 1 |

## ICaptainSpatialCandidateReader

`Tracking / Contracts` · **interface** · draw.io page `p047`

**Status:** R4 design proposal

Tracking executes bounded PostGIS candidate queries. This list is a suggestion; order acceptance rechecks identity and eligibility under lock.

```text
──────── operations ────────
+ GetCandidatesAsync(pickup: GeoPoint, radiusM: int, now: DateTimeOffset, ct: CancellationToken): Task<Guid[]>
```

## CaptainSpatialCandidateReader

`Tracking / Application` · **service** · draw.io page `p047`

**Status:** R4 design proposal

Tracking executes bounded PostGIS candidate queries. This list is a suggestion; order acceptance rechecks identity and eligibility under lock.

```text
- _trackingStore: ITrackingStore
──────── operations ────────
+ GetCandidatesAsync(pickup: GeoPoint, radiusM: int, now: DateTimeOffset, ct: CancellationToken): Task<Guid[]>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `ICaptainSpatialCandidateReader` | implements |  →  |
| association | `ITrackingStore` | _trackingStore | 0..* → 1 |

## IDispatchPolicyReader

`Dispatch / Contracts` · **interface** · draw.io page `p043`

**Status:** R4 design proposal

Current D-A93 bounds are used for analysis. D-P46 is required for production batch/window policy; never invent a historical snapshot.

```text
──────── operations ────────
+ ReadApprovedSettingsAsync(ct: CancellationToken): Task<DispatchSettingsDto>
```

## DispatchPolicyReader

`Dispatch / Application` · **service** · draw.io page `p043`

**Status:** R4 design proposal

Current D-A93 bounds are used for analysis. D-P46 is required for production batch/window policy; never invent a historical snapshot.

```text
- _dispatchStore: IDispatchStore
──────── operations ────────
+ ReadApprovedSettingsAsync(ct: CancellationToken): Task<DispatchSettingsDto>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IDispatchPolicyReader` | implements |  →  |
| association | `IDispatchStore` | _dispatchStore | 0..* → 1 |

## IMerchantOwnershipReader

`Accounts / Contracts` · **interface** · draw.io page `p023`

**Status:** R4 design proposal

Maps accounts.merchants.id to its owning user. No price, current pickup or orderability prerequisite. Orders compares this fact to the authenticated user under the order lock.

```text
──────── operations ────────
+ ReadOwnerUserIdAsync(merchantId: Guid, ct: CancellationToken): Task<Guid?>
```

## MerchantOwnershipReader

`Accounts / Application` · **service** · draw.io page `p023`

**Status:** R4 design proposal

Maps accounts.merchants.id to its owning user. No price, current pickup or orderability prerequisite. Orders compares this fact to the authenticated user under the order lock.

```text
- _accountStore: IAccountStore
──────── operations ────────
+ ReadOwnerUserIdAsync(merchantId: Guid, ct: CancellationToken): Task<Guid?>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `IMerchantOwnershipReader` | implements |  →  |
| association | `IAccountStore` | _accountStore | 0..* → 1 |

## OrderSubscriptionAuthorizer

`Platform / Application` · **service** · draw.io page `p058`

**Status:** R4 design proposal

Checks the current resource using Orders public access facts. Admin, Merchant and Captain use role-specific permissions. Merchant ownership and tracking privacy are separate; the latter always revalidates stage and current assignment. Hub group membership alone grants nothing.

```text
- _orderAccessReader: IOrderAccessReader
──────── operations ────────
+ RequireCanSubscribeAsync(context: OperationContext, orderId: Guid, ct: CancellationToken): Task
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| association | `IOrderAccessReader` | _orderAccessReader | 0..* → 1 |

## CaptainWorkFacts

`Orders / Contracts` · **record** · draw.io page `p038`

**Status:** R4 design proposal

```text
+ CaptainId: Guid
+ HasLiveAssignment: bool
+ NextUnstartedCommitmentAt: DateTimeOffset?
```

## ActiveCaptainSession

`Identity / Contracts` · **record** · draw.io page `p017`

**Status:** R4 design proposal

```text
+ CaptainId: Guid
+ SessionId: Guid
```

## CaptainTrackingFacts

`Tracking / Contracts` · **record** · draw.io page `p048`

**Status:** R4 design proposal

```text
+ CaptainId: Guid
+ ReportedSessionId: Guid?
+ Facts: TrackingEligibilityFacts
```

## ICaptainOfferEligibility

`Dispatch / Contracts` · **interface** · draw.io page `p043`

**Status:** R4 design proposal

Dispatch-owned policy facade. Acceptance runs after the order lock: lock Captain scope, verify active session, recheck last valid fix, availability and active assignment. Batch selection uses bounded set reads, aligns each fix to the current session and performs no per-Captain lock. A batch result grants no acceptance. Both invoke the same CaptainEligibilityPolicy.

```text
──────── operations ────────
+ EvaluateAcceptanceAsync(captainId: Guid, sessionId: Guid, now: DateTimeOffset, ct: CancellationToken): Task<EligibilityResult>
+ FilterDispatchBatchAsync(captainIds: Guid[], now: DateTimeOffset, ct: CancellationToken): Task<Guid[]>
```

## CaptainOfferEligibility

`Dispatch / Application` · **service** · draw.io page `p043`

**Status:** R4 design proposal

Dispatch-owned policy facade. Acceptance runs after the order lock: lock Captain scope, verify active session, recheck last valid fix, availability and active assignment. Batch selection uses bounded set reads, aligns each fix to the current session and performs no per-Captain lock. A batch result grants no acceptance. Both invoke the same CaptainEligibilityPolicy.

```text
- _accountDispatchReader: IAccountDispatchReader
- _trackingEligibilityReader: ITrackingEligibilityReader
- _activeSessionReader: IActiveSessionReader
- _orderDispatchReader: IOrderDispatchReader
- _captainEligibilityPolicy: CaptainEligibilityPolicy
──────── operations ────────
+ EvaluateAcceptanceAsync(captainId: Guid, sessionId: Guid, now: DateTimeOffset, ct: CancellationToken): Task<EligibilityResult>
+ FilterDispatchBatchAsync(captainIds: Guid[], now: DateTimeOffset, ct: CancellationToken): Task<Guid[]>
```

| Relation | Target | Role | Source → target multiplicity |
|---|---|---|---|
| realization | `ICaptainOfferEligibility` | implements |  →  |
| association | `IAccountDispatchReader` | _accountDispatchReader | 0..* → 1 |
| association | `ITrackingEligibilityReader` | _trackingEligibilityReader | 0..* → 1 |
| association | `IActiveSessionReader` | _activeSessionReader | 0..* → 1 |
| association | `IOrderDispatchReader` | _orderDispatchReader | 0..* → 1 |
| association | `CaptainEligibilityPolicy` | _captainEligibilityPolicy | 0..* → 1 |

