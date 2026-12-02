import { describe, expect, it } from 'vitest';
import { FRESHNESS_LABEL, locationFreshness } from '@/domain/location';
import { describeReasons, evaluateEligibility, INELIGIBILITY_LABEL } from '@/domain/eligibility';
import { makeCaptain, T0 } from '../../fixtures';

describe('locationFreshness (GPS only during an active delivery)', () => {
  const STALE_SEC = 60;
  const trip = (recordedAt: number, activeOrderId = 'o-1') =>
    makeCaptain({ lastLocation: { position: { lat: 31.9, lng: 35.9 }, recordedAt, source: 'trip_simulated', activeOrderId } });

  it('returns none when the captain has no location', () => {
    expect(locationFreshness(makeCaptain({ lastLocation: undefined }), T0, STALE_SEC, undefined)).toBe('none');
  });

  it('is live for a fresh trip fix that belongs to the active order', () => {
    expect(locationFreshness(trip(T0 - 30_000), T0, STALE_SEC, 'o-1')).toBe('live');
  });

  it('is stale when the trip fix is older than the threshold', () => {
    expect(locationFreshness(trip(T0 - 61_000), T0, STALE_SEC, 'o-1')).toBe('stale');
  });

  it('is stale when the trip fix belongs to another order', () => {
    expect(locationFreshness(trip(T0, 'o-other'), T0, STALE_SEC, 'o-1')).toBe('stale');
  });

  it('never claims live outside a trip: idle demo position is "demo"', () => {
    expect(locationFreshness(makeCaptain(), T0, STALE_SEC, undefined)).toBe('demo');
  });

  it('a trip fix without an active order is only the last known position', () => {
    expect(locationFreshness(trip(T0), T0, STALE_SEC, undefined)).toBe('last_known');
  });

  it('has an Arabic label for every state', () => {
    for (const s of ['live', 'stale', 'last_known', 'demo', 'none'] as const) expect(FRESHNESS_LABEL[s]).toBeTruthy();
  });
});

describe('evaluateEligibility', () => {
  const ctx = { hasActiveDelivery: false };

  it('accepts an active, available captain with a location', () => {
    expect(evaluateEligibility(makeCaptain(), ctx)).toEqual({ eligible: true, reasons: [] });
  });

  it('collects every reason at once, in a stable order', () => {
    const c = makeCaptain({ status: 'inactive', availability: 'offline', lastLocation: undefined });
    expect(evaluateEligibility(c, { hasActiveDelivery: true }).reasons).toEqual(['inactive_account', 'offline', 'busy', 'no_location']);
  });

  // Owner 2026-12-02: no commission hold and no demo 2-JOD threshold; any wallet condition is an open question.
  it('has no wallet reason at all (the hold and the demo threshold were removed)', () => {
    expect(Object.keys(INELIGIBILITY_LABEL)).not.toContain('insufficient_wallet');
  });

  it('an active account is not eligible until the Captain is Available (activation ≠ availability)', () => {
    expect(evaluateEligibility(makeCaptain({ availability: 'offline' }), ctx).reasons).toEqual(['offline']);
  });
});

describe('describeReasons', () => {
  it('joins Arabic labels with the Arabic comma', () => {
    expect(describeReasons(['offline', 'busy'])).toBe(`${INELIGIBILITY_LABEL.offline}، ${INELIGIBILITY_LABEL.busy}`);
  });

  it('returns an empty string for no reasons', () => {
    expect(describeReasons([])).toBe('');
  });
});
