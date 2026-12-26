import { createStore } from './store.js';

export const install$ = createStore({ prompt: null });

window.addEventListener('beforeinstallprompt', event => {
    event.preventDefault();
    install$.set({ prompt: event });
});

window.addEventListener('appinstalled', () => install$.set({ prompt: null }));

export async function installApp() {
    const { prompt } = install$.get();
    install$.set({ prompt: null });
    await prompt.prompt();
}

export function startWorker() {
    if ('serviceWorker' in navigator) {
        navigator.serviceWorker.register('/sw.js').catch(() => { });
    }
}
