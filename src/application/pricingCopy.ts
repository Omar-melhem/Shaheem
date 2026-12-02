import type { ID, Merchant, MerchantAreaPrice, Money } from '@/domain/types';
import { areaLabel, isDestinationActive } from '@/domain/regions';
import type { AppData } from '@/application/data';
import { ADMIN_ACTOR } from './data';
import { uid } from './orderMutations';
import { fail, ok, type Result } from './result';

type PricingData = Pick<AppData, 'areas' | 'prices' | 'coverage'>;

/**
 * Copying pricing (owner, 2026-12-02) has one rule: the target Merchant's delivery-pricing
 * configuration becomes the source's. Every source price row whose area still exists is copied
 * (fee and enabled/disabled status, matched by area ID); the target's own rows that the source does
 * not have are removed; the target's covered areas become the source's covered areas that are
 * still active (a stopped area can never be enabled — see `setMerchantCoverage`). Nothing else about
 * either Merchant changes, and orders keep their locked fees.
 */
export interface PricingCopyPlan {
  /** Price rows the target will have afterwards. */
  prices: Array<{ areaId: ID; price: Money; status: MerchantAreaPrice['status'] }>;
  /** Areas the target will cover afterwards. */
  coverage: ID[];
  /** The target's price rows today (replaced by the copy). */
  replacedCount: number;
  /** Source rows not copied because their area no longer exists. */
  skippedCount: number;
  /** The target already matches the source: the copy would change nothing. */
  unchanged: boolean;
  /** A few rows to recognise the source by (area label + fee), sorted by label. */
  sample: Array<{ areaId: ID; label: string; price: Money }>;
}

const SAMPLE_SIZE = 4;

export function planPricingCopy(data: PricingData, sourceId: ID, targetId: ID): PricingCopyPlan {
  const sourceRows = data.prices.filter((p) => p.merchantId === sourceId);
  const copied = sourceRows.filter((p) => data.areas.some((a) => a.id === p.areaId));
  const targetRows = data.prices.filter((p) => p.merchantId === targetId);
  const coverage = data.coverage
    .filter((c) => c.merchantId === sourceId)
    .map((c) => c.areaId)
    .filter((id) => {
      const area = data.areas.find((a) => a.id === id);
      return !!area && isDestinationActive(area, data.areas);
    });
  const targetCoverage = new Set(data.coverage.filter((c) => c.merchantId === targetId).map((c) => c.areaId));

  const prices = copied.map((p) => ({ areaId: p.areaId, price: p.price, status: p.status }));
  const samePrices =
    prices.length === targetRows.length &&
    prices.every((p) => targetRows.some((t) => t.areaId === p.areaId && t.price === p.price && t.status === p.status));
  const sameCoverage = coverage.length === targetCoverage.size && coverage.every((id) => targetCoverage.has(id));
  const sample = copied
    .map((p) => ({ areaId: p.areaId, label: areaLabel(data.areas.find((a) => a.id === p.areaId)!, data.areas), price: p.price }))
    .sort((a, b) => a.label.localeCompare(b.label, 'ar'))
    .slice(0, SAMPLE_SIZE);

  return { prices, coverage, replacedCount: targetRows.length, skippedCount: sourceRows.length - copied.length, unchanged: samePrices && sameCoverage, sample };
}

/** Merchants a target can copy from: active, not the target, with at least one saved price. */
export function pricingCopySources(data: Pick<AppData, 'merchants' | 'prices'>, targetId: ID): Merchant[] {
  return data.merchants
    .filter((m) => m.id !== targetId && m.status === 'active' && data.prices.some((p) => p.merchantId === m.id))
    .sort((a, b) => a.businessName.localeCompare(b.businessName, 'ar'));
}

export const COPY_SELF_ERROR = 'لا يمكن نسخ تسعيرة المتجر إلى نفسه';
export const COPY_NO_SOURCE_PRICES = 'لا توجد أسعار محفوظة لدى المتجر المصدر';

/**
 * The copy use case, run inside one store update (immer draft): every row changes together or none
 * does. Both Merchants are re-validated at execution time. A repeated copy changes nothing and adds
 * no audit entry. Production needs the same in one database transaction.
 */
export function copyMerchantPricing(d: AppData, now: number, sourceId: ID, targetId: ID): Result<{ copied: number; replaced: number }> {
  if (sourceId === targetId) return fail(COPY_SELF_ERROR);
  const source = d.merchants.find((m) => m.id === sourceId);
  if (!source || !d.merchants.some((m) => m.id === targetId)) return fail('التاجر غير موجود');
  if (source.status !== 'active') return fail('المتجر المصدر غير مفعّل');
  const plan = planPricingCopy(d, sourceId, targetId);
  if (plan.prices.length === 0) return fail(COPY_NO_SOURCE_PRICES);
  if (plan.prices.some((p) => !Number.isInteger(p.price) || p.price <= 0)) return fail('توجد رسوم غير صالحة لدى المتجر المصدر');
  if (plan.unchanged) return ok({ copied: 0, replaced: 0 });

  const previous = new Map(d.prices.filter((p) => p.merchantId === targetId).map((p) => [p.areaId, p.price]));
  d.prices = [
    ...d.prices.filter((p) => p.merchantId !== targetId),
    ...plan.prices.map((p) => ({ id: uid('pr'), merchantId: targetId, areaId: p.areaId, price: p.price, status: p.status, updatedAt: now, updatedBy: ADMIN_ACTOR.name })),
  ];
  const enabledBefore = new Map(d.coverage.filter((c) => c.merchantId === targetId).map((c) => [c.areaId, c.enabledAt]));
  d.coverage = [
    ...d.coverage.filter((c) => c.merchantId !== targetId),
    ...plan.coverage.map((areaId) => ({ merchantId: targetId, areaId, enabledAt: enabledBefore.get(areaId) ?? now })),
  ];
  const removed = [...previous.keys()].filter((areaId) => !plan.prices.some((p) => p.areaId === areaId));
  d.pricingAudit.unshift({
    id: uid('pa'),
    sourceMerchantId: sourceId,
    targetMerchantId: targetId,
    mode: 'replace',
    changes: [
      ...plan.prices.map((p) => ({ areaId: p.areaId, previous: previous.get(p.areaId), next: p.price })),
      ...removed.map((areaId) => ({ areaId, previous: previous.get(areaId) })),
    ],
    actor: ADMIN_ACTOR.name,
    at: now,
  });
  return ok({ copied: plan.prices.length, replaced: plan.replacedCount });
}
