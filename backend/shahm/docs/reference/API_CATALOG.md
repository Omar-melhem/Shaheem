# Proposed HTTP and realtime contract

**Design only — none of these endpoints is asserted to be implemented.** Existing documented paths are retained for the approved commands; the remaining paths are explicit design proposals. OpenAPI is generated from the eventual controllers, then tested and used to generate clients.

All routes below start with `/api/v1`. Authenticate first, construct OperationContext from server claims/session, authorize role and resource, validate inputs, then execute. Command rows marked Yes require `Idempotency-Key: <UUID>`; preview reads never write. Login/refresh have dedicated security semantics and must never replay stored token responses. Logout is repeat-safe; GPS uses monotonic/latest-sample validation.

All failures use RFC 9457 Problem Details with a stable `code`; field errors are safe and never echo secrets. Typical statuses: 400 invalid input, 401 inactive/expired session, 403 wrong role, 404 foreign/not-found resource, 409 state conflict / plan_changed / idempotency_payload_mismatch, 429 throttling, 503 unavailable dependency or unresolved required policy. Actor ids and roles are never accepted as authorization from request bodies.

Request classes combine route/query/body shape for UML readability; controller binding separates them explicitly. Route ids override any duplicate body/nested ids and mismatches are rejected. A nullable route id is omitted only for create. `CommitPricingCopyRequest.Draft.TargetId` is bound from `{targetId}`. `PageQuery` is query-only; `EmptyRequest` requires no body. Internal OperationContext is not part of public JSON.

| Method | Route | Controller operation | Request → response | Role | Idempotency | Success |
|---|---|---|---|---|---|---|
| POST | `/api/v1/auth/login` | `AuthController.LoginAsync` | `LoginRequest` → `TokenResponse` | Anonymous | No | 200 |
| POST | `/api/v1/auth/refresh` | `AuthController.RefreshAsync` | `RefreshRequest` → `TokenResponse` | Refresh credential | No | 200 |
| POST | `/api/v1/auth/logout` | `AuthController.LogoutAsync` | `EmptyRequest` → `ChangeReceipt` | Authenticated | No | 200 |
| GET | `/api/v1/auth/me` | `AuthController.GetMeAsync` | `EmptyRequest` → `MeDto` | Authenticated | No | 200 |
| PUT | `/api/v1/captain/push-registration` | `AuthController.RegisterPushAsync` | `PushRegistrationRequest` → `ChangeReceipt` | Captain | Yes | 200 |
| POST | `/api/v1/captain/account/deletion-request` | `AuthController.RequestDeletionAsync` | `EmptyRequest` → `DeletionRequestDto` | Captain | Yes | 200 |
| GET | `/api/v1/captain/account/deletion-request` | `AuthController.GetDeletionRequestAsync` | `EmptyRequest` → `DeletionRequestDto` | Captain | No | 200 |
| GET | `/api/v1/admin/captains` | `AdminCaptainsController.ListCaptainsAsync` | `PageQuery` → `PageResult<AdminCaptainDto>` | Admin | No | 200 |
| GET | `/api/v1/admin/captains/{id}` | `AdminCaptainsController.GetCaptainAsync` | `ResourceIdRequest` → `AdminCaptainDto` | Admin | No | 200 |
| POST | `/api/v1/admin/captains` | `AdminCaptainsController.CreateCaptainAsync` | `CreateCaptainRequest` → `AdminCaptainDto` | Admin | Yes | 201 |
| PATCH | `/api/v1/admin/captains/{captainId}` | `AdminCaptainsController.UpdateCaptainAsync` | `CaptainProfileRequest` → `AdminCaptainDto` | Admin | Yes | 200 |
| PUT | `/api/v1/admin/captains/{captainId}/rating` | `AdminCaptainsController.SetCaptainRatingAsync` | `CaptainRatingRequest` → `AdminCaptainDto` | Admin | Yes | 200 |
| POST | `/api/v1/admin/accounts/{userId}/password-reset` | `AdminCaptainsController.ResetPasswordAsync` | `PasswordResetRequest` → `ChangeReceipt` | Admin | Yes | 200 |
| POST | `/api/v1/admin/accounts/{userId}/status` | `AdminCaptainsController.SetAccountStatusAsync` | `SetAccountStatusRequest` → `ChangeReceipt` | Admin | Yes | 200 |
| GET | `/api/v1/admin/merchants` | `AdminMerchantsController.ListMerchantsAsync` | `PageQuery` → `PageResult<AdminMerchantDto>` | Admin | No | 200 |
| GET | `/api/v1/admin/merchants/{id}` | `AdminMerchantsController.GetMerchantAsync` | `ResourceIdRequest` → `AdminMerchantDto` | Admin | No | 200 |
| POST | `/api/v1/admin/merchants` | `AdminMerchantsController.CreateMerchantAsync` | `CreateMerchantRequest` → `AdminMerchantDto` | Admin | Yes | 201 |
| PATCH | `/api/v1/admin/merchants/{merchantId}` | `AdminMerchantsController.UpdateMerchantAsync` | `MerchantProfileRequest` → `AdminMerchantDto` | Admin | Yes | 200 |
| PATCH | `/api/v1/admin/merchants/{merchantId}/pickup` | `AdminMerchantsController.UpdatePickupAsync` | `MerchantPickupRequest` → `AdminMerchantDto` | Admin | Yes | 200 |
| GET | `/api/v1/merchant/account` | `MerchantAccountController.GetOwnMerchantAsync` | `EmptyRequest` → `MerchantAccountDto` | Merchant | No | 200 |
| GET | `/api/v1/captain/profile` | `CaptainProfileController.GetOwnCaptainAsync` | `EmptyRequest` → `CaptainProfileDto` | Captain | No | 200 |
| GET | `/api/v1/captain/rating` | `CaptainProfileController.GetOwnRatingAsync` | `EmptyRequest` → `CaptainRatingDto` | Captain | No | 200 |
| GET | `/api/v1/admin/governorates` | `AdminCatalogueController.ListGovernoratesAsync` | `PageQuery` → `PageResult<ReferenceDto>` | Admin | No | 200 |
| POST | `/api/v1/admin/governorates` | `AdminCatalogueController.CreateGovernorateAsync` | `ReferenceUpsertRequest` → `ReferenceDto` | Admin | Yes | 201 |
| PATCH | `/api/v1/admin/governorates/{id}` | `AdminCatalogueController.UpdateGovernorateAsync` | `ReferenceUpsertRequest` → `ReferenceDto` | Admin | Yes | 200 |
| GET | `/api/v1/admin/merchant-categories` | `AdminCatalogueController.ListCategorysAsync` | `PageQuery` → `PageResult<ReferenceDto>` | Admin | No | 200 |
| POST | `/api/v1/admin/merchant-categories` | `AdminCatalogueController.CreateCategoryAsync` | `ReferenceUpsertRequest` → `ReferenceDto` | Admin | Yes | 201 |
| PATCH | `/api/v1/admin/merchant-categories/{id}` | `AdminCatalogueController.UpdateCategoryAsync` | `ReferenceUpsertRequest` → `ReferenceDto` | Admin | Yes | 200 |
| GET | `/api/v1/admin/areas` | `AdminAreasController.ListAreasAsync` | `PageQuery` → `PageResult<AdminAreaDto>` | Admin | No | 200 |
| POST | `/api/v1/admin/areas` | `AdminAreasController.CreateAreaAsync` | `AreaUpsertRequest` → `AdminAreaDto` | Admin | Yes | 201 |
| PATCH | `/api/v1/admin/areas/{id}` | `AdminAreasController.UpdateAreaAsync` | `AreaUpsertRequest` → `AdminAreaDto` | Admin | Yes | 200 |
| POST | `/api/v1/admin/areas/bundles/preview` | `AdminAreasController.PreviewBundleAsync` | `AreaBundleDraft` → `AreaBundlePlan` | Admin | No | 200 |
| POST | `/api/v1/admin/areas/bundles` | `AdminAreasController.CommitBundleAsync` | `CommitAreaBundleRequest` → `BundleReceipt` | Admin | Yes | 201 |
| GET | `/api/v1/admin/merchants/{id}/pricing` | `PricingController.GetPricingAsync` | `ResourceIdRequest` → `IReadOnlyList<PricingRowDto>` | Admin | No | 200 |
| PUT | `/api/v1/admin/merchants/{merchantId}/pricing/{areaId}` | `PricingController.SetPriceAsync` | `PriceRequest` → `PricingRowDto` | Admin | Yes | 200 |
| PUT | `/api/v1/admin/merchants/{merchantId}/coverage` | `PricingController.SetCoverageAsync` | `CoverageRequest` → `ChangeReceipt` | Admin | Yes | 200 |
| POST | `/api/v1/admin/merchants/{targetId}/pricing/copy/preview` | `PricingController.PreviewCopyAsync` | `PricingCopyDraft` → `PricingCopyPlan` | Admin | No | 200 |
| POST | `/api/v1/admin/merchants/{targetId}/pricing/copy` | `PricingController.CommitCopyAsync` | `CommitPricingCopyRequest` → `ChangeReceipt` | Admin | Yes | 200 |
| GET | `/api/v1/merchant/destinations` | `PricingController.GetDestinationsAsync` | `PageQuery` → `PageResult<DestinationDto>` | Merchant | No | 200 |
| POST | `/api/v1/merchant/orders` | `MerchantOrdersController.CreateOrderAsync` | `CreateOrderRequest` → `MerchantOrderDto` | Merchant | Yes | 201 |
| GET | `/api/v1/merchant/orders` | `MerchantOrdersController.ListOwnOrdersAsync` | `PageQuery` → `PageResult<MerchantOrderDto>` | Merchant | No | 200 |
| GET | `/api/v1/merchant/orders/{orderId}` | `MerchantOrdersController.GetOwnOrderAsync` | `OrderActionRequest` → `MerchantOrderDto` | Merchant | No | 200 |
| POST | `/api/v1/merchant/orders/{orderId}/cancel` | `MerchantOrdersController.MerchantCancelAsync` | `CancelOrderRequest` → `MerchantOrderDto` | Merchant | Yes | 200 |
| GET | `/api/v1/admin/orders` | `AdminOrdersController.ListAdminOrdersAsync` | `PageQuery` → `PageResult<AdminOrderDto>` | Admin | No | 200 |
| GET | `/api/v1/admin/orders/{orderId}` | `AdminOrdersController.GetAdminOrderAsync` | `OrderActionRequest` → `AdminOrderDto` | Admin | No | 200 |
| POST | `/api/v1/admin/orders/{orderId}/cancel` | `AdminOrdersController.AdminCancelAsync` | `CancelOrderRequest` → `AdminOrderDto` | Admin | Yes | 200 |
| POST | `/api/v1/admin/orders/{orderId}/commitment` | `AdminOrdersController.ConfirmCommitmentAsync` | `ConfirmCommitmentRequest` → `CommitmentDto` | Admin | Yes | 200 |
| GET | `/api/v1/captain/orders/active` | `CaptainOrdersController.GetActiveOrderAsync` | `EmptyRequest` → `CaptainActiveOrderDto?` | Captain | No | 200 |
| GET | `/api/v1/captain/orders/history` | `CaptainOrdersController.GetCompletedOrdersAsync` | `PageQuery` → `PageResult<CaptainCompletedDeliveryDto>` | Captain | No | 200 |
| GET | `/api/v1/captain/orders/{orderId}/outcome` | `CaptainOrdersController.GetOutcomeAsync` | `OrderActionRequest` → `OrderOutcomeDto` | Captain | No | 200 |
| POST | `/api/v1/captain/orders/{orderId}/arrival` | `CaptainOrdersController.ArriveAsync` | `OrderActionRequest` → `CaptainActiveOrderDto` | Captain | Yes | 200 |
| POST | `/api/v1/captain/orders/{orderId}/pickup` | `CaptainOrdersController.ConfirmPickupAsync` | `OrderActionRequest` → `CaptainActiveOrderDto` | Captain | Yes | 200 |
| POST | `/api/v1/captain/orders/{orderId}/start-delivery` | `CaptainOrdersController.StartDeliveryAsync` | `OrderActionRequest` → `CaptainActiveOrderDto` | Captain | Yes | 200 |
| POST | `/api/v1/captain/orders/{orderId}/complete` | `CaptainOrdersController.CompleteDeliveryAsync` | `OrderActionRequest` → `DeliveryReceipt` | Captain | Yes | 200 |
| GET | `/api/v1/captain/commitments` | `CaptainOrdersController.ListCommitmentsAsync` | `PageQuery` → `PageResult<CommitmentDto>` | Captain | No | 200 |
| POST | `/api/v1/captain/commitments/{commitmentId}/start` | `CaptainOrdersController.StartCommitmentAsync` | `StartCommitmentRequest` → `CaptainActiveOrderDto` | Captain | Yes | 200 |
| GET | `/api/v1/captain/offers` | `DispatchController.GetOwnOffersAsync` | `EmptyRequest` → `IReadOnlyList<OfferDto>` | Captain | No | 200 |
| POST | `/api/v1/captain/offers/{offerId}/accept` | `DispatchController.AcceptOfferAsync` | `AcceptOfferRequest` → `CaptainActiveOrderDto` | Captain | Yes | 200 |
| POST | `/api/v1/admin/orders/{orderId}/private-offer` | `DispatchController.CreatePrivateOfferAsync` | `PrivateOfferRequest` → `ChangeReceipt` | Admin | Yes | 200 |
| POST | `/api/v1/admin/orders/{orderId}/dispatch` | `DispatchController.ReleaseQueuedOrderAsync` | `OrderActionRequest` → `ChangeReceipt` | Admin | Yes | 200 |
| GET | `/api/v1/admin/dispatch/queue` | `DispatchController.GetAdminQueueAsync` | `PageQuery` → `PageResult<DispatchQueueItemDto>` | Admin | No | 200 |
| GET | `/api/v1/admin/dispatch/settings` | `DispatchController.GetDispatchSettingsAsync` | `EmptyRequest` → `DispatchSettingsDto` | Admin | No | 200 |
| PATCH | `/api/v1/admin/dispatch/settings` | `DispatchController.UpdateDispatchSettingsAsync` | `DispatchSettingsRequest` → `DispatchSettingsDto` | Admin | Yes | 200 |
| POST | `/api/v1/admin/dispatch/broadcast` | `DispatchController.SetBroadcastAsync` | `BroadcastRequest` → `DispatchSettingsDto` | Admin | Yes | 200 |
| PUT | `/api/v1/captain/location` | `TrackingController.ReportLocationAsync` | `LocationSample` → `ChangeReceipt` | Captain | No | 200 |
| PUT | `/api/v1/captain/availability` | `TrackingController.SetAvailabilityAsync` | `AvailabilityRequest` → `AvailabilityDto` | Captain | Yes | 200 |
| GET | `/api/v1/captain/availability` | `TrackingController.GetAvailabilityAsync` | `EmptyRequest` → `AvailabilityDto` | Captain | No | 200 |
| GET | `/api/v1/merchant/orders/{orderId}/tracking` | `TrackingController.GetMerchantTrackingAsync` | `OrderActionRequest` → `MerchantTrackingDto` | Merchant | No | 200 |
| GET | `/api/v1/admin/tracking` | `TrackingController.GetAdminTrackingAsync` | `PageQuery` → `PageResult<AdminTrackingDto>` | Admin | No | 200 |
| GET | `/api/v1/captain/orders/{orderId}/pickup-route` | `TrackingController.GetPickupRouteAsync` | `OrderActionRequest` → `PickupRouteDto` | Captain | No | 200 |
| POST | `/api/v1/admin/captains/{captainId}/recharges` | `FinanceController.RechargeWalletAsync` | `RechargeRequest` → `RechargeReceipt` | Admin | Yes | 201 |
| GET | `/api/v1/admin/captains/{id}/recharges` | `FinanceController.ListRechargesAsync` | `ResourceIdRequest` → `IReadOnlyList<RechargeDto>` | Admin | No | 200 |
| GET | `/api/v1/admin/captains/{id}/wallet-entries` | `FinanceController.ListWalletEntriesAsync` | `ResourceIdRequest` → `IReadOnlyList<AdminWalletEntryDto>` | Admin | No | 200 |
| GET | `/api/v1/captain/wallet` | `FinanceController.GetOwnWalletAsync` | `EmptyRequest` → `CaptainWalletDto` | Captain | No | 200 |
| GET | `/api/v1/captain/statistics` | `FinanceController.GetOwnStatisticsAsync` | `EmptyRequest` → `CaptainStatisticsDto` | Captain | No | 200 |
| GET | `/api/v1/admin/commission` | `FinanceController.GetCommissionAsync` | `EmptyRequest` → `CommissionSettingDto` | Admin | No | 200 |
| PATCH | `/api/v1/admin/commission` | `FinanceController.SetCommissionAsync` | `CommissionSettingRequest` → `CommissionSettingDto` | Admin | Yes | 200 |
| GET | `/api/v1/admin/audit` | `AdminOperationsController.ListAuditAsync` | `PageQuery` → `PageResult<AuditEventDto>` | Admin | No | 200 |
| GET | `/api/v1/admin/alerts` | `AdminOperationsController.ListAlertsAsync` | `PageQuery` → `PageResult<AdminAlertDto>` | Admin | No | 200 |
| GET | `/api/v1/admin/dashboard` | `AdminOperationsController.GetDashboardAsync` | `PageQuery` → `DashboardDto` | Admin | No | 200 |

## SignalR contract

Endpoint: `/hubs/v1/shahm` (separate from the REST count). `ShahmHub : Hub<IShahmClient>` exposes `SubscribeOrder(orderId)` and `UnsubscribeOrder(orderId)`. The typed client callback `Invalidate(InvalidationHint)` contains identifiers only. Connect, reconnect, invocation and outgoing recipients re-check session/resource access. Group membership alone never grants permission. No GPS samples are written to the outbox.

After an invalidation the client re-reads the authorized REST view. MerchantTrackingDto withholds all position fields once pickup occurs, on reassignment, cancellation, completion or revoked access. IDs/revision on snapshots let the client discard stale in-flight responses. Captain clients cannot subscribe to other Captains; Merchant clients cannot subscribe to another Merchant’s order.

## Explicitly absent endpoints

No public signup, Captain reject/decline/cancel, pickup PIN, automated bank recharge, automated WhatsApp coordination, customer-account API, hard-delete execution or post-delivery refund/compensation command. Active-trip deactivation retains the documented refusal; a general reassignment workflow remains gated by D-P49/D-P54. No invented admin-level management routes.

## Response privacy

MerchantOrderDto exposes Captain first name only and no location; tracking is a separately authorized DTO. Captain rating excludes Admin notes and identity. Captain wallet returns balance and the seven-day debit window, never recharge history. Admin DTOs still exclude all password and token data. Internal read projections may include join keys; never serialize them as public DTOs.
