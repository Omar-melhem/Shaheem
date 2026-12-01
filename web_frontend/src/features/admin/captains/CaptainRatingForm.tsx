import { useState } from 'react';
import { Star } from 'lucide-react';
import { useAppStore } from '@/app/state';
import type { Captain } from '@/domain/types';
import { Button, Textarea } from '@/shared/components/ui';
import { reportResult } from '@/shared/components/toast';
import { cn } from '@/shared/lib/cn';

/**
 * The Captain's current rating out of 5, set by Admin (owner decision 2026-12-02; one value, not an
 * average of trips or merchants). The value is shown to the Captain on their account; every change
 * is audited with before/after, actor and time. Admin notes stay internal (never shown to the
 * Captain or any Merchant). Used in the Captain drawer and the row «تقييم» dialog.
 */
export function CaptainRatingForm({ captain, onSaved }: { captain: Captain; onSaved?: () => void }) {
  const rateCaptain = useAppStore((s) => s.rateCaptain);
  const [rating, setRating] = useState<number | undefined>(captain.rating);
  const [notes, setNotes] = useState(captain.adminNotes ?? '');

  const save = () => {
    if (reportResult(rateCaptain(captain.id, rating, notes), 'تم حفظ التقييم')) onSaved?.();
  };

  return (
    <div className="space-y-3">
      <div className="flex items-center gap-1" role="radiogroup" aria-label="التقييم من 5">
        {[1, 2, 3, 4, 5].map((n) => (
          <button key={n} type="button" role="radio" aria-checked={rating === n} aria-label={`${n} من 5`} onClick={() => setRating(rating === n ? undefined : n)}>
            <Star className={cn('h-6 w-6', rating && n <= rating ? 'fill-sand text-sand-dark' : 'text-cream-deep')} />
          </button>
        ))}
      </div>
      <Textarea value={notes} onChange={(e) => setNotes(e.target.value)} placeholder="ملاحظات إدارية داخلية" aria-label="ملاحظات إدارية" />
      <Button size="sm" variant="outline" onClick={save}>حفظ التقييم</Button>
      <p className="text-xs text-ink-muted">يظهر التقييم للكابتن في حسابه، ويُسجَّل كل تغيير مع المدير والوقت. الملاحظات الإدارية داخلية ولا تظهر للكابتن أو التاجر.</p>
    </div>
  );
}
