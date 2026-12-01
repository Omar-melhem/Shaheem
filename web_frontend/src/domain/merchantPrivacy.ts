import type { Captain, DeliveryOrder } from './types';

/**
 * What a Merchant may know about the Captain on its own branch's order (owner decision 2026-12-02,
 * R2 privacy policy R09). This projection is the prototype's stand-in for the Merchant DTO: only the
 * Captain's **first name** — never the phone, full name, user/session id, wallet or rating — and a
 * location only while the Captain is heading to the shop / waiting before pickup. After pickup the
 * location and all its helper data are withheld; order statuses keep flowing.
 *
 * The Merchant portal currently shows no Captain map at all, so `locationAllowed` is not consumed
 * by a map yet; it documents and tests the rule the server must apply to REST, SignalR, cache and
 * reconnect paths.
 */
export interface MerchantCaptainView {
  firstName: string;
}

/** First non-empty whitespace-delimited token of a display name; null when there is none. */
export function firstNameOf(fullName: string | undefined): string | null {
  const token = fullName?.trim().split(/\s+/)[0];
  return token ? token : null;
}

export function merchantCaptainView(captain: Pick<Captain, 'fullName'> | undefined): MerchantCaptainView | null {
  const firstName = firstNameOf(captain?.fullName);
  return firstName ? { firstName } : null;
}

/** Location may be shared with the Merchant only on the pickup leg of an assigned, started trip. */
export function merchantMayTrackCaptain(order: Pick<DeliveryOrder, 'status' | 'captainId'>): boolean {
  return !!order.captainId && (order.status === 'accepted' || order.status === 'heading_to_pickup');
}
