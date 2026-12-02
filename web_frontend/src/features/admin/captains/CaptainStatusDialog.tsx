import { useAppStore, captainActiveOrder } from '@/app/state';
import type { Captain } from '@/domain/types';
import { ConfirmDialog } from '@/shared/components/ui';
import { reportResult } from '@/shared/components/toast';

/**
 * Confirms activating / deactivating a Captain account. Account activity, availability, eligibility
 * and an active delivery are separate: deactivation withdraws unaccepted offers and blocks new ones;
 * it is refused while the Captain has an active delivery (existing guard — no automatic
 * cancel/reassign); activation never makes the Captain Available.
 */
export function CaptainStatusDialog({ captain, onClose }: { captain: Captain | null; onClose: () => void }) {
  const setCaptainStatus = useAppStore((s) => s.setCaptainStatus);
  const busy = useAppStore((s) => (captain ? !!captainActiveOrder(s, captain.id) : false));
  const active = captain?.status === 'active';
  return (
    <ConfirmDialog
      open={!!captain}
      onClose={onClose}
      onConfirm={() => captain && reportResult(setCaptainStatus(captain.id, !active), active ? 'تم إيقاف الكابتن' : 'تم تفعيل الكابتن')}
      title={active ? `إيقاف حساب ${captain?.fullName ?? ''}؟` : `تفعيل حساب ${captain?.fullName ?? ''}؟`}
      description={
        active
          ? busy
            ? 'لدى الكابتن توصيل نشط، لذلك لا يمكن إيقاف الحساب الآن. أكمل التوصيل أو عالجه من الطلبات أولاً؛ لا يُلغى الطلب تلقائياً.'
            : 'ستُسحب أي عروض قائمة له ولن يستقبل عروضاً جديدة. لا يُمحى أي سجل مالي أو تاريخي.'
          : 'يُفعَّل الحساب فقط؛ يبقى الكابتن «غير متاح» حتى يفعّل توفره بنفسه.'
      }
      variant={active ? 'danger' : 'secondary'}
    />
  );
}
