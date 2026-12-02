import { Plus, Trash2 } from 'lucide-react';
import type { BundleDraftNode, BundleDraftRoot, BundlePlanRoot } from '@/application/areaBundle';
import { Button, Field, IconAction, Input } from '@/shared/components/ui';

type NodePatch = Partial<Pick<BundleDraftNode, 'name' | 'aliases' | 'notes'>>;

/**
 * One area card of «إضافة حزمة مناطق»: the area name, optional aliases and notes («تفاصيل إضافية»),
 * its subdivision rows («اسم التفرع») and «إضافة تفرع من هذه المنطقة». Errors come from the shared
 * planner and are shown only after the first «إنشاء» attempt (`showErrors`).
 */
export function AreaBundleCard({
  index,
  root,
  plan,
  showErrors,
  canRemove,
  onChange,
  onRemove,
  onAddChild,
  onChangeChild,
  onRemoveChild,
}: {
  index: number;
  root: BundleDraftRoot;
  plan?: BundlePlanRoot;
  showErrors: boolean;
  canRemove: boolean;
  onChange: (patch: NodePatch) => void;
  onRemove: () => void;
  onAddChild: () => void;
  onChangeChild: (childKey: string, patch: NodePatch) => void;
  onRemoveChild: (childKey: string) => void;
}) {
  const id = `bundle-${root.key}`;
  const err = (e?: string) => (showErrors ? e ?? null : null);
  return (
    <section aria-labelledby={`${id}-title`} className="space-y-3 rounded-2xl border border-cream-dark bg-cream/40 p-3 sm:p-4">
      <div className="flex items-center justify-between gap-2">
        <h3 id={`${id}-title`} className="text-sm font-bold text-ink">المنطقة {index + 1}</h3>
        {canRemove && <IconAction icon={<Trash2 />} label={`حذف المنطقة ${index + 1} من الحزمة`} tone="danger" onClick={onRemove} />}
      </div>
      <Field label="اسم المنطقة" required htmlFor={`${id}-name`} error={err(plan?.error)}>
        <Input id={`${id}-name`} value={root.name} onChange={(e) => onChange({ name: e.target.value })} aria-invalid={!!err(plan?.error)} placeholder="مثال: خلدا" />
      </Field>
      <details className="rounded-xl border border-cream-dark bg-white px-3 py-2 text-sm" open={!!(root.aliases || root.notes)}>
        <summary className="cursor-pointer font-medium text-ink-soft">تفاصيل إضافية (اختياري)</summary>
        <div className="mt-3 space-y-3">
          <Field label="أسماء بديلة" optional htmlFor={`${id}-aliases`} hint="افصل بينها بفاصلة.">
            <Input id={`${id}-aliases`} value={root.aliases} onChange={(e) => onChange({ aliases: e.target.value })} />
          </Field>
          <Field label="ملاحظات" optional htmlFor={`${id}-notes`}>
            <Input id={`${id}-notes`} value={root.notes} onChange={(e) => onChange({ notes: e.target.value })} />
          </Field>
        </div>
      </details>

      {root.children.length > 0 && (
        <ul className="space-y-2 border-s-2 border-sand-dark ps-3" aria-label={`تفرعات المنطقة ${index + 1}`}>
          {root.children.map((c, i) => {
            const childPlan = plan?.children.find((p) => p.key === c.key);
            const cid = `${id}-c-${c.key}`;
            return (
              <li key={c.key} className="flex items-start gap-2">
                <Field label={`اسم التفرع ${i + 1}`} required htmlFor={cid} error={err(childPlan?.error)} className="min-w-0 flex-1">
                  <Input id={cid} value={c.name} onChange={(e) => onChangeChild(c.key, { name: e.target.value })} aria-invalid={!!err(childPlan?.error)} placeholder="مثال: الحي الشرقي" />
                </Field>
                <div className="pt-7">
                  <IconAction icon={<Trash2 />} label={`حذف التفرع ${i + 1}`} tone="danger" onClick={() => onRemoveChild(c.key)} />
                </div>
              </li>
            );
          })}
        </ul>
      )}
      <Button size="sm" variant="outline" icon={<Plus className="h-4 w-4" />} onClick={onAddChild}>إضافة تفرع من هذه المنطقة</Button>
    </section>
  );
}
