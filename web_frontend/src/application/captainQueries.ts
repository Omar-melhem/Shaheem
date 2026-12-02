import type { Captain, DeliveryOrder, ID, Money } from '@/domain/types';
import { evaluateEligibility } from '@/domain/eligibility';
import { isActiveDelivery } from '@/domain/orderStatus';
import { captainDeliveryStats as deliveryStats, ledgerBalance, type CaptainDeliveryStats } from '@/domain/wallet';
import type { AppData } from '@/application/data';

// Pure reads over AppData, shared by the store, the dispatch rounds and selectors.

/** Ledger balance: recharges minus finalised commission debits. */
export function captainBalance(data: AppData, captainId: ID): Money {
  return ledgerBalance(data.walletTx, captainId);
}

/** Lifetime delivered count and net earnings (fee − locked commission), null when a snapshot is missing. */
export function captainDeliveryStats(data: Pick<AppData, 'orders'>, captainId: ID): CaptainDeliveryStats {
  return deliveryStats(data.orders, captainId);
}

export function captainActiveOrder(data: AppData, captainId: ID): DeliveryOrder | undefined {
  return data.orders.find((o) => o.captainId === captainId && isActiveDelivery(o.status));
}

/** The one eligibility check used by automatic rounds, the private-assign dialog, acceptance and every list. */
export function captainEligibility(data: AppData, captain: Captain) {
  return evaluateEligibility(captain, {
    hasActiveDelivery: !!captainActiveOrder(data, captain.id),
  });
}

/** Captains who may receive an offer right now (same check as `captainEligibility`). */
export function eligibleCaptains(data: AppData): Captain[] {
  return data.captains.filter((c) => captainEligibility(data, c).eligible);
}
