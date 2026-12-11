import { useSyncExternalStore } from 'react';
type InstallEvent = Event & { prompt: () => Promise<void>; userChoice: Promise<{ outcome: string }> };
let pending: InstallEvent | null = null;
const listeners = new Set<() => void>();
const notify = () => listeners.forEach((listener) => listener());
window.addEventListener('beforeinstallprompt', (event) => { event.preventDefault(); pending = event as InstallEvent; notify(); });
window.addEventListener('appinstalled', () => { pending = null; notify(); });
export function useInstall() {
  const event = useSyncExternalStore((listener) => { listeners.add(listener); return () => { listeners.delete(listener); }; }, () => pending);
  return event ? async () => { await event.prompt(); await event.userChoice; pending = null; notify(); } : null;
}

export function useInstalled() {
  const query = window.matchMedia('(display-mode: standalone)');
  return useSyncExternalStore(
    (listener) => { query.addEventListener('change', listener); window.addEventListener('appinstalled', listener); return () => { query.removeEventListener('change', listener); window.removeEventListener('appinstalled', listener); }; },
    () => query.matches || Boolean((navigator as Navigator & { standalone?: boolean }).standalone),
  );
}
