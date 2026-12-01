import type { Captain } from './types';

/**
 * Why a Captain cannot receive an offer right now. Computed from live state every time (never a
 * stored Arabic sentence), so lists, details and dispatch always agree.
 *
 * There is deliberately **no wallet reason**: the commission hold and the demo 2-JOD threshold were
 * removed (owner decisions D-A74 and 2026-12-02). Whether any wallet condition (such as a negative
 * floor) gates eligibility, and where, is an open owner question (D-P41 / OPEN_QUESTIONS.md).
 */
export type IneligibilityReason = 'inactive_account' | 'offline' | 'busy' | 'no_location';

export const INELIGIBILITY_LABEL: Record<IneligibilityReason, string> = {
  inactive_account: 'الحساب غير مفعّل',
  offline: 'غير متاح حالياً',
  busy: 'لديه توصيل نشط',
  no_location: 'لا يتوفر موقع لترتيب القرب',
};

export interface EligibilityContext {
  hasActiveDelivery: boolean;
}

export interface Eligibility {
  eligible: boolean;
  reasons: IneligibilityReason[];
}

/**
 * Candidate eligibility (SRS §8.2). Account activation, availability and eligibility are separate:
 * an active account is not Available until the Captain turns availability on. One active delivery
 * at a time; a future scheduled commitment does not count as an active delivery.
 */
export function evaluateEligibility(captain: Captain, ctx: EligibilityContext): Eligibility {
  const reasons: IneligibilityReason[] = [];
  if (captain.status !== 'active') reasons.push('inactive_account');
  if (captain.availability !== 'available') reasons.push('offline');
  if (ctx.hasActiveDelivery) reasons.push('busy');
  if (!captain.lastLocation) reasons.push('no_location');
  return { eligible: reasons.length === 0, reasons };
}

export function describeReasons(reasons: IneligibilityReason[]): string {
  return reasons.map((r) => INELIGIBILITY_LABEL[r]).join('، ');
}
