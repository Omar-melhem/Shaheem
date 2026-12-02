// @vitest-environment jsdom
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { render, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { useAppStore } from '@/app/state';
import { COUNT_RANGE_ERROR } from '@/application/merchantPricingFilters';
import { CopyMerchantPricingDialog } from '@/features/admin/merchant-pricing/CopyMerchantPricingDialog';
import { MerchantPricingPage } from '@/features/admin/merchant-pricing/MerchantPricingPage';

const S = () => useAppStore.getState();
const merchant = (id: string) => S().merchants.find((m) => m.id === id)!;
const rows = (id: string) => S().prices.filter((p) => p.merchantId === id).map((p) => `${p.areaId}:${p.price}`).sort();

beforeEach(() => S().resetDemo());

describe('نسخ تسعيرة التوصيل dialog', () => {
  it('names the target, lists sources without it, and keeps the action disabled until a source is chosen', () => {
    render(<CopyMerchantPricingDialog target={merchant('m-zahra')} open onClose={() => {}} />);
    const dialog = screen.getByRole('dialog', { name: 'نسخ تسعيرة التوصيل' });
    expect(dialog.textContent).toContain('متجر زهرة البلد');
    const options = within(dialog).getAllByRole('radio').map((r) => r.textContent);
    expect(options.some((t) => t?.includes('متجر زهرة البلد'))).toBe(false);
    expect(options.some((t) => t?.includes('صيدلية الريحان'))).toBe(false); // inactive source
    expect(within(dialog).getByRole('button', { name: 'نسخ التسعيرة' })).toBeDisabled();
    expect(within(dialog).queryByRole('table')).not.toBeInTheDocument(); // no row-by-row comparison table
    expect(within(dialog).queryByText('إكمال الناقص فقط')).not.toBeInTheDocument();
  });

  it('search filters sources; choosing one shows a short summary', async () => {
    render(<CopyMerchantPricingDialog target={merchant('m-zahra')} open onClose={() => {}} />);
    const dialog = screen.getByRole('dialog');
    await userEvent.type(within(dialog).getByLabelText('المتجر المصدر', { selector: 'input' }), 'السنابل');
    expect(within(dialog).getAllByRole('radio')).toHaveLength(1);
    await userEvent.click(within(dialog).getByRole('radio', { name: /مطعم السنابل/ }));
    expect(within(dialog).getByText(/منطقة مسعّرة/)).toBeInTheDocument();
    expect(within(dialog).getByRole('button', { name: 'نسخ التسعيرة' })).toBeEnabled();
  });

  it('a target with prices gets one confirmation; cancel changes nothing; confirm copies once and closes', async () => {
    const onClose = vi.fn();
    const audits = S().pricingAudit.length;
    const before = rows('m-zahra');
    render(<CopyMerchantPricingDialog target={merchant('m-zahra')} open onClose={onClose} />);
    await userEvent.click(screen.getByRole('radio', { name: /مطعم السنابل/ }));
    await userEvent.click(screen.getByRole('button', { name: 'نسخ التسعيرة' }));
    const confirm = screen.getByRole('dialog', { name: 'تأكيد نسخ التسعيرة' });
    expect(confirm.textContent).toContain('مطعم السنابل');
    expect(confirm.textContent).toContain('متجر زهرة البلد');
    await userEvent.click(within(confirm).getByRole('button', { name: 'إلغاء' }));
    expect(rows('m-zahra')).toEqual(before);
    expect(screen.getByRole('radio', { name: /مطعم السنابل/ })).toHaveAttribute('aria-checked', 'true'); // selection kept
    await userEvent.click(screen.getByRole('button', { name: 'نسخ التسعيرة' }));
    await userEvent.click(screen.getByRole('button', { name: 'تأكيد النسخ' }));
    expect(rows('m-zahra')).toEqual(rows('m-sanabel'));
    expect(onClose).toHaveBeenCalledTimes(1);
    expect(S().pricingAudit.length).toBe(audits + 1); // exactly one copy
  });

  it('a failure stays open, keeps the source and explains it', async () => {
    const original = S().copyMerchantPricing;
    useAppStore.setState({ copyMerchantPricing: () => ({ ok: false, error: 'تعذّر حفظ البيانات' }) });
    const onClose = vi.fn();
    const target = merchant('m-zahra');
    useAppStore.setState({ prices: S().prices.filter((p) => p.merchantId !== 'm-zahra') }); // no confirm step
    render(<CopyMerchantPricingDialog target={target} open onClose={onClose} />);
    await userEvent.click(screen.getByRole('radio', { name: /مطعم السنابل/ }));
    await userEvent.click(screen.getByRole('button', { name: 'نسخ التسعيرة' }));
    expect(screen.getByRole('alert').textContent).toContain('تعذّر حفظ البيانات');
    expect(onClose).not.toHaveBeenCalled();
    expect(screen.getByRole('radio', { name: /مطعم السنابل/ })).toHaveAttribute('aria-checked', 'true');
    useAppStore.setState({ copyMerchantPricing: original });
  });
});

describe('priced-zone filters', () => {
  const renderPage = () => render(<MemoryRouter><MerchantPricingPage /></MemoryRouter>);

  it('starts empty (no contradictory defaults); min > max shows an inline error and is not applied', async () => {
    renderPage();
    const group = screen.getByRole('group', { name: 'عدد المناطق المسعّرة' });
    const [from, to] = within(group).getAllByRole('textbox');
    expect(from).toHaveValue('');
    expect(to).toHaveValue('');
    const all = screen.getAllByRole('listitem').length;
    await userEvent.type(from, '5');
    await userEvent.type(to, '1');
    const error = within(group).getByText(COUNT_RANGE_ERROR);
    expect(from).toHaveAttribute('aria-describedby', error.id);
    expect(screen.getAllByRole('listitem')).toHaveLength(all); // invalid range ignored, list not emptied
  });

  it('مسح الفلاتر clears area, both bounds and the error but keeps the name search', async () => {
    renderPage();
    await userEvent.type(screen.getByLabelText('بحث عن تاجر'), 'م');
    await userEvent.selectOptions(screen.getByLabelText('له سعر في منطقة'), 'a-khalda');
    const group = screen.getByRole('group', { name: 'عدد المناطق المسعّرة' });
    const [from, to] = within(group).getAllByRole('textbox');
    await userEvent.type(from, '5');
    await userEvent.type(to, '1');
    await userEvent.click(screen.getByRole('button', { name: 'مسح الفلاتر' }));
    expect(screen.getByLabelText('له سعر في منطقة')).toHaveValue('');
    expect(from).toHaveValue('');
    expect(to).toHaveValue('');
    expect(within(group).queryByText(COUNT_RANGE_ERROR)).not.toBeInTheDocument();
    expect(screen.getByLabelText('بحث عن تاجر')).toHaveValue('م');
  });
});
