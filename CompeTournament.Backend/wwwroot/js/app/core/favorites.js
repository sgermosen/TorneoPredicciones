import { api } from './api.js';
import { createStore, useStore } from './store.js';
import { toast } from '../ui/feedback.js';

export const favorites$ = createStore({ items: [], keys: new Set() });

function keep(items) {
    favorites$.set({ items, keys: new Set(items.map(item => `${item.kind}:${item.key}`)) });
}

export function useFavoritesFirst(sports) {
    const keys = useStore(favorites$, state => state.keys);
    const rank = sport => (keys.has(`Sport:${sport.code}`) ? 0 : 1);
    return [...sports].sort((a, b) => rank(a) - rank(b));
}

export async function loadFavorites() {
    keep(await api.get('favorites'));
}

export async function toggleFavorite(kind, key, name) {
    const { items } = favorites$.get();
    const marked = items.some(item => item.kind === kind && item.key === String(key));
    keep(marked
        ? items.filter(item => !(item.kind === kind && item.key === String(key)))
        : [...items, { kind, key: String(key), name }]);

    try {
        await (marked ? api.del(`favorites/${kind}/${key}`) : api.put(`favorites/${kind}/${key}`));
    } catch (error) {
        keep(items);
        toast(error.message, { tone: 'loss' });
    }
}
