from pathlib import Path
import re

root = Path(__file__).resolve().parents[1]
def read(p): return (root / p).read_text(encoding='utf-8-sig')
def write(p,s):
    f=root/p
    f.parent.mkdir(parents=True,exist_ok=True)
    f.write_text(s,encoding='utf-8')
def replace(p,a,b):
    s=read(p)
    assert a in s,(p,a)
    write(p,s.replace(a,b))

# Application contracts belong inward, independently of demo fixtures.
s=read('src/infrastructure/seed.ts')
start=s.index('export interface AppData')
end=s.index('export const DEFAULT_DEMO_SETTINGS')
contracts=s[start:end]
imports=s[:s.index("import { MAX_DISPATCH_ROUNDS")]
write('src/application/data.ts',imports+contracts)
write('src/infrastructure/seed.ts',s[:start]+"import { ADMIN_ACTOR, SYSTEM_ACTOR, type AppData } from '@/application/data';\nexport { ADMIN_ACTOR, SYSTEM_ACTOR, type AppData } from '@/application/data';\n\n"+s[end:])
for p in (root/'src/application').glob('*.ts'):
    if p.name=='store.ts': continue
    t=p.read_text(encoding='utf-8-sig').replace("@/infrastructure/seed","@/application/data")
    p.write_text(t,encoding='utf-8')

# The composition root injects seed and storage; the application store has no React/browser imports.
p='src/application/store.ts'
s=read(p).replace("import { create } from 'zustand';","import { createStore } from 'zustand/vanilla';")
s=s.replace("persist, createJSONStorage","persist, type PersistStorage")
s=s.replace("import { ADMIN_ACTOR, SYSTEM_ACTOR, createSeedData, type AppData } from '@/infrastructure/seed';","import { ADMIN_ACTOR, SYSTEM_ACTOR, type AppData } from './data';")
s=s.replace('export const useAppStore = create<AppState>()(', 'export const createApplicationStore = (createSeedData: () => AppData, storage: PersistStorage<AppData>) => createStore<AppState>()(')
s=s.replace('storage: createJSONStorage(() => localStorage),','storage,')
s=s[:s.index('/** Same-browser tab sync:')]+"export type { AppData, ServiceArea, DispatchOffer };\nexport { formatMoney };\n"
write(p,s)
write('src/infrastructure/browserState.ts', '''import { createJSONStorage } from 'zustand/middleware';
import type { AppData } from '@/application/data';

export const browserStorage = createJSONStorage<AppData>(() => localStorage)!;
export const sessionStorageAdapter = createJSONStorage(() => sessionStorage)!;

export function observeStorage(key: string, refresh: () => void) {
  const handler = (e: StorageEvent) => { if (e.key === key) refresh(); };
  window.addEventListener('storage', handler);
  return () => window.removeEventListener('storage', handler);
}

/** Existing single-browser demo lease; no dispatch policy lives in the adapter. */
export function startSimulationClock(tick: (now: number) => void) {
  const id = Math.random().toString(36).slice(2);
  const key = 'shahm-demo-tick-leader';
  const timer = setInterval(() => {
    const now = Date.now();
    try {
      const raw = localStorage.getItem(key);
      const leader = raw ? JSON.parse(raw) as { id: string; at: number } : null;
      if (leader && leader.id !== id && now - leader.at < 3000) return;
      localStorage.setItem(key, JSON.stringify({ id, at: now }));
    } catch { /* Storage unavailable: retain local demo ticking. */ }
    tick(now);
  }, 1000);
  return () => clearInterval(timer);
}
''')
write('src/app/state.ts', '''import { useStore } from 'zustand';
import { createApplicationStore, STORAGE_KEY, type AppState } from '@/application/store';
import { createSeedData } from '@/infrastructure/seed';
import { browserStorage, observeStorage, startSimulationClock } from '@/infrastructure/browserState';

export * from '@/application/store';
const store = createApplicationStore(createSeedData, browserStorage);
export const useAppStore = Object.assign(<T = AppState>(selector: (state: AppState) => T = (s) => s as unknown as T) => useStore(store, selector), store);
export const getAppData = () => store.getState();
export const enableCrossTabSync = () => observeStorage(STORAGE_KEY, () => { void store.persist.rehydrate(); });
export const startDemoClock = () => startSimulationClock((now) => store.getState().tick(now));
''')
s=read('src/application/hooks.ts').replace("from './store'","from '@/app/state'")
s=s[:s.index('/**\n * Drives the simulation clock')]+'''/** Presentation lifecycle delegates the browser lease to the composition root. */
export function useSimulationClock() {
  useEffect(() => startDemoClock(), []);
}
'''
s="import { startDemoClock } from '@/app/state';\n"+s
write('src/shared/hooks/application.ts',s)
(root/'src/application/hooks.ts').unlink()
# Session persistence and React binding are outer adapters, not application rules.
s=read('src/application/session.ts').replace("from './store'","from '@/application/store'")
write('src/app/session.ts',s.replace("storage: createJSONStorage(() => sessionStorage)","storage: createJSONStorage(() => sessionStorage)"))
(root/'src/application/session.ts').unlink()
for base in ['src/features','src/shared','tests']:
    for f in (root/base).rglob('*'):
        if f.suffix not in ('.ts','.tsx'): continue
        s=f.read_text(encoding='utf-8-sig').replace('@/application/store','@/app/state').replace('@/application/session','@/app/session').replace('@/application/hooks','@/shared/hooks/application')
        f.write_text(s,encoding='utf-8')
replace('src/app/App.tsx','@/application/store','@/app/state')
replace('src/app/App.tsx','@/application/hooks','@/shared/hooks/application')

# Latest explicit requirement supersedes the older optional-phone policy, without changing historical orders.
replace('src/application/store.ts','if (!isValidOptionalPhone(input.customerPhone))','if (!isValidPhone(input.customerPhone ?? \'\'))')
replace('src/features/merchant/request-captain/useRequestCaptainForm.ts','PHONE_ERROR, isValidOptionalPhone','PHONE_ERROR, isValidPhone')
replace('src/features/merchant/request-captain/useRequestCaptainForm.ts','!isValidOptionalPhone(form.customerPhone)','!isValidPhone(form.customerPhone)')
replace('src/features/merchant/request-captain/RequestCaptainPanel.tsx','label="رقم هاتف العميل" optional','label="رقم هاتف العميل" required')
replace('src/features/merchant/request-captain/RequestCaptainPanel.tsx','<PhoneField value=','<PhoneField required value=')

# Shared responsive primitives fix their consumers centrally.
replace('src/shared/components/ui/Inputs.tsx',"'w-full rounded-xl","'min-w-0 max-w-full w-full rounded-xl")
replace('src/shared/components/ui/Inputs.tsx',"'relative block w-full'","'relative block min-w-0 max-w-full w-full'")
replace('src/shared/components/ui/Card.tsx',"'rounded-2xl border","'min-w-0 break-words rounded-2xl border")
replace('src/shared/components/ui/PageHeader.tsx','<div>','<div className="min-w-0">')
replace('src/shared/components/ui/PageHeader.tsx','className="flex flex-wrap items-center gap-2"','className="flex w-full flex-wrap items-center gap-2 sm:w-auto [&>a]:min-h-11 [&>a]:justify-center"')
replace('src/features/admin/dispatch/DispatchPage.tsx','min-w-[240px] flex-1','min-w-0 basis-full flex-1 xl:basis-60')
replace('src/features/merchant/request-captain/RequestTypeSelector.tsx','grid grid-cols-2 gap-3','grid grid-cols-1 gap-3 sm:grid-cols-2')
replace('src/features/admin/live-map/LiveMapPage.tsx','xl:grid-cols-[1fr_340px]','xl:grid-cols-[minmax(0,1fr)_340px]')
replace('src/features/admin/live-map/LiveMapPage.tsx','h-[64vh] min-h-[460px]','h-[clamp(260px,55dvh,620px)]')
for p in ['src/features/admin/dashboard/OverviewSection.tsx','src/features/admin/live-map/LiveMapStats.tsx','src/features/admin/dispatch/DispatchSummary.tsx']:
    s=read(p).replace('grid grid-cols-2','grid grid-cols-1 sm:grid-cols-2')
    write(p,s)
for f in (root/'src/features').rglob('*.tsx'):
    s=f.read_text(encoding='utf-8')
    s=re.sub(r'min-w-\[(200|220)px\]', 'min-w-0 w-full sm:w-auto sm:min-w-[$1px]',s)
    s=s.replace('sm:min-w-[$1px]','sm:min-w-[200px]')
    f.write_text(s,encoding='utf-8')

replace('src/features/merchant/MerchantHeader.tsx','items-center gap-2 px-4 py-3','flex-wrap items-center gap-1 px-3 py-3 sm:flex-nowrap sm:gap-2 sm:px-4')
replace('src/features/merchant/MerchantHeader.tsx','className="h-11"','className="h-9 sm:h-11"')
replace('src/features/merchant/MerchantHeader.tsx','min-w-0 flex-1 border-s border-cream-deep ps-4','min-w-0 basis-[calc(100%-5rem)] flex-1 border-s border-cream-deep ps-2 sm:basis-auto sm:ps-4')
replace('src/features/captain/CaptainApp.tsx','px-4 py-6 lg:flex-row','px-0 py-0 sm:px-4 sm:py-6 lg:flex-row')
replace('src/features/captain/CaptainApp.tsx','max-w-xs space-y-2 text-center','hidden max-w-xs space-y-2 text-center sm:block')
replace('src/features/captain/CaptainApp.tsx','h-[min(820px,calc(100vh-90px))]','h-[100dvh] sm:h-[min(820px,calc(100dvh-90px))]')
replace('src/features/captain/CaptainApp.tsx','rounded-[2.5rem] border-[10px]','sm:rounded-[2.5rem] sm:border-[10px]')
replace('src/features/captain/CaptainApp.tsx','<main className="flex-1 overflow-y-auto">','<main className="min-h-0 flex-1 overflow-y-auto overscroll-contain">')
replace('src/features/captain/CaptainApp.tsx','bg-white pb-2','bg-white pb-[max(0.5rem,env(safe-area-inset-bottom))]')
replace('src/features/captain/CaptainApp.tsx','flex flex-col items-center gap-0.5 py-2','flex min-h-12 min-w-0 flex-col items-center justify-center gap-0.5 py-2')
replace('src/features/admin/AdminLayout.tsx','items-center gap-3 border-b','items-center gap-1 border-b sm:gap-3')
replace('src/features/admin/AdminLayout.tsx','z-50 w-80 overflow-hidden','z-50 w-[min(20rem,calc(100vw-2rem))] overflow-hidden')
replace('src/features/admin/AdminLayout.tsx','absolute end-0 top-12','fixed inset-x-4 top-16 sm:absolute sm:inset-x-auto sm:end-0 sm:top-12')
replace('src/features/admin/AdminLayout.tsx','<main className="mx-auto w-full','<main className="mx-auto min-w-0 w-full')

for p in ['src/shared/components/ui/Dialog.tsx','src/shared/components/ui/Drawer.tsx']:
    s=read(p).replace('flex max-h-[92vh]','flex min-h-0 max-h-[92dvh]').replace('overflow-y-auto px-5 py-4','min-h-0 flex-1 overflow-y-auto overscroll-contain px-4 py-4 sm:px-5').replace('flex-1 space-y-4 overflow-y-auto p-5','min-h-0 flex-1 space-y-4 overflow-y-auto overscroll-contain p-4 sm:p-5')
    s=s.replace('gap-2 border-t','gap-2 pb-[max(0.75rem,env(safe-area-inset-bottom))] border-t').replace('className="rounded-lg p-1.5','className="shrink-0 rounded-lg p-3')
    if p.endswith('Drawer.tsx'):
        s=s.replace('useEscape, useFocusOnOpen','trapTabKey, useEscape, useFocusOnOpen').replace('tabIndex={-1}','tabIndex={-1}\n        onKeyDown={trapTabKey}')
    else:
        s=s.replace('<div>\n            <h2','<div className="min-w-0 break-words">\n            <h2')
    write(p,s)
