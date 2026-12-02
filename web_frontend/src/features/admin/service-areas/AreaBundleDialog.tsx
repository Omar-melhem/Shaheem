import { useMemo, useRef, useState } from 'react';
import { Plus } from 'lucide-react';
import { getAppData, useAppStore } from '@/app/state';
import { isGovernorateId } from '@/domain/governorates';
import { planAreaBundle, type BundleDraft, type BundleDraftNode, type BundleDraftRoot, type BundlePlan } from '@/application/areaBundle';
import { Button, ConfirmDialog, Dialog, Field } from '@/shared/components/ui';
import { reportResult } from '@/shared/components/toast';
import { GovernorateSelect } from './GovernorateSelect';
import { AreaBundleCard } from './AreaBundleCard';
import { AreaBundleReview } from './AreaBundleReview';

let seq = 0;
const key = () => `n${++seq}`;
const emptyNode = (): BundleDraftNode => ({ key: key(), name: '', aliases: '', notes: '' });
const emptyRoot = (): BundleDraftRoot => ({ ...emptyNode(), children: [] });
const emptyDraft = (): BundleDraft => ({ governorateId: '', roots: [emptyRoot()] });
const isDirty = (d: BundleDraft) =>
  !!d.governorateId || d.roots.some((r) => [r.name, r.aliases, r.notes].some((v) => v.trim()) || r.children.some((c) => c.name.trim()));

type NodePatch = Partial<Pick<BundleDraftNode, 'name' | 'aliases' | 'notes'>>;

/**
 * «إضافة حزمة مناطق» (owner 2026-12-02, D-A100; replaces the textarea import): one Governorate,
 * repeated area cards with nested subdivisions. «إنشاء» only validates and opens «مراجعة حزمة
 * المناطق» — nothing is written until «تأكيد الإنشاء», which re-plans inside one store update
 * (all-or-nothing). If the catalogue changed since the review, the refreshed summary is shown
 * instead of writing. Closing with an unsaved draft asks before discarding it.
 */
export function AreaBundleDialog({ open, onClose, onCreated }: { open: boolean; onClose: () => void; onCreated: (governorateId: string) => void }) {
  const areas = useAppStore((s) => s.areas);
  const createAreaBundle = useAppStore((s) => s.createAreaBundle);
  const [draft, setDraft] = useState<BundleDraft>(emptyDraft);
  const [showErrors, setShowErrors] = useState(false);
  const [review, setReview] = useState<BundlePlan | null>(null);
  const [changedNotice, setChangedNotice] = useState(false);
  const [confirmDiscard, setConfirmDiscard] = useState(false);
  const [pending, setPending] = useState(false);
  const lock = useRef(false);
  const plan = useMemo(() => planAreaBundle(areas, draft, isGovernorateId), [areas, draft]);
  const nothingNew = plan.newRoots + plan.newChildren === 0;

  const reset = () => { setDraft(emptyDraft()); setShowErrors(false); setReview(null); setChangedNotice(false); };
  const finish = () => { reset(); onClose(); };
  const requestClose = () => { if (lock.current) return; if (isDirty(draft)) setConfirmDiscard(true); else finish(); };

  const setRoot = (rootKey: string, f: (r: BundleDraftRoot) => BundleDraftRoot) =>
    setDraft((d) => ({ ...d, roots: d.roots.map((r) => (r.key === rootKey ? f(r) : r)) }));
  const patchRoot = (rootKey: string, patch: NodePatch) => setRoot(rootKey, (r) => ({ ...r, ...patch }));
  const patchChild = (rootKey: string, childKey: string, patch: NodePatch) =>
    setRoot(rootKey, (r) => ({ ...r, children: r.children.map((c) => (c.key === childKey ? { ...c, ...patch } : c)) }));

  const openReview = () => {
    setShowErrors(true);
    if (plan.errors > 0 || nothingNew) return;
    setChangedNotice(false);
    setReview(plan);
  };

  const confirm = () => {
    if (!review || lock.current) return;
    lock.current = true;
    setPending(true);
    const result = createAreaBundle(draft, review.fingerprint);
    lock.current = false;
    setPending(false);
    if (result.ok) {
      reportResult(result, `أُنشئت ${result.value.createdRoots} منطقة و${result.value.createdChildren} تفرع، واستُخدم ${result.value.reused} سجل موجود`);
      const governorateId = draft.governorateId;
      finish();
      onCreated(governorateId);
      return;
    }
    if (result.code === 'plan_changed') {
      // Show the refreshed summary computed from the current catalogue; the Admin confirms again.
      setReview(planAreaBundle(getAppData().areas, draft, isGovernorateId));
      setChangedNotice(true);
      return;
    }
    reportResult(result);
    setReview(null);
  };

  const footer = review ? (
    <>
      <Button variant="outline" onClick={() => setReview(null)} disabled={pending}>رجوع للتعديل</Button>
      <Button onClick={confirm} loading={pending} disabled={review.errors > 0 || review.newRoots + review.newChildren === 0}>تأكيد الإنشاء</Button>
    </>
  ) : (
    <>
      <Button variant="outline" onClick={requestClose}>إلغاء</Button>
      <Button onClick={openReview}>إنشاء</Button>
    </>
  );

  return (
    <>
      <Dialog
        open={open}
        onClose={review ? () => (pending ? undefined : setReview(null)) : requestClose}
        size="lg"
        title={review ? 'مراجعة حزمة المناطق' : 'إضافة حزمة مناطق'}
        description={review ? 'لن يُكتب شيء قبل «تأكيد الإنشاء».' : 'محافظة واحدة، ومناطق يتفرع منها ما تحتاجه. الأسماء الموجودة تُستخدم ولا تتكرر.'}
        footer={footer}
      >
        {review ? (
          <div className="space-y-3">
            {changedNotice && (
              <p role="alert" className="rounded-xl border border-amber-300 bg-amber-50 p-3 text-sm text-amber-900">
                تغيّرت المناطق المحفوظة منذ المراجعة. هذا هو الملخص المحدّث؛ راجعه ثم أكّد مجدداً.
              </p>
            )}
            <AreaBundleReview plan={review} />
          </div>
        ) : (
          <div className="space-y-4">
            <Field label="المحافظة" required htmlFor="bundle-gov" error={showErrors ? plan.governorateError ?? null : null}>
              <GovernorateSelect id="bundle-gov" value={draft.governorateId} onChange={(e) => setDraft((d) => ({ ...d, governorateId: e.target.value }))} aria-invalid={showErrors && !!plan.governorateError} />
            </Field>
            {draft.roots.map((r, i) => (
              <AreaBundleCard
                key={r.key}
                index={i}
                root={r}
                plan={plan.roots.find((p) => p.key === r.key)}
                showErrors={showErrors}
                canRemove={draft.roots.length > 1}
                onChange={(patch) => patchRoot(r.key, patch)}
                onRemove={() => setDraft((d) => ({ ...d, roots: d.roots.filter((x) => x.key !== r.key) }))}
                onAddChild={() => setRoot(r.key, (x) => ({ ...x, children: [...x.children, emptyNode()] }))}
                onChangeChild={(childKey, patch) => patchChild(r.key, childKey, patch)}
                onRemoveChild={(childKey) => setRoot(r.key, (x) => ({ ...x, children: x.children.filter((c) => c.key !== childKey) }))}
              />
            ))}
            <Button variant="secondary" size="lg" className="w-full" icon={<Plus className="h-5 w-5" />} onClick={() => setDraft((d) => ({ ...d, roots: [...d.roots, emptyRoot()] }))}>
              إضافة منطقة جديدة
            </Button>
            {showErrors && (plan.errors > 0 || nothingNew) && (
              <p role="alert" className="text-sm text-red-700">
                {plan.errors > 0 ? `صحّح ${plan.errors} من الأخطاء قبل المتابعة.` : 'كل ما في الحزمة موجود مسبقاً — لا يوجد ما يُنشأ.'}
              </p>
            )}
          </div>
        )}
      </Dialog>
      <ConfirmDialog
        open={confirmDiscard}
        onClose={() => setConfirmDiscard(false)}
        onConfirm={finish}
        title="تجاهل الحزمة؟"
        description="لم تُنشأ المناطق التي أدخلتها بعد. إغلاق النافذة يحذف المسودة."
        confirmLabel="تجاهل المسودة"
        cancelLabel="متابعة التعديل"
        variant="danger"
      />
    </>
  );
}
