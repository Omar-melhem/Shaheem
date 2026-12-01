import type { DeliveryOrder, ID, Money, WalletTransaction } from './types';

/**
 * Wallet balance ceiling (owner decision D-A75, re-confirmed 2026-12-02): the **resulting balance
 * after a recharge** may not exceed 5,000 fils (5.000 JOD). It is not a per-transfer limit and it
 * never rewrites, truncates or splits an existing balance that is already above it.
 */
export const MAX_WALLET_BALANCE_FILS: Money = 5_000;
export const RECHARGE_AMOUNT_ERROR = 'أدخل مبلغاً موجباً، مثل 5 أو 2.5';
export const RECHARGE_LIMIT_ERROR = 'الرصيد بعد الشحن يتجاوز الحد الأقصى 5.000 د.أ';

/** How much may still be credited before the resulting balance reaches the ceiling (never negative). */
export function rechargeHeadroom(balance: Money): Money {
  return Math.max(0, MAX_WALLET_BALANCE_FILS - balance);
}

/**
 * Why a recharge is refused, or null. The amount must be a positive integer number of fils and the
 * resulting balance (current balance + amount) must stay at or below the ceiling. Examples
 * (owner, binding): 4,000 + 1,000 = 5,000 allowed; 4,000 + 1,001 refused; 4,500 + 500 allowed;
 * -1,000 + 6,000 = 5,000 allowed (an amount above 5 JOD alone is not a reason to refuse).
 */
export function rechargeAmountError(amount: Money, currentBalance: Money): string | null {
  if (!Number.isInteger(amount) || amount <= 0) return RECHARGE_AMOUNT_ERROR;
  if (currentBalance + amount > MAX_WALLET_BALANCE_FILS) return RECHARGE_LIMIT_ERROR;
  return null;
}

/** One ledger entry per business operation, whatever is retried. */
export const rechargeKey = (operationId: string) => `recharge:${operationId}`;
export const commissionKey = (orderId: ID) => `commission:${orderId}`;

/** Ledger balance: the signed sum of every entry (credits minus commission debits). One balance only. */
export function ledgerBalance(tx: WalletTransaction[], captainId: ID): Money {
  return tx.filter((t) => t.captainId === captainId).reduce((sum, t) => sum + t.amount, 0);
}

/**
 * Lifetime delivery statistics for one Captain (owner decision 2026-12-02, earnings formula):
 * earnings = Σ (full delivery fee − the commission snapshot locked on that order) over every order
 * this Captain **completed** (`captainId` on a delivered order is the completing Captain, so a
 * reassigned order counts once, for whoever delivered it). Wallet top-ups and goods value never
 * count, and fuel is never deducted. A delivered order without a commission snapshot is never
 * treated as 0% commission: `earnings` becomes null and `missingSnapshots` says how many.
 */
export interface CaptainDeliveryStats {
  deliveredCount: number;
  /** Net earnings in fils, or null when at least one delivered order lacks its commission snapshot. */
  earnings: Money | null;
  missingSnapshots: number;
}

export function captainDeliveryStats(orders: ReadonlyArray<DeliveryOrder>, captainId: ID): CaptainDeliveryStats {
  let deliveredCount = 0;
  let net = 0;
  let missingSnapshots = 0;
  for (const o of orders) {
    if (o.status !== 'delivered' || o.captainId !== captainId) continue;
    deliveredCount += 1;
    if (o.commissionFils === undefined) missingSnapshots += 1;
    else net += o.deliveryPrice - o.commissionFils;
  }
  return { deliveredCount, earnings: missingSnapshots > 0 ? null : net, missingSnapshots };
}

/**
 * SHAHM's realised commission revenue: the finalised commission debits (as a positive amount).
 * Top-ups are never revenue. Gross revenue, not profit after costs.
 */
export function realizedCommission(tx: WalletTransaction[], include: (t: WalletTransaction) => boolean = () => true): Money {
  return tx.filter((t) => t.type === 'commission_debit' && include(t)).reduce((sum, t) => sum - t.amount, 0);
}
