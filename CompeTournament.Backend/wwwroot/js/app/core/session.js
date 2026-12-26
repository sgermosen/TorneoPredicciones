import { api } from './api.js';
import { createStore } from './store.js';
import { sportsbook } from './hub.js';

export const session$ = createStore({ ready: false, error: null, user: null, wallets: [], points: [], unread: 0 });

export async function startSession() {
    try {
        const [user, wallets, points, unread] = await Promise.all([
            api.get('auth/me'),
            api.get('wallet'),
            api.get('wallet/points'),
            api.get('notifications/unread-count')
        ]);
        session$.set({ ready: true, error: null, user, wallets, points, unread });
    } catch (error) {
        session$.set({ error });
        return;
    }

    sportsbook.on('WalletChanged', refreshWallets);
    sportsbook.on('NotificationReceived', () => session$.set(state => ({ unread: state.unread + 1 })));
    sportsbook.start();
}

export async function refreshWallets() {
    const [wallets, points] = await Promise.all([api.get('wallet'), api.get('wallet/points')]);
    session$.set({ wallets, points });
}

export function findWallet(wallets, kind, scopeId = 0) {
    return wallets.find(wallet => wallet.kind === kind && wallet.scopeId === scopeId);
}
