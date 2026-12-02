import fs from 'node:fs';
import path from 'node:path';
const read=p=>fs.readFileSync(p,'utf8').replace(/^\uFEFF/,'');
const write=(p,s)=>{fs.mkdirSync(path.dirname(p),{recursive:true});fs.writeFileSync(p,s);};
const replace=(p,a,b)=>{const s=read(p);if(!s.includes(a))throw Error(p+': '+a);write(p,s.replaceAll(a,b));};
const files=(p)=>fs.readdirSync(p,{withFileTypes:true}).flatMap(f=>f.isDirectory()?files(path.join(p,f.name)):[path.join(p,f.name)]);
let s=read('src/infrastructure/seed.ts');
const start=s.indexOf('export interface AppData'),end=s.indexOf('export const DEFAULT_DEMO_SETTINGS');
write('src/application/data.ts',s.slice(0,s.indexOf('import { MAX_DISPATCH_ROUNDS'))+s.slice(start,end));
write('src/infrastructure/seed.ts',s.slice(0,start)+"import { ADMIN_ACTOR, SYSTEM_ACTOR, type AppData } from '@/application/data';\nexport { ADMIN_ACTOR, SYSTEM_ACTOR, type AppData } from '@/application/data';\n\n"+s.slice(end));
for(const p of files('src/application').filter(p=>p.endsWith('.ts')&&!p.endsWith('store.ts')))write(p,read(p).replaceAll('@/infrastructure/seed','@/application/data'));
s=read('src/application/store.ts').replace("import { create } from 'zustand';","import { createStore } from 'zustand/vanilla';").replace('persist, createJSONStorage','persist, type PersistStorage').replace("import { ADMIN_ACTOR, SYSTEM_ACTOR, createSeedData, type AppData } from '@/infrastructure/seed';","import { ADMIN_ACTOR, SYSTEM_ACTOR, type AppData } from './data';").replace('export const useAppStore = create<AppState>()(', 'export const createApplicationStore = (createSeedData: () => AppData, storage: PersistStorage<AppData>) => createStore<AppState>()(').replace('storage: createJSONStorage(() => localStorage),','storage,');
s=s.slice(0,s.indexOf('/** Same-browser tab sync:'))+'export type { AppData, ServiceArea, DispatchOffer };\nexport { formatMoney };\n';
write('src/application/store.ts',s);
write('src/infrastructure/browserState.ts',`import { createJSONStorage } from 'zustand/middleware';
import type { AppData } from '@/application/data';
export const browserStorage = createJSONStorage<AppData>(() => localStorage)!;
export function observeStorage(key: string, refresh: () => void) {
  const handler = (e: StorageEvent) => { if (e.key === key) refresh(); };
  window.addEventListener('storage', handler);
  return () => window.removeEventListener('storage', handler);
}
/** Existing single-browser demo lease, outside the application policy. */
export function startSimulationClock(tick: (now: number) => void) {
  const id = Math.random().toString(36).slice(2), key = 'shahm-demo-tick-leader';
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
`);
write('src/app/state.ts',`import { useStore } from 'zustand';
import { createApplicationStore, STORAGE_KEY, type AppState } from '@/application/store';
import { createSeedData } from '@/infrastructure/seed';
import { browserStorage, observeStorage, startSimulationClock } from '@/infrastructure/browserState';
export * from '@/application/store';
const store = createApplicationStore(createSeedData, browserStorage);
export const useAppStore = Object.assign(<T = AppState>(selector: (state: AppState) => T = (s) => s as unknown as T) => useStore(store, selector), store);
export const getAppData = () => store.getState();
export const enableCrossTabSync = () => observeStorage(STORAGE_KEY, () => { void store.persist.rehydrate(); });
export const startDemoClock = () => startSimulationClock((now) => store.getState().tick(now));
`);
s=read('src/application/hooks.ts').replace("from './store'","from '@/app/state'");
s="import { startDemoClock } from '@/app/state';\n"+s.slice(0,s.indexOf('/**\n * Drives the simulation clock'))+'export function useSimulationClock() { useEffect(() => startDemoClock(), []); }\n';
write('src/shared/hooks/application.ts',s);fs.unlinkSync('src/application/hooks.ts');
s=read('src/application/session.ts').replace("from './store'","from '@/application/store'");
write('src/infrastructure/session.ts',s);fs.unlinkSync('src/application/session.ts');
write('src/app/session.ts',"export { useSession, homePathFor } from '@/infrastructure/session';\n");
for(const p of [...files('src/features'),...files('src/shared'),...files('tests'),'src/app/App.tsx'].filter(p=>/\.tsx?$/.test(p)))write(p,read(p).replaceAll('@/application/store','@/app/state').replaceAll('@/application/session','@/app/session').replaceAll('@/application/hooks','@/shared/hooks/application'));
// Run the shared presentation replacements from the reviewed migration specification.
const spec=read('tools/refine-project.py');
const lines=spec.split('\n');
let active=false;
for(const line of lines){
  if(line.startsWith('# Latest explicit'))active=true;
  if(!active||!line.startsWith('replace('))continue;
  // These replacement calls use string literals only, with JavaScript-compatible escapes.
  Function('replace',line)(replace);
}
for(const p of ['src/features/admin/dashboard/OverviewSection.tsx','src/features/admin/live-map/LiveMapStats.tsx','src/features/admin/dispatch/DispatchSummary.tsx'])replace(p,'grid grid-cols-2','grid grid-cols-1 sm:grid-cols-2');
for(const p of files('src/features').filter(p=>p.endsWith('.tsx')))write(p,read(p).replace(/min-w-\[(200|220)px\]/g,'min-w-0 w-full sm:w-auto sm:min-w-[200px]'));
for(const p of ['src/shared/components/ui/Dialog.tsx','src/shared/components/ui/Drawer.tsx']){
 s=read(p).replaceAll('flex max-h-[92vh]','flex min-h-0 max-h-[92dvh]').replaceAll('overflow-y-auto px-5 py-4','min-h-0 flex-1 overflow-y-auto overscroll-contain px-4 py-4 sm:px-5').replaceAll('flex-1 space-y-4 overflow-y-auto p-5','min-h-0 flex-1 space-y-4 overflow-y-auto overscroll-contain p-4 sm:p-5').replaceAll('className="rounded-lg p-1.5','className="shrink-0 rounded-lg p-3');
 if(p.endsWith('Drawer.tsx'))s=s.replace('useEscape, useFocusOnOpen','trapTabKey, useEscape, useFocusOnOpen').replace('tabIndex={-1}','tabIndex={-1}\n        onKeyDown={trapTabKey}');
 else s=s.replace('<div>\n            <h2','<div className="min-w-0 break-words">\n            <h2');
 write(p,s);
}
