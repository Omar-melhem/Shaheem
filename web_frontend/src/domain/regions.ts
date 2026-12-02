import type { ID, ServiceArea } from './types';
import { governorateName } from './governorates';

// Data-driven region catalogue (owner decision 2026-12-02, D-A94): Governorate → Area → Subdivision.
// There is no City layer. A subdivision is a ServiceArea whose `parentId` points at a top-level area
// of the same governorate; one level only. Each area and subdivision is its own destination with its
// own explicit coverage and price (no inheritance). Legacy `cityId` values stay on old records.

/**
 * Spelling-insensitive key for duplicate checks: trims, lower-cases, unifies أ/إ/آ→ا, ة→ه, ى→ي and
 * collapses spaces. Used by the store and the import preview so both agree.
 */
export const normalizeAreaName = (v: string) =>
  v.trim().toLowerCase().replace(/[أإآ]/g, 'ا').replace(/ة/g, 'ه').replace(/ى/g, 'ي').replace(/\s+/g, ' ');

export const isSubArea = (a: ServiceArea) => !!a.parentId;

export const childrenOf = (areas: ServiceArea[], parentId: ID) =>
  areas.filter((a) => a.parentId === parentId).sort((a, b) => a.name.localeCompare(b.name, 'ar'));

export const topLevelAreas = (areas: ServiceArea[]) => areas.filter((a) => !a.parentId);

/** A destination is orderable only if it and (for a subdivision) its parent are active. */
export function isDestinationActive(area: ServiceArea, areas: ServiceArea[]): boolean {
  if (area.status !== 'active') return false;
  if (!area.parentId) return true;
  return areas.find((p) => p.id === area.parentId)?.status === 'active';
}

/** "خلدا › الحي الشرقي" — the name a Merchant, Captain and Admin all see for a destination. */
export function areaLabel(area: ServiceArea, areas: ServiceArea[]): string {
  const parent = area.parentId ? areas.find((p) => p.id === area.parentId) : undefined;
  return parent ? `${parent.name} › ${area.name}` : area.name;
}

/** Full path including the governorate, for printed lists and Admin tables. */
export const areaFullPath = (area: ServiceArea, areas: ServiceArea[]) => `${governorateName(area.governorateId)} › ${areaLabel(area, areas)}`;
