import type { DeliveryOrder } from './types';

/**
 * Cancellation rights (owner decision 2026-12-02, R2 R04). Only a Merchant or an Admin may cancel;
 * a Captain never cancels (there is no Captain cancel or reject action anywhere).
 *
 * - Merchant: its own branch's order, while it is not final, not picked up, and **before the
 *   Captain's first arrival at the shop** (`pickupArrivedAt` unset). After arrival the right ends,
 *   even if pickup has not happened, and reassignment never clears the arrival to reopen it.
 * - Admin: any stage except a delivered order. Cancelling after a delivery whose commission was
 *   already debited has no approved financial treatment, so it is refused rather than leaving a
 *   contradictory record (open question; see docs/decisions/OPEN_QUESTIONS.md).
 *
 * Production must run these checks under a row lock on the same order as «وصلت للمتجر», so that
 * whichever command commits first decides the other; this pure check is the prototype's stand-in.
 */
export const MERCHANT_CANCEL_AFTER_ARRIVAL = 'وصل الكابتن إلى المتجر، فلم يعد إلغاء الطلب متاحاً. تواصل مع إدارة شهم عند الحاجة.';
export const ORDER_ALREADY_FINAL = 'الطلب منتهٍ ولا يمكن إلغاؤه';
export const ADMIN_CANCEL_DELIVERED = 'إلغاء طلب مُسلَّم خُصمت عمولته غير محسوم مالياً بعد، فلا يتوفر هذا الإجراء حالياً.';

export function merchantCancellationError(order: Pick<DeliveryOrder, 'status' | 'pickupArrivedAt'>): string | null {
  if (order.status === 'delivered' || order.status === 'cancelled') return ORDER_ALREADY_FINAL;
  if (order.pickupArrivedAt !== undefined || order.status === 'picked_up' || order.status === 'on_the_way') return MERCHANT_CANCEL_AFTER_ARRIVAL;
  return null;
}

export function adminCancellationError(order: Pick<DeliveryOrder, 'status'>): string | null {
  if (order.status === 'cancelled') return ORDER_ALREADY_FINAL;
  if (order.status === 'delivered') return ADMIN_CANCEL_DELIVERED;
  return null;
}

export const canMerchantCancel = (order: Pick<DeliveryOrder, 'status' | 'pickupArrivedAt'>) => merchantCancellationError(order) === null;
export const canAdminCancel = (order: Pick<DeliveryOrder, 'status'>) => adminCancellationError(order) === null;
