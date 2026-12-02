import { describe, expect, it } from 'vitest';
import { previewAreaImport } from '@/application/areaImport';
import { makeArea } from '../../fixtures';

// §3.6.11 (owner 2026-12-02): validate before applying; added / skipped / errors per line.
describe('previewAreaImport', () => {
  const areas = [makeArea({ id: 'k', name: 'خلدا', governorateId: 'amman', aliases: ['Khalda'] })];

  it('marks new, existing (spelling/alias-insensitive) and invalid lines without applying anything', () => {
    const p = previewAreaImport(areas, 'amman', 'خلدا\nkhalda / الحي الشرقي\nتلاع العلي\nتلاع العلي\nأ / ب / ج');
    expect(p.rows.map((r) => r.error ? 'error' : `${r.area!.status}${r.subdivision ? '+' + r.subdivision.status : ''}`))
      .toEqual(['skip', 'skip+add', 'add', 'skip', 'error']);
    expect([p.added, p.skipped, p.errors]).toEqual([2, 3, 1]);
    expect(areas).toHaveLength(1);
  });

  it('the same name in another governorate is new there', () => {
    expect(previewAreaImport(areas, 'irbid', 'خلدا').added).toBe(1);
  });
});
