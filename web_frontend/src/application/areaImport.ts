import type { ServiceArea } from '@/domain/types';
import { normalizeAreaName } from '@/domain/regions';

/**
 * Dry run of an area import (owner decision 2026-12-02, §3.6.11): validates every line **before**
 * anything is applied and says, per line, whether the area / subdivision will be added, skipped as
 * an existing name (same governorate + same parent, spelling-normalized, aliases included) or is
 * invalid. Nothing is written; `importAreas` applies the same rules. No official list is assumed.
 */
export type ImportLineStatus = 'add' | 'skip' | 'error';

export interface ImportPreviewRow {
  line: number;
  text: string;
  area?: { name: string; status: ImportLineStatus };
  subdivision?: { name: string; status: ImportLineStatus };
  error?: string;
}

export interface ImportPreview {
  rows: ImportPreviewRow[];
  added: number;
  skipped: number;
  errors: number;
}

const splitLine = (l: string) => l.split(/\s*[/›>]\s*/).map((x) => x.trim()).filter(Boolean);

export function previewAreaImport(areas: ServiceArea[], governorateId: string, lines: string): ImportPreview {
  const known = (name: string, parentKey: string | null, extra: Set<string>) => {
    const n = normalizeAreaName(name);
    const key = `${parentKey ?? ''}|${n}`;
    if (extra.has(key)) return true;
    return areas.some((a) => {
      if (a.governorateId !== governorateId) return false;
      const parentName = a.parentId ? areas.find((p) => p.id === a.parentId)?.name : null;
      const sameParent = (parentName ? normalizeAreaName(parentName) : null) === parentKey;
      return sameParent && [a.name, ...a.aliases].map(normalizeAreaName).includes(n);
    });
  };
  const added = new Set<string>();
  const rows: ImportPreviewRow[] = [];
  lines.split('\n').forEach((raw, i) => {
    const text = raw.trim();
    if (!text) return;
    const parts = splitLine(text);
    if (parts.length > 2) {
      rows.push({ line: i + 1, text, error: 'مستويان كحد أقصى: «منطقة» أو «منطقة / تقسيم»' });
      return;
    }
    const [areaName, subName] = parts;
    const areaKey = normalizeAreaName(areaName);
    const areaStatus: ImportLineStatus = known(areaName, null, added) ? 'skip' : 'add';
    added.add(`|${areaKey}`);
    const row: ImportPreviewRow = { line: i + 1, text, area: { name: areaName, status: areaStatus } };
    if (subName) {
      row.subdivision = { name: subName, status: known(subName, areaKey, added) ? 'skip' : 'add' };
      added.add(`${areaKey}|${normalizeAreaName(subName)}`);
    }
    rows.push(row);
  });
  const statuses = rows.flatMap((r) => [r.area?.status, r.subdivision?.status]).filter(Boolean);
  return {
    rows,
    added: statuses.filter((s) => s === 'add').length,
    skipped: statuses.filter((s) => s === 'skip').length,
    errors: rows.filter((r) => r.error).length,
  };
}
