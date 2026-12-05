# ERD R4.1 to C# mapping

All 32 stored tables and 6 internal read projections are covered. No database modification has been applied. Extra Identity storage and technical proposals are separately documented.

| R4.1 object | C# type | Kind | Mapped columns |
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

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `username` | `UserName` | `string` | False | `varchar(30)` |
| `normalized_username` | `NormalizedUserName` | `string` | False | `varchar(30)` |
| `password_hash` | `PasswordHash` | `string` | False | `text` |
| `is_active` | `IsActive` | `bool` | False | `boolean` |
| `security_stamp` | `SecurityStamp` | `string?` | True | `text` |
| `concurrency_stamp` | `ConcurrencyStamp` | `string?` | True | `text` |
| `access_failed_count` | `AccessFailedCount` | `int` | False | `integer` |
| `lockout_enabled` | `LockoutEnabled` | `bool` | False | `boolean` |
| `lockout_end` | `LockoutEnd` | `DateTimeOffset?` | True | `timestamptz` |
| `created_at` | `CreatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `updated_at` | `UpdatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `created_by_user_id` | `CreatedByUserId` | `Guid?` | True | `uuid` |

## auth.roles

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `name` | `Name` | `string` | False | `varchar(50)` |
| `normalized_name` | `NormalizedName` | `string` | False | `varchar(50)` |
| `concurrency_stamp` | `ConcurrencyStamp` | `string?` | True | `text` |

## auth.user_roles

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `user_id` | `UserId` | `Guid` | False | `uuid` |
| `role_id` | `RoleId` | `Guid` | False | `uuid` |

## auth.user_sessions

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `user_id` | `UserId` | `Guid` | False | `uuid` |
| `client_type` | `ClientType` | `string` | False | `text` |
| `created_at` | `CreatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `expires_at` | `ExpiresAt` | `DateTimeOffset` | False | `timestamptz` |
| `revoked_at` | `RevokedAt` | `DateTimeOffset?` | True | `timestamptz` |
| `revocation_reason` | `RevocationReason` | `string?` | True | `text` |

## auth.refresh_tokens

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `session_id` | `SessionId` | `Guid` | False | `uuid` |
| `token_hash` | `TokenHash` | `string` | False | `text` |
| `created_at` | `CreatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `expires_at` | `ExpiresAt` | `DateTimeOffset` | False | `timestamptz` |
| `used_at` | `UsedAt` | `DateTimeOffset?` | True | `timestamptz` |
| `revoked_at` | `RevokedAt` | `DateTimeOffset?` | True | `timestamptz` |
| `replaced_by_token_id` | `ReplacedByTokenId` | `Guid?` | True | `uuid` |

## accounts.user_profiles

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `user_id` | `UserId` | `Guid` | False | `uuid` |
| `full_name` | `FullName` | `string?` | True | `text` |
| `updated_at` | `UpdatedAt` | `DateTimeOffset` | False | `timestamptz` |

## reference.governorates

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `name_ar` | `NameAr` | `string` | False | `text` |
| `name_en` | `NameEn` | `string?` | True | `text` |
| `is_active` | `IsActive` | `bool` | False | `boolean` |

## reference.areas

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `governorate_id` | `GovernorateId` | `Guid` | False | `uuid` |
| `parent_area_id` | `ParentAreaId` | `Guid?` | True | `uuid` |
| `name_ar` | `NameAr` | `string` | False | `text` |
| `normalized_name` | `NormalizedName` | `string` | False | `text` |
| `name_en` | `NameEn` | `string?` | True | `text` |
| `is_active` | `IsActive` | `bool` | False | `boolean` |
| `aliases` | `Aliases` | `string[]` | False | `text[]` |
| `admin_notes` | `AdminNotes` | `string?` | True | `text` |

## reference.merchant_categories

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `name_ar` | `NameAr` | `string` | False | `text` |
| `name_en` | `NameEn` | `string?` | True | `text` |
| `is_active` | `IsActive` | `bool` | False | `boolean` |

## pricing.merchant_area_prices

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `merchant_id` | `MerchantId` | `Guid` | False | `uuid` |
| `area_id` | `AreaId` | `Guid` | False | `uuid` |
| `delivery_fee_fils` | `DeliveryFeeFils` | `long` | False | `bigint` |
| `is_active` | `IsActive` | `bool` | False | `boolean` |
| `updated_at` | `UpdatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `updated_by_user_id` | `UpdatedByUserId` | `Guid` | False | `uuid` |

## pricing.merchant_area_coverage

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `merchant_id` | `MerchantId` | `Guid` | False | `uuid` |
| `area_id` | `AreaId` | `Guid` | False | `uuid` |
| `enabled_at` | `EnabledAt` | `DateTimeOffset` | False | `timestamptz` |
| `enabled_by_user_id` | `EnabledByUserId` | `Guid` | False | `uuid` |

## accounts.merchants

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `user_id` | `UserId` | `Guid` | False | `uuid` |
| `store_name` | `StoreName` | `string` | False | `text` |
| `category_id` | `CategoryId` | `Guid` | False | `uuid` |
| `store_phone_number` | `StorePhoneNumber` | `string` | False | `varchar(10)` |
| `is_active` | `IsActive` | `bool` | False | `boolean` |
| `created_at` | `CreatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `updated_at` | `UpdatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `created_by_user_id` | `CreatedByUserId` | `Guid` | False | `uuid` |

## accounts.merchant_pickup_locations

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `merchant_id` | `MerchantId` | `Guid` | False | `uuid` |
| `area_id` | `AreaId` | `Guid` | False | `uuid` |
| `pickup_point` | `PickupPoint` | `GeoPoint` | False | `geography(Point,4326)` |
| `is_active` | `IsActive` | `bool` | False | `boolean` |
| `created_at` | `CreatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `updated_at` | `UpdatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `updated_by_user_id` | `UpdatedByUserId` | `Guid` | False | `uuid` |

## accounts.captains

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `user_id` | `UserId` | `Guid` | False | `uuid` |
| `phone_number` | `PhoneNumber` | `string` | False | `varchar(10)` |
| `work_governorate_id` | `WorkGovernorateId` | `Guid?` | True | `uuid` |
| `created_at` | `CreatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `updated_at` | `UpdatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `admin_rating` | `AdminRating` | `decimal?` | True | `numeric` |
| `rated_by_user_id` | `RatedByUserId` | `Guid?` | True | `uuid` |
| `rated_at` | `RatedAt` | `DateTimeOffset?` | True | `timestamptz` |
| `admin_notes` | `AdminNotes` | `string?` | True | `text` |

## tracking.captain_availability

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `captain_user_id` | `CaptainUserId` | `Guid` | False | `uuid` |
| `is_available` | `IsAvailable` | `bool` | False | `boolean` |
| `changed_at` | `ChangedAt` | `DateTimeOffset` | False | `timestamptz` |
| `changed_by_user_id` | `ChangedByUserId` | `Guid?` | True | `uuid` |

## tracking.captain_latest_locations

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `captain_user_id` | `CaptainUserId` | `Guid` | False | `uuid` |
| `session_id` | `SessionId` | `Guid` | False | `uuid` |
| `position` | `Position` | `GeoPoint` | False | `geography(Point,4326)` |
| `accuracy_m` | `AccuracyM` | `double` | False | `double precision` |
| `captured_at` | `CapturedAt` | `DateTimeOffset` | False | `timestamptz` |
| `received_at` | `ReceivedAt` | `DateTimeOffset` | False | `timestamptz` |
| `sequence_number` | `SequenceNumber` | `long?` | True | `bigint` |

## auth.push_registrations

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `session_id` | `SessionId` | `Guid` | False | `uuid` |
| `platform` | `Platform` | `string` | False | `text` |
| `push_token` | `PushToken` | `string` | False | `text` |
| `registered_at` | `RegisteredAt` | `DateTimeOffset` | False | `timestamptz` |
| `updated_at` | `UpdatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `revoked_at` | `RevokedAt` | `DateTimeOffset?` | True | `timestamptz` |

## finance.commission_settings

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `short` | False | `smallint` |
| `commission_rate_bps` | `CommissionRateBps` | `int` | False | `integer` |
| `updated_at` | `UpdatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `updated_by_user_id` | `UpdatedByUserId` | `Guid` | False | `uuid` |

## orders.orders

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `order_number` | `OrderNumber` | `long` | False | `bigint` |
| `merchant_id` | `MerchantId` | `Guid` | False | `uuid` |
| `created_by_user_id` | `CreatedByUserId` | `Guid` | False | `uuid` |
| `pickup_location_id` | `PickupLocationId` | `Guid` | False | `uuid` |
| `destination_area_id` | `DestinationAreaId` | `Guid` | False | `uuid` |
| `order_kind` | `OrderKind` | `string` | False | `text` |
| `status` | `Status` | `string` | False | `text` |
| `merchant_name_snapshot` | `MerchantNameSnapshot` | `string` | False | `text` |
| `pickup_label_snapshot` | `PickupLabelSnapshot` | `string?` | True | `text` |
| `pickup_point_snapshot` | `PickupPointSnapshot` | `GeoPoint` | False | `geography(Point,4326)` |
| `destination_area_name_snapshot` | `DestinationAreaNameSnapshot` | `string` | False | `text` |
| `customer_name` | `CustomerName` | `string?` | True | `text` |
| `customer_phone` | `CustomerPhone` | `string?` | True | `varchar(10)` |
| `delivery_notes` | `DeliveryNotes` | `string?` | True | `text` |
| `pickup_instructions` | `PickupInstructions` | `string?` | True | `text` |
| `delivery_fee_fils` | `DeliveryFeeFils` | `long` | False | `bigint` |
| `commission_rate_bps_snapshot` | `CommissionRateBpsSnapshot` | `int?` | True | `integer` |
| `commission_amount_fils_snapshot` | `CommissionAmountFilsSnapshot` | `long?` | True | `bigint` |
| `scheduled_pickup_at` | `ScheduledPickupAt` | `DateTimeOffset?` | True | `timestamptz` |
| `pickup_arrived_at` | `PickupArrivedAt` | `DateTimeOffset?` | True | `timestamptz` |
| `created_at` | `CreatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `updated_at` | `UpdatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `delivered_at` | `DeliveredAt` | `DateTimeOffset?` | True | `timestamptz` |
| `cancelled_at` | `CancelledAt` | `DateTimeOffset?` | True | `timestamptz` |

## orders.order_assignments

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `order_id` | `OrderId` | `Guid` | False | `uuid` |
| `captain_user_id` | `CaptainUserId` | `Guid` | False | `uuid` |
| `started_at` | `StartedAt` | `DateTimeOffset` | False | `timestamptz` |
| `ended_at` | `EndedAt` | `DateTimeOffset?` | True | `timestamptz` |
| `start_reason` | `StartReason` | `string` | False | `text` |
| `end_reason` | `EndReason` | `string?` | True | `text` |
| `actor_user_id` | `ActorUserId` | `Guid?` | True | `uuid` |

## orders.order_events

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `order_id` | `OrderId` | `Guid` | False | `uuid` |
| `assignment_id` | `AssignmentId` | `Guid?` | True | `uuid` |
| `actor_user_id` | `ActorUserId` | `Guid?` | True | `uuid` |
| `event_type` | `EventType` | `string` | False | `text` |
| `from_status` | `FromStatus` | `string?` | True | `text` |
| `to_status` | `ToStatus` | `string?` | True | `text` |
| `occurred_at` | `OccurredAt` | `DateTimeOffset` | False | `timestamptz` |
| `reason` | `Reason` | `string?` | True | `text` |
| `operation_id` | `OperationId` | `Guid?` | True | `uuid` |

## orders.scheduled_commitments

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `order_id` | `OrderId` | `Guid` | False | `uuid` |
| `captain_user_id` | `CaptainUserId` | `Guid` | False | `uuid` |
| `confirmed_by_user_id` | `ConfirmedByUserId` | `Guid` | False | `uuid` |
| `confirmed_at` | `ConfirmedAt` | `DateTimeOffset` | False | `timestamptz` |
| `scheduled_pickup_at_snapshot` | `ScheduledPickupAtSnapshot` | `DateTimeOffset` | False | `timestamptz` |
| `ended_at` | `EndedAt` | `DateTimeOffset?` | True | `timestamptz` |
| `end_reason` | `EndReason` | `string?` | True | `text` |
| `activated_assignment_id` | `ActivatedAssignmentId` | `Guid?` | True | `uuid` |

## dispatch.settings

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `short` | False | `smallint` |
| `public_dispatch_enabled` | `PublicDispatchEnabled` | `bool` | False | `boolean` |
| `initial_radius_m` | `InitialRadiusM` | `int` | False | `integer` |
| `maximum_radius_m` | `MaximumRadiusM` | `int` | False | `integer` |
| `batch_size` | `BatchSize` | `int` | False | `integer` |
| `batch_window_seconds` | `BatchWindowSeconds` | `int` | False | `integer` |
| `policy_revision` | `PolicyRevision` | `long` | False | `bigint` |
| `updated_at` | `UpdatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `updated_by_user_id` | `UpdatedByUserId` | `Guid` | False | `uuid` |

## dispatch.attempts

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `order_id` | `OrderId` | `Guid` | False | `uuid` |
| `policy_revision` | `PolicyRevision` | `long` | False | `bigint` |
| `status` | `Status` | `string` | False | `text` |
| `started_at` | `StartedAt` | `DateTimeOffset` | False | `timestamptz` |
| `ended_at` | `EndedAt` | `DateTimeOffset?` | True | `timestamptz` |
| `manual_handoff_at` | `ManualHandoffAt` | `DateTimeOffset?` | True | `timestamptz` |
| `end_reason` | `EndReason` | `string?` | True | `text` |

## dispatch.batches

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `attempt_id` | `AttemptId` | `Guid` | False | `uuid` |
| `batch_number` | `BatchNumber` | `int` | False | `integer` |
| `radius_m` | `RadiusM` | `int` | False | `integer` |
| `opened_at` | `OpenedAt` | `DateTimeOffset` | False | `timestamptz` |
| `window_ends_at` | `WindowEndsAt` | `DateTimeOffset` | False | `timestamptz` |
| `closed_at` | `ClosedAt` | `DateTimeOffset?` | True | `timestamptz` |

## dispatch.order_offers

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `order_id` | `OrderId` | `Guid` | False | `uuid` |
| `captain_user_id` | `CaptainUserId` | `Guid` | False | `uuid` |
| `batch_id` | `BatchId` | `Guid?` | True | `uuid` |
| `offer_mode` | `OfferMode` | `string` | False | `text` |
| `status` | `Status` | `string` | False | `text` |
| `created_at` | `CreatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `expires_at` | `ExpiresAt` | `DateTimeOffset` | False | `timestamptz` |
| `responded_at` | `RespondedAt` | `DateTimeOffset?` | True | `timestamptz` |
| `withdrawn_at` | `WithdrawnAt` | `DateTimeOffset?` | True | `timestamptz` |

## finance.wallets

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `captain_user_id` | `CaptainUserId` | `Guid` | False | `uuid` |
| `balance_fils` | `BalanceFils` | `long` | False | `bigint` |
| `created_at` | `CreatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `updated_at` | `UpdatedAt` | `DateTimeOffset` | False | `timestamptz` |

## finance.wallet_recharges

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `wallet_id` | `WalletId` | `Guid` | False | `uuid` |
| `amount_fils` | `AmountFils` | `long` | False | `bigint` |
| `transfer_method` | `TransferMethod` | `string` | False | `text` |
| `external_reference` | `ExternalReference` | `string?` | True | `text` |
| `confirmed_by_user_id` | `ConfirmedByUserId` | `Guid` | False | `uuid` |
| `confirmed_at` | `ConfirmedAt` | `DateTimeOffset` | False | `timestamptz` |

## finance.wallet_entries

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `wallet_id` | `WalletId` | `Guid` | False | `uuid` |
| `entry_type` | `EntryType` | `string` | False | `text` |
| `delta_fils` | `DeltaFils` | `long` | False | `bigint` |
| `order_id` | `OrderId` | `Guid?` | True | `uuid` |
| `recharge_id` | `RechargeId` | `Guid?` | True | `uuid` |
| `financial_effect_id` | `FinancialEffectId` | `Guid` | False | `uuid` |
| `actor_user_id` | `ActorUserId` | `Guid?` | True | `uuid` |
| `created_at` | `CreatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `reason` | `Reason` | `string?` | True | `text` |

## system.idempotency_records

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `actor_user_id` | `ActorUserId` | `Guid` | False | `uuid` |
| `operation_key` | `OperationKey` | `string` | False | `text` |
| `command_type` | `CommandType` | `string` | False | `text` |
| `target_order_id` | `TargetOrderId` | `Guid?` | True | `uuid` |
| `request_fingerprint` | `RequestFingerprint` | `string` | False | `text` |
| `processing_state` | `ProcessingState` | `string` | False | `text` |
| `created_at` | `CreatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `completed_at` | `CompletedAt` | `DateTimeOffset?` | True | `timestamptz` |
| `response_code` | `ResponseCode` | `short?` | True | `smallint` |
| `response_payload` | `ResponsePayload` | `JsonDocument?` | True | `jsonb` |

## system.outbox_messages

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `event_type` | `EventType` | `string` | False | `text` |
| `aggregate_id` | `AggregateId` | `Guid` | False | `uuid` |
| `payload` | `Payload` | `JsonDocument` | False | `jsonb` |
| `created_at` | `CreatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `next_attempt_at` | `NextAttemptAt` | `DateTimeOffset` | False | `timestamptz` |
| `attempt_count` | `AttemptCount` | `int` | False | `integer` |
| `processed_at` | `ProcessedAt` | `DateTimeOffset?` | True | `timestamptz` |
| `lease_until` | `LeaseUntil` | `DateTimeOffset?` | True | `timestamptz` |
| `lease_token` | `LeaseToken` | `Guid?` | True | `uuid` |
| `last_error_code` | `LastErrorCode` | `string?` | True | `text` |

## system.audit_events

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `id` | `Id` | `Guid` | False | `uuid` |
| `actor_user_id` | `ActorUserId` | `Guid?` | True | `uuid` |
| `subject_user_id` | `SubjectUserId` | `Guid?` | True | `uuid` |
| `session_id` | `SessionId` | `Guid?` | True | `uuid` |
| `event_type` | `EventType` | `string` | False | `text` |
| `resource_type` | `ResourceType` | `string?` | True | `text` |
| `resource_id` | `ResourceId` | `string?` | True | `text` |
| `outcome` | `Outcome` | `string` | False | `text` |
| `occurred_at` | `OccurredAt` | `DateTimeOffset` | False | `timestamptz` |
| `reason` | `Reason` | `string?` | True | `text` |
| `changes` | `Changes` | `JsonDocument?` | True | `jsonb` |

## readmodels.captain_rating_summary

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `captain_user_id` | `CaptainUserId` | `Guid` | False | `uuid` |
| `rating_value` | `RatingValue` | `decimal?` | True | `numeric` |
| `rated_at` | `RatedAt` | `DateTimeOffset?` | True | `timestamptz` |

## readmodels.captain_delivery_statistics

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `captain_user_id` | `CaptainUserId` | `Guid` | False | `uuid` |
| `delivered_orders_count` | `DeliveredOrdersCount` | `long` | False | `bigint` |
| `earnings_fils` | `EarningsFils` | `long?` | True | `bigint` |

## readmodels.captain_completed_deliveries

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `order_id` | `OrderId` | `Guid` | False | `uuid` |
| `assignment_id` | `AssignmentId` | `Guid` | False | `uuid` |
| `captain_user_id` | `CaptainUserId` | `Guid` | False | `uuid` |
| `merchant_name` | `MerchantName` | `string` | False | `text` |
| `destination_area_name` | `DestinationAreaName` | `string` | False | `text` |
| `customer_name` | `CustomerName` | `string?` | True | `text` |
| `customer_phone` | `CustomerPhone` | `string?` | True | `varchar(10)` |
| `delivery_notes` | `DeliveryNotes` | `string?` | True | `text` |
| `delivery_fee_fils` | `DeliveryFeeFils` | `long` | False | `bigint` |
| `delivered_at` | `DeliveredAt` | `DateTimeOffset` | False | `timestamptz` |

## readmodels.merchant_account_status

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `merchant_id` | `MerchantId` | `Guid` | False | `uuid` |
| `user_id` | `UserId` | `Guid` | False | `uuid` |
| `merchant_is_active` | `MerchantIsActive` | `bool` | False | `boolean` |
| `login_is_active` | `LoginIsActive` | `bool` | False | `boolean` |
| `created_at` | `CreatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `updated_at` | `UpdatedAt` | `DateTimeOffset` | False | `timestamptz` |

## readmodels.merchant_order_history

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `order_id` | `OrderId` | `Guid` | False | `uuid` |
| `merchant_id` | `MerchantId` | `Guid` | False | `uuid` |
| `order_kind` | `OrderKind` | `string` | False | `text` |
| `status` | `Status` | `string` | False | `text` |
| `destination_area_id` | `DestinationAreaId` | `Guid` | False | `uuid` |
| `destination_area_name` | `DestinationAreaName` | `string` | False | `text` |
| `delivery_fee_fils` | `DeliveryFeeFils` | `long` | False | `bigint` |
| `scheduled_pickup_at` | `ScheduledPickupAt` | `DateTimeOffset?` | True | `timestamptz` |
| `created_at` | `CreatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `updated_at` | `UpdatedAt` | `DateTimeOffset` | False | `timestamptz` |
| `delivered_at` | `DeliveredAt` | `DateTimeOffset?` | True | `timestamptz` |
| `cancelled_at` | `CancelledAt` | `DateTimeOffset?` | True | `timestamptz` |
| `current_assignment_id` | `CurrentAssignmentId` | `Guid?` | True | `uuid` |
| `current_captain_first_name` | `CurrentCaptainFirstName` | `string?` | True | `text` |

## readmodels.merchant_current_order_tracking

| Column | C# property | C# type | Null | SQL type |
|---|---|---|---|---|
| `order_id` | `OrderId` | `Guid` | False | `uuid` |
| `merchant_id` | `MerchantId` | `Guid` | False | `uuid` |
| `order_kind` | `OrderKind` | `string` | False | `text` |
| `order_status` | `OrderStatus` | `string` | False | `text` |
| `assignment_id` | `AssignmentId` | `Guid?` | True | `uuid` |
| `captain_first_name` | `CaptainFirstName` | `string?` | True | `text` |
| `pickup_point` | `PickupPoint` | `GeoPoint` | False | `geography(Point,4326)` |
| `destination_area_name` | `DestinationAreaName` | `string` | False | `text` |
| `captain_position` | `CaptainPosition` | `GeoPoint?` | True | `geography(Point,4326)` |
| `accuracy_m` | `AccuracyM` | `double?` | True | `double precision` |
| `location_captured_at` | `LocationCapturedAt` | `DateTimeOffset?` | True | `timestamptz` |
| `location_received_at` | `LocationReceivedAt` | `DateTimeOffset?` | True | `timestamptz` |
| `location_revision` | `LocationRevision` | `string?` | True | `text` |
| `is_location_stale` | `IsLocationStale` | `bool?` | True | `boolean` |
| `tracking_state` | `TrackingState` | `string` | False | `text` |
| `snapshot_at` | `SnapshotAt` | `DateTimeOffset` | False | `timestamptz` |
