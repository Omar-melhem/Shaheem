import type { ID, ServiceArea } from '@/domain/types';
import { normalizeAreaName } from '@/domain/regions';

/**
 * «إضافة حزمة مناطق» (owner decision 2026-12-02, D-A100): one Governorate, several top-level areas,
 * each with optional subdivisions («تفرعات»), reviewed before anything is written.
 *
 * `planAreaBundle` is pure and write-free: the review step and the commit both call it, so the
 * summary the Admin confirms is computed by the same rules that create the records.
 *
 * Matching (scoped, never fuzzy):
 * - a root matches a stored top-level area of the same governorate with the same normalized name;
 * - a subdivision matches a stored child of that matched parent with the same normalized name;
 * - an unambiguous name match is reused (status `existing`) and never modified — aliases, notes,
 *   activation, coverage and prices stay as they are; inactive records stay inactive;
 * - alias-only matches, several possible matches and repeated paths inside the draft are errors
 *   that the Admin must resolve; nothing is merged silently.
 * Creating areas never adds Merchant coverage or delivery prices.
 */
export interface BundleDraftNode {
  /** Client-only row key for React lists; never a stored area ID. */
  key: string;
  name: string;
  /** Comma-separated aliases as typed (same convention as the single-area form). */
  aliases: string;
  notes: string;
}
export interface BundleDraftRoot extends BundleDraftNode {
  children: BundleDraftNode[];
}
export interface BundleDraft {
  governorateId: string;
  roots: BundleDraftRoot[];
}

export type BundleNodeStatus = 'new' | 'existing';

export interface BundlePlanNode {
  key: string;
  name: string;
  aliases: string[];
  notes?: string;
  status: BundleNodeStatus;
  /** Stored record that will be reused (status `existing`). */
  existingId?: ID;
  /** The reused record is inactive; it stays inactive. */
  existingInactive?: boolean;
  /** Arabic message shown beside the field; any error blocks creation. */
  error?: string;
}
export interface BundlePlanRoot extends BundlePlanNode {
  children: BundlePlanNode[];
}
export interface BundlePlan {
  governorateId: string;
  governorateError?: string;
  roots: BundlePlanRoot[];
  newRoots: number;
  newChildren: number;
  /** Existing records referenced by the draft (each counted once). */
  reused: number;
  errors: number;
  /** Identity of the outcome (what is new / reused), used to detect catalogue changes before commit. */
  fingerprint: string;
}

export const BUNDLE_NAME_REQUIRED = 'الاسم مطلوب';
export const BUNDLE_REPEATED = 'مكرر في هذه الحزمة — احذفه أو غيّر الاسم';
export const BUNDLE_ALIAS_MATCH = (other: string) => `يطابق اسماً بديلاً للمنطقة الموجودة «${other}» — غيّر الاسم أو استخدم الاسم الأساسي`;
export const BUNDLE_AMBIGUOUS = 'يطابق أكثر من منطقة موجودة — غيّر الاسم ليكون واضحاً';
export const BUNDLE_ALIAS_COLLISION = (alias: string, other: string) => `الاسم البديل «${alias}» مستخدم للمنطقة «${other}» في المحافظة نفسها`;

const splitAliases = (raw: string) => raw.split(/[،,]/).map((a) => a.trim()).filter(Boolean);

/** Stored siblings in one scope: top-level areas of a governorate, or children of one parent. */
function siblings(areas: ServiceArea[], governorateId: string, parentId: ID | null) {
  return areas.filter((a) => a.governorateId === governorateId && (a.parentId ?? null) === parentId);
}

/** Resolves one draft name against its stored siblings. */
function match(scope: ServiceArea[], name: string): { existing?: ServiceArea; error?: string } {
  const n = normalizeAreaName(name);
  const byName = scope.filter((a) => normalizeAreaName(a.name) === n);
  if (byName.length > 1) return { error: BUNDLE_AMBIGUOUS };
  if (byName.length === 1) return { existing: byName[0] };
  const byAlias = scope.filter((a) => a.aliases.some((x) => normalizeAreaName(x) === n));
  if (byAlias.length > 0) return { error: BUNDLE_ALIAS_MATCH(byAlias[0].name) };
  return {};
}

/** A new record's aliases must not collide with a sibling's name or alias. */
function aliasCollision(scope: ServiceArea[], aliases: string[]): string | undefined {
  for (const alias of aliases) {
    const n = normalizeAreaName(alias);
    const hit = scope.find((a) => [a.name, ...a.aliases].some((x) => normalizeAreaName(x) === n));
    if (hit) return BUNDLE_ALIAS_COLLISION(alias, hit.name);
  }
  return undefined;
}

export function planAreaBundle(areas: ServiceArea[], draft: BundleDraft, isGovernorate: (id: string) => boolean): BundlePlan {
  const governorateError = isGovernorate(draft.governorateId) ? undefined : 'اختر المحافظة';
  const rootScope = siblings(areas, draft.governorateId, null);
  const seenRoots = new Set<string>();
  const reused = new Set<ID>();

  const roots: BundlePlanRoot[] = draft.roots.map((r) => {
    const name = r.name.trim();
    const aliases = splitAliases(r.aliases);
    const node: BundlePlanRoot = { key: r.key, name, aliases, notes: r.notes.trim() || undefined, status: 'new', children: [] };
    if (!name) node.error = BUNDLE_NAME_REQUIRED;
    else if (seenRoots.has(normalizeAreaName(name))) node.error = BUNDLE_REPEATED;
    else {
      seenRoots.add(normalizeAreaName(name));
      const m = match(rootScope, name);
      if (m.error) node.error = m.error;
      else if (m.existing) {
        node.status = 'existing';
        node.existingId = m.existing.id;
        node.existingInactive = m.existing.status !== 'active';
        reused.add(m.existing.id);
      } else {
        node.error = aliasCollision(rootScope, aliases);
      }
    }

    const childScope = node.existingId ? siblings(areas, draft.governorateId, node.existingId) : [];
    const seenChildren = new Set<string>();
    node.children = r.children.map((c) => {
      const childName = c.name.trim();
      const childAliases = splitAliases(c.aliases);
      const child: BundlePlanNode = { key: c.key, name: childName, aliases: childAliases, notes: c.notes.trim() || undefined, status: 'new' };
      if (!childName) child.error = BUNDLE_NAME_REQUIRED;
      else if (seenChildren.has(normalizeAreaName(childName))) child.error = BUNDLE_REPEATED;
      else {
        seenChildren.add(normalizeAreaName(childName));
        const m = match(childScope, childName);
        if (m.error) child.error = m.error;
        else if (m.existing) {
          child.status = 'existing';
          child.existingId = m.existing.id;
          child.existingInactive = m.existing.status !== 'active';
          reused.add(m.existing.id);
        } else {
          child.error = aliasCollision(childScope, childAliases);
        }
      }
      return child;
    });
    return node;
  });

  const all = roots.flatMap((r) => [r, ...r.children]);
  const errors = all.filter((n) => n.error).length + (governorateError ? 1 : 0) + (roots.length === 0 ? 1 : 0);
  return {
    governorateId: draft.governorateId,
    governorateError,
    roots,
    newRoots: roots.filter((r) => r.status === 'new').length,
    newChildren: roots.reduce((n, r) => n + r.children.filter((c) => c.status === 'new').length, 0),
    reused: reused.size,
    errors,
    fingerprint: JSON.stringify([draft.governorateId, roots.map((r) => [r.name, r.status, r.existingId ?? '', r.children.map((c) => [c.name, c.status, c.existingId ?? ''])])]),
  };
}
