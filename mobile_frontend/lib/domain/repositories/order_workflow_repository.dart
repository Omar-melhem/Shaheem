// Contract for the captain's active-delivery commands (D-A67, D-A81).

import 'package:mobile_frontend/domain/entities/active_order.dart';
import 'package:mobile_frontend/domain/entities/order_workflow.dart';

/// Task-oriented commands on the captain's active order, plus the outcome
/// lookup that reconciles an unknown command result.
///
/// **API contract: TO SPECIFY** (`docs/quality/reports/2026-11-22-post-fix/
/// 03_SYSTEM_DATA_REQUIREMENTS.md`). The server derives the actor from the
/// session, validates assignment and stage, records the transition and —
/// for completion only — appends the one commission debit atomically. The
/// app never sends a target status, an amount or another captain.
///
/// Every command carries an [operationKey]: the same key for a retry of the
/// same attempt (so a lost response cannot create a second effect), a new
/// key for a new attempt. Implementations map failures to
/// `OrderWorkflowException` subtypes.
abstract interface class OrderWorkflowRepository {
  /// Records «وصلت للمتجر» for [target] on the pickup leg (owner decision
  /// 2026-12-02). The server stores the **first** arrival time from its own
  /// clock, idempotently (a repeat returns the same time), under a lock on
  /// the order so a concurrent merchant cancellation and the arrival cannot
  /// both win. No GPS proximity or code is involved. Returns the
  /// authoritative order with `pickupArrivedAt` set.
  Future<ActiveOrder> arriveAtPickup(
    OrderCommandTarget target, {
    required String operationKey,
  });

  /// Confirms that the captain picked up [target] from the merchant. No
  /// verification code is sent: the server validates the session,
  /// assignment, stage and that arrival was recorded first. Returns the authoritative order after a
  /// confirmed pickup (status `picked_up`).
  Future<ActiveOrder> confirmPickup(
    OrderCommandTarget target, {
    required String operationKey,
  });

  /// Starts the delivery (`picked_up` → `on_the_way`). Returns the
  /// authoritative order after confirmation.
  Future<ActiveOrder> startDelivery(
    OrderCommandTarget target, {
    required String operationKey,
  });

  /// Completes the delivery. Returns the server's completion receipt.
  Future<DeliveryCompletionReceipt> completeDelivery(
    OrderCommandTarget target, {
    required String operationKey,
  });

  /// What happened to [orderId] (still active, delivered, cancelled,
  /// reassigned, or not resolved yet).
  Future<OrderOutcome> getOrderOutcome(String orderId);
}
