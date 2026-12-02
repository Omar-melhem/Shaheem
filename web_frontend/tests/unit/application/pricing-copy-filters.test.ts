import { describe, expect, it } from 'vitest';
import { COPY_NO_SOURCE_PRICES, COPY_SELF_ERROR, planPricingCopy, pricingCopySources } from '@/application/pricingCopy';
import { COUNT_BOUND_ERROR, COUNT_RANGE_ERROR, filterMerchantsByPricing, parseCountBound, parseCountRange } from '@/application/merchantPricingFilters';
import { pricedAreaIds } from '@/application/queries';
import { failureOf, memoryRepository, newStore, valueOf } from './storeHarness';

const rowsOf = (state: ReturnType<ReturnType<typeof newStore>['state']>, merchantId: string) =>
  state.prices.filter((p) => p.merchantId === merchantId).map((p) => [p.areaId, p.price, p.status]).sort();
const coverageOf = (state: ReturnType<ReturnType<typeof newStore>['state']>, merchantId: string) =>
  state.coverage.filter((c) => c.merchantId === merchantId).map((c) => c.areaId).sort();

describe('copy merchant pricing: the target becomes the source (owner 2026-12-02)', () => {
  it('copies every price row and the covered areas; removes target-only rows; no duplicates', () => {
    const { state } = newStore();
    valueOf(state().setMerchantAreaPriceStatus('m-sanabel', 'a-tla', false)); // a disabled row is copied as disabled
    // Give the target a row the source does not have.
    valueOf(state().setMerchantAreaPrice('m-zahra', 'a-khalda', 3_333));
    expect(state().prices.some((p) => p.merchantId === 'm-sanabel' && p.areaId === 'a-abdoun')).toBe(false);
    valueOf(state().setMerchantAreaPrice('m-zahra', 'a-abdoun', 4_444));
    const result = valueOf(state().copyMerchantPricing('m-sanabel', 'm-zahra'));
    expect(result.copied).toBe(rowsOf(state(), 'm-sanabel').length);
    expect(rowsOf(state(), 'm-zahra')).toEqual(rowsOf(state(), 'm-sanabel'));
    expect(coverageOf(state(), 'm-zahra')).toEqual(coverageOf(state(), 'm-sanabel'));
    expect(state().prices.some((p) => p.merchantId === 'm-zahra' && p.areaId === 'a-abdoun')).toBe(false);
    const keys = state().prices.filter((p) => p.merchantId === 'm-zahra').map((p) => p.areaId);
    expect(new Set(keys).size).toBe(keys.length);
  });

  it('never changes the source, other merchants, the target profile or order fees', () => {
    const { state } = newStore();
    const sourceBefore = rowsOf(state(), 'm-sanabel');
    const hailBefore = rowsOf(state(), 'm-hail');
    const zahraBefore = { ...state().merchants.find((m) => m.id === 'm-zahra')! };
    const fees = state().orders.map((o) => [o.id, o.deliveryPrice]);
    valueOf(state().copyMerchantPricing('m-sanabel', 'm-zahra'));
    expect(rowsOf(state(), 'm-sanabel')).toEqual(sourceBefore);
    expect(rowsOf(state(), 'm-hail')).toEqual(hailBefore);
    expect(state().merchants.find((m) => m.id === 'm-zahra')).toEqual(zahraBefore);
    expect(state().orders.map((o) => [o.id, o.deliveryPrice])).toEqual(fees);
  });

  it('keeps exact fils values and a stopped area is never covered', () => {
    const { state } = newStore();
    valueOf(state().setMerchantAreaPrice('m-sanabel', 'a-khalda', 1_235));
    valueOf(state().setServiceAreaStatus('a-tla', false));
    valueOf(state().copyMerchantPricing('m-sanabel', 'm-zahra'));
    expect(state().prices.find((p) => p.merchantId === 'm-zahra' && p.areaId === 'a-khalda')?.price).toBe(1_235);
    expect(coverageOf(state(), 'm-zahra')).not.toContain('a-tla');
  });

  it('rejects self, unknown merchants, an inactive source and a source without prices', () => {
    const { state } = newStore();
    expect(failureOf(state().copyMerchantPricing('m-hail', 'm-hail'))).toBe(COPY_SELF_ERROR);
    expect(failureOf(state().copyMerchantPricing('m-nobody', 'm-hail'))).toBe('التاجر غير موجود');
    expect(failureOf(state().copyMerchantPricing('m-rayhan', 'm-hail'))).toBe('المتجر المصدر غير مفعّل');
    const fresh = valueOf(state().createMerchant({ businessName: 'جديد', category: 'restaurant', phone: '0791112299', cityId: 'amman', areaId: 'a-khalda', pickup: { lat: 31.99, lng: 35.83 }, username: 'freshshop', password: 'x' }));
    expect(failureOf(state().copyMerchantPricing(fresh, 'm-hail'))).toBe(COPY_NO_SOURCE_PRICES);
  });

  it('a target with no prices is copied directly; a repeat changes nothing and adds no audit', () => {
    const { state } = newStore();
    const fresh = valueOf(state().createMerchant({ businessName: 'جديد', category: 'restaurant', phone: '0791112299', cityId: 'amman', areaId: 'a-khalda', pickup: { lat: 31.99, lng: 35.83 }, username: 'freshshop', password: 'x' }));
    expect(planPricingCopy(state(), 'm-sanabel', fresh).replacedCount).toBe(0);
    valueOf(state().copyMerchantPricing('m-sanabel', fresh));
    const audits = state().pricingAudit.length;
    expect(valueOf(state().copyMerchantPricing('m-sanabel', fresh))).toEqual({ copied: 0, replaced: 0 });
    expect(planPricingCopy(state(), 'm-sanabel', fresh).unchanged).toBe(true);
    expect(state().pricingAudit.length).toBe(audits);
  });

  it('a failed save reports failure and leaves the target untouched', () => {
    const repo = memoryRepository();
    const { state } = newStore(repo);
    const before = rowsOf(state(), 'm-zahra');
    repo.failNextSave = true;
    expect(state().copyMerchantPricing('m-sanabel', 'm-zahra').ok).toBe(false);
    expect(rowsOf(state(), 'm-zahra')).toEqual(before);
  });

  it('source list: active merchants with saved prices, never the target', () => {
    const { state } = newStore();
    const ids = pricingCopySources(state(), 'm-zahra').map((m) => m.id);
    expect(ids).not.toContain('m-zahra');
    expect(ids).not.toContain('m-rayhan'); // inactive
    expect(ids).toContain('m-sanabel');
  });
});

describe('priced-zone filters', () => {
  it('bounds: blank = no limit, whole numbers only (Arabic digits ok)', () => {
    expect(parseCountBound('')).toEqual({ ok: true, value: null });
    expect(parseCountBound(' 3 ')).toEqual({ ok: true, value: 3 });
    expect(parseCountBound('٢')).toEqual({ ok: true, value: 2 });
    expect(parseCountBound('0')).toEqual({ ok: true, value: 0 });
    for (const bad of ['-1', '1.5', 'abc', '1e2']) expect(parseCountBound(bad)).toEqual({ ok: false, error: COUNT_BOUND_ERROR });
  });

  it('range: either bound alone is valid; min > max is invalid; empty is unbounded', () => {
    expect(parseCountRange('', '')).toMatchObject({ lo: null, hi: null, valid: true });
    expect(parseCountRange('2', '')).toMatchObject({ lo: 2, hi: null, valid: true });
    expect(parseCountRange('', '2')).toMatchObject({ lo: null, hi: 2, valid: true });
    expect(parseCountRange('2', '2').valid).toBe(true);
    expect(parseCountRange('3', '1')).toMatchObject({ rangeError: COUNT_RANGE_ERROR, valid: false });
    expect(parseCountRange('x', '1')).toMatchObject({ minError: COUNT_BOUND_ERROR, valid: false });
  });

  it('valid filters return the right merchants; an invalid range is not applied', () => {
    const { state } = newStore();
    const counts = Object.fromEntries(state().merchants.map((m) => [m.id, pricedAreaIds(state(), m.id).size]));
    const atLeast = (n: number) => state().merchants.filter((m) => counts[m.id] >= n).map((m) => m.id);
    const run = (min: string, max: string, areaId = '') => filterMerchantsByPricing(state(), { needle: '', areaId, range: parseCountRange(min, max) }).map((m) => m.id);
    expect(run('7', '')).toEqual(atLeast(7));
    expect(run('', '6')).toEqual(state().merchants.filter((m) => counts[m.id] <= 6).map((m) => m.id));
    expect(run('9', '1')).toEqual(state().merchants.map((m) => m.id)); // invalid → ignored, never an empty list
    expect(run('', '', 'a-abdoun')).not.toContain('m-sanabel'); // sanabel has no Abdoun price
  });
});
