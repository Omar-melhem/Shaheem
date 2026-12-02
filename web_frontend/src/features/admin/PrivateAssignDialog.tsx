import { useMemo, useState } from 'react';
import { useAppStore } from '@/app/state';
import { isAutoDispatchEligible } from '@/domain/dispatch';
import { useCaptainViews, useNow } from '@/shared/hooks/application';
import type { DeliveryOrder } from '@/domain/types';
import { destinationParts } from '@/domain/destination';
import { haversineMeters, formatDistance } from '@/domain/geo';
import { describeReasons } from '@/domain/eligibility';
import { formatMoney } from '@/domain/money';
import { Button, Dialog, OpenDecision } from '@/shared/components/ui';
import { CaptainStatusBadge, FreshnessBadge } from '@/shared/components/StatusBadge';
import { reportResult } from '@/shared/components/toast';
import { cn } from '@/shared/lib/cn';

/**
 * Manual dispatch for one order.
 * - Instant order: a private offer to one eligible Captain (SRS §4.8), who accepts it in the app.
 * - Scheduled order (owner 2026-12-02): after coordinating on WhatsApp outside the system, Admin
 *   confirms one Captain's **future commitment**. No offer and no second acceptance: the Captain later
 *   presses «بدء الذهاب للاستلام». Only an active account is required now; availability and the
 *   one-active-delivery rule are checked when the Captain starts.
 */
export function PrivateAssignDialog({ order, onClose }: { order: DeliveryOrder | null; onClose: () => void }) {
  const now = useNow(5000);
  const views = useCaptainViews(now);
  const confirmCommitment = useAppStore((s) => s.confirmScheduledCommitment);
  const timeout = useAppStore((s) => s.demo.offerTimeoutSec);
  const assignPrivate = useAppStore((s) => s.assignPrivate);
  const [selected, setSelected] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  const ranked = useMemo(() => {
    if (!order) return [];
    return views
      .map((v) => ({ ...v, distance: v.captain.lastLocation ? haversineMeters(v.captain.lastLocation.position, order.pickup.position) : Infinity }))
      .sort((a, b) => Number(b.eligibility.eligible) - Number(a.eligibility.eligible) || a.distance - b.distance);
  }, [views, order]);

  const close = () => {
    setSelected(null);
    onClose();
  };

  const scheduled = !!order && !isAutoDispatchEligible(order);
  const submit = () => {
    if (!order || !selected) return;
    setSubmitting(true);
    const ok = scheduled
      ? reportResult(confirmCommitment(order.id, selected), 'تم تأكيد الالتزام المؤجل للكابتن')
      : reportResult(assignPrivate(order.id, selected), 'تم إرسال العرض الخاص للكابتن');
    setSubmitting(false);
    if (ok) close();
  };

  return (
    <Dialog
      open={!!order}
      onClose={close}
      size="lg"
      title={`${scheduled ? 'تأكيد التزام مؤجل' : 'إسناد خاص'} — ${order?.reference ?? ''}`}
      description={scheduled ? 'اختر الكابتن الذي تم التنسيق معه عبر واتساب. لا يحتاج إلى قبول ثانٍ؛ يبدأ الرحلة بنفسه بزر «بدء الذهاب للاستلام».' : 'يظهر العرض للكابتن المختار فقط. يُعاد التحقق من الأهلية عند الإرسال وعند القبول.'}
      footer={
        <>
          <Button variant="outline" onClick={close}>
            إلغاء
          </Button>
          <Button onClick={submit} disabled={!selected} loading={submitting}>
            {scheduled ? 'تأكيد الالتزام' : 'إرسال العرض الخاص'}
          </Button>
        </>
      }
    >
      {order && (
        <div className="space-y-3">
          <div className="rounded-xl bg-cream px-4 py-3 text-sm">
            <b>{order.areaName}</b>{destinationParts(order).place && ` · ${destinationParts(order).place}`} · {formatMoney(order.deliveryPrice)}
          </div>
          <ul className="space-y-2" role="radiogroup" aria-label="اختر الكابتن">
            {ranked.map((v) => {
              const disabled = scheduled ? v.captain.status !== 'active' : !v.eligibility.eligible;
              return (
                <li key={v.captain.id}>
                  <button
                    role="radio"
                    aria-checked={selected === v.captain.id}
                    disabled={disabled}
                    onClick={() => setSelected(v.captain.id)}
                    className={cn(
                      'flex w-full flex-wrap items-center gap-3 rounded-xl border p-3 text-start transition-colors',
                      selected === v.captain.id ? 'border-primary bg-primary-50' : 'border-cream-deep bg-white hover:bg-cream',
                      disabled && 'cursor-not-allowed opacity-60 hover:bg-white',
                    )}
                  >
                    <div className="min-w-0 flex-1">
                      <p className="font-bold">{v.captain.fullName}</p>
                      <p className="text-xs text-ink-muted">
                        {Number.isFinite(v.distance) ? `${formatDistance(v.distance)} من التاجر (خط مستقيم)` : 'لا يوجد موقع'} · رصيد {formatMoney(v.balance)}
                      </p>
                      {disabled && <p className="mt-1 text-xs font-medium text-red-700">{scheduled ? 'الحساب غير مفعّل' : `غير مؤهل: ${describeReasons(v.eligibility.reasons)}`}</p>}
                    </div>
                    <CaptainStatusBadge status={v.opStatus} />
                    <FreshnessBadge freshness={v.freshness} />
                  </button>
                </li>
              );
            })}
          </ul>
          {scheduled ? <OpenDecision id="O-04">تعديل الموعد بعد التأكيد، والبدء المبكر، وعدم الحضور غير محسومة بعد ولا ينفذها هذا النموذج.</OpenDecision> : <OpenDecision id="O-006 / O-031">مهلة العرض الخاص {timeout} ثانية (قيمة تجريبية). عند الرفض أو انتهاء المهلة يعود الطلب إلى طابور الإدارة. تجاوز قيود الأهلية غير مسموح.</OpenDecision>}
        </div>
      )}
    </Dialog>
  );
}
