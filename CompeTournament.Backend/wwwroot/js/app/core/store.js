import { useEffect, useReducer, useRef } from './dom.js';

export function createStore(initial) {
    let state = initial;
    const listeners = new Set();

    return {
        get: () => state,
        set(change) {
            const patch = typeof change === 'function' ? change(state) : change;
            state = { ...state, ...patch };
            listeners.forEach(listener => listener(state));
        },
        subscribe(listener) {
            listeners.add(listener);
            return () => listeners.delete(listener);
        }
    };
}

export function useStore(store, select = state => state) {
    const [, refresh] = useReducer(count => count + 1, 0);
    const shown = useRef({});
    shown.current = { select, value: select(store.get()) };

    useEffect(() => {
        const check = () => {
            if (!Object.is(shown.current.select(store.get()), shown.current.value)) {
                refresh();
            }
        };

        check();
        return store.subscribe(check);
    }, [store]);

    return shown.current.value;
}
