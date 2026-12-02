// «إضافة حزمة مناطق» (owner 2026-12-02, D-A100): the pure planner and the all-or-nothing commit.
import { describe, expect, it } from 'vitest';
import { isGovernorateId } from '@/domain/governorates';
import { BUNDLE_AMBIGUOUS, BUNDLE_NAME_REQUIRED, BUNDLE_REPEATED, planAreaBundle, type BundleDraft, type BundleDraftRoot } from '@/application/areaBundle';
import { failureOf, newStore, valueOf } from './storeHarness';

let n = 0;
const node = (name: string, aliases = '') => ({ key: `k${++n}`, name, aliases, notes: '' });
const root = (name: string, children: string[] = [], aliases = ''): BundleDraftRoot => ({ ...node(name, aliases), children: children.map((c) => node(c)) });
const draft = (roots: BundleDraftRoot[], governorateId = 'amman'): BundleDraft => ({ governorateId, roots });
const plan = (s: ReturnType<typeof newStore>, d: BundleDraft) => planAreaBundle(s.state().areas, d, isGovernorateId);

describe('planAreaBundle (write-free)', () => {
  it('counts new roots, new subdivisions and reused records separately', () => {
    const s = newStore();
    const p = plan(s, draft([root('النخيل', ['الشمالي', 'الجنوبي']), root('خلدا', ['الحي الشرقي'])]));
    expect(p).toMatchObject({ newRoots: 1, newChildren: 3, reused: 1, errors: 0 });
    expect(p.roots[1]).toMatchObject({ status: 'existing', existingId: 'a-khalda' });
  });

  it('requires a governorate and at least one area', () => {
    const s = newStore();
    expect(plan(s, draft([root('x')], '')).governorateError).toBe('اختر المحافظة');
    expect(plan(s, draft([])).errors).toBe(1);
  });

  it('blank names and repeated paths are errors; the same child under different roots is fine', () => {
    const s = newStore();
    const p = plan(s, draft([root('النخيل', ['الشرقي', 'الشرقي', ' ']), root('النخيل'), root('الياسمين', ['الشرقي'])]));
    expect(p.roots[0].children.map((c) => c.error)).toEqual([undefined, BUNDLE_REPEATED, BUNDLE_NAME_REQUIRED]);
    expect(p.roots[1].error).toBe(BUNDLE_REPEATED);
    expect(p.roots[2].children[0].error).toBeUndefined();
  });

  it('an alias-only match, an alias collision and an ambiguous match are never merged silently', () => {
    const s = newStore();
    expect(plan(s, draft([root('Khalda')])).roots[0].error).toContain('«خلدا»');
    expect(plan(s, draft([root('جديدة', [], 'تلاع')])).roots[0].error).toContain('«تلاع العلي»');
    // Two stored siblings with the same normalized name (legacy data) → ambiguous.
    const areas = [...s.state().areas, { ...s.state().areas.find((a) => a.id === 'a-khalda')!, id: 'a-khalda-2' }];
    expect(planAreaBundle(areas, draft([root('خلدا')]), isGovernorateId).roots[0].error).toBe(BUNDLE_AMBIGUOUS);
  });

  it('an existing subdivision under an existing root is reused, not recreated', () => {
    const s = newStore();
    valueOf(s.state().createZone({ governorateId: 'amman', parentId: 'a-khalda', name: 'الحي الشرقي', aliases: [] }));
    const p = plan(s, draft([root('خلدا', ['الحي الشرقي', 'الحي الغربي'])]));
    expect(p).toMatchObject({ newRoots: 0, newChildren: 1, reused: 2 });
  });
});

describe('createAreaBundle (one update, all or nothing)', () => {
  it('creates two roots with subdivisions in one write, audited without names', () => {
    const s = newStore();
    const before = s.state().areas.length;
    const d = draft([root('النخيل', ['الشمالي']), root('الياسمين', ['أ', 'ب'])]);
    const result = valueOf(s.state().createAreaBundle(d, plan(s, d).fingerprint));
    expect(result).toMatchObject({ createdRoots: 2, createdChildren: 3, reused: 0 });
    expect(s.state().areas.length).toBe(before + 5);
    const nakheel = s.state().areas.find((a) => a.name === 'النخيل')!;
    expect(s.state().areas.find((a) => a.name === 'الشمالي')).toMatchObject({ parentId: nakheel.id, governorateId: 'amman', status: 'active' });
    expect(s.state().adminAudit[0]).toMatchObject({ kind: 'area_bundle', createdRoots: 2, createdChildren: 3, reused: 0 });
    // Creating areas adds no coverage and no prices.
    expect(s.state().coverage.some((c) => result.createdIds.includes(c.areaId))).toBe(false);
    expect(s.state().prices.some((p) => result.createdIds.includes(p.areaId))).toBe(false);
  });

  it('adds a new subdivision to an existing root without touching the root', () => {
    const s = newStore();
    const khalda = s.state().areas.find((a) => a.id === 'a-khalda')!;
    const d = draft([root('خلدا', ['الحي الغربي'])]);
    valueOf(s.state().createAreaBundle(d, plan(s, d).fingerprint));
    expect(s.state().areas.find((a) => a.id === 'a-khalda')).toEqual(khalda);
    expect(s.state().areas.find((a) => a.name === 'الحي الغربي')?.parentId).toBe('a-khalda');
  });

  it('an invalid draft or nothing new writes nothing', () => {
    const s = newStore();
    const before = s.state().areas;
    const bad = draft([root('النخيل', ['', 'x'])]);
    expect(failureOf(s.state().createAreaBundle(bad, plan(s, bad).fingerprint))).toBe('راجع الأخطاء في الحزمة قبل الإنشاء');
    const same = draft([root('خلدا')]);
    expect(failureOf(s.state().createAreaBundle(same, plan(s, same).fingerprint))).toContain('لا يوجد ما يُنشأ');
    expect(s.state().areas).toBe(before);
  });

  it('a second confirm of the same reviewed plan creates nothing more', () => {
    const s = newStore();
    const d = draft([root('النخيل', ['الشمالي'])]);
    const fingerprint = plan(s, d).fingerprint;
    valueOf(s.state().createAreaBundle(d, fingerprint));
    const count = s.state().areas.length;
    const again = s.state().createAreaBundle(d, fingerprint);
    expect(again.ok).toBe(false);
    expect(s.state().areas.length).toBe(count);
  });

  it('refuses when the catalogue changed after the review (plan_changed) and writes nothing', () => {
    const s = newStore();
    const d = draft([root('النخيل', ['الشمالي']), root('الياسمين')]);
    const reviewed = plan(s, d).fingerprint;
    valueOf(s.state().createZone({ governorateId: 'amman', name: 'النخيل', aliases: [] }));
    const count = s.state().areas.length;
    const result = s.state().createAreaBundle(d, reviewed);
    expect(result).toMatchObject({ ok: false, code: 'plan_changed' });
    expect(s.state().areas.length).toBe(count);
    // The refreshed plan now reuses «النخيل» and can be confirmed.
    const fresh = plan(s, d);
    expect(fresh).toMatchObject({ newRoots: 1, newChildren: 1, reused: 1 });
    valueOf(s.state().createAreaBundle(d, fresh.fingerprint));
  });
});

describe('subdivisions and renames keep pricing and history independent', () => {
  it('a new subdivision under a covered, priced parent inherits neither coverage nor price', () => {
    const s = newStore();
    expect(s.state().coverage.some((c) => c.areaId === 'a-khalda')).toBe(true);
    const d = draft([root('خلدا', ['الحي الغربي'])]);
    const { createdIds } = valueOf(s.state().createAreaBundle(d, plan(s, d).fingerprint));
    expect(s.state().coverage.some((c) => c.areaId === createdIds[0])).toBe(false);
    expect(s.state().prices.some((p) => p.areaId === createdIds[0])).toBe(false);
  });

  it('renaming an area keeps its ID, references and order snapshots', () => {
    const s = newStore();
    const orders = s.state().orders.filter((o) => o.areaId === 'a-khalda').map((o) => JSON.stringify(o.destination));
    valueOf(s.state().updateZone('a-khalda', { name: 'خلدا الجديدة' }));
    expect(s.state().areas.find((a) => a.id === 'a-khalda')?.name).toBe('خلدا الجديدة');
    expect(s.state().coverage.some((c) => c.areaId === 'a-khalda')).toBe(true);
    expect(s.state().orders.filter((o) => o.areaId === 'a-khalda').map((o) => JSON.stringify(o.destination))).toEqual(orders);
  });
});
