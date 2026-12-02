import { describe, expect, it } from 'vitest';
import { areaFullPath, areaLabel, childrenOf, isDestinationActive, isSubArea, topLevelAreas } from '@/domain/regions';
import { governorateName, GOVERNORATES, isGovernorateId } from '@/domain/governorates';
import { makeArea } from '../../fixtures';

const khalda = makeArea({ id: 'a-khalda', name: 'خلدا' });
const east = makeArea({ id: 's-east', name: 'الحي الشرقي', parentId: 'a-khalda' });
const alef = makeArea({ id: 's-alef', name: 'أ', parentId: 'a-khalda' });
const other = makeArea({ id: 'a-other', name: 'عبدون' });
const areas = [khalda, east, alef, other];

describe('region catalogue', () => {
  it('a sub-area is one with a parent', () => {
    expect(isSubArea(east)).toBe(true);
    expect(isSubArea(khalda)).toBe(false);
  });

  it('childrenOf returns the sections of an area sorted by Arabic name', () => {
    expect(childrenOf(areas, 'a-khalda').map((a) => a.id)).toEqual(['s-alef', 's-east']);
  });

  it('topLevelAreas excludes sections', () => {
    expect(topLevelAreas(areas).map((a) => a.id)).toEqual(['a-khalda', 'a-other']);
  });

  it('a section is orderable only while its parent is active', () => {
    expect(isDestinationActive(east, areas)).toBe(true);
    const stoppedParent = [{ ...khalda, status: 'inactive' as const }, east];
    expect(isDestinationActive(east, stoppedParent)).toBe(false);
  });

  it('a stopped area or section is never orderable', () => {
    expect(isDestinationActive({ ...khalda, status: 'inactive' }, areas)).toBe(false);
    expect(isDestinationActive({ ...east, status: 'inactive' }, areas)).toBe(false);
  });

  it('a section whose parent is missing is not orderable', () => {
    expect(isDestinationActive(east, [east])).toBe(false);
  });

  it('labels a section with its parent and an area with its own name', () => {
    expect(areaLabel(east, areas)).toBe('خلدا › الحي الشرقي');
    expect(areaLabel(khalda, areas)).toBe('خلدا');
  });

  it('full path starts with the city', () => {
    expect(areaFullPath(east, areas)).toBe('عمّان › خلدا › الحي الشرقي');
  });
});

describe('governorates', () => {
  it('lists the twelve governorates of Jordan', () => {
    expect(GOVERNORATES).toHaveLength(12);
  });

  it('accepts only known governorate ids', () => {
    expect(isGovernorateId('irbid')).toBe(true);
    expect(isGovernorateId('nowhere')).toBe(false);
    expect(isGovernorateId(undefined)).toBe(false);
  });

  it('names a governorate, or says it is unspecified', () => {
    expect(governorateName('aqaba')).toBe('العقبة');
    expect(governorateName(undefined)).toBe('غير محددة');
  });
});

// Owner decision 2026-12-02 (D-A94): Governorate → Area → Subdivision; there is no City layer.
describe('geography without a City layer', () => {
  it('the full path of an area is governorate › area (› subdivision)', () => {
    const parent = makeArea({ id: 'p', name: 'خلدا', governorateId: 'amman' });
    const sub = makeArea({ id: 's', name: 'الحي الشرقي', parentId: 'p', governorateId: 'amman' });
    expect(areaFullPath(sub, [parent, sub])).toBe('عمّان › خلدا › الحي الشرقي');
  });
});
