import { useMemo, useState } from 'react';
import { AlertTriangle, Check } from 'lucide-react';
import { useAppStore } from '@/app/state';
import { planPricingCopy, pricingCopySources } from '@/application/pricingCopy';
import { formatMoney } from '@/domain/money';
import type { Merchant } from '@/domain/types';
import { Button, Dialog, SearchField } from '@/shared/components/ui';
import { toast } from '@/shared/components/toast';
import { cn } from '@/shared/lib/cn';
import { categoryLabel } from '@/features/merchants/categories';

/**
 * «نسخ تسعيرة التوصيل» (owner, 2026-12-02): pick the source Merchant → short summary → one action.
 * When the target already has prices, one confirmation names both Merchants and the counts before
 * they are replaced. The rule itself lives in `application/pricingCopy.ts`.
 */
export function CopyMerchantPricingDialog({ target, open, onClose }: { target: Merchant; open: boolean; onClose: () => void }) {
  const merchants = useAppStore((s) => s.merchants);
  const areas = useAppStore((s) => s.areas);
  const prices = useAppStore((s) => s.prices);
  const coverage = useAppStore((s) => s.coverage);
  const copyPricing = useAppStore((s) => s.copyMerchantPricing);
  const [q, setQ] = useState('');
  const [sourceId, setSourceId] = useState('');
  const [confirming, setConfirming] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const sources = useMemo(() => pricingCopySources({ merchants, prices }, target.id), [merchants, prices, target.id]);
  const needle = q.trim();
  const listed = sources.filter((m) => !needle || m.businessName.includes(needle) || m.address.includes(needle));
  const source = sources.find((m) => m.id === sourceId);
  const plan = useMemo(() => (source ? planPricingCopy({ areas, prices, coverage }, source.id, target.id) : null), [areas, prices, coverage, source, target.id]);
  const canCopy = !!plan && plan.prices.length > 0 && !plan.unchanged && !submitting;

  const close = () => {
    if (submitting) return;
    setQ('');
    setSourceId('');
    setConfirming(false);
    setError(null);
    onClose();
  };
<<<<<<< HEAD:src/features/admin/merchant-pricing/CopyMerchantPricingDialog.tsx
  const copy = () => {
    if (!source || !canCopy) return;
    setSubmitting(true);
    const result = copyPricing(source.id, target.id);
    setSubmitting(false);
    if (!result.ok) {
      setConfirming(false);
      setError(result.error);
      return;
    }
    toast.success('تم نسخ التسعيرة بنجاح', { description: `${result.value.copied} منطقة من «${source.businessName}»` });
    setSourceId('');
    setQ('');
    setConfirming(false);
    setError(null);
    onClose();
=======
  const apply = () => {
    if (!source) return;
    const result = copyPricing(source.id, target.id, mode);
    const changed = result.ok ? result.value.changed : 0;
    if (reportResult(result, `تم نسخ ${changed} سعر من «${source.businessName}» إلى «${target.businessName}». لم تُفعَّل أي تغطية — فعّلها من صفحة المتجر.`)) close();
>>>>>>> origin/merge/yousef-omar:web_frontend/src/features/admin/merchant-pricing/CopyMerchantPricingDialog.tsx
  };
  const requestCopy = () => (plan && plan.replacedCount > 0 ? setConfirming(true) : copy());

  if (confirming && source && plan) {
    return (
      <Dialog
        open={open}
        onClose={() => setConfirming(false)}
        size="sm"
        title="تأكيد نسخ التسعيرة"
        footer={
          <>
            <Button variant="outline" className="flex-1 sm:flex-none" onClick={() => setConfirming(false)} disabled={submitting}>إلغاء</Button>
            <Button variant="danger" className="flex-1 sm:flex-none" onClick={copy} loading={submitting}>تأكيد النسخ</Button>
          </>
        }
      >
        <div className="space-y-2 text-sm text-ink-soft">
          <p>
            سيتم نسخ تسعيرة <b className="text-ink">{source.businessName}</b> إلى <b className="text-ink">{target.businessName}</b>، واستبدال إعدادات الأسعار الحالية للمتجر الهدف.
          </p>
          <p>
            سيتم نسخ <b className="text-ink">{plan.prices.length}</b> منطقة، واستبدال <b className="text-ink">{plan.replacedCount}</b> سعر حالي.
          </p>
        </div>
      </Dialog>
    );
  }

  return (
    <Dialog
      open={open}
      onClose={close}
      size="md"
      title="نسخ تسعيرة التوصيل"
      description={<>اختر المتجر الذي تريد نسخ أسعاره إلى هذا المتجر. النسخ إلى: <b className="text-ink">{target.businessName}</b></>}
      footer={
        <>
          <Button variant="outline" className="flex-1 sm:flex-none" onClick={close} disabled={submitting}>إلغاء</Button>
          <Button className="flex-1 sm:flex-none" onClick={requestCopy} disabled={!canCopy} loading={submitting}>نسخ التسعيرة</Button>
        </>
      }
    >
      <div className="space-y-4">
        {sources.length === 0 ? (
          <p className="rounded-xl bg-cream px-4 py-3 text-sm text-ink-soft">لا توجد متاجر أخرى مفعّلة لديها أسعار محفوظة للنسخ منها.</p>
        ) : (
          <div className="space-y-2">
            <SearchField label="المتجر المصدر" placeholder="ابحث عن المتجر الذي تريد نسخ تسعيرته" value={q} onChange={(e) => setQ(e.target.value)} />
            <ul className="max-h-56 divide-y divide-cream-dark overflow-y-auto rounded-xl border border-cream-deep" role="radiogroup" aria-label="المتجر المصدر">
              {listed.map((m) => {
                const selected = m.id === sourceId;
                return (
                  <li key={m.id}>
                    <button
                      type="button"
                      role="radio"
                      aria-checked={selected}
                      onClick={() => { setSourceId(m.id); setError(null); }}
                      className={cn('flex w-full items-center gap-3 px-4 py-2.5 text-start hover:bg-cream focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-inset focus-visible:ring-secondary-300', selected && 'bg-primary-50')}
                    >
                      <span className="min-w-0 flex-1">
                        <span className="block truncate text-sm font-bold">{m.businessName}</span>
                        <span className="block truncate text-xs text-ink-muted">{categoryLabel(m.category)} · {m.address}</span>
                      </span>
                      {selected && <Check className="h-4 w-4 shrink-0 text-primary" aria-hidden />}
                    </button>
                  </li>
                );
              })}
              {listed.length === 0 && <li className="p-4 text-center text-sm text-ink-muted">لا توجد متاجر مطابقة</li>}
            </ul>
          </div>
        )}

<<<<<<< HEAD:src/features/admin/merchant-pricing/CopyMerchantPricingDialog.tsx
        {source && plan && (
          <div className="space-y-2 rounded-xl bg-cream p-4 text-sm" aria-live="polite">
            <p>
              <b>{source.businessName}</b> · <b>{plan.prices.length}</b> منطقة مسعّرة
            </p>
            <ul className="space-y-0.5 text-xs text-ink-soft">
              {plan.sample.map((r) => (
                <li key={r.areaId} className="flex justify-between gap-3">
                  <span className="truncate">{r.label}</span>
                  <span className="shrink-0 font-bold">{formatMoney(r.price)}</span>
                </li>
              ))}
              {plan.prices.length > plan.sample.length && <li className="text-ink-muted">و{plan.prices.length - plan.sample.length} مناطق أخرى</li>}
            </ul>
            {plan.unchanged ? (
              <p className="font-medium text-secondary" role="status">تسعيرة هذا المتجر مطابقة للمصدر — لا يوجد ما يُنسخ.</p>
            ) : (
              <p className="text-xs text-ink-muted">
                {plan.replacedCount > 0 ? `ستُستبدل أسعار هذا المتجر الحالية (${plan.replacedCount}) لتطابق المصدر. ` : ''}
                الطلبات السابقة تحتفظ برسومها.
                {plan.skippedCount > 0 ? ` لن تُنسخ ${plan.skippedCount} منطقة محذوفة.` : ''}
              </p>
=======
          {source && preview && (
            <>
              <div className="grid gap-2 md:grid-cols-2" role="radiogroup" aria-label="طريقة النسخ">
                {MODES.map(([value, label, description]) => (
                  <button
                    key={value}
                    type="button"
                    role="radio"
                    aria-checked={mode === value}
                    onClick={() => { setMode(value); setOverwriteApproved(false); }}
                    className={cn('rounded-xl border p-3 text-start', mode === value ? 'border-primary bg-primary-50' : 'border-cream-deep hover:bg-cream')}
                  >
                    <span className="block text-sm font-bold">{label}</span>
                    <span className="block text-xs text-ink-muted">{description}</span>
                  </button>
                ))}
              </div>
              {preview.rows.length === 0 ? (
                <EmptyState title="لا توجد أسعار لدى هذا المتجر" />
              ) : (
                <PricingCopyPreviewTable preview={preview} />
              )}
              {preview.rows.length > 0 && preview.changes === 0 && <p className="text-sm font-medium text-ink-soft" role="status">لا يوجد ما يتغير بهذه الطريقة.</p>}
            </>
          )}
        </div>
      ) : (
        source && preview && (
          <div className="space-y-3 text-sm">
            <div className="space-y-1 rounded-xl bg-cream p-4">
              <p>من: <b>{source.businessName}</b></p>
              <p>إلى: <b>{target.businessName}</b></p>
              <p>إضافة <b>{preview.counts.add}</b> سعر · استبدال <b>{preview.counts.update}</b> سعر · بدون تغيير <b>{preview.counts.unchanged + preview.counts.kept + preview.counts.skipped}</b></p>
            </div>
            <p className="text-xs text-ink-muted">تنطبق الأسعار على الطلبات الجديدة فقط؛ الطلبات السابقة تحتفظ برسومها المحفوظة. النسخ يغيّر الأسعار فقط ولا يفعّل تغطية أي منطقة؛ فعّل التغطية من «تحديد جميع المناطق» أو لكل منطقة. النسخ لقطة مستقلة: تعديلات المتجر المصدر لاحقاً لا تنتقل.</p>
            {mode === 'overwrite' && (
              <div className="rounded-xl border border-red-200 bg-red-50 p-3">
                <Toggle checked={overwriteApproved} onChange={setOverwriteApproved} label={`أؤكد استبدال ${preview.counts.update} سعر حالي لهذا المتجر`} />
              </div>
>>>>>>> origin/merge/yousef-omar:web_frontend/src/features/admin/merchant-pricing/CopyMerchantPricingDialog.tsx
            )}
          </div>
        )}

        {error && (
          <p className="flex items-start gap-2 rounded-xl border border-red-200 bg-red-50 p-3 text-sm text-red-800" role="alert">
            <AlertTriangle className="mt-0.5 h-4 w-4 shrink-0" aria-hidden /> <span>لم تُنسخ التسعيرة: {error}</span>
          </p>
        )}
      </div>
    </Dialog>
  );
}
