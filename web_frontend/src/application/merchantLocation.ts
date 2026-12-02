import type { ID, LatLng, Merchant, ServiceArea } from '@/domain/types';
import { governorateName } from '@/domain/governorates';
import { isValidLatLng } from '@/domain/geo';

export interface PickupLocationInput {
  /** The governorate the Admin picked first; it must match the chosen Area's governorate. */
  governorateId: string | null;
  areaId: ID | null;
  pickup: LatLng;
}

export const PICKUP_REQUIRED = 'حدّد موقع المتجر: اضغط على الخريطة أو ابحث باسم المتجر أو العنوان';

/**
 * Validates a Merchant **pickup point** (owner decisions 2026-11-25 and 2026-12-02, D-A94):
 * Governorate → Area (or Subdivision) from the catalogue — any area, priced or not — and any valid
 * coordinate that is not (0,0). Registration is never limited by delivery zones, polygons/boundaries
 * or the dispatch radius. The Area is stored as chosen and is never derived from the coordinate.
 */
export function pickupLocationError(areas: ServiceArea[], input: PickupLocationInput): string | null {
  if (!input.governorateId) return 'اختر المحافظة';
  const area = areas.find((a) => a.id === input.areaId);
  if (!area || area.governorateId !== input.governorateId) return 'اختر منطقة تابعة للمحافظة المختارة';
  if (!isValidLatLng(input.pickup) || (input.pickup.lat === 0 && input.pickup.lng === 0)) return PICKUP_REQUIRED;
  return null;
}

/** A legacy Merchant (text address only, no Area) stays valid until Admin changes its location. */
export const isUnchangedLegacyLocation = (existing: Merchant | undefined, input: PickupLocationInput): boolean =>
  !!existing && !existing.areaId && !input.areaId && existing.pickup.lat === input.pickup?.lat && existing.pickup.lng === input.pickup?.lng;

/** Display label kept for screens that show `Merchant.address`; IDs and coordinates remain the source of truth. */
export function pickupAddressLabel(areas: ServiceArea[], existing: Merchant | undefined, input: PickupLocationInput): string {
  if (existing && existing.areaId === input.areaId) return existing.address;
  const area = areas.find((a) => a.id === input.areaId);
  return `${area?.name ?? ''}، ${governorateName(area?.governorateId ?? input.governorateId ?? undefined)}`;
}
