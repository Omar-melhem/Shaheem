import { useMemo, useState } from 'react';
import { useAppStore } from '@/app/state';
import { Button, Dialog, Field, OpenDecision, Textarea } from '@/shared/components/ui';
import { reportResult } from '@/shared/components/toast';
import { GovernorateSelect } from './GovernorateSelect';
import { previewAreaImport } from '@/application/areaImport';
import { cn } from '@/shared/lib/cn';

const EXAMPLE = 'خلدا\nخلدا / الحي الشرقي\nتلاع العلي';

/**
 * Fills the catalogue from a list typed or pasted by Admin: one area per line, or «منطقة / تقسيم».
 * Names only — SHAHM has no approved official dataset, so nothing is pre-filled or invented. Every
 * line is validated **before** applying (owner decision 2026-12-02): the preview lists what will be
 * added, skipped as already existing, or is invalid; import is blocked while any line is invalid.
 */
export function AreaImportDialog({ open, onClose }: { open: boolean; onClose: () => void }) {
  const importAreas = useAppStore((s) => s.importAreas);
  const [governorateId, setGovernorateId] = useState('');
  const [lines, setLines] = useState('');
  const areas = useAppStore((s) => s.areas);
  const preview = useMemo(() => (governorateId ? previewAreaImport(areas, governorateId, lines) : null), [areas, governorateId, lines]);
  const count = preview?.added ?? 0;
  const label = { add: 'تُضاف', skip: 'موجودة — تُتخطّى', error: 'خطأ' } as const;

  const close = () => {
    setLines('');
    onClose();
  };
  const submit = () => {
    const result = importAreas({ governorateId, lines });
    if (reportResult(result, result.ok ? `أُضيف ${result.value.created}، وتُخطّي ${result.value.skipped} موجود مسبقاً` : undefined)) close();
  };

  return (
    <Dialog
      open={open}
      onClose={close}
      title="استيراد مناطق وتقسيمات"
      description="سطر لكل منطقة، أو «منطقة / تقسيم» لإضافة تقسيم تحتها."
      footer={
        <>
          <Button variant="outline" onClick={close}>إلغاء</Button>
          <Button onClick={submit} disabled={!preview || preview.errors > 0 || count === 0}>استيراد ({count})</Button>
        </>
      }
    >
      <div className="space-y-4">
        <Field label="المحافظة" required htmlFor="import-gov">
          <GovernorateSelect id="import-gov" value={governorateId} onChange={(e) => setGovernorateId(e.target.value)} />
        </Field>
        <Field label="القائمة" required hint="الأسماء الموجودة تُتخطّى تلقائياً ولا تتكرر.">
          <Textarea className="min-h-[160px]" value={lines} onChange={(e) => setLines(e.target.value)} placeholder={EXAMPLE} />
        </Field>
        {preview && preview.rows.length > 0 && (
          <section aria-labelledby="import-preview" className="space-y-2">
            <h3 id="import-preview" className="text-sm font-bold">
              معاينة قبل التطبيق: {preview.added} تُضاف · {preview.skipped} موجودة · {preview.errors} أخطاء
            </h3>
            <ul className="max-h-48 space-y-1 overflow-y-auto rounded-xl border border-cream-deep p-2 text-xs">
              {preview.rows.map((r) => (
                <li key={r.line} className="flex flex-wrap items-center gap-x-2">
                  <span className="font-mono text-ink-muted" dir="ltr">{r.line}</span>
                  {r.error ? (
                    <span className="text-red-700">{r.text} — {r.error}</span>
                  ) : (
                    <>
                      <span className={cn(r.area!.status === 'add' ? 'text-secondary' : 'text-ink-muted')}>{r.area!.name} ({label[r.area!.status]})</span>
                      {r.subdivision && <span className={cn(r.subdivision.status === 'add' ? 'text-secondary' : 'text-ink-muted')}>› {r.subdivision.name} ({label[r.subdivision.status]})</span>}
                    </>
                  )}
                </li>
              ))}
            </ul>
          </section>
        )}
        <OpenDecision id="CR-1.4 §1.2">لا توجد قائمة رسمية معتمدة لمناطق الأردن في المشروع؛ أدخل الأسماء من المصدر الذي تعتمده الإدارة.</OpenDecision>
      </div>
    </Dialog>
  );
}
